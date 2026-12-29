using System;
using SquareCat.Core;

namespace SquareCat
{
    public sealed class UnreadablePhotoException : Exception
    {
        public UnreadablePhotoException() : base(Texts.PhotoUnreadable) { }
    }
}
