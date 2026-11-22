using System;
using UnityEditor;
using UnityEngine;

namespace Sackrany.HierarchyActiveToggle
{
    /// <summary>
    /// Single place that flips GameObject active state (Undo-aware).
    /// </summary>
    internal static class ActiveStateService
    {
        public static event Action Changed;

        public static void Set(GameObject go, bool active)
        {
            if (go == null || go.activeSelf == active)
                return;
            Undo.RecordObject(go, "Toggle Active");
            go.SetActive(active);
            EditorUtility.SetDirty(go);
            Changed?.Invoke();
        }

        public static void Toggle(GameObject go)
        {
            if (go == null)
                return;
            Set(go, !go.activeSelf);
        }
    }
}
