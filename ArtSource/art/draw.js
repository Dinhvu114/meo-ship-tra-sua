// Drawing helpers shared by every picture of the game. A picture is a string of SVG elements.

/** Colors that come back everywhere: the ink of the outlines, the shop sign, the awning, the delivery box. */
const C = {
  ink: '#43232f', cream: '#fff6e4', pink: '#e8556f', pinkDark: '#b93453', teal: '#1f7f74', gold: '#f4b93a', green: '#2f9b72',
};

const channels = hex => [1, 3, 5].map(i => parseInt(hex.slice(i, i + 2), 16));

/** Color between a and b: t = 0 gives a, t = 1 gives b. */
const mix = (a, b, t) => {
  const from = channels(a), to = channels(b);
  return '#' + from.map((v, i) => Math.round(v + (to[i] - v) * t).toString(16).padStart(2, '0')).join('');
};

// ---------------------------------------------------------------- paths
const ellipse = (cx, cy, rx, ry) => `M${cx - rx} ${cy} a${rx} ${ry} 0 1 0 ${2 * rx} 0 a${rx} ${ry} 0 1 0 ${-2 * rx} 0Z`;
const roundRect = (x, y, w, h, r) => `M${x + r} ${y} h${w - 2 * r} a${r} ${r} 0 0 1 ${r} ${r} v${h - 2 * r} a${r} ${r} 0 0 1 ${-r} ${r} h${-(w - 2 * r)} a${r} ${r} 0 0 1 ${-r} ${-r} v${-(h - 2 * r)} a${r} ${r} 0 0 1 ${r} ${-r}Z`;

// ---------------------------------------------------------------- flat elements, used for scenery
const rect = (x, y, w, h, color, r = 0, extra = '') => `<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${color}" ${r ? `rx="${r}"` : ''} ${extra}/>`;
const circle = (x, y, r, color, extra = '') => `<circle cx="${x}" cy="${y}" r="${r}" fill="${color}" ${extra}/>`;
const fill = (d, color, extra = '') => `<path d="${d}" fill="${color}" ${extra}/>`;
const line = (d, color, width, extra = '') => `<path d="${d}" fill="none" stroke="${color}" stroke-width="${width}" stroke-linecap="round" stroke-linejoin="round" ${extra}/>`;

/** Moves, turns and scales a drawing. */
const at = (x, y, inner, scale = 1, turn = 0) => `<g transform="translate(${x} ${y}) rotate(${turn}) scale(${scale})">${inner}</g>`;

/** Vertical gradient to use as a fill: put the result in the picture once, then fill with url(#id). */
const gradient = (id, ...stops) => `<defs><linearGradient id="${id}" x1="0" y1="0" x2="0" y2="1">${stops.map(([offset, color, opacity = 1]) => `<stop offset="${offset}" stop-color="${color}" stop-opacity="${opacity}"/>`).join('')}</linearGradient></defs>`;

let nextId = 0;
const newId = prefix => prefix + nextId++;

/** Letters in the title font. outline = [color, width] draws a border behind them. */
const words = (x, y, text, size, color, { outline, anchor = 'middle', spacing = 0, font = 'Phudu' } = {}) =>
  `<text x="${x}" y="${y}" font-family="${font}" font-size="${size}" text-anchor="${anchor}" fill="${color}" ${spacing ? `letter-spacing="${spacing}"` : ''} ` +
  `${outline ? `stroke="${outline[0]}" stroke-width="${outline[1]}" stroke-linejoin="round" paint-order="stroke"` : ''}>${text}</text>`;

// ---------------------------------------------------------------- outlined shapes, used for characters and props
// pen = { color, width } of the outline. The line is a little heavier at the lower right, as if drawn by hand.
const PEN = '#4a2733';

/** A filled shape with an outline. pattern and shade are drawn inside it (cut at its edge). */
function shape(pen, d, color, { pattern = '', shade = '', width = pen.width, ink = pen.color } = {}) {
  const round = 'stroke-linejoin="round" stroke-linecap="round"';
  let s = width ? `<path d="${d}" fill="${ink}" stroke="${ink}" stroke-width="${width}" ${round} transform="translate(${width * 0.12} ${width * 0.22})"/>` : '';
  s += `<path d="${d}" fill="${color}"/>`;
  if (pattern || shade) {
    const id = newId('cut');
    s += `<clipPath id="${id}"><path d="${d}"/></clipPath><g clip-path="url(#${id})">${pattern}${shade}</g>`;
  }
  return s + (width ? `<path d="${d}" fill="none" stroke="${ink}" stroke-width="${width * 0.82}" ${round}/>` : '');
}

/** An arm, leg or tail: a thick outlined line. rings = [color, dashes, offset] paints stripes across it. */
function limb(pen, d, thickness, color, rings) {
  const round = 'fill="none" stroke-linejoin="round" stroke-linecap="round"';
  let s = `<path d="${d}" ${round} stroke="${pen.color}" stroke-width="${thickness + pen.width * 1.7}" transform="translate(${pen.width * 0.08} ${pen.width * 0.15})"/>`;
  s += `<path d="${d}" ${round} stroke="${color}" stroke-width="${thickness}"/>`;
  if (rings) s += `<path d="${d}" fill="none" stroke="${rings[0]}" stroke-width="${thickness}" stroke-dasharray="${rings[1]}" stroke-dashoffset="${rings[2]}"/>`;
  return s;
}
