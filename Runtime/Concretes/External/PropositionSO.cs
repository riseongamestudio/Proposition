using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Proposition {
    /// <summary>
    /// Keeps a proposition in an asset so trees in different scenes can share it
    /// through <see cref="PropositionExternal"/>.
    /// </summary>
    [CreateAssetMenu(menuName = nameof(RiseOn) + "/" + nameof(Proposition) + "/" + nameof(PropositionSO))]
    public sealed class PropositionSO : ScriptableObject, IProposition {
        [SerializeReference, HideLabel]
        internal IProposition proposition;

        /// <summary>Returns the serialized proposition tree without exposing a setter.</summary>
        public IProposition Proposition => proposition;

        public bool Evaluate() => proposition != null && proposition.Evaluate();
    }
}