# Publish to Steam Workshop

1. Download **WorkshopWorkspace.zip** from the same GitHub release as the player ZIP (or run `sh tools/package.sh`). Extract it into a fresh folder. It contains `workshop.json`, the listing cover and gallery, and `content/VakuusAgenticAuditor/` with only the mod DLL and manifest. For an update, copy the existing `mod_id.txt` into the fresh folder and verify it contains `3842451639`.
2. Install [Mega Crit’s ModUploader](https://github.com/megacrit/sts2-mod-uploader/releases) for your OS and sign into Steam as the intended owner.
3. From the uploader folder run `./ModUploader upload -w "/path/to/workspace"` (Windows: `ModUploader.exe upload -w "C:\path\to\workspace"`). Review and accept any Steam Workshop terms in Steam. The workspace omits `visibility` so uploads preserve the listing’s current visibility. A new item stays hidden until you make it visible in Steam.
4. Keep the generated **mod_id.txt** with this workspace. Future updates use that ID; unpacking an update into a fresh folder without it can create another listing.
5. Remove any duplicate local install, subscribe to the item, and restart. Test on public build `26655341` and the audited public-beta builds `26660232` and `26909018`. Check picking/skipping, suggestions on V, dragging across screens, and the configuration menu. The uploader clears the listing’s game branch restriction on upload. For a new listing, set visibility to public in Steam after testing.

Do not put Steam credentials or `mod_id.txt` in the public ZIP. The CI pipeline prepares the workspace; it does not upload it to Steam.

ModUploader replaces the cover and removes gallery files whose filenames are missing from the workspace. Keep `workshop/image.png` and `workshop/previews/` in sync with the live listing. When changing the gallery, update the preview list in `tools/workshop.sh` and check the listing after uploading. CI checks that the ZIP contains the full gallery with the original asset bytes.
