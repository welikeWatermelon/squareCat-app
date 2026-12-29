namespace SquareCat.Core
{
    /// <summary>이름 뒤에 붙는 조사를 받침에 맞춘다.</summary>
    public static class Korean
    {
        private const int FirstSyllable = 0xAC00, LastSyllable = 0xD7A3, FinalsPerSyllable = 28;
        private const string DigitsWithFinal = "013678"; // 영, 일, 삼, 육, 칠, 팔

        /// <example>With("호두", "을", "를") → "호두를"</example>
        public static string With(string word, string afterFinal, string afterVowel) =>
            word + (HasFinal(word) ? afterFinal : afterVowel);

        /// <summary>영어나 이모지로 끝나면 읽는 법을 알 수 없어 받침이 없는 것으로 본다.</summary>
        private static bool HasFinal(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            char last = word[word.Length - 1];
            if (last >= FirstSyllable && last <= LastSyllable) return (last - FirstSyllable) % FinalsPerSyllable != 0;
            return DigitsWithFinal.IndexOf(last) >= 0;
        }
    }
}
