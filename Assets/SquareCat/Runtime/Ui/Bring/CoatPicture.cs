using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>민무늬 고양이 위로 칠한 고양이가 아래에서부터 올라온다. 경계는 네모 계단 모양이다.</summary>
    public sealed class CoatPicture : VisualElement
    {
        private const int Columns = 30;
        private static readonly float[] Stairs = { 0f, 0f, 2f, 1f, 1f, 3f, 2f, 0f, 1f, 1f, 2f, 3f, 3f, 1f, 0f };

        private Texture _plain, _painted;
        private float _line;

        public CoatPicture()
        {
            this.Untouchable();
            generateVisualContent += Draw;
        }

        /// <param name="painted">아직 없으면 null.</param>
        /// <param name="line">칠이 올라온 높이. 0이면 모두 민무늬, 1이면 모두 칠한 모습이다.</param>
        public void Set(Texture plain, Texture painted, float line)
        {
            _plain = plain;
            _painted = painted;
            _line = painted == null ? 0f : line;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            if (_plain == null) return;
            if (_line <= 0f) DrawStrips(context, _plain, _ => (0f, 1f));
            else if (_line >= 1f) DrawStrips(context, _painted, _ => (0f, 1f));
            else
            {
                DrawStrips(context, _painted, column => (0f, EdgeAt(column)));
                DrawStrips(context, _plain, column => (EdgeAt(column), 1f));
            }
        }

        private float EdgeAt(int column)
        {
            const float step = 1f / Columns;
            // 두 칸씩 같은 높이로 묶어서 계단이 네모로 보이게 한다.
            float stairs = Stairs[column / 2 % Stairs.Length] - 1.5f;
            return Mathf.Clamp01(Mathf.Round(_line / step + stairs) * step);
        }

        /// <param name="rangeOf">세로 줄마다 그릴 높이의 시작과 끝. 아래가 0이다.</param>
        private void DrawStrips(
            MeshGenerationContext context, Texture texture, System.Func<int, (float From, float To)> rangeOf)
        {
            float width = contentRect.width, height = contentRect.height;
            if (!(width > 0f && height > 0f)) return;
            var mesh = context.Allocate(Columns * 4, Columns * 6, texture);
            for (int i = 0; i < Columns; i++)
            {
                var (from, to) = rangeOf(i);
                float left = (float)i / Columns, right = (float)(i + 1) / Columns;
                Add(left, to);
                Add(right, to);
                Add(right, from);
                Add(left, from);
            }
            for (int i = 0; i < Columns; i++)
                foreach (int corner in new[] { 0, 1, 2, 0, 2, 3 }) mesh.SetNextIndex((ushort)(i * 4 + corner));

            void Add(float u, float v) => mesh.SetNextVertex(new Vertex
            {
                position = new Vector3(u * width, (1f - v) * height, Vertex.nearZ),
                tint = Color.white,
                uv = new Vector2(u, v),
            });
        }
    }
}
