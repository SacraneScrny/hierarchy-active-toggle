using UnityEditor;
using UnityEngine;
#if UNITY_6000_6_OR_NEWER
using System.Collections.Generic;
using Unity.Hierarchy;
using Unity.Hierarchy.Editor;
using UnityEngine.UIElements;
#endif

namespace Sackrany.HierarchyActiveToggle
{
    [InitializeOnLoad]
    internal static class HierarchyActiveCheckboxes
    {
        private const float ToggleSize = 15f;
        private const float NameGap = 16f;

        static HierarchyActiveCheckboxes()
        {
#if UNITY_6000_6_OR_NEWER
            HierarchyWindow.BindViewItem += OnBindViewItem;
            HierarchyWindow.UnbindViewItem += OnUnbindViewItem;
            ActiveStateService.Changed += RefreshToggles;
            EditorApplication.hierarchyChanged += RefreshToggles;
            Undo.undoRedoPerformed += RefreshToggles;
#endif
#if UNITY_6000_5_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += OnLegacyHierarchyGUI;
#else
            EditorApplication.hierarchyWindowItemOnGUI += OnLegacyHierarchyGUI;
#endif
        }

#if UNITY_6000_6_OR_NEWER
        private const string ToggleUssClass = "hierarchy-active-toggle";
        private const float ToggleOpacity = 0.45f;
        private static readonly Dictionary<Toggle, EntityId> s_Toggles = new Dictionary<Toggle, EntityId>();

        private static void OnBindViewItem(HierarchyWindow window, HierarchyView view, HierarchyViewItem item)
        {
            var goHandler = item.Handler as HierarchyGameObjectHandler;
            if (goHandler == null)
                return;

            GameObject go = goHandler.GetGameObject(item.Node);
            if (go == null)
                return;

            EntityId id = go.GetEntityId();

            RemoveToggle(item);

            var toggle = new Toggle { tooltip = "ActiveSelf (Alt+A toggles hovered)" };
            toggle.AddToClassList(ToggleUssClass);
            toggle.style.width = 16;
            toggle.style.flexShrink = 0;
            toggle.style.alignSelf = Align.Center;
            toggle.style.marginLeft = 16;
            toggle.style.marginRight = 0;
            toggle.focusable = false;
            toggle.style.opacity = ToggleOpacity;
            toggle.RegisterCallback<MouseEnterEvent>(evt => toggle.style.opacity = 1f);
            toggle.RegisterCallback<MouseLeaveEvent>(evt => toggle.style.opacity = ToggleOpacity);
            toggle.SetValueWithoutNotify(go.activeSelf);
            toggle.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());
            toggle.RegisterValueChangedCallback(evt =>
            {
                GameObject target = EditorUtility.EntityIdToObject(id) as GameObject;
                ActiveStateService.Set(target, evt.newValue);
            });

            item.LeftCustomContainer.Add(toggle);
            HoverTracker.TrackRow(item.RowContainer, id);
            s_Toggles[toggle] = id;
        }

        private static void OnUnbindViewItem(HierarchyWindow window, HierarchyView view, HierarchyViewItem item)
        {
            HoverTracker.UntrackRow(item.RowContainer);
            RemoveToggle(item);
        }

        private static void RemoveToggle(HierarchyViewItem item)
        {
            item.LeftCustomContainer.Query<Toggle>(className: ToggleUssClass).ForEach(toggle =>
            {
                s_Toggles.Remove(toggle);
                toggle.RemoveFromHierarchy();
            });
        }

        private static void RefreshToggles()
        {
            foreach (KeyValuePair<Toggle, EntityId> pair in s_Toggles)
            {
                GameObject go = EditorUtility.EntityIdToObject(pair.Value) as GameObject;
                if (go != null)
                    pair.Key.SetValueWithoutNotify(go.activeSelf);
            }
        }
#endif

#if UNITY_6000_5_OR_NEWER
        private static void OnLegacyHierarchyGUI(EntityId entityId, Rect selectionRect)
        {
            GameObject go = EditorUtility.EntityIdToObject(entityId) as GameObject;
#else
        private static void OnLegacyHierarchyGUI(int instanceID, Rect selectionRect)
        {
            GameObject go = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
#endif
            HoverTracker.UpdateLegacyHover(go, selectionRect);

            if (go == null)
                return;

            float labelWidth = EditorStyles.label.CalcSize(new GUIContent(go.name)).x;
            var toggleRect = new Rect(
                selectionRect.x + labelWidth + NameGap,
                selectionRect.y + (selectionRect.height - ToggleSize) * 0.5f,
                ToggleSize,
                ToggleSize);

            EditorGUI.BeginChangeCheck();
            bool newActive = GUI.Toggle(toggleRect, go.activeSelf, GUIContent.none);
            if (EditorGUI.EndChangeCheck())
                ActiveStateService.Set(go, newActive);
        }
    }
}
