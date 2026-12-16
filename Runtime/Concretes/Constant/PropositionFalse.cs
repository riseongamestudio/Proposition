using System;
using Sirenix.OdinInspector;

namespace RiseOn.Proposition {
    [Serializable, TypeRegistryItem("False")]
    public class PropositionFalse : Proposition {
        public override bool Evaluate() {
            return false;
        }
    }
}