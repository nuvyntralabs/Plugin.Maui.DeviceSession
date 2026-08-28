# Plugin.Maui.DeviceSession

[NuGet](https://www.nuget.org/packages/Plugin.Maui.DeviceSession)

A .NET MAUI plugin for **Android** and **iOS** that gives you one API for:

- Device identity (`ANDROID_ID` / `identifierForVendor`)
- App installation identity (survives updates, resets on uninstall or data clear)
- Analytics-style sessions (rotate after 30 minutes in the background by default)

## Install

Package: [https://www.nuget.org/packages/Plugin.Maui.DeviceSession](https://www.nuget.org/packages/Plugin.Maui.DeviceSession)

```bash
dotnet add package Plugin.Maui.DeviceSession
```

Or reference the project:

```xml
<ProjectReference Include="..\src\Plugin.Maui.DeviceSession\Plugin.Maui.DeviceSession.csproj" />
```

## Register the plugin

```csharp
builder
    .UseMauiApp<App>()
    .UseDeviceSession(options =>
    {
        options.EnableLogging = true;
        options.SessionTimeout = TimeSpan.FromMinutes(30);
        options.StartSessionOnInitialize = true;
        options.ResumeSessionAcrossProcessRestarts = true;
    });
```

Resolve `IDeviceSession` from dependency injection, or use `DeviceSession.Current`.

`UseDeviceSession` hooks Android `OnResume`/`OnPause` and iOS `OnActivated`/`DidEnterBackground` so sessions rotate automatically.

## Read identity and session

```csharp
var session = DeviceSession.Current;
var snapshot = session.Snapshot;

var deviceId = snapshot.Identity.DeviceId;
var installationId = snapshot.Installation.InstallationId;
var sessionId = snapshot.Session?.SessionId;

if (snapshot.Installation.IsFirstLaunch)
{
    // First run after install or data clear.
}

if (snapshot.Installation.IsUpdated)
{
    // First run after an app version change.
}
```

## Manage sessions

```csharp
session.SessionStarted += (_, e) => { /* persist e.Session.SessionId */ };
session.SessionEnded += (_, e) => { /* e.Reason is Manual, Timeout, or Reset */ };

session.StartSession();
session.EndSession();
session.NotifyForeground();
session.NotifyBackground();
session.ResetInstallation();
```

`ResetInstallation` clears persisted install/session state and creates a new installation id. The native device id is unchanged.

## What each id means

| Id | Lifetime | Android | iOS |
| --- | --- | --- | --- |
| `DeviceId` | Device / vendor scoped | `Settings.Secure.ANDROID_ID` | `UIDevice.IdentifierForVendor` |
| `InstallationId` | This app install | GUID in `Preferences` | GUID in `Preferences` |
| `SessionId` | Until background timeout (default 30 min) | Same | Same |

Android `ANDROID_ID` is scoped to your app signing key (Android 8+) and changes after factory reset or a signing-key change.

iOS `identifierForVendor` changes if the user uninstalls every app from the same vendor.

`InstallationId` is the value to use when you need “this install of this app”. It survives updates and is cleared when the app is uninstalled or its data is wiped.

## Host app setup

### Android

No extra permissions or manifest entries are required.

### iOS

The plugin stores install and session state in `Preferences` (User Defaults). Add the User Defaults reason to the iOS privacy manifest if you have not already:

```xml
<key>NSPrivacyAccessedAPIType</key>
<string>NSPrivacyAccessedAPICategoryUserDefaults</string>
```

## Platform notes

| | Android | iOS | `net10.0` |
| --- | --- | --- | --- |
| Device id | `ANDROID_ID` | `identifierForVendor` | Persisted fallback GUID |
| Installation / sessions | Yes | Yes | Yes (for shared code and tests) |

These identifiers are not secrets. Treat them as analytics/support identifiers and disclose them in your privacy policy if you send them off-device.

## Sample

`samples/DeviceSession.Sample` shows device identity, installation flags, the current session, and reset.

```bash
dotnet build src/Plugin.Maui.DeviceSession/Plugin.Maui.DeviceSession.csproj
dotnet pack src/Plugin.Maui.DeviceSession/Plugin.Maui.DeviceSession.csproj -c Release
dotnet test tests/Plugin.Maui.DeviceSession.Tests/Plugin.Maui.DeviceSession.Tests.csproj
dotnet build samples/DeviceSession.Sample/DeviceSession.Sample.csproj -f net10.0-android
```

## Pack

```bash
dotnet pack src/Plugin.Maui.DeviceSession/Plugin.Maui.DeviceSession.csproj -c Release
```

Packages are written to `artifacts/`.

## Support

> If this plugin saved you a weekend of native plumbing, consider buying me a coffee.
> Your support keeps it maintained, documented, and free.

[![Buy Me A Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-ffdd00?style=for-the-badge&logo=buy-me-a-coffee&logoColor=black)](https://buymeacoffee.com/npadhy)

This library stays open source. A coffee helps cover time for bug fixes, new features, and docs.
