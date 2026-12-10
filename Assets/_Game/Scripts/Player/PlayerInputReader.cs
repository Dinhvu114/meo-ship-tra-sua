using UnityEngine;
using UnityEngine.InputSystem;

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

            // 2) Touch screen (phone): primary finger held down
            Touchscreen touch = Touchscreen.current;
            if (touch != null && touch.primaryTouch.press.isPressed)
                return ScreenHalfToDirection(touch.primaryTouch.position.ReadValue().x);

            // 3) Mouse left button held (lets us test "touch" controls in the editor)
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
                return ScreenHalfToDirection(mouse.position.ReadValue().x);

            return 0f;
        }

        /// <summary>Converts a screen x position (pixels) to -1 (left half) or +1 (right half).</summary>
        private static float ScreenHalfToDirection(float screenX)
        {
            return screenX < Screen.width * 0.5f ? -1f : 1f;
        }
    }
}
