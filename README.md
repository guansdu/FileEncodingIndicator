# File Encoding Indicator

A Visual Studio 2022 extension that displays the current text file’s encoding at the lower-right corner of its editor, beside the editor’s status indicators. Hover over the label to see the full encoding name and code page. The label follows the open editor and updates when Visual Studio reports an encoding change.

This extension has only been tested in Visual Studio 2022.

When Visual Studio reports a single-byte encoding, the indicator checks the applicable EditorConfig charset and the saved bytes. A UTF-8 declaration is used when the bytes validate. Without a charset rule, ASCII-only files default to `UTF-8` and valid UTF-8 files with multibyte characters show `UTF-8 (inferred)`. Files with invalid UTF-8 retain Visual Studio’s reported encoding. The tooltip explains the result and the indicator never changes how Visual Studio opens or saves a file.

## Install

Close Visual Studio 2022 and open `bin/Release/FileEncodingIndicator.vsix` to install it. Reopen Visual Studio and open a text file.

## Build

Open `FileEncodingIndicator.sln` in Visual Studio 2022 with the **Visual Studio extension development** workload installed. Build the **Release** configuration to produce `bin/Release/FileEncodingIndicator.vsix`. Press **F5** in the **Debug** configuration to try it in an experimental Visual Studio instance.

From a Visual Studio 2022 Developer Command Prompt:

```bat
msbuild FileEncodingIndicator.sln /restore /p:Configuration=Release
```

The project uses the editor margin approach from [DocumentMargin](https://github.com/madskristensen/DocumentMargin).

## License

This project is licensed under the [Apache License 2.0](LICENSE).
