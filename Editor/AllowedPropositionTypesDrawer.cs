using System;
using System.Collections.Generic;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace RiseOn.Proposition.Editor {
    internal sealed class AllowedPropositionTypesDrawer : OdinAttributeDrawer<AllowedPropositionTypesAttribute> {
        private readonly PropositionDisplayCache display = new();
        protected override void Initialize() {
            Property.ValueEntry.OnValueChanged += _ => display.Invalidate();
            Property.ValueEntry.OnChildValueChanged += _ => display.Invalidate();
        }
        protected override void DrawPropertyLayout(GUIContent label) {
            // Wrapper forwarding repeats the attribute; report the graph once at its declared root.
            var forwarded = false;
            for (var ancestor = Property.Parent; ancestor != null; ancestor = ancestor.Parent) {
                if (ReferenceEquals(ancestor.GetAttribute<AllowedPropositionTypesAttribute>(), Attribute)) {
                    forwarded = true;
                    break;
                }
            }

            if (!forwarded) {
                foreach (var error in display.Read(Property, Attribute))
                    EditorGUILayout.HelpBox(error, MessageType.Error);
            }

            using var changed = new EditorGUI.ChangeCheckScope();
            CallNextDrawer(label);
            if (changed.changed) display.Invalidate();
        }
    }
    // A static epoch holds no Inspector/tree references. Each drawer owns its result.
    [InitializeOnLoad]
    internal static class PropositionDisplayRevision {
        internal static int Value { get; private set; }
        static PropositionDisplayRevision() {
            Undo.undoRedoPerformed += Changed;
            EditorApplication.projectChanged += Changed;
            EditorApplication.hierarchyChanged += Changed;
            EditorApplication.playModeStateChanged += _ => Changed();
            ObjectChangeEvents.changesPublished += ObjectChanged;
        }
        private static void Changed() { unchecked { Value++; } }
        private static void ObjectChanged(ref ObjectChangeEventStream _) { Changed(); }
    }

    internal sealed class PropositionDisplayCache {
        private List<string> errors;
        private object[] roots, targets;
        private AllowedPropositionTypesAttribute policy;
        private string path;
        private int revision;
        private readonly List<(UnityEngine.Object Target, int Dirty)> watched = new();
        internal void Invalidate() { errors = null; }
        internal List<string> Read(InspectorProperty property, AllowedPropositionTypesAttribute currentPolicy) {
            var values = property.ValueEntry.WeakValues;
            var currentTargets = property.Tree.WeakTargets;
            var same = errors != null && revision == PropositionDisplayRevision.Value && ReferenceEquals(policy, currentPolicy) && path == property.Path && roots.Length == values.Count && targets.Length == currentTargets.Count;
            if (same) {
                for (var i = 0; i < roots.Length; i++) if (!ReferenceEquals(roots[i], Root(values[i]))) { same = false; break; }
                for (var i = 0; i < targets.Length; i++) if (!ReferenceEquals(targets[i], currentTargets[i])) { same = false; break; }
                foreach (var item in watched) if (item.Target == null || EditorUtility.GetDirtyCount(item.Target) != item.Dirty) { same = false; break; }
            }
            if (same) return errors;
            errors = null;
            var next = new List<string>();
            roots = new object[values.Count]; targets = new object[currentTargets.Count]; watched.Clear();
            for (var i = 0; i < targets.Length; i++) { targets[i] = currentTargets[i]; Watch(targets[i] as UnityEngine.Object); }
            for (var i = 0; i < roots.Length; i++) {
                roots[i] = Root(values[i]);
                var targetPath = roots.Length > 1 ? $"{property.Path} (target {i})" : property.Path;
                next.AddRange(PropositionTreeValidation.GetErrors(values[i], currentPolicy, targetPath, Watch));
            }
            policy = currentPolicy; path = property.Path; revision = PropositionDisplayRevision.Value;
            return errors = next;
        }
        private void Watch(UnityEngine.Object target) {
            if (target != null) watched.Add((target, EditorUtility.GetDirtyCount(target)));
        }
        // WeakValues boxes SerRef anew; key its referenced graph, not the transient box.
        private static object Root(object value) => value is RiseOn.Serialization.SerRef<IProposition> reference ? reference.Value : value;
    }

}