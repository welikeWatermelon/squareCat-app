#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace SquareCat
{
    /// <summary>자바의 Answer.java를 대신한다. 결과는 유니티가 아닌 스레드에서 올 수 있다.</summary>
    public sealed class AndroidAnswer : AndroidJavaProxy
    {
        private readonly Action<string> _onAnswer;

        public AndroidAnswer(Action<string> onAnswer) : base("com.squarecat.phone.Answer") => _onAnswer = onAnswer;

        /// <summary>자바가 이름으로 부른다. C#에서 부르는 곳이 없어도 지워지지 않게 한다.</summary>
        [Preserve]
        public void onAnswer(string result) => _onAnswer(result);
    }
}
#endif
