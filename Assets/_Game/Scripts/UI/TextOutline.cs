using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MeoShip.UI
{
    /// <summary>
    /// A thick outline around a Text, for the numbers and titles that stand directly on the picture.
    /// HOW: before the text is drawn, its letters are copied 16 times in a small circle around their place, in the
    /// outline color, and the real letters go on top. (Unity's own Outline makes only 4 copies, which leaves notches
    /// at the corners when the line is thick.)
    /// </summary>
    public class TextOutline : BaseMeshEffect
    {
        private const int Copies = 16;

        public Color color = Color.black;
        public float width = 8f;   // canvas units

        private static readonly List<UIVertex> letters = new List<UIVertex>(), result = new List<UIVertex>();

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive()) return;
            letters.Clear();
            result.Clear();
            mesh.GetUIVertexStream(letters);

            for (int c = 0; c < Copies; c++)
            {
                float angle = c * Mathf.PI * 2f / Copies;
                var offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * width;
                foreach (UIVertex letter in letters)
                {
                    UIVertex copy = letter;
                    copy.position += offset;
                    copy.color = color;
                    result.Add(copy);
                }
            }
            result.AddRange(letters);

            mesh.Clear();
            mesh.AddUIVertexTriangleStream(result);
        }
    }
}
