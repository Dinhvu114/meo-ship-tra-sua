// Signs, cards, buttons and icons. Units are points on a 390 point wide phone, unless a comment says otherwise.
const BODY_FONT = 'Be Vietnam Pro';

function star(x, y, r, color, width = 1.6) {
  let d = '';
  for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, q = i % 2 ? r * 0.46 : r; d += (i ? 'L' : 'M') + (x + Math.cos(a) * q).toFixed(1) + ' ' + (y + Math.sin(a) * q).toFixed(1); }
  return fill(d + 'Z', color, width ? `stroke="${C.ink}" stroke-width="${width}" stroke-linejoin="round"` : '');
}

/** Small light bulbs all around a sign. */
function bulbs(x, y, w, h, across, down, r, inset) {
  let s = '';
  for (let i = 0; i < across; i++) for (const by of [y + inset, y + h - inset]) s += circle(x + 3 * inset + i * (w - 6 * inset) / (across - 1), by, r, '#fff8dc');
  for (let i = 1; i < down; i++) for (const bx of [x + inset, x + w - inset]) s += circle(bx, y + inset + i * (h - 2 * inset) / down, r, '#fff8dc');
  return s;
}

// ---------------------------------------------------------------- menu
/** Shop sign with the name of the game in raised letters, lit by two lamps. Same place as on the menu picture. */
function titleSign() {
  const x = 36, y = 104, w = 318, h = 172;
  let s = rect(x + 4, y + 6, w, h, '#2b1420', 9, 'opacity=".28"') + rect(x, y, w, h, C.gold, 9, `stroke="${C.ink}" stroke-width="2.4"`) + rect(x + 7, y + 7, w - 14, h - 14, C.pink, 5);
  s += fill(`M${x + 7} ${y + h * 0.42} C${x + w * 0.3} ${y + h * 0.3} ${x + w * 0.6} ${y + h * 0.6} ${x + w - 7} ${y + h * 0.36} V${y + h - 31} H${x + 7}Z`, '#d9405c') + bulbs(x, y, w, h, 13, 6, 1.9, 3.6);
  s += rect(x + 7, y + h - 31, w - 14, 24, '#fff1cf') + rect(x + 7, y + h - 31, w - 14, 1.6, C.ink, 0, 'opacity=".55"') + words(x + w / 2, y + h - 14.2, 'Tap left / right to steer', 13.5, C.ink, { font: BODY_FONT });
  const raised = (text, ty, size) => {
    let letters = '';
    for (let i = 6; i > 0; i--) letters += words(x + w / 2 + i * 0.35, ty + i, text, size, C.ink, { outline: [C.ink, 3], spacing: 0.6 });
    return letters + words(x + w / 2, ty, text, size, C.cream, { outline: [C.ink, 3], spacing: 0.6 }) + words(x + w / 2, ty, text, size, C.cream, { spacing: 0.6 });
  };
  s += raised('MÈO SHIP', y + 63, 53) + raised('TRÀ SỮA', y + 124, 58);
  const lamp = (lx, ly, side) => {
    const cx = lx + 16 * side;
    return line(`M${lx} ${ly} q${2 * side} -20 ${16 * side} -18`, '#4a3a40', 2.6) + fill(`M${cx - 10} ${ly - 10} q10 -14 20 0 z`, '#4a3a40') + fill(`M${cx - 9} ${ly - 10} L${cx - 26} ${ly + 34} H${cx + 26} L${cx + 9} ${ly - 10}Z`, '#ffe9a8', 'opacity=".22"') + fill(ellipse(cx, ly - 9.6, 7, 2.6), '#fff3c4');
  };
  return s + lamp(92, 104, -1) + lamp(298, 104, 1);
}

/** Paper tag for the best score, 150 x 40. The trophy is on it, the text is written by the game. */
function bestTag() {
  const tag = (dx, dy) => `M${6 + dx} ${2 + dy} H${136 + dx} L${147 + dx} ${20 + dy} L${136 + dx} ${38 + dy} H${6 + dx} Q${dx} ${38 + dy} ${dx} ${32 + dy} V${8 + dy} Q${dx} ${2 + dy} ${6 + dx} ${2 + dy}Z`;
  return at(2, 0, fill(tag(1.5, 3), '#3a1a24', 'opacity=".25"') + fill(tag(0, 0), '#fff1cf', `stroke="${C.ink}" stroke-width="2"`) + circle(137, 20, 3, C.ink) + trophy(21, 21, 0.84));
}

// ---------------------------------------------------------------- Game Over
/** Light box with a cup of tea spilled on its top edge. The game writes the title, the score and the buttons on it. */
function lightBox() {
  const x = 38, y = 262, w = 314, h = 416;
  let s = rect(x + 3, y + 7, w, h, '#06151a', 14, 'opacity=".45"') + rect(x, y, w, h, C.gold, 14, `stroke="${C.ink}" stroke-width="2.6"`) + rect(x + 8, y + 8, w - 16, h - 16, C.cream, 8);
  s += fill(`M${x + 16} ${y + 8} H${x + w - 16} a8 8 0 0 1 8 8 V${y + 66} H${x + 8} V${y + 16} a8 8 0 0 1 8 -8Z`, C.pink) + rect(x + 8, y + 64, w - 16, 2.2, C.ink) + bulbs(x, y, w, h, 13, 16, 2, 4.2);
  s += fill(`M276 ${y + 1} q4 -8 14 -7 h16 v7 q0 9 -3.4 9 q-3.6 0 -3.6 -7 q0 -3 -3.4 -3 q-3.4 0 -3.4 4 v15 q0 5 -3.4 5 q-3.6 0 -3.6 -5 v-13 q0 -5 -4 -5z`, FUR.tea, `stroke="${C.ink}" stroke-width="1.6" stroke-linejoin="round"`);
  return s + at(322, y - 16, cup({ color: PEN, width: 4 }), 0.6, 94) + [[285, -10], [276, -4.6], [294, -11]].map(([px, py]) => circle(px, y + py, 3.6, C.ink)).join('');
}

/** One piece of the ropes that hold the light box, 6 x 10, repeated up to the top of the screen. */
const rope = () => rect(1.5, 0, 3, 10, '#d8c7a8') + rect(1.5, 0, 3, 5, '#8a6f58');

const newBestStamp = () => rect(4, 7, 94, 30, '#06151a', 5, 'opacity=".22"') + rect(3, 3, 94, 30, C.teal, 5, `stroke="${C.ink}" stroke-width="2"`) + rect(6.4, 6.4, 87.2, 23.2, 'none', 3, `stroke="${C.cream}" stroke-width="1"`) + words(50, 24.4, 'NEW BEST!', 18.5, C.cream, { spacing: 0.4 });

// ---------------------------------------------------------------- upgrade cards
/** The front of a card, 116 x 225: milk with a wavy edge under a window. The game paints the window behind it. */
function cardFront() {
  const wave = 'M0 112 V98 q10 -8 20 0 q6 5 12 0 q10 -9 22 1 q7 5 14 -1 q9 -8 18 0 q6 5 12 1 q9 -8 18 -1 V112Z';
  let s = `<clipPath id="card"><path d="${roundRect(0, 0, 116, 225, 12)}"/></clipPath><g clip-path="url(#card)">` + circle(58, 54, 45, '#ffffff', 'opacity=".3"') + fill(wave, C.cream) + rect(0, 111, 116, 114, C.cream) + '</g>';
  return s + fill(roundRect(0, 0, 116, 225, 12), 'none', `stroke="${C.ink}" stroke-width="2.4"`);
}
const newBurst = () => fill('M0 -17 L5 -13.6 L11 -14 L12.6 -8 L17 -4 L15 2 L16.6 8 L11 11 L8 16 L2 14.4 L-3.6 17 L-7.6 12.4 L-13.6 11.6 L-14 5.6 L-17.6 1 L-14.4 -4 L-14.6 -10 L-9 -12 L-5.6 -16.4Z', C.gold, `stroke="${C.ink}" stroke-width="1.8" stroke-linejoin="round"`) + words(0, 4.3, 'NEW', 12.4, C.ink);

// Card levels are counted in tapioca pearls.
const pearl = () => circle(0, 0, 5, C.ink) + circle(-1.6, -1.8, 1.3, '#fff', 'opacity=".8"');
const pearlNext = () => circle(0, 0, 7, 'none', `stroke="${C.pink}" stroke-width="1.8"`) + circle(0, 0, 4.6, C.pink);
const pearlEmpty = () => circle(0, 0, 4.4, 'none', 'stroke="#c9b49a" stroke-width="1.6"');

const card = { color: PEN, width: 4 }; // pen of the big icons on the cards, drawn in a 100 x 100 box
function shieldIcon() {
  return shape(card, 'M0 -36 C12 -28 22 -26 32 -26 C34 2 24 24 0 38 C-24 24 -34 2 -32 -26 C-22 -26 -12 -28 0 -36Z', '#3f9fd0', { shade: fill('M0 -40 H40 V40 H0Z', '#17456b', 'opacity=".28"'), pattern: fill('M0 -26 C8 -21 15 -19 23 -18 C23 2 17 17 0 27 C-17 17 -23 2 -23 -18 C-15 -19 -8 -21 0 -26Z', C.cream) }) + star(0, 0, 15.5, C.gold, 0);
}
function jetpackIcon() {
  const tank = x => fill(`M${x - 9} 20 Q${x - 6} 38 ${x} 48 Q${x + 6} 38 ${x + 9} 20Z`, '#ff8f2e') + fill(`M${x - 4.6} 20 Q${x - 3} 30 ${x} 35 Q${x + 3} 30 ${x + 4.6} 20Z`, '#ffe58a') +
    shape(card, `M${x - 13} -14 C${x - 13} -40 ${x + 13} -40 ${x + 13} -14 V14 H${x - 13}Z`, C.pink, { shade: rect(x + 3, -44, 14, 60, '#7c1c3a', 0, 'opacity=".35"') + line(`M${x - 7} -14 v18`, '#fff', 4, 'opacity=".8"'), pattern: rect(x - 14, 4, 28, 12, C.cream) }) +
    shape(card, `M${x - 8} 14 H${x + 8} L${x + 10} 22 H${x - 10}Z`, '#8d9aa3');
  return shape(card, 'M-8 -10 H8 V4 H-8Z', '#8d9aa3') + tank(-18) + tank(18);
}
const twoCupsIcon = () => at(13, 2, cup(card, C.green), 0.58, 12) + at(-12, 7, cup(card), 0.68, -7);
function springIcon() {
  const coil = 'M-15 30 C-22 22 22 24 16 16 C10 9 -22 14 -16 5 C-10 -3 22 3 15 -6';
  let s = limb(card, coil, 6, '#b9c4cc') + shape(card, roundRect(-26, 29, 52, 10, 4), '#8d9aa3') + shape(card, roundRect(-23, -15, 46, 10, 4), '#d9e1e6');
  return s + shape(card, 'M0 -46 L20 -28 H9 V-19 H-9 V-28 H-20Z', C.green, { shade: fill('M0 -50 H30 V-10 H0Z', '#0f4a3a', 'opacity=".25"') });
}
const HEART = 'M0 12 C-26 -4 -20 -24 -8 -22 C-3 -21 0 -17 0 -14 C0 -17 3 -21 8 -22 C20 -24 26 -4 0 12Z';
const heartShade = fill('M2 14 C24 0 24 -16 14 -24 L34 -20 L30 14Z', '#a82540', 'opacity=".45"') + line('M-12.6 -10 C-12.6 -14.6 -10 -17 -7.6 -17', '#fff', 3.2);
function extraHeartIcon() {
  const plus = circle(24, 20, 15, C.green, `stroke="${PEN}" stroke-width="3.4"`) + line('M24 12.4 V27.6 M16.4 20 H31.6', '#fff', 5);
  return at(-3, 10, shape({ color: PEN, width: 2 }, HEART, '#ee4f63', { shade: heartShade }), 1.95) + plus;
}
function magnetIcon() {
  const horseshoe = 'M-29 -6 V14 A29 29 0 0 0 29 14 V-6 H12 V13 A12 12 0 0 1 -12 13 V-6Z';
  let s = shape(card, horseshoe, '#e0444a', { pattern: rect(-34, -10, 68, 15, '#eef2f4'), shade: fill('M4 -10 H40 V50 H-6 Q30 40 14 -10Z', '#7c1c2a', 'opacity=".28"') });
  s += at(0, -26, cup({ color: PEN, width: 6 }), 0.38, 8) + line('M-26 -18 L-22 -26 M26 -18 L22 -26 M-34 -16 L-36 -25 M34 -16 L36 -25', C.gold, 3.4);
  return at(0, 5, s, 0.92);
}

// ---------------------------------------------------------------- icons
const heart = () => shape({ color: C.ink, width: 3.2 }, HEART, '#ee4f63', { shade: heartShade });
const heartEmpty = () => shape({ color: C.ink, width: 3.2 }, HEART, '#ffffff');

function trophy(x, y, scale) {
  const ink = C.ink;
  return at(x, y, fill('M-9 -12 H9 V-3 A9 9 0 0 1 -9 -3Z', C.gold, `stroke="${ink}" stroke-width="2" stroke-linejoin="round"`) + line('M-9 -9 h-4.4 a4.6 4.6 0 0 0 5 7.4 M9 -9 h4.4 a4.6 4.6 0 0 1 -5 7.4', ink, 2) + rect(-1.8, 5, 3.6, 5, ink) + rect(-7, 9, 14, 4.4, '#d08f22', 1.2, `stroke="${ink}" stroke-width="1.8"`) + line('M-4.6 -8 v5', '#fff', 2.2), scale);
}
/** Winners' podium: the button that opens the leaderboard. */
function podium() {
  const block = (x, y, h, color) => rect(x, y, 9.4, h, color, 1.4, `stroke="${C.ink}" stroke-width="2"`);
  return block(-14, 0, 11, C.pink) + block(4.6, 3.4, 7.6, C.teal) + block(-4.7, -4.6, 15.6, C.gold) + star(0, -11.4, 4.6, C.gold);
}
const speaker = on => fill('M-12 -4.6 H-6 L2 -11 V11 L-6 4.6 H-12Z', C.ink, `stroke="${C.ink}" stroke-width="1.4" stroke-linejoin="round"`) + (on ? line('M7 -5.4 q4 5.4 0 10.8 M11.6 -9.4 q7 9.4 0 18.8', C.ink, 2.8) : line('M7 -5 l9 10 M16 -5 l-9 10', C.pink, 3.2));
const retry = () => line('M9 -5 A10.4 10.4 0 1 0 10.4 3.4', C.cream, 4) + fill('M4.6 -11 L14.4 -5.4 L5.4 .4Z', C.cream);

// Parts of the boxes and buttons: a round piece that the game cuts into 9 and stretches (UIFactory.AddSliced).
const boxFill = () => circle(64, 64, 62, '#ffffff');
const boxLine = () => circle(64, 64, 59, 'none', `stroke="${C.ink}" stroke-width="9.5"`);
