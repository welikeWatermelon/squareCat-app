using System;
using SquareCat.Core;
using UnityEngine;

namespace SquareCat
{
    public sealed class UnityJson : IJson
    {
        public string Write<T>(T value) => JsonUtility.ToJson(value);

        public T Read<T>(string text) where T : class
        {
            try
            {
                return JsonUtility.FromJson<T>(text);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
