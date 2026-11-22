using UnityEditor;
using UnityEditor.ShortcutManagement;
using UnityEngine;

namespace Sackrany.HierarchyActiveToggle
{
    /// <summary>
    /// Hotkey: toggles the GameObject under the cursor in the Hierarchy window,
    /// or the selected GameObject when the mouse is elsewhere.
    /// Rebindable via Edit > Shortcuts.
    /// </summary>
    internal static class ToggleActiveHotkey
    {
        [Shortcut("Hierarchy Active Toggle/Toggle Hovered or Selected", KeyCode.A, ShortcutModifiers.Alt)]
        private static void ToggleHoveredOrSelected()
        {
            GameObject target = null;
            if (HoverTracker.IsMouseOverHierarchy())
                target = HoverTracker.Hovered;
            if (target == null)
                target = Selection.activeGameObject;
            ActiveStateService.Toggle(target);
        }
    }
}
