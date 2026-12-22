using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MeoShip.Player
{
    /// <summary>
    /// Reads the horizontal steering input from every supported device (new Input System).
    /// WHAT: returns -1 (left), +1 (right) or 0 (no input).
    /// HOW: keyboard (A/D, Left/Right arrows) wins; otherwise a held touch or held left mouse button
    /// on the left half of the screen means left, on the right half means right.
    /// Every device can be missing (e.g. no keyboard on a phone), so each one is null-checked.
    /// </summary>
    public static class PlayerInputReader
    {
        /// <summary>Current horizontal direction: -1, 0 or +1.</summary>
        public static float ReadHorizontal()
        {
            // 1) Keyboard
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                float dir = 0f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) dir -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) dir += 1f;
                if (dir != 0f) return dir;
            }

            // 2) Touch screen (phone): the newest finger still held down
            Touchscreen touch = Touchscreen.current;
            if (touch != null && TryGetNewestTouch(touch, out float touchX))
                return ScreenHalfToDirection(touchX);

            // 3) Mouse left button held (lets us test "touch" controls in the editor)
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
                return ScreenHalfToDirection(mouse.position.ReadValue().x);

            return 0f;
        }

        /// <summary>
        /// Finds the finger that went down last and is still held. With two thumbs, pressing the other side
        /// turns at once, and lifting one thumb hands control to the other (primaryTouch would keep the first finger).
        /// </summary>
        private static bool TryGetNewestTouch(Touchscreen screen, out float x)
        {
            x = 0f;
            int newestId = 0; // touch ids start at 1 and grow with every new finger
            var touches = screen.touches;
            for (int i = 0; i < touches.Count; i++)
            {
                TouchControl finger = touches[i];
                if (!finger.press.isPressed) continue;
                int id = finger.touchId.ReadValue();
                if (id <= newestId) continue;
                newestId = id;
                x = finger.position.ReadValue().x;
            }
            return newestId != 0;
        }

        /// <summary>Converts a screen x position (pixels) to -1 (left half) or +1 (right half).</summary>
        private static float ScreenHalfToDirection(float screenX)
        {
            return screenX < Screen.width * 0.5f ? -1f : 1f;
        }
    }
}
