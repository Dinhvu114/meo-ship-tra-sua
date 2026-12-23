// Tests of firestore.rules against the Firebase emulator, with the same web requests the game sends.
// Run: see README.md in this folder. Needs no npm packages.
import { test, before, beforeEach } from 'node:test';
import assert from 'node:assert/strict';

const PROJECT = 'demo-catship'; // "demo-" projects exist only in the emulator
const AUTH = 'http://127.0.0.1:9099/identitytoolkit.googleapis.com/v1';
const STORE = `http://127.0.0.1:8080/v1/projects/${PROJECT}/databases/(default)/documents`;

/** Makes an anonymous account, like the game does. */
async function signUp() {
  const answer = await fetch(`${AUTH}/accounts:signUp?key=emulator`, {
    method: 'POST', headers: { 'Content-Type': 'application/json' }, body: '{"returnSecureToken":true}',
  });
  const { idToken, localId } = await answer.json();
  return { idToken, uid: localId };
}

/** Sends a request to the database and returns the HTTP status (200 = allowed, 403 = refused by the rules). */
async function call(method, path, who, body) {
  const headers = { 'Content-Type': 'application/json' };
  if (who) headers.Authorization = `Bearer ${who.idToken}`;
  const answer = await fetch(STORE + path, { method, headers, body: body && JSON.stringify(body) });
  const text = await answer.text();
  return { status: answer.status, json: text ? JSON.parse(text) : null };
}

const text = (value) => ({ stringValue: value });
const whole = (value) => ({ integerValue: String(value) });
const row = (name, score) => ({ fields: { name: text(name), score: whole(score) } });
const write = (who, uid, body) => call('PATCH', `/scores/${uid}`, who, body);
const topQuery = { structuredQuery: { from: [{ collectionId: 'scores' }], orderBy: [{ field: { fieldPath: 'score' }, direction: 'DESCENDING' }], limit: 10 } };
const countAbove = (score) => ({
  structuredAggregationQuery: {
    structuredQuery: { from: [{ collectionId: 'scores' }], where: { fieldFilter: { field: { fieldPath: 'score' }, op: 'GREATER_THAN', value: whole(score) } } },
    aggregations: [{ alias: 'above', count: {} }],
  },
});

let ann, bob;
before(async () => { [ann, bob] = await Promise.all([signUp(), signUp()]); });
beforeEach(async () => { // empty the database (only the emulator has this address)
  await fetch(`http://127.0.0.1:8080/emulator/v1/projects/${PROJECT}/databases/(default)/documents`, { method: 'DELETE' });
});

async function allowed(promise) { assert.equal((await promise).status, 200); }
async function refused(promise) { assert.equal((await promise).status, 403); }

test('a player creates their own row and reads it back', async () => {
  await allowed(write(ann, ann.uid, row('Bé Ba', 1234)));
  const { json } = await call('GET', `/scores/${ann.uid}`, ann);
  assert.deepEqual(json.fields, row('Bé Ba', 1234).fields);
});

test('nobody writes the row of another player', async () => {
  await refused(write(bob, ann.uid, row('Bé Ba', 1234)));
  await allowed(write(ann, ann.uid, row('Bé Ba', 1234)));
  await refused(write(bob, ann.uid, row('Hacked', 2000)));
});

test('without an account nothing can be written or read', async () => {
  await refused(write(null, 'someone', row('Bé Ba', 1234)));
  await refused(call('GET', '/scores/someone', null));
  await refused(call('POST', ':runQuery', null, topQuery));
});

test('the score goes up or stays, never down', async () => {
  await allowed(write(ann, ann.uid, row('Bé Ba', 500)));
  await allowed(write(ann, ann.uid, row('Bé Ba', 510)));
  await refused(write(ann, ann.uid, row('Bé Ba', 500)));
});

test('the nickname can change without a new score', async () => {
  await allowed(write(ann, ann.uid, row('Bé Ba', 500)));
  await allowed(write(ann, ann.uid, row('Trà Đá', 500)));
});

test('nobody deletes, not even the owner', async () => {
  await allowed(write(ann, ann.uid, row('Bé Ba', 500)));
  await refused(call('DELETE', `/scores/${ann.uid}`, ann));
  await refused(call('DELETE', `/scores/${ann.uid}`, bob));
});

test('the score is a whole number from 1 to 100000', async () => {
  for (const score of [1, 100000]) await allowed(write(ann, ann.uid, row('Bé Ba', score)));
  for (const score of [0, -10, 100001, '9223372036854775807']) await refused(write(bob, bob.uid, row('Bơ', score)));
  await refused(write(bob, bob.uid, { fields: { name: text('Bơ'), score: { doubleValue: 12.5 } } }));
  await refused(write(bob, bob.uid, { fields: { name: text('Bơ'), score: { doubleValue: 1000 } } }));
  await refused(write(bob, bob.uid, { fields: { name: text('Bơ'), score: text('900') } }));
});

test('nicknames: letters, digits, space . _ - and at most 12 characters', async () => {
  for (const name of ['a', 'Trà Sữa Đá', 'ƯỚT ỄNH ỪƠ', 'shipper_99', 'a.b-c d', 'x'.repeat(12), 'ữ'.repeat(12)])
    await allowed(write(ann, ann.uid, row(name, 500)));
  for (const name of ['', ' ', ' Ba', 'Ba ', 'x'.repeat(13), '<b>Ba</b>', '😺', 'Ba\nBốn', 'Ba\u202EBốn', '猫', 'a"b', 'a\\b'])
    await refused(write(bob, bob.uid, row(name, 500)));
  await refused(write(bob, bob.uid, { fields: { name: whole(5), score: whole(500) } }));
});

test('every character the game keeps in a nickname is accepted', async () => {
  // The same ranges as Nickname.IsAllowed, in names of 12 characters.
  const keep = [...'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789._-'];
  for (let c = 0x00c0; c <= 0x024f; c++) keep.push(String.fromCodePoint(c));
  for (let c = 0x1e00; c <= 0x1eff; c++) keep.push(String.fromCodePoint(c));
  const names = [];
  for (let i = 0; i < keep.length; i += 12) names.push(keep.slice(i, i + 12).join(''));
  const accounts = await Promise.all(names.map(signUp));
  const results = await Promise.all(names.map((name, i) => write(accounts[i], accounts[i].uid, row(name, 10))));
  assert.deepEqual(results.map((r, i) => (r.status === 200 ? null : names[i])).filter(Boolean), []);
});

test('no missing and no extra fields', async () => {
  await refused(write(ann, ann.uid, { fields: { score: whole(500) } }));
  await refused(write(ann, ann.uid, { fields: { name: text('Bé Ba') } }));
  await refused(write(ann, ann.uid, { fields: { ...row('Bé Ba', 500).fields, admin: { booleanValue: true } } }));
});

test('no other collection is open', async () => {
  await refused(write2('/players/x'));
  await refused(write2(`/scores/${ann.uid}/more/x`));
  await refused(call('GET', '/players/x', ann));
  function write2(path) { return call('PATCH', path, ann, row('Bé Ba', 500)); }
});

test('the list comes back best first, and the rank is a count', async () => {
  const players = await Promise.all(Array.from({ length: 12 }, signUp));
  await Promise.all(players.map((p, i) => allowed(write(p, p.uid, row('P' + i, 100 * (i + 1))))));
  const list = await call('POST', ':runQuery', ann, topQuery);
  assert.deepEqual(list.json.map((r) => Number(r.document.fields.score.integerValue)), [1200, 1100, 1000, 900, 800, 700, 600, 500, 400, 300]);
  const count = await call('POST', ':runAggregationQuery', ann, countAbove(200));
  assert.equal(count.json[0].result.aggregateFields.above.integerValue, '10');
});
