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
    /// <summary>
    /// Per-row ActiveSelf checkboxes at the left edge of the Hierarchy window.
    /// </summary>
    [InitializeOnLoad]
    internal static class HierarchyActiveCheckboxes
    {
        private const float ToggleSize = 15f;
        private const float LeftMargin = 1f;

        static HierarchyActiveCheckboxes()
        {
#if UNITY_6000_6_OR_NEWER
            // Новая Hierarchy (UI Toolkit, дефолт в 6000.6+).
            HierarchyWindow.BindViewItem += OnBindViewItem;
            HierarchyWindow.UnbindViewItem += OnUnbindViewItem;
            ActiveStateService.Changed += RefreshToggles;
            EditorApplication.hierarchyChanged += RefreshToggles;
            Undo.undoRedoPerformed += RefreshToggles;
#endif
#if UNITY_6000_5_OR_NEWER
            // Legacy Hierarchy в Unity 6000.5+.
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += OnLegacyHierarchyGUI;
#else
            // Legacy Hierarchy в Unity старше 6000.5.
            EditorApplication.hierarchyWindowItemOnGUI += OnLegacyHierarchyGUI;
#endif
        }

#if UNITY_6000_6_OR_NEWER
        private const string ToggleUssClass = "hierarchy-active-toggle";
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

            // Айтем могли перебиндить без отвязки — убираем старый тоггл, чтобы не дублировать.
            RemoveToggle(item);

            var toggle = new Toggle { tooltip = "ActiveSelf (Alt+A toggles hovered)" };
            toggle.AddToClassList(ToggleUssClass);
            toggle.style.width = 16;
            toggle.style.flexShrink = 0;
            toggle.style.alignSelf = Align.Center;
            toggle.style.marginLeft = 2;
            toggle.style.marginRight = 1;
            toggle.SetValueWithoutNotify(go.activeSelf);
            // Клики по чекбоксу не должны долетать до строки,
            // иначе даблклик (выкл-вкл) включает переименование.
            toggle.RegisterCallback<ClickEvent>(evt => evt.StopPropagation());
            toggle.RegisterValueChangedCallback(evt =>
            {
                GameObject target = EditorUtility.EntityIdToObject(id) as GameObject;
                ActiveStateService.Set(target, evt.newValue);
            });

            // Индекс 0 = самый левый край строки: все чекбоксы в одну линию.
            item.RowContainer.Insert(0, toggle);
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
            // Вью переиспользует айтемы, поэтому добавленный тоггл убираем при отвязке.
            item.RowContainer.Query<Toggle>(className: ToggleUssClass).ForEach(toggle =>
            {
                s_Toggles.Remove(toggle);
                toggle.RemoveFromHierarchy();
            });
        }

        // Подтягиваем состояние, если activeSelf поменяли не через наш тоггл
        // (инспектор, хоткей, Undo, код), т.к. забинженные айтемы сами не обновляются.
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

            // Фиксированный левый край, не зависит от индента вложенности.
            var toggleRect = new Rect(
                LeftMargin,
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
