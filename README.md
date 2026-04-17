# uno-macos-filepicker-cancel-repro

Minimal repro for [unoplatform/uno#23071](https://github.com/unoplatform/uno/issues/23071): `FileOpenPicker.PickMultipleFilesAsync()` throws `AccessViolationException` on Skia macOS when the user presses **Cancel** in the native file picker.

## Run

```
git clone https://github.com/jpnurmi/uno-macos-filepicker-cancel-repro
cd uno-macos-filepicker-cancel-repro
dotnet run --project FilePickerCancelRepro -f net10.0-desktop
```

Click **Pick files...**, press **Cancel** → `System.AccessViolationException`.
