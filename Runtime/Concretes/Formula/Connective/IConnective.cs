using System.Collections.Generic;

namespace RiseOn.Proposition {
    public interface IConnective {
        bool Evaluate(IReadOnlyList<IProposition> operands);
    }
}