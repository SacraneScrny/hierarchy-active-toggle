# Changelog

## [1.0.0] - 2026-11-22

### Added
- Per-row `ActiveSelf` checkbox at the left edge of the Hierarchy window.
- New UI Toolkit Hierarchy backend (Unity 6000.6+): `Toggle` inserted at row index 0, click propagation stopped (no rename on double-click), state refresh on `hierarchyChanged` / `undoRedoPerformed`.
- Legacy IMGUI Hierarchy backends: `EntityId` (Unity 6000.5+) and `instanceID` (older Unity).
- UPM packaging: `package.json`, Editor asmdef, namespaced code (`Sackrany.HierarchyActiveToggle`).
