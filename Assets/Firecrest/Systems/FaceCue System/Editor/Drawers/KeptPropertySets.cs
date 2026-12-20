// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Drawers
{










    internal sealed class KeptPropertySets<T> where T : class
    {
        readonly Func<SerializedProperty, T> _build;
        readonly Dictionary<string, T> _sets = new Dictionary<string, T>();
        SerializedObject _serializedObject;



        public KeptPropertySets(Func<SerializedProperty, T> build) => _build = build;




        public T For(SerializedProperty property)
        {
            var serializedObject = property.serializedObject;
            if (!ReferenceEquals(serializedObject, _serializedObject))
            {
                _sets.Clear();
                _serializedObject = serializedObject;
            }

            string path = property.propertyPath;
            if (!_sets.TryGetValue(path, out T set))
            {
                set = _build(property);
                _sets[path] = set;
            }
            return set;
        }
    }
}
#endif
