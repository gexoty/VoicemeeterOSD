# Third-party notices

The root MIT license covers the project's own code and resources. It does not
relicense Microsoft or VB-Audio components. Audit date: 2026-12-27.

## Voicemeeter Remote API / VB-Audio Software

Voicemeeter is installed and licensed separately by the user. No VB-Audio DLL,
installer, SDK header or SDK example is distributed with this project. The app
loads VoicemeeterRemote64.dll from the installed Voicemeeter directory.

The [official API documentation](https://download.vb-audio.com/Download_CABLE/VoicemeeterRemoteAPI.pdf)
(September 2026, X.1.2.9, pages 5–7) permits API use in open-source and commercial
projects; this does not grant a Voicemeeter product license. Consult
[VB-Audio licensing](https://vb-audio.com/Services/licensing.htm) for that license.

The SDK has a modified MIT license with an additional API-interaction condition;
it is not the standard MIT license. The interop declarations follow the published
API. No copied SDK implementation was identified in the supplied tree, but source
history is unavailable. The upstream notice is preserved below conservatively;
any SDK-derived material remains under those terms, not the root MIT license.
This application's purpose is interaction with the Voicemeeter Remote API.

Source: [Voicemeeter SDK license](https://github.com/vburel2018/Voicemeeter-SDK/blob/main/LICENSE).

```text
MIT License (with one restriction)

Copyright (c) 2021 Vincent Burel

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software and the created Software Application
must interact with the VoicemeeterRemote API.
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## .NET, WPF and Windows Forms

There are no direct or transitive third-party NuGet package dependencies in the
application or test project. Framework/runtime packs are supplied by Microsoft.
Self-contained builds include Microsoft runtime components and their license and
third-party notice files; keep those files in the release ZIP. .NET sources and
notices: [dotnet/runtime](https://github.com/dotnet/runtime),
[dotnet/wpf](https://github.com/dotnet/wpf),
[dotnet/winforms](https://github.com/dotnet/winforms).

## Graphics and fonts

App.ico and App.png have a corresponding procedural drawing generator in
`tools/IconBuilder/Program.cs`. Device icons are inline path geometry and Windows
Segoe MDL2 Assets glyphs. Segoe UI and Segoe MDL2 Assets are referenced as installed
Windows fonts; font files are not redistributed. Existing documentation screenshots
are development previews, not evidence of testing this release. No external icon,
font or image package was identified. Without source history, authorship of the
supplied paths, images and code cannot be independently established; the owner
must confirm rights before public distribution.
