using UnityEditor;
using UnityEngine;
#if UNITY_6000_6_OR_NEWER
using System.Collections.Generic;
using UnityEngine.UIElements;
#endif

namespace Sackrany.HierarchyActiveToggle
{
    /// <summary>
    /// Tracks the GameObject currently under the mouse cursor in the Hierarchy window.
    /// </summary>
    internal static class HoverTracker
    {
        private static GameObject s_Hovered;

        public static GameObject Hovered => s_Hovered != null ? s_Hovered : null;

        /// <summary>
        /// True when the mouse is currently over any Hierarchy window (new or legacy).
        /// Guards against stale hover data.
        /// </summary>
        public static bool IsMouseOverHierarchy()
        {
            EditorWindow window = EditorWindow.mouseOverWindow;
            return window != null && window.GetType().FullName.Contains("Hierarchy");
        }

#if UNITY_6000_6_OR_NEWER
        private static readonly Dictionary<VisualElement, EntityId> s_RowIds = new Dictionary<VisualElement, EntityId>();

        public static void TrackRow(VisualElement row, EntityId id)
        {
            // Unregister first: view items are recycled, so bind can run several times per row.
            row.UnregisterCallback<MouseEnterEvent>(OnRowMouseEnter);
            row.RegisterCallback<MouseEnterEvent>(OnRowMouseEnter);
            row.UnregisterCallback<MouseLeaveEvent>(OnRowMouseLeave);
            row.RegisterCallback<MouseLeaveEvent>(OnRowMouseLeave);
            s_RowIds[row] = id;
        }

        public static void UntrackRow(VisualElement row)
        {
            row.UnregisterCallback<MouseEnterEvent>(OnRowMouseEnter);
            row.UnregisterCallback<MouseLeaveEvent>(OnRowMouseLeave);
            s_RowIds.Remove(row);
        }

        private static void OnRowMouseEnter(MouseEnterEvent evt)
        {
            if (evt.currentTarget is VisualElement row && s_RowIds.TryGetValue(row, out EntityId id))
                s_Hovered = EditorUtility.EntityIdToObject(id) as GameObject;
        }

        private static void OnRowMouseLeave(MouseLeaveEvent evt)
        {
            if (evt.currentTarget is VisualElement row
                && s_RowIds.TryGetValue(row, out EntityId id)
                && s_Hovered == (EditorUtility.EntityIdToObject(id) as GameObject))
                s_Hovered = null;
        }
#else
        private static Event s_LastLegacyEvent;

        /// <summary>
        /// Legacy IMGUI Hierarchy: call for every visible row on every GUI event.
        /// Resets on each new event pass, so hovering empty window space clears the hover.
        /// </summary>
        public static void UpdateLegacyHover(GameObject go, Rect selectionRect)
        {
            Event e = Event.current;
            if (e == null || e.type == EventType.Layout)
                return;
            if (!ReferenceEquals(e, s_LastLegacyEvent))
            {
                s_LastLegacyEvent = e;
                s_Hovered = null;
            }
            if (go != null && selectionRect.Contains(e.mousePosition))
                s_Hovered = go;
        }
#endif
    }
}
