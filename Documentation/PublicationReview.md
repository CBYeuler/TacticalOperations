# Repository publication review

Review date: 2026-12-09. Target: https://github.com/CBYeuler/TacticalOperations

## Repository and authentication

- The target repository already exists, is public, and had no Git refs when inspected. No replacement repository or forced history rewrite is needed.
- The GitHub connector identifies the maintainer as `CBYeuler` and reports administrative and push access.
- GitHub CLI was initially absent from PATH. An official portable copy was downloaded into ignored `.tools/`, and `gh auth status` reported no signed-in hosts. Connector authentication and CLI/Git authentication are separate; successful Git publication must be verified independently.
- Commits use the maintainer's GitHub noreply address rather than exposing the workstation's configured email address.

## Included and excluded content

The initial source snapshot includes `Assets`, `Packages`, `ProjectSettings`, `Documentation`, README, third-party notices, and Git configuration files. Source assets retain their `.meta` files, including folder metadata. The vendor URP import archive is retained as source content.

The Unity `.gitignore` excludes generated Library/Temp/Logs/Obj folders, UserSettings, builds, IDE configuration, generated project files, local tooling, common credential files, signing keys, and local AI Assistant checkpoint/editor settings. The installed Unity editor and package cache are not included.

Text attributes normalize source and serialized Unity text files for useful cross-platform diffs. Binary source assets remain binary. Existing Unity-generated YAML contains trailing spaces; these were not reformatted across the whole project merely for publication.

## Size and Git LFS

The source snapshot is approximately 14 MiB before Git compression. The largest source file is `Assets/PolygonPrototype/Textures/PolygonPrototype_Texture_Metallic.tga`, at 4,194,348 bytes (approximately 4 MiB). No current file requires Git LFS or approaches GitHub's 100 MiB regular-Git file limit, so no unnecessary LFS filter or quota dependency is introduced.

Before introducing substantially larger binary art, audio, or video, configure appropriate Git LFS patterns **before** committing those files. Existing small binaries need not be migrated merely because they are binary.

## Licensing review

Synty POLYGON Prototype art is present, and its standard licenses must not be mistaken for blanket public raw-asset redistribution rights. The original providers and license documents for the seven animation FBXs and cursor texture were not present locally.

The maintainer explicitly confirmed that public redistribution permission covers the raw Synty files, all seven animation FBXs, and the cursor texture. Publication proceeds based on that confirmation. The permission instrument itself was not inspected. See [THIRD_PARTY_NOTICES.md](../THIRD_PARTY_NOTICES.md) for the scope, credits, and source links. No general open-source license has been invented for project code or third-party assets.

## Security review

The staged source is scanned for common private-key headers, GitHub/Slack/AWS/Google token formats, credential-like assignments, and authenticated URLs. This is a heuristic check, not a guarantee that arbitrary secrets cannot exist. Generated logs, caches, credential stores, signing files, and local tooling are excluded from the staged snapshot. Unity cloud project/organization identifiers are unset in the project settings, and no account credentials are intentionally published.

## Saved scene audit

The on-disk `Assets/Scenes/SampleScene.unity` contains:

- A MainCamera-tagged Camera, URP camera data, and CinemachineBrain. Both Brain update methods are Late Update.
- A Tactical Camera with CinemachineCamera, CinemachineFollow, and TacticalCameraController.
- Assigned references from the controller to UnitActionSystem and the separate root Camera Target, and from CinemachineCamera to that target.
- An assigned initial selected Unit through a prefab reference.
- MouseWorld using the MousePlane layer mask, and a collider-bearing ground Plane on MousePlane.
- GridSystemComponent plus GridSystemVisual, with Main Camera, grid material, and ground mask assigned.
- Existing unit and selected-visual objects/prefabs, plus the optional Testing diagnostics.

The grid visual's owner reference was the one missing dependency discovered during preparation. It was repaired to reference GridSystemComponent on the same object (`fileID: 586962008`). No gameplay scripts or unrelated scene objects were changed.

The project is configured for Force Text serialization and Visible Meta Files. A static reference audit checks asset metadata for missing/duplicate GUIDs and scene-local references for missing file IDs. Package-owned scene script GUIDs resolve to the installed URP/Core/Cinemachine packages; built-in mesh/material GUIDs are provided by Unity.

The manifest's Cinemachine declaration was aligned from its earlier 3.1.8 request to the actual editor-supplied 6.6.0 package recorded by Unity's lock file. This avoids publishing contradictory version records. Other package dependencies were retained.

## Verification boundary

These checks inspect files, serialized references, package metadata, and Git contents. They do **not** establish successful Unity script/shader compilation, Play mode behavior, or a working player build. Historical editor logs were not treated as fresh test results. Run the manual checklist in [TacticalCameraAndGrid.md](TacticalCameraAndGrid.md) after import.

The final publication result and commit identity are verified against GitHub after pushing; consult the repository history for the actual commit rather than treating this preparation record as proof that a push succeeded.
