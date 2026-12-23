// The app icon, 1024 x 1024. iOS rounds the corners itself, so nothing important goes near them.
// ArtSource/export-icon.sh renders it; the drafts that were not chosen are in docs/aso/icon-concepts.html.

/** Fills the icon with a color that is lighter around (cx, cy). */
function iconBackground(cx, cy, r, inner, outer) {
  const id = newId('icon');
  return `<defs><radialGradient id="${id}" gradientUnits="userSpaceOnUse" cx="${cx}" cy="${cy}" r="${r}"><stop offset="0" stop-color="${inner}"/><stop offset="1" stop-color="${outer}"/></radialGradient></defs>`
    + rect(0, 0, 1024, 1024, `url(#${id})`);
}

const iconPaw = (pen, x, y, rx, ry, turn = 0) => at(x, y, shape(pen, ellipse(0, 0, rx, ry), FUR.cream), 1, turn);

/** The cat close up in front of the shop's green tiles: one paw up like a lucky cat, the order in the other. */
function appIcon() {
  const pen = { color: PEN, width: 5.6 }, joint = 'opacity=".10"';
  let s = iconBackground(490, 430, 780, '#86dfcb', '#15807a');
  for (let row = 0; row < 7; row++) s += rect(0, 146 * row + 60, 1024, 9, '#ffffff', 0, joint);
  for (let row = 0; row < 8; row++) for (let i = 0; i < 5; i++) s += rect(256 * i + (row % 2 ? 128 : 0), 146 * row - 77, 9, 137, '#ffffff', 0, joint);
  s += circle(490, 480, 430, '#ffffff', 'opacity=".14"');

  let c = shape(pen, 'M-26 12 C-36 34 -40 62 -38 96 L38 96 C40 62 36 34 26 12Z', FUR.orange, {
    pattern: fill('M-18 34 C-27 50 -27 76 -24 98 L24 98 C27 76 27 50 18 34 C8 28 -8 28 -18 34Z', FUR.cream),
    shade: fill('M12 10 h60 v90 h-50 q14 -40 -10 -90z', FUR.orangeDark, 'opacity=".45"') });
  c += catHead(pen, 'jump');
  c += limb(pen, 'M-32 40 C-48 52 -62 46 -66 30', 19, FUR.orange) + iconPaw(pen, -67, 23, 14, 13.5);
  c += at(69, 5, cup(pen), 1.04, 10);
  c += limb(pen, 'M32 48 C38 48 42 44 44 38', 18, FUR.orange) + iconPaw(pen, 45, 31, 12.5, 11.5, -20);
  return s + at(462, 738, c, 4.86, -3);
}
