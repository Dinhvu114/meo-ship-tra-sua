// The list of pictures: name, size in pixels, the part of the drawing to show (SVG viewBox) and the drawing.
// Sizes are multiples of 4 so that the phone can store the pictures compressed.
// World/GameArt.cs knows how many pixels make one world unit and where the pivot is: keep both files in step.
const SPRITES = [];
const sprite = (name, width, height, view, draw) => SPRITES.push({ name, width, height, view, draw });

const small = { color: PEN, width: 4.6 };  // characters in the game
const large = { color: PEN, width: 4 };    // the same cat, big, on the menu and on Game Over

for (const pose of ['idle', 'jump', 'hurt', 'jet']) sprite('cat_' + pose, 308, 392, '-100 -138 220 280', () => cat(small, pose));
sprite('dog', 336, 288, '-100 -124 224 192', () => dog(small));
sprite('bird', 264, 216, '-92 -90 176 144', () => `<g transform="scale(-1 1)">${pigeon(small)}</g>`);
sprite('boba', 180, 320, '-36 -78 72 128', () => cup(small));

sprite('plat_street', 432, 528, '0 0 108 132', () => threeWidths(awning));
sprite('plat_roof', 432, 528, '0 0 108 132', () => threeWidths(roofTiles));
sprite('plat_cloud', 432, 528, '0 0 108 132', () => threeWidths(cloudPlatform));
sprite('plat_space', 432, 528, '0 0 108 132', () => threeWidths(solarPanel));
sprite('plat_moving', 432, 528, '0 0 108 132', () => threeWidths(drone));
sprite('plat_box', 432, 528, '0 0 108 132', () => threeWidths(cardboard));

for (const [name, draw] of Object.entries({ bg_street: streetPicture, bg_roof: roofPicture, bg_sky: skyPicture, bg_space: spacePicture })) sprite(name, 780, 2112, `0 0 ${PICTURE_W} ${PICTURE_H}`, draw);
sprite('plat_start', 1168, 852, '0 -6 390 284', startPlatform);
sprite('menu_shop', 1168, 2528, '0 0 390 844', shopFront);
sprite('menu_ground', 8, 360, '0 724 4 120', () => pavement(724, 120, false));

sprite('menu_sign', 996, 672, '30 64 332 224', titleSign);
sprite('menu_cat', 660, 840, '-100 -138 220 280', () => cat(large, 'jump'));
sprite('menu_tag', 456, 132, '0 0 152 44', bestTag);
sprite('over_box', 1008, 1440, '31 210 336 480', lightBox);
sprite('over_rope', 24, 40, '0 0 6 10', rope);
sprite('over_cat', 660, 840, '-100 -138 220 280', () => cat(large, 'hurt'));
sprite('over_stamp', 312, 120, '0 0 104 40', newBestStamp);
sprite('card_front', 360, 684, '-2 -1.5 120 228', cardFront);
sprite('card_new', 144, 144, '-20 -20 40 40', newBurst);
sprite('card_pearl', 64, 64, '-8 -8 16 16', pearl);
sprite('card_pearl_next', 64, 64, '-8 -8 16 16', pearlNext);
sprite('card_pearl_empty', 64, 64, '-8 -8 16 16', pearlEmpty);

sprite('ui_fill', 128, 128, '0 0 128 128', boxFill);
sprite('ui_line', 128, 128, '0 0 128 128', boxLine);
sprite('ui_heart', 96, 96, '-24 -29 48 48', heart);
sprite('ui_heart_empty', 96, 96, '-24 -29 48 48', heartEmpty);
sprite('ui_trophy', 96, 96, '-17 -16 34 34', () => trophy(0, 0, 1));
sprite('ui_rank', 128, 128, '-17 -18.5 34 34', podium);
sprite('ui_sound_on', 128, 128, '-15 -17 34 34', () => speaker(true));
sprite('ui_sound_off', 128, 128, '-15 -17 34 34', () => speaker(false));
sprite('ui_retry', 96, 96, '-15 -15 30 30', retry);
sprite('ui_star', 96, 96, '-11 -11 22 22', () => star(0, 0, 9.5, '#ffd65c'));

// Icons of the upgrade cards: card_ + the UpgradeType (CardArt.cs).
for (const [name, draw] of Object.entries({ Jetpack: jetpackIcon, LongShield: shieldIcon, DoubleBoba: twoCupsIcon, SuperJump: springIcon, ExtraHeart: extraHeartIcon, BobaMagnet: magnetIcon })) sprite('card_' + name, 288, 288, '-50 -50 100 100', draw);
