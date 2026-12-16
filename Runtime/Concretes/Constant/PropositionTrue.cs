using System;
using Sirenix.OdinInspector;

namespace RiseOn.Proposition {
    [Serializable, TypeRegistryItem("True")]
    public class PropositionTrue : Proposition {
        public override bool Evaluate() {
            return true;
        }
    }
}