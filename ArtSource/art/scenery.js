// Scenery without outlines, so the platforms and the characters (which have outlines) stand out in front of it:
// Vietnamese tube houses, the tea shop, and the four tall pictures behind the game.
// Units are points on a 390 point wide phone. "tone" is a function that pushes a color toward the haze of the picture.
const PICTURE_W = 390, PICTURE_H = 1056; // taller than the 844 point screen: it slides down while the cat climbs a zone

// ---------------------------------------------------------------- parts of a house
function louver(x, y, w, h, color, tone) {
  const slat = tone(mix(color, '#0c2b2b', 0.28));
  let s = rect(x, y, w, h, tone(color), 1);
  for (let i = y + 4; i < y + h - 3; i += 4) s += rect(x + 2, i, w - 4, 1.5, slat);
  return s;
}

function shutterWindow(x, y, w, h, tone, { color = '#4f8f7b', open = false, wall = '#ffffff' } = {}) {
  let s = rect(x - 3, y - 4, w + 6, 3.4, tone(mix(wall, '#ffffff', 0.55))) + rect(x - 3, y + h, w + 6, 3, tone(mix(wall, '#5a3a30', 0.25)));
  if (!open) return s + louver(x, y, w / 2 - 0.6, h, color, tone) + louver(x + w / 2 + 0.6, y, w / 2 - 0.6, h, color, tone);
  s += rect(x, y, w, h, tone('#5b6f74')) + rect(x, y, w, h * 0.5, tone('#6f868a')) + rect(x + w / 2 - 1, y, 2, h, tone('#e9e2d0')) + rect(x, y + h * 0.42, w, 2, tone('#e9e2d0'));
  return s + louver(x - w * 0.42, y, w * 0.42, h, color, tone) + louver(x + w, y, w * 0.42, h, color, tone);
}

function plant(x, y, h, tone, { color = '#5d9a5c', pot = true } = {}) {
  let s = '';
  for (let i = 0; i < 7; i++) {
    const a = -1.02 + i * 0.34, r = h * (0.78 + 0.26 * Math.cos(i * 2.1)), sin = Math.sin(a) * r, cos = Math.cos(a) * r;
    s += fill(`M${x} ${y} Q${x + sin * 0.75 - 3} ${y - cos * 0.6} ${x + sin} ${y - cos} Q${x + sin * 0.6 + 4} ${y - cos * 0.4} ${x} ${y}Z`, tone(i % 2 ? color : mix(color, '#1f4a3a', 0.35)));
  }
  return pot ? s + fill(`M${x - 6} ${y - 1} h12 l-2 10 h-8z`, tone('#c8694a')) : s;
}

function balcony(x, y, w, tone, { color = '#53636b', wall = '#f0dcb0', solid = false, curls = false, plants = [] } = {}) {
  let s = rect(x - 3, y + 22, w + 6, 5, tone(mix(wall, '#ffffff', 0.35))) + rect(x - 3, y + 27, w + 6, 2, tone(mix(wall, '#5a3a30', 0.35)));
  if (solid) {
    s += rect(x, y + 4, w, 18, tone(mix(wall, '#ffffff', 0.22)));
    for (let i = x + 6; i < x + w - 6; i += 9) s += rect(i, y + 8, 4, 10, tone(mix(wall, '#5a3a30', 0.22)), 2);
  } else {
    for (let i = x + 1; i <= x + w - 1; i += 5.5) s += rect(i - 0.6, y + 2, 1.4, 20, tone(color));
    s += rect(x - 1, y, w + 2, 2.4, tone(color));
    if (curls) for (let i = x + 6; i < x + w - 6; i += 16) s += line(`M${i} ${y + 12} q4 -6 8 0 q-4 6 -8 0`, tone(color), 1.3);
  }
  return s + plants.map(([px, h]) => plant(x + px, y + 1, h, tone)).join('');
}

function airConditioner(x, y, tone) {
  const vent = tone('#b9c3c2');
  return rect(x, y, 22, 14, tone('#eef0ea'), 2) + circle(x + 8, y + 7, 5, vent) + circle(x + 8, y + 7, 1.6, tone('#8b9897')) + [3, 6, 9].map(d => rect(x + 16, y + d, 4, 1.3, vent)).join('');
}

/** Steel water tank, on almost every Vietnamese roof. */
function waterTank(x, y, tone) {
  const leg = tone('#77858a'), band = tone('#a2b2b5');
  return rect(x + 2, y + 18, 2, 8, leg) + rect(x + 24, y + 18, 2, 8, leg) + rect(x, y, 28, 18, tone('#c3d0d2'), 8) + rect(x + 4, y + 4, 20, 2.6, tone('#e6eeee'), 1.3) + rect(x + 7, y, 1.6, 18, band) + rect(x + 19, y, 1.6, 18, band) + rect(x - 1, y + 25, 30, 2, leg);
}

/** Pitched tile roof seen from the front. */
function tileRoof(x, y, w, h, tone, color = '#c9674a') {
  let s = fill(`M${x - 6} ${y + h} L${x + 8} ${y} H${x + w - 8} L${x + w + 6} ${y + h}Z`, tone(color));
  for (let r = 1; r < h / 7; r++) {
    const inset = 8 - 14 * (r * 7 / h);
    for (let i = x + inset; i < x + w - inset - 3; i += 7) s += line(`M${i} ${y + r * 7} q3.5 4 7 0`, tone(mix(color, '#5a2a20', 0.38)), 1.2);
  }
  return s + rect(x + 4, y - 3, w - 8, 4.5, tone(mix(color, '#5a2a20', 0.2)), 2);
}

function antenna(x, y, h, tone) { return line(`M${x} ${y} v${-h} m-13 6 h26 m-22 7 h18 m-15 7 h12`, tone('#6a5a52'), 1.8); }

/** Shop sign with the letters one under the other. */
function verticalSign(x, y, w, h, text, back, front, tone) {
  let s = rect(x - 3, y + 6, 4, 2, tone('#5b666a')) + rect(x - 3, y + h - 10, 4, 2, tone('#5b666a')) + rect(x, y, w, h, tone(back), 2) + rect(x + 1.5, y + 1.5, w - 3, h - 3, 'none', 1, `stroke="${tone(front)}" stroke-width=".8"`);
  const letters = [...text], step = (h - 6) / letters.length;
  return s + letters.map((letter, i) => words(x + w / 2, y + 3 + step * (i + 0.78), letter, Math.min(step * 1.02, w * 0.95), tone(front))).join('');
}

/** Clothes on a line between two poles. */
function laundry(x, y, w, tone) {
  let s = rect(x, y, 2, 34, tone('#6a5a52')) + rect(x + w, y, 2, 34, tone('#6a5a52')) + line(`M${x + 1} ${y + 3} Q${x + w / 2} ${y + 9} ${x + w + 1} ${y + 3}`, tone('#6a5a52'), 1.2);
  ['#e8556f', '#fff6e4', '#3f8fb8', '#f4b93a'].slice(0, Math.floor(w / 15)).forEach((color, i) => { s += rect(x + 6 + i * 14, y + 6, 10, 13 + (i % 2) * 4, tone(color), 1.5); });
  return s;
}

function powerPole(x, y, h, tone) {
  let s = fill(`M${x - 3} ${y} h6 l1.5 ${h} h-9z`, tone('#8d8d8a')) + rect(x - 20, y + 10, 40, 3.4, tone('#6f706e'), 1) + rect(x - 15, y + 24, 30, 3, tone('#6f706e'), 1);
  for (const i of [-17, -9, 8, 16]) s += rect(x + i - 1.4, y + 4, 2.8, 6, tone('#c96f55'), 1);
  s += rect(x + 4, y + 40, 14, 22, tone('#b9bdb8'), 2) + rect(x + 7, y + 44, 8, 3, tone('#8a908c'));
  return s + circle(x - 2, y + 36, 8, 'none', `stroke="${tone('#4b4f58')}" stroke-width="2.2"`) + circle(x - 3, y + 37, 5, 'none', `stroke="${tone('#4b4f58')}" stroke-width="1.6"`);
}
const wire = (x1, y1, x2, y2, sag, width, tone) => line(`M${x1} ${y1} Q${(x1 + x2) / 2} ${(y1 + y2) / 2 + sag * 2} ${x2} ${y2}`, tone('#4b4f58'), width);

/** One tube house from its roof down to the ground. floors: from the top floor down. */
function tubeHouse({ x, w, top, ground, wall, roof, tank, floors }, tone) {
  const FLOOR = 62, shade = tone(mix(wall, '#5a3a45', 0.16)), light = tone(mix(wall, '#ffffff', 0.28)), side = Math.min(9, w * 0.1);
  let s = rect(x, top, w, ground - top, tone(wall)) + rect(x + w - side, top, side, ground - top, shade);
  if (roof === 'tiles') s += tileRoof(x, top - 24, w, 26, tone);
  else if (roof === 'gable') {
    s += fill(`M${x - 2} ${top + 1} v-12 q${w * 0.16} 0 ${w * 0.2} -10 q${w * 0.12} -18 ${w * 0.3 + 2} -18 q${w * 0.18} 0 ${w * 0.3 + 2} 18 q${w * 0.04} 10 ${w * 0.2} 10 v12z`, tone(mix(wall, '#ffffff', 0.2)));
    s += circle(x + w / 2, top - 15, 6.5, tone(mix(wall, '#5a3a45', 0.25))) + words(x + w / 2, top - 12.4, '1987', 7, light);
  } else if (roof === 'stairs') { // small room over the stairs, with a tank
    const rx = x + w * 0.5, rw = w * 0.42;
    s += rect(rx, top - 34, rw, 34, tone(mix(wall, '#ffffff', 0.15))) + rect(rx + rw - 6, top - 34, 6, 34, shade) + rect(x + w * 0.56, top - 24, w * 0.18, 24, tone('#6c8a86'), 1);
    s += fill(`M${x + w * 0.44} ${top - 34} l5 -7 h${w * 0.5} l3 7z`, tone('#7f9aa6')) + rect(x - 2, top - 9, w * 0.5, 9, light) + waterTank(x + 6, top - 35, tone);
  } else {
    s += rect(x - 3, top - 10, w + 6, 5, light) + rect(x, top - 5, w, 6, shade) + rect(x - 1, top - 21, w + 2, 2.2, tone('#5f6f74'));
    for (let i = x + 3; i < x + w - 4; i += 9) s += rect(i, top - 20, 2.2, 10, tone('#5f6f74'));
    if (tank) s += waterTank(x + tank, top - 38, tone);
  }
  floors.forEach((floor, i) => {
    const y = top + 8 + i * FLOOR, width = floor.w || w * 0.42, wx = x + w / 2 - width / 2, look = { color: floor.color, open: floor.open, wall };
    if (i > 0) s += rect(x - 2, y - 7, w + 4, 3.4, light) + rect(x - 2, y - 3.6, w + 4, 1.4, shade);
    if (floor.type === 'window') s += shutterWindow(wx, y + 7, width, FLOOR - 24, tone, look);
    if (floor.type === 'two') s += shutterWindow(x + w * 0.12, y + 8, w * 0.3, FLOOR - 26, tone, look) + shutterWindow(x + w * 0.56, y + 8, w * 0.3, FLOOR - 26, tone, look);
    if (floor.type === 'balcony') s += shutterWindow(wx, y + 3, width, FLOOR - 14, tone, look) + balcony(x + 4, y + FLOOR - 35, w - 10, tone, { ...floor.balcony, wall });
    if (floor.type === 'cage') { // balcony closed with iron bars, laundry inside
      s += rect(wx, y + 6, width, FLOOR - 22, tone('#6a7d82')) + rect(x + 10, y + 16, 10, 16, tone('#e88a93'), 1) + rect(x + 23, y + 16, 12, 13, tone('#f4efe0'), 1) + rect(x + 38, y + 16, 8, 18, tone('#6f9fbe'), 1);
      s += balcony(x + 3, y + FLOOR - 35, w - 8, tone, { wall, color: '#7a868a' });
      for (let bar = x + 5; bar < x + w - 6; bar += 6.5) s += rect(bar, y + 3, 1.1, FLOOR - 18, tone('#8a969a'));
      s += rect(x + 3, y + 3, w - 8, 1.6, tone('#8a969a')) + rect(x + 3, y + FLOOR * 0.35, w - 8, 1.4, tone('#8a969a'));
    }
    if (floor.ac) s += airConditioner(x + floor.ac[0], y + floor.ac[1], tone);
  });
  // Signs last: a long one hangs over the ledge of the floor below.
  floors.forEach((floor, i) => {
    if (floor.sign) s += verticalSign(x + floor.sign[0], top + 8 + i * FLOOR + floor.sign[1], ...floor.sign.slice(2), tone);
  });
  return s;
}

function cloud(x, y, scale, color = '#ffffff', opacity = 0.9, shade = '#cfe0e2') {
  return `<g transform="translate(${x} ${y}) scale(${scale})" opacity="${opacity}">` + fill('M-58 0 C-66 -14 -50 -24 -38 -20 C-36 -38 -10 -44 0 -28 C10 -40 34 -34 34 -18 C50 -22 64 -10 56 0 C40 5 -40 5 -58 0Z', color) + fill('M-58 0 C-40 -8 -30 0 -14 -4 C6 -10 20 0 56 0 C40 5 -40 5 -58 0Z', shade, 'opacity=".5"') + '</g>';
}

function tree(x, y, r, color, tone, flowers) {
  const puffs = [[-0.9, 0.25, 0.62], [0.9, 0.3, 0.6], [-0.45, -0.35, 0.72], [0.5, -0.3, 0.7], [0, 0.1, 0.85], [0, -0.62, 0.6]];
  let s = rect(x - r * 0.1, y + r * 0.5, r * 0.2, r * 3, tone('#7a5a48')) + puffs.map(([dx, dy, k]) => circle(x + dx * r, y + dy * r, k * r, tone(mix(color, '#174a3f', 0.16)))).join('');
  s += puffs.map(([dx, dy, k]) => circle(x + dx * r - r * 0.08, y + dy * r - r * 0.12, k * r * 0.8, tone(color))).join('');
  if (flowers) for (let i = 0; i < 16; i++) s += circle(x + Math.sin(i * 2.4) * r * (0.3 + 0.065 * i), y - r * 0.2 + Math.cos(i * 2.4) * r * 0.052 * i, r * 0.075, tone(flowers));
  return s;
}

/** Hazy skyline far behind the houses. */
function skyline(bottom, tone, wall = '#8bbab8', wallDark = '#7fb0b4', glass = '#a5cbc8') {
  let s = '';
  [[-10, 60, 150], [44, 46, 190], [86, 64, 128], [146, 40, 232], [182, 70, 160], [248, 50, 205], [294, 58, 140], [348, 60, 182]].forEach(([x, w, h], i) => {
    s += rect(x, bottom - h, w, h + 200, tone(i % 2 ? wallDark : wall));
    if (i % 3 === 0) s += rect(x + 8, bottom - h - 12, 18, 12, tone(wallDark), 4);
    if (i % 3 === 1) s += line(`M${x + w - 10} ${bottom - h} v-22 m-6 5 h12 m-10 5 h8`, tone(wallDark), 1.6);
    for (let r = 0; r < 5; r++) for (let c = 0; c < 3; c++) if ((r * 3 + c + i) % 4) s += rect(x + 7 + c * (w - 14) / 3, bottom - h + 14 + r * 20, (w - 14) / 3 - 5, 8, tone(glass), 1);
  });
  return s;
}

const haze = (color, amount) => c => mix(c, color, amount);
const sky = (id, ...stops) => gradient(id, ...stops) + rect(0, 0, PICTURE_W, PICTURE_H, `url(#${id})`);

// ---------------------------------------------------------------- the four zones, from the bottom of the climb to the top
/** 0 m: a street of tube houses in the morning. */
function streetPicture() {
  const tone = haze('#dcece0', 0.36), ground = 1100;
  let s = sky('skyStreet', [0, '#a9dbd6'], [0.44, '#d9eee2'], [0.8, '#fbeed3']);
  s += cloud(74, 150, 0.82) + cloud(318, 92, 0.62, '#ffffff', 0.75) + cloud(250, 300, 1.02, '#ffffff', 0.8) + cloud(40, 372, 0.6, '#ffffff', 0.6);
  s += skyline(560, haze('#cfe7e0', 0.56));
  s += tubeHouse({ x: 328, w: 92, top: 580, ground, wall: '#9fc6d2', roof: 'flat', tank: 30, floors: [{ type: 'window', w: 34, ac: [6, 34] }, { type: 'cage', w: 44 }, { type: 'window', w: 34 }, { type: 'balcony', w: 34, balcony: { plants: [[14, 18]] } }, { type: 'window', w: 34, ac: [6, 34] }, { type: 'cage', w: 44 }, { type: 'window', w: 34 }] }, tone);
  s += tubeHouse({ x: -26, w: 102, top: 542, ground, wall: '#efbf5f', roof: 'gable', floors: [{ type: 'balcony', w: 36, balcony: { plants: [[14, 20], [78, 16]], curls: true } }, { type: 'two', color: '#3f8571' }, { type: 'balcony', w: 36, balcony: { curls: true } }, { type: 'two', color: '#3f8571' }, { type: 'balcony', w: 36, balcony: { curls: true, plants: [[60, 18]] } }, { type: 'two', color: '#3f8571' }, { type: 'two', color: '#3f8571' }] }, tone);
  s += tubeHouse({ x: 148, w: 106, top: 616, ground, wall: '#de927c', roof: 'tiles', floors: [{ type: 'two', color: '#5b8fa3' }, { type: 'balcony', w: 40, color: '#5b8fa3', balcony: { solid: true, plants: [[20, 18], [74, 22]] } }, { type: 'two', color: '#5b8fa3' }, { type: 'balcony', w: 40, color: '#5b8fa3', open: true, balcony: { solid: true, plants: [[48, 16]] } }, { type: 'two', color: '#5b8fa3' }, { type: 'two', color: '#5b8fa3' }] }, tone);
  s += tubeHouse({ x: 254, w: 76, top: 488, ground, wall: '#f3e2bd', roof: 'stairs', floors: [{ type: 'window', w: 30, color: '#b4644e', ac: [50, 30] }, { type: 'balcony', w: 30, color: '#b4644e', open: true, balcony: { plants: [[12, 16]] } }, { type: 'window', w: 30, color: '#b4644e', sign: [60, -4, 17, 70, 'CÀ PHÊ', '#a8443f', '#ffe9b8'] }, { type: 'window', w: 30, color: '#b4644e' }, { type: 'balcony', w: 30, color: '#b4644e', balcony: { plants: [[50, 18]] } }, { type: 'window', w: 30, color: '#b4644e', ac: [50, 30] }, { type: 'window', w: 30, color: '#b4644e' }, { type: 'window', w: 30, color: '#b4644e' }] }, tone);
  s += tubeHouse({ x: 74, w: 76, top: 508, ground, wall: '#86bfae', roof: 'flat', tank: 8, floors: [{ type: 'window', w: 32, color: '#e8d9b0', open: true }, { type: 'cage', w: 44 }, { type: 'window', w: 32, color: '#e8d9b0', ac: [48, 34], sign: [2, -2, 17, 58, 'PHỞ', '#e9b03a', '#8d2f2f'] }, { type: 'window', w: 32, color: '#e8d9b0' }, { type: 'balcony', w: 32, color: '#e8d9b0', open: true, balcony: { plants: [[16, 18], [48, 14]] } }, { type: 'cage', w: 44 }, { type: 'window', w: 32, color: '#e8d9b0' }] }, tone);
  s += powerPole(142, 410, 700, tone);
  for (const [x1, y1, x2, y2, sag, width] of [[142, 422, -20, 460, 16, 1.3], [142, 422, -20, 472, 20, 1], [142, 437, -20, 488, 22, 1.3], [142, 422, 420, 392, 18, 1.3], [142, 422, 420, 406, 22, 1], [142, 437, 420, 420, 22, 1.3], [142, 437, 420, 432, 26, 1], [142, 446, 262, 500, 10, 1], [142, 446, 82, 520, 8, 1]]) s += wire(x1, y1, x2, y2, sag, width, tone);
  return s + tree(20, 1010, 42, '#6fae72', tone) + tree(212, 1022, 40, '#6fae72', tone, '#e8604a') + tree(366, 1004, 46, '#6fae72', tone) + tree(112, 1034, 34, '#7dba7a', tone) + tree(298, 1040, 32, '#7dba7a', tone);
}

/** 100 m: tile roofs and terraces at sunset. */
function roofPicture() {
  const far = haze('#f8c49a', 0.62), middle = haze('#fbd0a4', 0.6), tone = haze('#fbd9b0', 0.48);
  let s = sky('skyRoof', [0, '#ef9d84'], [0.44, '#fbcf9d'], [0.8, '#fdeac6']) + circle(282, 356, 92, '#fff0bf', 'opacity=".3"') + circle(282, 356, 64, '#fff0bf', 'opacity=".9"');
  s += cloud(80, 190, 0.8, '#fff1df', 0.7, '#f6cfae') + cloud(300, 120, 0.6, '#fff1df', 0.6, '#f6cfae') + cloud(150, 440, 0.7, '#fff1df', 0.55, '#f6cfae') + skyline(660, far);
  const terrace = (x, y, w, wall, t) => rect(x, y, w, 500, t(wall)) + rect(x - 4, y - 8, w + 8, 8, t(mix(wall, '#ffffff', 0.4)));
  const house = (x, y, w, h, wall, t, roof = '#c65f42') => rect(x + 6, y + h, w - 12, 460, t(wall)) + rect(x + 6, y + h, w - 12, 6, t(mix(wall, '#5a3a45', 0.3))) + tileRoof(x, y, w, h, t, roof);
  // farthest row
  s += house(-30, 606, 170, 46, '#efc165', middle) + house(128, 634, 130, 44, '#8fb9a9', middle, '#b9573f') + terrace(250, 622, 160, '#e6a08a', middle) + waterTank(268, 588, middle) + laundry(312, 588, 58, middle) + antenna(206, 634, 34, middle);
  // middle row
  s += terrace(-10, 744, 120, '#9fc6c0', tone) + waterTank(6, 710, tone) + plant(56, 736, 22, tone) + plant(78, 736, 18, tone) + house(96, 716, 176, 66, '#efc165', tone) + house(258, 748, 170, 58, '#f3e2bd', tone, '#b9573f') + antenna(300, 748, 44, tone);
  s += rect(128, 694, 24, 34, tone('#b4644e')) + rect(124, 690, 32, 5, tone('#8f4a3a')) + shutterWindow(140, 806, 30, 38, tone, { wall: '#efc165' }) + shutterWindow(204, 806, 30, 38, tone, { wall: '#efc165', open: true }) + shutterWindow(300, 830, 28, 34, tone, { wall: '#f3e2bd', color: '#5b8fa3' }) + shutterWindow(350, 830, 28, 34, tone, { wall: '#f3e2bd', color: '#5b8fa3' }) + shutterWindow(22, 772, 28, 36, tone, { wall: '#9fc6c0', color: '#b4644e' });
  // nearest row
  s += house(-40, 872, 210, 74, '#e6a08a', tone) + terrace(176, 912, 230, '#86bfae', tone) + laundry(196, 876, 74, tone) + waterTank(336, 878, tone) + plant(292, 904, 24, tone) + plant(314, 904, 18, tone);
  return s + shutterWindow(30, 976, 32, 44, tone, { wall: '#e6a08a' }) + shutterWindow(96, 976, 32, 44, tone, { wall: '#e6a08a' }) + shutterWindow(214, 950, 34, 46, tone, { wall: '#86bfae', color: '#e8d9b0' }) + shutterWindow(300, 950, 34, 46, tone, { wall: '#86bfae', color: '#e8d9b0', open: true });
}

/** 250 m: above the clouds, with kites. */
function skyPicture() {
  const kite = (x, y, color, scale, turn) => at(x, y, line('M0 30 q-14 18 2 32 q14 14 0 30 q-10 14 2 26', mix(color, '#ffffff', 0.45), 2.4) + fill('M0 -26 L20 0 L0 30 L-20 0Z', color) + fill('M0 -26 L20 0 L0 30Z', mix(color, '#5a1030', 0.16)) + line('M-20 0 H20 M0 -26 V30', mix(color, '#ffffff', 0.5), 1.2), scale, turn);
  let s = sky('skyCloud', [0, '#4f9fd0'], [0.5, '#8fcbe6'], [1, '#e4f5f8']);
  s += line('M-10 250 Q160 196 300 178', '#ffffff', 3.4, 'opacity=".45"') + at(312, 176, fill('M-12 -2 L10 -3 Q15 -1 10 2 L-10 4Z M-2 0 L-8 11 H-4 L5 1Z M-10 -1 L-14 -8 H-10 L-6 -2Z', '#f4fbff'), 1, -8);
  for (const [x, y, size] of [[70, 130, 1.1], [330, 268, 0.9], [150, 366, 0.6], [84, 530, 1], [318, 640, 1.2], [130, 770, 1.1]]) s += cloud(x, y, size, '#e6f4fa', 0.6, '#b9dcec'); // paler than the cloud platforms
  s += kite(300, 440, '#ee7f8f', 0.95, 14) + kite(58, 330, '#f3cb74', 0.7, -12) + kite(214, 600, '#7cc4b4', 0.55, 8);
  const bank = (y, color, seed) => { // a sea of clouds
    let q = '';
    for (let i = -1; i < 9; i++) q += circle(i * 52 + 20, y + 20 + 12 * Math.sin(i * seed), 40 + 9 * Math.cos(i * seed * 1.7), color);
    return q + rect(0, y + 30, PICTURE_W, 300, color);
  };
  return s + bank(880, '#d4ecf6', 1.9) + bank(944, '#e9f6fb', 2.7) + bank(1004, '#ffffff', 1.3);
}

/** 500 m: space on a Mid-Autumn night. The banyan tree stands on the moon, star lanterns drift by. */
function spacePicture() {
  const night = haze('#3a3270', 0.42);
  let s = sky('skySpace', [0, '#1d1b45'], [0.45, '#35296a'], [0.8, '#6a4a8f'], [1, '#b87a9c']), seed = 7;
  const random = () => (seed = seed * 16807 % 2147483647) / 2147483647;
  for (let i = 0; i < 90; i++) s += circle((random() * PICTURE_W).toFixed(1), (random() * 940).toFixed(1), (0.7 + random() * 1.1).toFixed(2), '#ffffff', `opacity="${(0.35 + random() * 0.5).toFixed(2)}"`);
  const twinkle = (x, y, r) => fill(`M${x} ${y - r} Q${x} ${y} ${x + r} ${y} Q${x} ${y} ${x} ${y + r} Q${x} ${y} ${x - r} ${y} Q${x} ${y} ${x} ${y - r}Z`, '#fff3cf', 'opacity=".85"');
  s += twinkle(52, 96, 9) + twinkle(206, 176, 6) + twinkle(352, 520, 8) + twinkle(120, 640, 7) + twinkle(36, 430, 6) + twinkle(300, 780, 7);
  // moon with the banyan tree of the folk tale
  s += circle(276, 330, 104, '#fff1c4', 'opacity=".10"') + circle(276, 330, 90, '#fff1c4', 'opacity=".14"') + circle(276, 330, 74, '#f6e3b4');
  s += `<clipPath id="moon"><circle cx="276" cy="330" r="74"/></clipPath><g clip-path="url(#moon)">` + circle(300, 352, 80, '#ecd29c', 'opacity=".55"') + circle(262, 306, 66, '#f6e3b4') + [[236, 300, 9], [318, 300, 7], [310, 366, 12], [250, 268, 6]].map(([x, y, r]) => circle(x, y, r, '#e6cb93')).join('');
  s += fill('M190 372 Q276 346 362 380 V420 H190Z', '#d9ba80') + fill('M268 366 q3 -20 -3 -34 h13 q-4 16 3 34z', '#a98654') + [[246, 326, 15], [262, 312, 18], [284, 314, 18], [299, 328, 13], [272, 330, 15]].map(([x, y, r]) => circle(x, y, r, '#a7a866')).join('') + '</g>';
  // star lanterns, in the color of the night so nobody takes them for boba
  const lantern = (x, y, r, color, turn) => {
    let d = '';
    for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, q = i % 2 ? r * 0.44 : r * 0.92; d += (i ? 'L' : 'M') + (Math.cos(a) * q).toFixed(1) + ' ' + (Math.sin(a) * q).toFixed(1); }
    const c = night(color), l = night('#ffe9a8');
    return at(x, y, line(`M0 ${-r} v${-r * 0.9}`, l, 1.2) + circle(0, 0, r, 'none', `stroke="${l}" stroke-width="2"`) + fill(d + 'Z', c) + line('M0 0 V' + -r * 0.9 + ` M0 0 L${r * 0.86} ${-r * 0.28} M0 0 L${r * 0.53} ${r * 0.73} M0 0 L${-r * 0.53} ${r * 0.73} M0 0 L${-r * 0.86} ${-r * 0.28}`, l, 1) + line(`M-4 ${r} l-2 14 M0 ${r} v17 M4 ${r} l2 14`, c, 2), 1, turn);
  };
  s += lantern(70, 250, 25, '#ff6f6f', -8) + lantern(330, 640, 20, '#ffb347', 10) + lantern(92, 800, 17, '#6fd3b0', -12);
  // the edge of the Earth
  return s + circle(195, 2010, 1060, '#9fd6ea', 'opacity=".22"') + circle(195, 2010, 1036, '#a9def0', 'opacity=".4"') + circle(195, 2010, 1014, '#6fb7d8');
}

// ---------------------------------------------------------------- the tea shop: behind the menu, and under the first platform
const plain = c => c;

function stool(x, y, color, scale) {
  const dark = mix(color, '#2a1530', 0.28);
  return at(x, y, fill('M-15 -24 L15 -24 L19 0 H13 L10.5 -15 H-10.5 L-13 0 H-19Z', color) + fill('M-15 -24 H15 L16 -18 H-16Z', dark) + rect(-16, -28, 32, 5.6, mix(color, '#ffffff', 0.22), 2) + rect(-11, -13, 22, 3, dark), scale);
}

/** Delivery scooter with the shop's box on the back. Faces left. */
function scooter(x, y, scale, body = C.pink) {
  const wheel = cx => circle(cx, -15, 15, '#3a2a33') + circle(cx, -15, 8.6, '#cfd4d2') + circle(cx, -15, 3, '#7d8687');
  let s = wheel(-46) + wheel(44) + line('M-46 -15 L-36 -56', '#8f999b', 5) + fill('M-60 -27 C-56 -36 -38 -37 -32 -26 L-36 -22 C-42 -30 -52 -28 -56 -22Z', body);
  s += fill('M-40 -64 C-34 -68 -26 -64 -26 -56 L-20 -24 H8 C10 -44 22 -48 34 -48 H60 C66 -38 64 -26 60 -22 C54 -34 34 -36 28 -18 L24 -12 H-24 C-32 -16 -34 -30 -40 -64Z', body);
  s += fill('M-20 -24 H8 C10 -44 22 -48 34 -48 L36 -44 C24 -42 16 -38 14 -14 H-22Z', mix(body, '#5a1030', 0.3));
  s += rect(12, -55, 46, 8, '#40303a', 4) + line('M-38 -64 L-34 -76 L-44 -80', '#8f999b', 4) + circle(-42, -62, 5.6, '#ffe9a8') + rect(-51, -83, 12, 5, '#40303a', 2.4) + circle(-30, -84, 5, '#cfd4d2') + line('M-34 -76 L-30 -82', '#8f999b', 2);
  s += rect(26, -92, 40, 37, C.teal, 3) + rect(26, -92, 40, 10, mix(C.teal, '#0a2a2a', 0.3), 3) + rect(26, -62, 40, 7, mix(C.teal, '#0a2a2a', 0.18), 2) + at(46, -66, cup({ color: C.ink, width: 0 }, '#ffffff'), 0.2);
  return at(x, y, s + line('M20 -14 L26 0', '#7d8687', 3.2), scale);
}

/** Green tiled room with shelves of tea jars, lamps and a wooden counter. */
function shopRoom({ top, bottom, shelves, lamps, counter }) {
  let s = gradient('room', [0, '#0f3a3f', 0.55], [0.35, '#2f8078', 0.25], [1, '#0f3a3f', 0.25]) + '<defs><radialGradient id="glow"><stop offset="0" stop-color="#ffe7a0" stop-opacity=".75"/><stop offset="1" stop-color="#ffe7a0" stop-opacity="0"/></radialGradient></defs>';
  s += rect(16, top, 358, bottom - top, '#23635f') + rect(16, top, 358, bottom - top, 'url(#room)') + rect(16, top, 12, bottom - top, '#e2b055') + rect(362, top, 12, bottom - top, '#c9964a');
  for (let y = top + 52, row = 0; y < counter - 12; y += 17, row++) {
    s += rect(28, y, 334, 0.9, '#4f9b92', 0, 'opacity=".35"');
    for (let x = 28 + (row % 2) * 17; x < 362; x += 34) s += rect(x, y, 0.9, 17, '#4f9b92', 0, 'opacity=".35"');
  }
  const jar = (x, y, color) => rect(x, y - 20, 13, 20, mix(color, '#ffffff', 0.1), 2.5) + rect(x + 1, y - 23, 11, 4, '#e9d7b0', 1.4) + rect(x + 2.4, y - 14, 8, 7, '#fff3d8', 1);
  const smallCup = (x, y, color) => fill(`M${x} ${y - 15} h11 l-1.6 15 h-7.8z`, color) + rect(x - 1, y - 17.6, 13, 3.2, '#fff7e6', 1.2);
  const goods = [
    [38, [[jar, 6, '#b5654a'], [jar, 22, '#d99b52'], [jar, 38, '#7d9f5a'], [smallCup, 58, '#e9c9a0'], [smallCup, 71, '#e9c9a0']], [[smallCup, 4, '#e08a96'], [smallCup, 18, '#e9c9a0'], [smallCup, 32, '#c0a7d6'], [jar, 52, '#5c3a34'], [jar, 68, '#c98a3f']]],
    [266, [[smallCup, 4, '#e9c9a0'], [smallCup, 18, '#9cc07a'], [smallCup, 32, '#e08a96'], [jar, 50, '#8f5a38'], [jar, 66, '#d99b52']], [[jar, 6, '#7d9f5a'], [jar, 23, '#b5654a']]],
  ];
  for (const [x, ...rows] of goods) shelves.forEach((y, i) => { s += rect(x, y, 86, 5, '#c98a55', 1) + rect(x, y + 5, 86, 2, '#8f5a38') + rows[i].map(([draw, dx, color]) => draw(x + dx, y, color)).join(''); });
  s += plant(326, shelves[shelves.length - 1] - 12, 20, plain);
  for (const [x, y] of lamps) s += circle(x, y, 52, 'url(#glow)') + line(`M${x} ${top + 12} V${y - 9}`, '#17393b', 1.6) + fill(`M${x - 10} ${y - 3} q10 -13 20 0z`, C.pink) + circle(x, y, 4.6, '#fff3c0');
  s += rect(28, counter + 8, 334, bottom - counter - 8, '#9f5b3a');
  for (let x = 28; x < 362; x += 22.3) s += rect(x, counter + 16, 1.4, bottom - counter - 16, '#7f4630', 0, 'opacity=".7"');
  return s + rect(22, counter, 346, 10, '#e9c9a0', 2) + rect(22, counter + 10, 346, 3, '#7f4630', 0, 'opacity=".6"');
}

/** Sidewalk with a curb. Without stones it can be stretched to any width. */
function pavement(y, h, stones = true) {
  let s = rect(0, y, 390, h, '#cdbfae') + rect(0, y, 390, 4, '#a8988a');
  for (let r = 0; r < 4 && stones; r++) {
    const top = y + 4 + r * (10 + r * 4), size = 10 + r * 3, spread = 1 + r * 0.13;
    s += rect(0, top + size, 390, 1.2, '#b3a493');
    for (let i = -1; i < 11; i++) { const x = i * 40 - 200 + (r % 2) * 20; s += line(`M${195 + x * spread} ${top} L${195 + x * (spread + 0.13)} ${top + size}`, '#b3a493', 1.1); }
  }
  return s + rect(0, y + 84, 390, 6, '#e6dccb') + rect(0, y + 88, 390, h, '#7d7a80') + rect(0, y + 90, 390, 1.6, '#5f5c63');
}

/** Front of the tea shop, 390 x 844, on the menu. Behind it stands the street picture; the sign, the cat and the buttons are separate. */
function shopFront() {
  let s = '';
  s += rect(16, 34, 358, 300, '#efc165') + rect(360, 34, 14, 300, '#d9a850') + rect(8, 26, 374, 9, '#f9e3ae', 2) + rect(8, 35, 374, 2.4, '#c9964a');
  s += shutterWindow(74, 46, 46, 62, plain, { open: true, wall: '#efc165', color: '#3f8a75' }) + shutterWindow(270, 46, 46, 62, plain, { open: true, wall: '#efc165', color: '#3f8a75' });
  s += balcony(30, 72, 330, plain, { wall: '#f3cf83', color: '#3f5560', curls: true, plants: [[14, 24], [150, 20], [180, 26], [312, 22]] });
  s += shopRoom({ top: 300, bottom: 726, shelves: [424, 482], lamps: [[88, 372], [195, 358], [302, 372]], counter: 632 }) + pavement(724, 120);
  s += rect(16, 300, 358, 24, '#0b2529', 0, 'opacity=".35"') + at(8, 262, awning(374, { stripes: 17, drop: 34, scallop: 8, slant: 9 }));
  return s + stool(52, 790, '#d8433f', 1.05) + stool(96, 802, '#3f7fc0', 1.1) + scooter(306, 806, 0.98);
}

/** The first platform: the awning of the shop, with the shop under it. y = 0 is the landing line. */
function startPlatform() {
  let s = shopRoom({ top: 26, bottom: 214, shelves: [104, 146], lamps: [[88, 78], [195, 70], [302, 78]], counter: 170 }) + pavement(212, 80);
  s += rect(16, 26, 358, 28, '#0b2529', 0, 'opacity=".35"') + stool(60, 262, '#d8433f', 1.05) + stool(104, 272, '#3f7fc0', 1.1) + scooter(300, 270, 0.95);
  return s + at(1, 0, awning(388, { stripes: 19, drop: 32, scallop: 8, slant: 7 }));
}
