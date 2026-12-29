namespace SquareCat.Core
{
    /// <summary>자세를 정하는 값. 모두 0이면 가만히 서 있다.</summary>
    public struct CatMotion
    {
        /// <summary>다리 주기. 1이 한 바퀴.</summary>
        public float Phase;

        /// <summary>0이면 서 있고 1이면 걷는다. 사이 값으로 부드럽게 이어진다.</summary>
        public float Walk;

        /// <summary>0이면 서 있고 1이면 앉아 있다.</summary>
        public float Sit;

        /// <summary>가만히 있을 때 고개를 드는 각도(도). 위에서 보는 공원에서 얼굴이 보이게 한다.</summary>
        public float LookUp;

        /// <summary>숨쉬기와 꼬리 흔들기에 쓰는 시간(초).</summary>
        public float Time;

        /// <summary>터치한 뒤 지난 시간(초). 반응 중이 아니면 null.</summary>
        public float? React;

        /// <summary>하늘에서 떨어지기 시작한 뒤 지난 시간(초). 떨어지는 중이 아니면 null.</summary>
        public float? Fall;
    }
}
