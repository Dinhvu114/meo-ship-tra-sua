// Platforms. The cat lands on y = 0; the collider is 26.4 points tall, the drawings hang a little lower.
// Units are points on a 390 point wide phone, so every platform is drawn in three widths and the game
// takes the closest one (GameArt.Platform): stripes and boxes are never cut and hardly stretched.
const PLATFORM_WIDTHS = [62, 82, 102];
const PLATFORM_ROW = 44; // height of one width in the picture; the landing line is 6 points below its top

const edge = (d, color, width = 1.9) => line(d, color, width);

/** Green and white shop awning with a wooden rail on top. */
function awning(w, { stripes = Math.max(5, Math.round(w / 13) | 1), drop = 22, scallop = 5, slant = 3 } = {}) {
  const ink = '#1c4a45', sw = w / stripes;
  let s = '', hem = `M0 ${drop} v${scallop}`;
  for (let i = 0; i < stripes; i++) {
    const color = i % 2 ? '#fff6e4' : '#2f9b72', top = v => slant + v * (w - 2 * slant) / w, x = i * sw;
    s += fill(`M${top(x)} 3 H${top(x + sw)} L${x + sw} ${drop} H${x}Z`, color);
    s += fill(`M${x} ${drop} h${sw} v${scallop} a${sw / 2} ${sw / 2.1} 0 0 1 ${-sw} 0Z`, mix(color, '#173f3f', i % 2 ? 0.12 : 0.2));
    hem += ` a${sw / 2} ${sw / 2.1} 0 0 0 ${sw} 0`;
  }
  s += fill(`M${slant} 3 H${w - slant} l.8 5 H${slant - 0.8}Z`, '#ffffff', 'opacity=".35"');
  s += edge(hem + ` v${-scallop}`, ink) + edge(`M${slant} 3 L0 ${drop} H${w} L${w - slant} 3`, ink);
  return s + rect(0.6, -0.6, w - 1.2, 5.4, '#f4e4c4', 2.7, `stroke="${ink}" stroke-width="1.8"`);
}

/** Red clay roof tiles with a ridge on top. */
function roofTiles(w) {
  const ink = '#6b2a24', n = Math.round(w / 12), t = w / n;
  const id = newId('roof'), side = `M3 0 H${w - 3} L${w} 26 V34 H0 V26Z`;
  let s = `<clipPath id="${id}"><path d="${side}"/></clipPath><g clip-path="url(#${id})">` + fill(`M0 3 H${w} V25 H0Z`, '#d1684a');
  for (let row = 0; row < 3; row++) for (let i = 0; i < n; i++) {
    const x = i * t, y = 6 + row * 8;
    s += fill(`M${x} ${y} h${t} v4 a${t / 2} 5 0 0 1 ${-t} 0z`, (row + i) % 3 === 0 ? '#e08059' : row % 2 ? '#c55a3f' : '#d9734f') + line(`M${x} ${y + 4} a${t / 2} 5 0 0 0 ${t} 0`, '#97402f', 1.1);
  }
  s += '</g>' + edge('M3 3 L0 26' + ` a${t / 2} 5 0 0 0 ${t} 0`.repeat(n) + ` L${w - 3} 3`, ink);
  return s + rect(0.6, -1, w - 1.2, 7, '#e98a63', 3.5, `stroke="${ink}" stroke-width="1.8"`) + line(`M6 1.2 H${w - 6}`, '#f7b591', 1.6);
}

/** Cloud with a flat base. The puffs start and end inside the picture, so nothing is cut at the sides. */
function cloudPlatform(w) {
  const ink = '#4f86ad', puffs = { 62: [1.12, 0.88], 82: [0.9, 1.24, 0.86], 102: [0.86, 1.18, 1.06, 0.9] }[w], step = (w - 22) / puffs.length;
  const outline = 'M11 31 a10.5 10.5 0 0 1 0 -21' + puffs.map(p => ` a${p * step / 2} ${p * step / 2} 0 0 1 ${p * step} 0`).join('') + ' a10.5 10.5 0 0 1 0 21Z';
  const id = newId('cloud'), wave = `M0 24 q${w / 8} -7 ${w / 4} 0 t${w / 4} 0 t${w / 4} 0 t${w / 4} 0 V34 H0Z`;
  let s = fill(outline, '#ffffff') + `<clipPath id="${id}"><path d="${outline}"/></clipPath><g clip-path="url(#${id})">${fill(wave, '#c9e6f3')}</g>`;
  s += line(`M${w * 0.27} 13 q5 5 11 1 M${w * 0.6} 11 q5 5 10 0.5`, '#b5d9ea', 1.8);
  return s + edge(outline, ink, 2);
}

/** Solar panel of a space station. */
function solarPanel(w) {
  const ink = '#1d2b52', n = Math.round(w / 15), cell = (w - 8) / n;
  let s = rect(1.6, 4, w - 3.2, 24, '#2b5aa8', 3);
  for (let i = 0; i < n; i++) {
    const x = 4 + i * cell;
    s += rect(x + 0.8, 7.4, cell - 1.6, 8, '#4f8be0', 1) + rect(x + 0.8, 17, cell - 1.6, 8, '#3d74cb', 1) + fill(`M${x + 1.6} 14.4 l${cell * 0.45} -6.2 h2.6 l${-cell * 0.45} 6.2z`, '#a9cdf8', 'opacity=".75"');
  }
  s += rect(1.6, 4, w - 3.2, 24, 'none', 3, `stroke="${ink}" stroke-width="1.9"`);
  s += rect(w / 2 - 7, 25, 14, 8, '#c9d2dc', 2, `stroke="${ink}" stroke-width="1.7"`) + circle(w / 2, 29, 1.7, '#ff7f6e');
  return s + rect(0.8, -0.6, w - 1.6, 7, '#e6ecf2', 3, `stroke="${ink}" stroke-width="1.8"`) + rect(5, 3.4, w - 10, 1.6, '#b4c0cd', 0.8);
}

/** Moving platform: a delivery drone. The rotors tell the player that it flies. */
function drone(w) {
  const ink = '#27506b';
  let s = '';
  for (const x of [15, w - 15]) {
    s += fill(ellipse(x, 29, 15, 3.6), '#ffffff', `opacity=".85" stroke="${ink}" stroke-width="1" stroke-opacity=".6"`);
    s += rect(x - 4, 16, 8, 12, '#4d86a6', 2, `stroke="${ink}" stroke-width="1.6"`);
  }
  s += rect(0.9, 0, w - 1.8, 18, '#6fb7dc', 6) + rect(2, 11, w - 4, 6, '#4f98c0', 3) + rect(7, 3, w - 14, 3, '#d3eefb', 1.5);
  s += rect(0.9, 0, w - 1.8, 18, 'none', 6, `stroke="${ink}" stroke-width="1.9"`);
  return s + line(`M${w / 2 - 9} 6 l-4.5 4 l4.5 4 M${w / 2 + 9} 6 l4.5 4 l-4.5 4`, '#ffffff', 2.4);
}

/** Breakable platform: cardboard boxes with a crack. */
function cardboard(w) {
  const ink = '#6b3d2a', n = Math.max(1, Math.round(w / 44)), bw = w / n;
  let s = '';
  for (let i = 0; i < n; i++) {
    const x = i * bw + 0.9, inner = bw - 1.8, up = `v-7 m-2.4 2.4 l2.4 -2.6 l2.4 2.6`;
    s += rect(x, 0, inner, 31, '#dba468', 1.6) + rect(x, 22, inner, 9, '#c98d52', 1.6) + rect(x, 0, inner, 5, '#ecc28c') + rect(x + inner / 2 - 4, 0, 8, 13, '#f6e3b8');
    s += line(`M${x + inner * 0.24 - 4.5} 26 ${up} M${x + inner * 0.24 + 2.5} 26 ${up}`, '#a8693c', 1.3);
    s += line(`M${x + inner * 0.74} 1 l-3 7 l5 5 l-4 7 l2.4 4`, ink, 1.5);
    s += rect(x, 0, inner, 31, 'none', 1.6, `stroke="${ink}" stroke-width="1.8" stroke-linejoin="round"`);
  }
  return s;
}

/** The three widths of one platform, one above the other (short on top), centered in a 108 point wide picture. */
const threeWidths = draw => PLATFORM_WIDTHS.map((w, row) => at(54 - w / 2, row * PLATFORM_ROW + 6, draw(w))).join('');
