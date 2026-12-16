using System;
using RiseOn.Serialization;
using Sirenix.OdinInspector;
using UnityEngine;

namespace RiseOn.Proposition {
    [Serializable, TypeRegistryItem("External")]
    public class PropositionExternal : Proposition {
        [SerializeField, Required]
        internal SerObject<IProposition> source;

        public IProposition Source => source.Value;

        public override bool Evaluate() {
            return source.Value.Evaluate();
        }
    }
}