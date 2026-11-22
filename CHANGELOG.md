# Changelog

## [1.1.0] - 2026-11-22
### Added
- `Alt+A` hotkey (rebindable via Edit > Shortcuts): toggles the GameObject under the cursor in the Hierarchy window, or the selected GameObject when the mouse is elsewhere.
- Code split by responsibility: `ActiveStateService`, `HoverTracker`, `HierarchyActiveCheckboxes`, `ToggleActiveHotkey`.

## [1.0.0] - 2026-11-22

### Added
- Per-row `ActiveSelf` checkbox at the left edge of the Hierarchy window.
- New UI Toolkit Hierarchy backend (Unity 6000.6+): `Toggle` inserted at row index 0, click propagation stopped (no rename on double-click), state refresh on `hierarchyChanged` / `undoRedoPerformed`.
- Legacy IMGUI Hierarchy backends: `EntityId` (Unity 6000.5+) and `instanceID` (older Unity).
- UPM packaging: `package.json`, Editor asmdef, namespaced code (`Sackrany.HierarchyActiveToggle`).
