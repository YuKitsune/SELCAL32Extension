<h1 align="center">
  SELCAL32
</h1>

<h3 align="center">
  Adds SELCAL32 support to vatSys.

  [![GitHub Workflow Status](https://img.shields.io/github/actions/workflow/status/YuKitsune/SELCAL32Extension/build.yml?branch=main)](https://github.com/YuKitsune/SELCAL32Extension/actions/workflows/build.yml)
  [![License](https://img.shields.io/github/license/YuKitsune/SELCAL32Extension)](https://github.com/YuKitsune/SELCAL32Extension/blob/main/LICENSE)
  [![Latest Release](https://img.shields.io/github/v/release/YuKitsune/SELCAL32Extension?include_prereleases)](https://github.com/YuKitsune/SELCAL32Extension/releases)
  [![built with Fallout](https://img.shields.io/badge/built%20with-Fallout-F5C800?logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCI%2BPGNpcmNsZSBjeD0iMTIiIGN5PSIxMiIgcj0iMTIiIGZpbGw9IiNGNUM4MDAiLz48ZyBmaWxsPSIjMTExIj48Y2lyY2xlIGN4PSIxMiIgY3k9IjEyIiByPSIzLjEiLz48cGF0aCBkPSJNOS45OSA5LjAyQTMuNiAzLjYgMCAwIDEgMTQuMDEgOS4wMkwxOC40OSAyLjM4QTExLjYgMTEuNiAwIDAgMCA1LjUxIDIuMzhaTTE1LjU5IDExLjc1QTMuNiAzLjYgMCAwIDEgMTMuNTggMTUuMjRMMTcuMDkgMjIuNDNBMTEuNiAxMS42IDAgMCAwIDIzLjU3IDExLjE5Wk0xMC40MiAxNS4yNEEzLjYgMy42IDAgMCAxIDguNDEgMTEuNzVMMC40MyAxMS4xOUExMS42IDExLjYgMCAwIDAgNi45MSAyMi40M1oiLz48L2c%2BPC9zdmc%2B)](https://github.com/Fallout-build/Fallout)
</h3>

## About

[SELCAL](https://en.wikipedia.org/wiki/SELCAL) lets a ground station call one aircraft on an HF frequency.
A SELCAL code has two pairs of tones (for example, `AB-CD`).
SELCAL uses 16 tones, `A` to `S`.
SELCAL32 adds 16 more tones, `T` to `Z` and `1` to `9`, so that there are more codes available.

vatSys supports only the 16 SELCAL tones. This extension adds the SELCAL32 tones to vatSys:

- The vatSys SELCAL window accepts codes that have SELCAL32 tones (for example, `AB-1T`).
- vatSys transmits the SELCAL32 tones on the frequencies that are set to transmit, in the same way as the SELCAL tones.
- Other plugins can send a message to this extension to transmit a SELCAL or SELCAL32 code. See [Messages](#messages).

> [!NOTE]
> The extension does not check the SELCAL code rules (for example, a tone must not occur two times in a code). vatSys does not check them for the SELCAL tones either.

## Installation

Download the extension or the plugin from the [latest release](https://github.com/YuKitsune/SELCAL32Extension/releases/latest).
The release has two files:

- `SELCAL32Extension.<version>.vsext`: The extension. It needs the [vatSys Extension Host](https://github.com/YuKitsune/vatSysToolbox/tree/main/source/VatSysExtensionHost).
- `SELCAL32Plugin.<version>.zip`: The plugin. It does not need the vatSys Extension Host.

> [!WARNING]
> Install the extension or the plugin. **Do not install both at the same time.**
> If you install both, vatSys runs SELCAL32 two times, and SELCAL32 does not operate correctly.
> Before you install one of them, remove the other.

### Extension

1. If the plugin is installed, remove it. Delete the `SELCAL32Plugin` directory from the profile `Plugins` directory and from `<vatSys directory>\bin\Plugins`.
2. Install the [vatSys Extension Host](https://github.com/YuKitsune/vatSysToolbox/tree/main/source/VatSysExtensionHost).
3. Put the `.vsext` file in one of these directories:
   - `Documents\vatSys Files\Profiles\<profile name>\Plugins`, to use the extension with one profile.
   - `<vatSys directory>\bin\Plugins`, to use the extension with all the profiles. The vatSys directory is usually in Program Files. To write to Program Files, you must have administrator privileges.
4. Start vatSys.

The extension host can stop, start, and reload the extension while vatSys runs.

### Plugin

1. If the extension is installed, remove it. Delete the `SELCAL32Extension` `.vsext` file from the profile `Plugins` directory and from `<vatSys directory>\bin\Plugins`.
2. Extract the zip file to one of these directories:
   - `Documents\vatSys Files\Profiles\<profile name>\Plugins\SELCAL32Plugin`, to use the plugin with one profile.
   - `<vatSys directory>\bin\Plugins\SELCAL32Plugin`, to use the plugin with all the profiles. The vatSys directory is usually in Program Files. To write to Program Files, you must have administrator privileges.
3. Run `unblock-dlls.bat` in that directory. Windows blocks the DLL files that you download from the internet, and vatSys cannot load blocked files.
4. Start vatSys.

## Messages

Other plugins and extensions can send messages to SELCAL32 with [VatSysExtensions.Messaging](https://github.com/YuKitsune/vatSysToolbox/tree/main/source/VatSysExtensions.Messaging).
The mailbox name of SELCAL32 is `dev.eoinmotherway.selcal32`.

### Transmit a SELCAL code

Transmits a SELCAL or SELCAL32 code on the frequencies that are set to transmit.
It does the same steps as the send button of the vatSys SELCAL window: it transmits the tones, and then sends the code as a text message (for example, `SELCAL AB-1T`).

| | |
|---|---|
| Kind | Request |
| Type | `dev.eoinmotherway.selcal32.transmit` |
| Content type | `application/json` |
| Request | `{ "code": "AB-1T" }` |
| Reply | No content |

- `code` is the SELCAL code, with or without the hyphen (for example, `AB-1T` or `AB1T`). The property name is not case-sensitive.
- The reply comes when the tones and the text message are sent. This is approximately 2 seconds after the request.
- If SELCAL32 is not installed, the request stays in the queue and the requester does not receive a reply. Use a cancellation token with a timeout.
- If SELCAL32 cannot transmit the code, the requester receives a `MessagingException` that gives the reason. For example:
  - The code is not valid.
  - The controller is not connected as a valid ATC.
  - No frequencies are set to transmit.
  - vatSys is already transmitting.
  - The voice client is not connected.

```csharp
var json = new JsonMessageSerializer();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

try
{
    await messenger.RequestAsync(
        "dev.eoinmotherway.selcal32",
        "dev.eoinmotherway.selcal32.transmit",
        new { code = "AB-1T" },
        json,
        timeout.Token);
}
catch (MessagingException ex)
{
    // SELCAL32 did not transmit the code. ex.Message gives the reason.
}
catch (OperationCanceledException)
{
    // No reply. SELCAL32 is possibly not installed.
}
```
