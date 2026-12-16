using System;

namespace RiseOn.Proposition {
    [Serializable]
    public abstract class Proposition : IProposition {
        public abstract bool Evaluate();
    }
}