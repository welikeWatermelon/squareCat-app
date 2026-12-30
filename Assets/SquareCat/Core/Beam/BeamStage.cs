namespace SquareCat.Core
{
    /// <summary>네모네모빔 연출의 순서. 디자인팀 화면 기준서 6번이다.</summary>
    public enum BeamStage
    {
        /// <summary>발사대로 네모 조각이 모인다.</summary>
        Charge,

        /// <summary>조각 줄기가 사진까지 올라간다.</summary>
        Fire,

        /// <summary>사진 속 고양이가 아래부터 납작한 네모 조각으로 바뀐다.</summary>
        Flatten,

        /// <summary>조각이 도톰해지며 머리·몸·다리·꼬리 블록으로 뭉친다.</summary>
        Build,

        /// <summary>부품이 떠 있는 동안 이름과 체형을 받는다. 얼굴이 도착하고 이름도 다 적어야 끝난다.</summary>
        Wait,

        /// <summary>이름을 받는 창이 내려가고 무대가 다시 커진다.</summary>
        Return,

        /// <summary>부품이 차례로 붙는다.</summary>
        Assemble,

        /// <summary>털 무늬가 발끝에서 귀 끝까지 올라온다.</summary>
        Coat,

        /// <summary>얼굴이 나타난다.</summary>
        Face,

        /// <summary>번쩍하고 네모냥이가 튀어나온다.</summary>
        Reveal,

        /// <summary>'공원으로 보내기'를 누를 때까지 보여 준다.</summary>
        Hold,
    }
}
