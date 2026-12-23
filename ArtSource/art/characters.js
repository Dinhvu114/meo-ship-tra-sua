// The cat, the dog, the pigeon and the bubble tea cup. All are drawn around (0, 0), about 200 units wide.
const FUR = {
  orange: '#f6a044', orangeDark: '#dd7a2c', cream: '#fff1da', creamDark: '#f1d7b4', pink: '#e8607a', pinkDark: '#c74563', pinkLight: '#f58fa0',
  box: '#2f9e8f', boxDark: '#227a70', white: '#fffaf0', black: '#33202a',
  dog: '#7a4b34', dogDark: '#5b3526', tan: '#e2a868', collar: '#d8433f', gold: '#f2b632',
  bird: '#8a93a8', birdDark: '#6a7289', tea: '#c98a55', milk: '#f3dcc0', sugar: '#7b4327',
};

/** Bubble tea: milk on top, brown sugar on the walls, pearls at the bottom. */
function cup(pen, straw = FUR.pink) {
  const milk = `<path d="M-30 -30 h60 v16 q-8 9 -15 2 q-7 -7 -15 3 q-8 9 -15 1 q-8 -6 -15 1z" fill="${FUR.milk}"/>`;
  const pearls = [[-9, 33], [1, 35], [10, 32], [-5, 24], [5, 24.5], [13, 22.5], [-13, 24]].map(([x, y]) => circle(x, y, 5, FUR.black)).join('');
  const sugar = line('M-15 -12 q4 14 0 26 M12 -10 q-3 9 1 20', FUR.sugar, 4.5, 'opacity=".75"');
  let s = limb(pen, 'M6 -34 L13 -66', 8, straw);
  s += shape(pen, 'M-24 -28 L24 -28 L18 34 Q17 42 9 42 L-9 42 Q-17 42 -18 34Z', FUR.tea, {
    pattern: milk + pearls + sugar, shade: fill('M10 -30 h20 v80 h-22 q8 -40 2 -80z', '#000', 'opacity=".1"') });
  s += shape(pen, 'M-20 -31 C-19 -50 19 -50 20 -31Z', '#ffffff', { shade: line('M-12 -36 q2 -6 9 -7', '#cfe6e4', 4) });
  return s + shape(pen, roundRect(-27, -34, 54, 9, 4), '#ffffff', { shade: rect(-28, -29, 56, 6, '#d9d3cf') });
}

/** The delivery cat. pose = 'idle', 'jump', 'hurt' or 'jet'. */
function cat(pen, pose) {
  const c = FUR, paw = (x, y, rx, ry, turn = 0) => at(x, y, shape(pen, ellipse(0, 0, rx, ry), c.cream), 1, turn);
  let s = '';

  const tail = pose === 'jump' ? 'M20 66 C48 86 76 76 74 50 C72 36 80 28 90 33' : pose === 'hurt' ? 'M24 74 C46 84 70 84 84 74 C92 68 96 74 94 80' : 'M22 70 C48 82 76 70 72 40 C70 26 78 18 88 24';
  s += limb(pen, tail, 15, c.orange, [c.orangeDark, '9 14', -26]);

  // Delivery box on the back; it turns into a rocket when the cat flies.
  if (pose === 'jet') s += at(-46, 76, fill('M-19 0 Q-14 40 0 58 Q14 40 19 0Z', '#ff9a2e') + fill('M-10 0 Q-7 22 0 33 Q7 22 10 0Z', '#ffe58a') + shape(pen, 'M-14 -8 H14 L19 6 H-19Z', '#8d9aa3'), 1, -8);
  s += at(-50, 44, shape(pen, roundRect(-34, -36, 60, 66, 8), c.box, {
    pattern: fill('M-40 -40 h72 v20 h-72z', c.boxDark), shade: fill('M-40 14 h72 v24 h-72z', '#000', 'opacity=".12"') }) + at(-8, 6, cup(pen, c.white), 0.36), 1, -8);

  if (pose === 'jump') {
    s += limb(pen, 'M14 72 C30 78 40 88 32 98', 20, c.orange) + paw(36, 101, 14, 9.5, 28);
    s += limb(pen, 'M-14 74 C-18 88 -24 98 -26 106', 20, c.orange) + paw(-30, 111, 14, 9.5, -22);
  } else s += paw(-15, 90, 16, 10) + paw(17, 90, 16, 10);

  s += shape(pen, 'M-27 12 C-40 32 -43 60 -31 77 C-20 90 20 90 31 77 C43 60 40 32 27 12Z', c.orange, {
    pattern: fill('M-17 34 C-24 50 -22 74 -10 84 L10 84 C22 74 24 50 17 34 C8 28 -8 28 -17 34Z', c.cream),
    shade: fill('M8 10 h60 v90 h-70 q34 -22 10 -90z', c.orangeDark, 'opacity=".45"') });
  s += line('M-25 22 C-20 36 -22 50 -34 58 M25 22 C22 34 24 46 36 54', c.boxDark, 5.5); // straps of the box

  if (pose === 'jump') s += limb(pen, 'M-26 30 C-42 40 -62 36 -74 18', 17, c.orange) + paw(-76, 14, 11, 10.5);
  else if (pose === 'hurt') s += limb(pen, 'M-26 32 C-40 44 -46 56 -44 68', 17, c.orange) + limb(pen, 'M26 32 C40 44 46 56 44 68', 17, c.orange);
  else if (pose === 'jet') s += limb(pen, 'M-26 30 C-40 36 -48 44 -46 56', 17, c.orange);
  else s += limb(pen, 'M-26 30 C-42 38 -56 30 -66 16 M26 30 C42 38 56 30 66 16', 17, c.orange) + paw(-68, 12, 10.5, 10) + paw(68, 12, 10.5, 10);

  s += catHead(pen, pose);

  // The arm that holds the cup is in front of the head.
  if (pose === 'jump') s += at(84, -62, cup(pen), 0.72, 10) + limb(pen, 'M27 32 C52 32 74 14 80 -18', 17, c.orange) + paw(81, -24, 12, 11);
  if (pose === 'jet') s += limb(pen, 'M27 32 C50 30 66 12 70 -10', 17, c.orange) + paw(71, -16, 11.5, 11);
  return s;
}

function catHead(pen, pose) {
  const c = FUR;
  let s = shape(pen, 'M-54 -66 C-62 -92 -61 -112 -54 -124 C-41 -121 -24 -107 -13 -92Z', c.orange, { pattern: fill('M-50 -76 C-55 -92 -55 -104 -51 -112 C-42 -109 -32 -100 -26 -90Z', c.pinkLight) });
  s += shape(pen, 'M54 -66 C62 -92 61 -112 54 -124 C41 -121 24 -107 13 -92Z', c.orange, { pattern: fill('M50 -76 C55 -92 55 -104 51 -112 C42 -109 32 -100 26 -90Z', c.pinkLight), shade: fill('M40 -130 h30 v70 h-20z', c.orangeDark, 'opacity=".4"') });

  const muzzle = fill('M-34 27 C-38 8 -22 -5 -9 -4 C-4 -8 4 -8 9 -4 C22 -5 38 8 34 27Z', c.cream);
  const stripes = fill('M-66 -22 l19 5 l-18 3z M-68 -8 l17 0 l-14 5z M66 -22 l-19 5 l18 3z M68 -8 l-17 0 l14 5z', c.orangeDark);
  s += shape(pen, 'M-61 -26 C-63 -62 -38 -86 0 -86 C38 -86 63 -62 61 -26 C61 -17 65 -10 72 -6 C65 -2 60 1 56 6 C45 20 24 26 0 26 C-24 26 -45 20 -56 6 C-60 1 -65 -2 -72 -6 C-65 -10 -61 -17 -61 -26Z', c.orange, {
    pattern: muzzle + stripes,
    shade: fill('M34 -90 C66 -60 52 10 6 27 L80 40 L80 -90Z', c.orangeDark, 'opacity=".32"') + fill('M-70 -48 C-40 -40 40 -40 70 -48 L70 -37 C40 -31 -40 -31 -70 -37Z', c.orangeDark, 'opacity=".55"') });

  // Helmet: strap, shell with a white stripe, visor.
  s += line('M-57 -30 C-54 -8 -47 6 -37 15 M57 -30 C54 -8 47 6 37 15', c.black, 4);
  s += shape(pen, 'M-62 -39 C-66 -78 -37 -102 0 -102 C37 -102 66 -78 62 -39 C42 -49 20 -52 0 -52 C-20 -52 -42 -49 -62 -39Z', c.pink, {
    pattern: fill('M-10 -112 C-12 -90 -12 -66 -11 -46 L11 -46 C12 -66 12 -90 10 -112Z', c.white),
    shade: fill('M30 -110 C56 -84 50 -56 38 -47 L76 -30 L76 -112Z', c.pinkDark, 'opacity=".75"') + line('M-49 -62 C-48 -76 -39 -86 -28 -91', '#fff', 7, 'opacity=".75"') });
  s += shape(pen, 'M-67 -39 C-46 -53 -22 -58 0 -58 C22 -58 46 -53 67 -39 C71 -33 66 -28 60 -31 C40 -41 20 -45 0 -45 C-20 -45 -40 -41 -60 -31 C-66 -28 -71 -33 -67 -39Z', c.white, { shade: fill('M10 -61 C36 -57 56 -49 74 -33 L60 -25 C44 -39 30 -43 10 -46Z', c.creamDark) });

  if (pose === 'hurt') {
    s += line('M-34 -22 l12 8 l-12 8 M34 -22 l-12 8 l12 8', c.black, 5.5);
    s += fill(ellipse(0, 14, 6, 7), c.black) + fill(ellipse(0, 17, 4, 3.4), c.pinkLight);
  } else {
    const y = pose === 'jump' ? -15 : -14;
    for (const x of [-25, 25]) s += fill(ellipse(x, y, 8, 10), c.black) + circle(x - 2.6, y - 4.4, 3.4, '#fff') + circle(x + 3, y + 4.4, 1.6, '#fff', 'opacity=".85"');
    if (pose !== 'idle') s += fill('M-7 9.5 Q0 7 7 9.5 Q6.5 20.5 0 20.5 Q-6.5 20.5 -7 9.5Z', '#8f2f3f') + fill('M-4.6 16.5 Q0 12.8 4.6 16.5 Q2.8 20.5 0 20.5 Q-2.8 20.5 -4.6 16.5Z', c.pinkLight);
    s += line('M-10 8 Q-5 12.5 0 7.5 Q5 12.5 10 8', '#8f4a4a', 2.6) + fill('M5.4 10.6 l4 -0.6 l-1.2 5z', '#fff'); // mouth and one tooth
  }
  s += fill('M-5 -2 Q0 -4 5 -2 Q4 3 0 5 Q-4 3 -5 -2Z', '#c4506a'); // nose
  s += fill(ellipse(-42, 3, 8.5, 5), c.pinkLight, 'opacity=".8"') + fill(ellipse(42, 3, 8.5, 5), c.pinkLight, 'opacity=".8"');
  return s + line('M-50 -9 L-80 -15 M-51 -1 L-79 3 M50 -9 L80 -15 M51 -1 L79 3', pen.color, 2); // whiskers
}

/** Village dog with pricked ears and a curled tail, barking. Faces right. */
function dog(pen) {
  const c = FUR;
  let s = limb(pen, 'M-64 -14 C-86 -24 -92 -52 -70 -58 C-56 -61 -52 -46 -63 -43', 13, c.dog);
  s += limb(pen, 'M-46 12 C-52 28 -46 40 -50 54', 14, c.dogDark) + limb(pen, 'M20 14 C24 28 20 42 21 54', 13, c.dogDark);
  s += shape(pen, 'M-72 -8 C-70 -32 -40 -34 -14 -31 C8 -29 24 -40 40 -40 C58 -36 60 -4 48 12 C38 25 20 26 4 20 C-12 15 -28 14 -42 22 C-62 30 -76 12 -72 -8Z', c.dog, {
    pattern: fill('M60 -10 C52 10 34 24 14 22 L30 34 L70 30Z', c.tan), shade: fill('M-80 8 C-50 4 -20 0 10 12 C30 18 46 14 60 0 L60 40 L-80 40Z', '#000', 'opacity=".16"') });
  s += limb(pen, 'M-58 10 C-66 26 -58 38 -63 54', 15, c.dog) + limb(pen, 'M37 12 C41 26 36 40 38 54', 14, c.dog);
  for (const x of [-60, -47, 24, 41]) s += shape(pen, `M${x - 9} 61 C${x - 9} 52 ${x + 8} 51 ${x + 11} 61Z`, c.tan);
  s += shape(pen, 'M58 -78 C60 -98 68 -110 74 -112 C80 -104 82 -90 80 -76Z', c.dogDark); // far ear
  s += shape(pen, 'M28 -52 C26 -78 48 -90 68 -86 C82 -83 88 -74 96 -70 C112 -66 117 -58 113 -49 C108 -40 94 -38 82 -36 C70 -26 50 -22 40 -28 C32 -33 28 -42 28 -52Z', c.dog, {
    pattern: fill('M76 -66 C92 -76 122 -66 118 -48 C110 -34 90 -34 74 -34 C60 -36 62 -56 76 -66Z', c.tan), shade: fill('M24 -44 C40 -30 70 -36 90 -40 L90 -10 L24 -10Z', '#000', 'opacity=".14"') });
  s += shape(pen, 'M32 -72 C30 -96 36 -112 42 -116 C52 -110 60 -96 62 -82Z', c.dog, { pattern: fill('M38 -78 C37 -92 40 -102 43 -106 C49 -101 53 -92 55 -84Z', c.tan) });
  s += shape(pen, 'M78 -46 C88 -44 100 -45 107 -48 C106 -38 96 -30 86 -32 C80 -34 77 -40 78 -46Z', '#8f2f3f', { width: pen.width * 0.7,
    pattern: fill('M84 -34 Q94 -42 104 -36 L98 -26 L84 -26Z', c.pinkLight) + fill('M95 -48 l3 6 l3.5 -6.6z', '#fff') });
  s += fill(ellipse(110, -62, 7, 5.4), c.black) + fill(ellipse(76, -66, 4.6, 5.6), c.black) + circle(74.6, -68, 1.8, '#fff') + line('M66 -78 L82 -73', pen.color, 4.2);
  return s + limb(pen, 'M33 -36 C40 -24 52 -19 62 -23', 8, c.collar) + circle(52, -14, 6, c.gold, `stroke="${pen.color}" stroke-width="${pen.width * 0.6}"`);
}

/** Pigeon with an angry brow. Faces left. */
function pigeon(pen) {
  const c = FUR;
  let s = shape(pen, 'M22 -12 C16 -40 24 -66 44 -80 C50 -70 50 -62 47 -54 C54 -58 60 -58 63 -56 C62 -36 48 -14 34 -4Z', c.birdDark); // far wing
  s += limb(pen, 'M-4 30 L-6 41 M10 30 L9 41', 4, '#e07a5f');
  s += shape(pen, 'M50 -8 L86 -16 L82 -4 L88 4 L56 12Z', c.birdDark); // tail
  s += shape(pen, 'M-52 -14 C-52 -36 -30 -44 -16 -36 C-4 -28 10 -22 30 -22 C48 -22 62 -14 66 -4 C58 18 34 34 2 33 C-28 32 -44 16 -44 2 C-50 -2 -52 -8 -52 -14Z', c.bird, {
    pattern: fill('M-50 -4 C-38 6 -22 4 -8 -12 L2 6 C-16 24 -34 22 -48 10Z', '#4f9b8c') + fill('M-48 6 C-34 18 -16 16 0 0 L6 8 C-10 28 -34 26 -46 14Z', '#a56a9f'),
    shade: fill('M-44 16 C-10 34 40 22 70 -8 L70 44 L-44 44Z', '#000', 'opacity=".14"') });
  s += shape(pen, 'M-4 -6 C-16 -34 -10 -64 10 -82 C18 -72 19 -62 17 -54 C24 -60 32 -61 36 -59 C37 -52 35 -46 32 -41 C38 -44 43 -44 46 -42 C44 -20 28 0 10 4Z', mix(c.bird, '#ffffff', 0.18), {
    pattern: line('M2 -22 Q20 -26 40 -24 M6 -10 Q20 -14 34 -14', c.birdDark, 5) });
  s += shape(pen, 'M-50 -20 L-72 -14 L-50 -9Z', '#eea13c', { width: pen.width * 0.8 });
  s += circle(-36, -22, 7.4, '#ffd65c', `stroke="${pen.color}" stroke-width="${pen.width * 0.5}"`) + circle(-38, -21.4, 3.6, c.black);
  return s + line('M-46 -33 L-29 -28', pen.color, 4);
}
