using UnityEngine;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>그림 파일을 보여 주고, 화면에서 사라질 때 메모리를 비운다.</summary>
    public sealed class PictureView : Image
    {
        private Texture2D _texture;

        public PictureView(byte[] file, params string[] classes)
        {
            this.With(classes);
            _texture = Pictures.Open(file);
            image = _texture;
            scaleMode = ScaleMode.ScaleToFit;
            RegisterCallback<DetachFromPanelEvent>(_ => Release());
        }

        private void Release()
        {
            image = null;
            if (_texture != null) Object.Destroy(_texture);
            _texture = null;
        }
    }
}
