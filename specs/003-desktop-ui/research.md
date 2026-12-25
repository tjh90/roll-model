# Research: Desktop UI

**Date**: 2026-12-25 | **Plan**: [plan.md](./plan.md)

Findings marked *tested* were confirmed in throwaway projects with .NET SDK 11.0.101, on Windows 11 and
on Ubuntu 26.04 LTS under WSL. WSL runs the same Ubuntu packages but is not a full Ubuntu desktop.

## 1. UI stack

- **Decision**: [Avalonia](https://avaloniaui.net/) 12.2.2 (MIT), using its own controls. The maintainer
  chose this over Blazor on 2026-12-25, and the constitution was amended to match.
- **Rationale**: Blazor also works in a desktop window on both platforms, but on Linux only through a
  small community project or an unsupported preview. Avalonia is a large, established project that
  supports Windows and Linux directly. It needs no browser, JavaScript, or web view settings.

The two leading options, each running the real dice core:

| | Avalonia 12.2.2 | Blazor in PhotinoX 5.9.0 |
|---|---|---|
| Rolls and copies on Windows and Ubuntu (*tested*) | Yes | Yes |
| Ready after opening, Windows / Ubuntu (*tested*) | 0.6 to 0.8 s / 1.4 s | 0.7 to 1.6 s / 0.6 to 1.9 s |
| Files in the Windows build (*tested*) | 4, using 38 MB | About 12, using 41 MB |
| Maintained by | A company and many contributors, with 32,000 stars | One person |
| Reusing the screens for phone access | No | Yes |
| Constitution | Needed amending | No change |

- **What this costs**: phone access will need its own small web UI. It can reuse the core, which still
  runs in a browser, but not these screens. Avalonia can itself run in a browser, but its
  documentation describes [accessibility there as
  partial](https://docs.avaloniaui.net/docs/app-development/accessibility).

### Other options considered

| Option | Why not |
|--------|---------|
| Blazor in [Hermes](https://github.com/mythetech/Hermes) or [Photino](https://github.com/tryphotino/photino.Blazor) (both *tested*, and work) | Hermes is newer and smaller than PhotinoX. Photino's last release was in January 2025. |
| Blazor in Avalonia's web view | On Linux it can watch the page's requests but not answer them, so it could not serve the app without opening a local port. Confirmed in its source code. |
| Blazor in [Microsoft's .NET MAUI for Linux](https://github.com/dotnet/maui-labs) | An experimental preview that Microsoft does not support |
| Blazor in Microsoft's WPF host | Windows only |
| Blazor in the user's own browser | Opens a local port and has no window of its own, so it fails FR-023 |
| [Electron.NET](https://github.com/ElectronNET/Electron.NET) | Adds Node.js to the build, and a whole browser to the download |

## 2. Build telemetry

- **Decision**: Turn off Avalonia's build telemetry in three ways:

  | Layer | Covers | Status |
  |-------|--------|--------|
  | `AVALONIA_TELEMETRY_OPTOUT: "1"` in the environment of `ci.yml` | CI | Documented by Avalonia |
  | A target that sets the same variable at the start of each project's build | Every machine, with no setup | The variable is documented. Setting it from the build is our own approach. |
  | An empty target that replaces Avalonia's `AvaloniaStats` target | Every machine, with no setup | Our own approach. It relies on an internal name that an update could change. |

  The last two go in `Directory.Build.targets`:

  ```xml
  <Project InitialTargets="SetAvaloniaTelemetryOptOut">

    <UsingTask TaskName="OptOutOfAvaloniaTelemetry" TaskFactory="RoslynCodeTaskFactory"
               AssemblyFile="$(MSBuildToolsPath)\Microsoft.Build.Tasks.Core.dll">
      <Task>
        <Code Type="Fragment" Language="cs">
          System.Environment.SetEnvironmentVariable("AVALONIA_TELEMETRY_OPTOUT", "1");
        </Code>
      </Task>
    </UsingTask>

    <Target Name="SetAvaloniaTelemetryOptOut" Condition="'$(AVALONIA_TELEMETRY_OPTOUT)' != '1'">
      <OptOutOfAvaloniaTelemetry />
    </Target>

    <Target Name="AvaloniaStats" />

  </Project>
  ```

- **Rationale**: Avalonia's packages include [a
  component](https://www.nuget.org/packages/Avalonia.BuildServices) that reports on every build. It sends
  a random machine identifier, a hash of the project's name, and details of the computer and tools, but
  no source code. Avalonia says that apps built with it send nothing. Principle VI asks for the most
  private default. The empty target stops the component running at all. If an update renames it, the
  variable still opts out.
- **Is this allowed?** Yes. Its documentation says a build with no Avalonia licence is always free to opt
  out. That stops being true if a free Community licence is installed on the machine, so do not add one
  without reviewing this decision.
- **Evidence** (*tested* on Windows, building three projects that use Avalonia):
  - With the empty target, the component never ran.
  - With only the variable set by the build, the component ran in all three projects but created none of
    its files, including when they were built in parallel by separate processes. [Its source
    code](https://github.com/AvaloniaUI/Avalonia.BuildServices) checks the variable before it collects,
    writes, or sends anything.
  - When the variable is already set, as in CI, the target that sets it is skipped.
- **Limit**: The target that sets the variable makes MSBuild's experimental multithreaded mode, `-mt`, fail
  with an internal error in SDK 11.0.101. That mode is off by default. Anyone who wants it can set the
  variable on their machine first, which skips the target.
- **Documentation**: The README explains the telemetry and these workarounds, so that nobody has to read
  the build files to find out.
- **Alternatives considered**: The variable alone, set by hand, protects only machines where someone has
  remembered to set it.

## 3. Packaging

- **Decision**: Native AOT, as for the CLI, with Avalonia's native libraries beside the executable.
- **Rationale**: On Windows this gives four files using 38 MB, with no trimming warnings, and opens in
  under a second (*tested*). CI already has the tools for it.
- **On Linux**: Native AOT also works there. CI publishes the app, then opens, uses, and closes it on a virtual
  display.
- **Opening it from Ubuntu's Files app** is untested. On Zorin OS, which is based on Ubuntu,
  [a user reports](https://forum.zorin.com/t/double-clicking-an-application-on-my-desktop-wont-run-it-but-right-clicking-and-choosing-run-as-a-program-will/69330)
  that double-clicking a program fails but **Run as a Program** works. The maintainer decided on
  2026-12-25 to write the README without testing this, because no full Ubuntu desktop was available.
- **On Ubuntu 26.04 under WSL** (*tested* with the finished app, but without Native AOT): it opened maximised from
  a command in 0.7 s, had its icon, used no network, and left no trace of a roll in the user's files.
- **Alternative considered**: A compressed single-file build uses 57 MB in three files, and opened on Ubuntu in
  1.4 seconds (*tested*).
- **System libraries**: The prototype ran on Ubuntu 26.04 with nothing extra installed (*tested*). SkiaSharp 4
  also needs `libstdc++`, which Ubuntu always has because `apt` uses it.

## 4. State and bindings

- **Decision**: XAML views with compiled bindings, and view models using
  [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) 8.4.2 (MIT).
- **Rationale**: This is the usual structure for Avalonia. Both parts generate code at build time, so they
  work with Native AOT. The view models hold no Avalonia types and can be tested alone.
- **Alternatives considered**: Writing change notifications by hand adds repetitive code. ReactiveUI does
  far more than this app needs.

## 5. Large results

- **Decision**: In results of over 1,000 dice, hide each repetition's dice until the user asks for them.
- **Rationale**: One repetition has at most 1,100 dice, so opening it stays quick. Time to create, lay out,
  and draw (*tested*):

  | Content | Time |
  |---------|------|
  | 1,000 dice in 10 blocks of text, styled individually | 0.3 s |
  | 110,000 dice in 1,100 blocks of plain text | 1.4 to 2.2 s |
  | 110,000 dice in 1,100 blocks, styled individually | 4.0 s |

  In the finished app, 20 dice take about 0.04 s to appear, and 1,000 dice as tiles about 1 s.

- **Alternatives considered**: Showing everything would pause the app for seconds. Drawing only what is on
  screen avoids that, but a list of 110,000 dice is still hard to read.

## 6. Sharing the text and JSON formats

- **Decision**: Move `TextOutput` and `JsonOutput` from the CLI to the core.
- **Rationale**: FR-016 requires the same formats in both front ends, and neither should depend on the
  other. The formatters use only .NET itself and already avoid reflection, so the core still runs in a
  browser.
- **Alternatives considered**: Copying them would let the formats drift apart. Another shared project
  would hold two small files.

## 7. Testing

- **Decision**: Three layers.

  | Layer | Tool | Runs on |
  |-------|------|---------|
  | Screens, rules, and messages | [Avalonia.Headless](https://docs.avaloniaui.net/docs/concepts/headless/) 12.2.2 (MIT), in the existing test project | Both |
  | Published app | [FlaUI](https://github.com/FlaUI/FlaUI) 5.0.0 (MIT) | Windows |
  | Published app | Keyboard input on a virtual display, with `xvfb`, `xdotool`, and `xclip` | Linux |

- **Rationale**: Headless tests run the real screens without a display, and can press keys. One passed on
  the project's xUnit.net version (*tested* on Windows). Scripted dice make every acceptance scenario
  repeatable.
- **Not the usual package**: `Avalonia.Headless.XUnit` 12.2.2 does not accept xUnit.net 4, which this
  project uses. `Avalonia.Headless` alone does the same job with a few lines to start a session
  (*tested*).
- **FlaUI works** with the published app (*tested*). It cannot report the exit code of an app it starts, so the
  test starts the app itself.
- **`xdotool` works** with the published app in CI.

## 8. Accessibility

- **Decision**: Use standard Avalonia controls and its Fluent theme, name every control, and mark errors and
  totals as live regions. Do nothing further, and do not check against a standard. The maintainer decided on
  2026-12-25 that WCAG conformance would be nice to have, but is not needed.
- **Rationale**: Names and live regions take one attribute each, and tests find controls by name anyway.
  Avalonia's documentation lists [screen reader support on Windows and
  Linux](https://docs.avaloniaui.net/docs/app-development/accessibility).
- **Known gap**: An automated scan (*tested*) suggested that screen readers may not be able to move through
  the text in Avalonia's text fields by word or character.

## 9. Randomness, storage, and network

Nothing new is needed. The core supplies the random values. Avalonia stores nothing and opens no ports by
itself, and the app adds neither. The quickstart checks this on the finished app.

## 10. Licences

- **Decision**: Use SkiaSharp 4, although Avalonia 12 asks for version 3. The app references it directly.
- **Rationale**: Version 3 includes Adobe's DNG SDK, which reads camera images. The app never uses it, but its
  [licence](https://android.googlesource.com/platform/external/dng_sdk/+/b76282adc88bc87cc28ce629f45c9051efd95e53/LICENSE)
  has terms on indemnifying Adobe and on Californian law, which the GPL might count as further restrictions.
  The project's own copyright holders could still publish the app, but other people might not be allowed to
  pass it on. No ruling was found on whether the two are compatible.

  SkiaSharp 4 is [built without that code](https://github.com/mono/SkiaSharp/pull/5190). In 4.159.0,
  `libSkiaSharp.dll` and `libSkiaSharp.so` for x64 no longer contain any of its functions, which begin with
  `dng_` (*tested*). Its notices file still lists the SDK.
- **Risk**: An Avalonia maintainer says that
  [12.1 already works with SkiaSharp 4](https://github.com/AvaloniaUI/Avalonia/discussions/22235), but Avalonia
  will not require it until about version 13. Mapsui
  [found a crash](https://github.com/Mapsui/Mapsui/pull/3390) with Avalonia's Vulkan renderer, which this app
  does not turn on.
- **Alternatives considered**: Adding a
  [permission](https://spdx.org/licenses/GPL-3.0-linking-exception.html) to the project's licence would also
  allow the combination, but every copyright holder would have to agree. Building SkiaSharp 3 without the SDK
  would mean maintaining a native build for each platform.

Every other package that the app ships is MIT, apart from ANGLE, which is BSD 3-Clause. Both are compatible
with GPL-3.0, as are the licences of the other libraries inside SkiaSharp. This is not legal advice.
