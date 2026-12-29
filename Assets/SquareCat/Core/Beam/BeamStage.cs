namespace SquareCat.Core
{
    /// <summary>네모네모빔 연출의 순서.</summary>
    public enum BeamStage
    {
        /// <summary>빔을 모은다. 서버가 얼굴을 다 그릴 때까지 계속된다.</summary>
        Charge,

        /// <summary>네모 고리가 사진으로 날아간다.</summary>
        Fire,

        /// <summary>사진 속 고양이가 네모 조각으로 튀어나온다.</summary>
        Extrude,

        /// <summary>조각들이 한 덩어리로 모인다.</summary>
        Gather,

        /// <summary>네모냥이가 튀어나온다.</summary>
        Reveal,

        /// <summary>네모냥이를 잠깐 보여 준다.</summary>
        Hold,

        /// <summary>화면 위로 뛰어올라 나간다.</summary>
        Leave,

        Done,
    }
}
