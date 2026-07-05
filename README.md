# 🛡️ OTP Vault

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![MAUI](https://img.shields.io/badge/.NET%20MAUI-Windows%20%7C%20Android-512BD4?style=flat-square)](https://learn.microsoft.com/dotnet/maui/)
[![Console](https://img.shields.io/badge/Console-CLI-green?style=flat-square)]()
[![Platform](https://img.shields.io/badge/Platforms-Windows%20%7C%20Android%20%7C%20Console-blue?style=flat-square)]()
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](LICENSE)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat-square&logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)

**OTP Vault** is a secure, modern, multi-interface TOTP authenticator built with **.NET 8** and **C#**.

The project provides both a **Console/CLI version** and a **cross-platform .NET MAUI version** for managing two-factor authentication accounts inside encrypted vaults.

OTP Vault supports encrypted local storage, master password protection, recovery keys, live OTP generation, QR import, biometric unlock in the MAUI app, clipboard cleanup, and Persian/RTL-friendly UI support.

---

## ✨ Features

### 🔐 Secure Vault Management

- Create and manage multiple encrypted vaults
- Protect vaults using a master password
- Recovery key support for account recovery scenarios
- Encrypted local storage
- Secure vault unlock workflow
- Failed unlock attempt handling
- Local-first architecture with no cloud dependency

---

### 🔑 TOTP Authenticator

- Generate time-based one-time passwords
- Live OTP refresh
- Remaining time indicator
- Support for standard authenticator account data
- Copy OTP codes quickly
- Clipboard cleanup after copying sensitive codes
- Support for standard `otpauth://` URIs

---

## 🖥️ Console Version

OTP Vault includes a dedicated **Console/CLI version** for users who prefer a lightweight terminal-based workflow.

The console app is useful for:

- Fast access to OTP codes
- Running on developer machines
- Minimal-resource environments
- Keyboard-driven vault management
- Simple and clean terminal experience

### Console Features

- Create and open encrypted vaults
- Add, list, and manage OTP accounts
- Generate live TOTP codes
- Display remaining OTP time
- Search accounts
- Copy codes where supported
- Recovery key workflow
- Secure master password based unlock
- Lightweight execution without desktop UI

### Run Console App
```bash
dotnet run --project OTP.ConsoleApp/OTP.ConsoleApp.csproj

### Build Console App

bash
dotnet build OTP.ConsoleApp/OTP.ConsoleApp.csproj -c Release

### Publish Console App

#### Windows x64

bash
dotnet publish OTP.ConsoleApp/OTP.ConsoleApp.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true

#### Framework-dependent

bash
dotnet publish OTP.ConsoleApp/OTP.ConsoleApp.csproj \
  -c Release \
  --self-contained false

> The Console version uses the shared core library, so encryption, vault management, and TOTP logic remain consistent with the MAUI version.

---

## 📱 MAUI Version

OTP Vault also includes a modern **.NET MAUI** application designed for desktop and mobile usage.

Supported targets:

- Windows
- Android

The MAUI version provides a graphical user interface with a smoother user experience for managing vaults, accounts, QR imports, and secure unlock flows.

### MAUI Features

- Modern graphical interface
- Windows and Android support
- Vault selection and management
- OTP account list with live refresh
- QR code import
- Biometric unlock on supported devices
- Auto-lock support
- Screenshot/screen capture protection
- Clipboard timeout cleanup
- Persian/RTL-friendly layout support

---

## 🧬 Biometric Unlock

The MAUI app supports optional biometric authentication on supported platforms.

Biometric unlock improves usability while keeping access protected through platform authentication features.

> Biometric unlock is available in the MAUI version and may depend on device and platform capabilities.

---

## 📷 QR Code Support

OTP Vault can import accounts using standard authenticator QR codes.

Supported URI format:

text
otpauth://totp/Issuer:account@example.com?secret=BASE32SECRET&issuer=Issuer

This makes it easier to add accounts from services such as:

- GitHub
- Google
- Microsoft
- Cloudflare
- Discord
- Other TOTP-compatible services

---

## 🌐 Persian / RTL Friendly

OTP Vault is designed with Persian and RTL usage in mind.

- Persian-friendly interface support
- RTL layout considerations
- Proper handling of mixed Persian/English text
- OTP code display optimized for readability
- Suitable for both English and Persian users

---

## 📸 Screenshots

> Add your screenshots to `docs/images` and replace the paths below.

| Console App | MAUI Vaults | MAUI OTP Accounts |
|------------|-------------|-------------------|
| ![Console App](docs/images/console-app.png) | ![Vault List](docs/images/vault-list.png) | ![OTP Accounts](docs/images/otp-accounts.png) |

---

## 🧱 Project Structure

The project uses a shared core architecture.  
The core logic is separated from the user interfaces, allowing the Console and MAUI apps to use the same security, storage, and TOTP services.

text
OTP-Vault
├── OTP.Core.Modern
│   ├── Models
│   ├── Services
│   ├── Security
│   ├── Storage
│   └── TOTP
│
├── OTP.ConsoleApp
│   ├── Program.cs
│   ├── Menus
│   ├── Commands
│   └── Console UI
│
├── OTP.Maui
│   ├── Views
│   ├── ViewModels
│   ├── Services
│   ├── Resources
│   ├── Platforms
│   │   ├── Android
│   │   └── Windows
│   └── MauiProgram.cs
│
├── docs
│   └── images
│
├── LICENSE
└── README.md

---

## 🛠️ Technologies

- **.NET 8**
- **C# 12**
- **.NET MAUI**
- **Console Application**
- **System.Security.Cryptography**
- **Local encrypted storage**
- **TOTP standard implementation**
- **Windows platform APIs**
- **Android platform APIs**

---

## 🔐 Security Overview

OTP Vault is designed with local-first security in mind.

### Encryption

Vault data is encrypted before being stored locally.  
Sensitive account information and OTP secrets are not intended to be stored as plain text.

### Master Password

Vault access is protected using a master password.  
The master password is used in the unlock process and should be kept private.

### Recovery Key

Recovery key support helps restore access in supported recovery scenarios.

Users should store their recovery key in a safe place.

### Clipboard Protection

Copied OTP codes can be cleared automatically after a short timeout to reduce accidental exposure.

### Screenshot Protection

The MAUI version includes platform-specific protections against screenshots and screen capture on sensitive pages.

### Local-First

OTP Vault stores data locally and does not require a cloud account.

---

## 🚀 Getting Started

### Prerequisites

Make sure you have the following installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or newer
- .NET MAUI workload if you want to build the MAUI app

Install MAUI workload if needed:

bash
dotnet workload install maui

---

## 📦 Clone Repository

bash
git clone https://github.com/your-username/otp-vault.git
cd otp-vault

> Replace `your-username` with your GitHub username or organization name.

---

## ▶️ Run Applications

### Run Console App

bash
dotnet run --project OTP.ConsoleApp/OTP.ConsoleApp.csproj

### Run MAUI App - Windows

bash
dotnet run --project OTP.Maui/OTP.Maui.csproj -f net8.0-windows10.0.19041.0

### Build MAUI App - Android

bash
dotnet build OTP.Maui/OTP.Maui.csproj -f net8.0-android

You can also run the MAUI app directly from Visual Studio by selecting the target device, emulator, or Windows machine.

---

## 🧪 Build

### Build Entire Solution

bash
dotnet build

### Build Core Library

bash
dotnet build OTP.Core.Modern/OTP.Core.Modern.csproj

### Build Console App

bash
dotnet build OTP.ConsoleApp/OTP.ConsoleApp.csproj -c Release

### Build MAUI App - Windows

bash
dotnet build OTP.Maui/OTP.Maui.csproj -f net8.0-windows10.0.19041.0 -c Release

### Build MAUI App - Android

bash
dotnet build OTP.Maui/OTP.Maui.csproj -f net8.0-android -c Release

---

## 📦 Publish

### Publish Console App - Windows x64

bash
dotnet publish OTP.ConsoleApp/OTP.ConsoleApp.csproj \
  -c Release \
  -r win-x64 \
  --self-contained true

### Publish MAUI App - Windows

bash
dotnet publish OTP.Maui/OTP.Maui.csproj \
  -f net8.0-windows10.0.19041.0 \
  -c Release

### Publish MAUI App - Android

bash
dotnet publish OTP.Maui/OTP.Maui.csproj \
  -f net8.0-android \
  -c Release

---

## 📁 Data Storage

Vault data is stored locally on the device.

Typical storage locations depend on the platform and application configuration.

### Windows

text
%LocalAppData%

### Android

text
App-specific internal storage

### Console

The console version may use a local application data directory or a configured vault path depending on implementation.

> Exact storage paths may vary based on platform, package identity, and application settings.

---

## 📲 Adding Accounts

Accounts can be added manually or through QR import where supported.

### Manual Entry

Typical account fields:

- Issuer
- Account name
- Secret key
- Digits
- Period
- Algorithm

### QR Code Import

Standard `otpauth://` URI example:

text
otpauth://totp/GitHub:user@example.com?secret=BASE32SECRET&issuer=GitHub

---

## 🧭 Roadmap

Planned and recommended improvements:

- [ ] Account editing
- [ ] Secure export/import
- [ ] Change master password
- [ ] Regenerate recovery key
- [ ] Favorite/pinned accounts
- [ ] Account sorting
- [ ] Improved backup workflow
- [ ] Advanced vault metadata
- [ ] Enhanced onboarding experience
- [ ] Additional language support
- [ ] More UI polish and animations
- [ ] Improved Console command mode
- [ ] Optional CLI arguments for quick OTP retrieval

---

## ✅ Security Checklist

Recommended checks before each release:

- [ ] No secrets are written to logs
- [ ] Master password is not stored as plain text
- [ ] OTP secrets are encrypted at rest
- [ ] Clipboard is cleared after copying OTP
- [ ] Screenshot protection is enabled on sensitive MAUI pages
- [ ] Vault locks correctly after inactivity
- [ ] Vault locks correctly when app goes to background
- [ ] Recovery flow is tested
- [ ] QR import validates input safely
- [ ] Corrupted vault files are handled safely
- [ ] Console and MAUI apps use the same core security logic
- [ ] Android and Windows lifecycle behavior is tested

---

## 🤝 Contributing

Contributions are welcome.

To contribute:

1. Fork the repository
2. Create a new branch

bash
git checkout -b feature/my-feature

3. Commit your changes

bash
git commit -m "Add my feature"

4. Push your branch

bash
git push origin feature/my-feature

5. Open a Pull Request

---

## 🐛 Issues

If you find a bug or want to request a feature, please open an issue in the GitHub repository.

When reporting a bug, include:

- App version
- Interface type: Console or MAUI
- Platform
- Device/OS version
- Steps to reproduce
- Expected behavior
- Actual behavior
- Screenshots or terminal output if applicable

---

## ⚠️ Disclaimer

OTP Vault is a local authenticator application.

Always keep secure backups of your vault and recovery information. Losing your master password or recovery key may result in permanent loss of access to your saved OTP accounts.

---

## 📄 License

This project is licensed under the **MIT License**.

See the [LICENSE](LICENSE) file for details.

---

## 💙 About

OTP Vault is a secure multi-interface TOTP authenticator built with **C#**, **.NET 8**, and **.NET MAUI**.

It provides both a lightweight Console version and a modern graphical MAUI version for managing encrypted OTP vaults across desktop and mobile environments.


---

## متن اصلاح‌شده About گیت‌هاب

برای Description این نسخه بهتر است:

```text
A secure multi-interface TOTP authenticator built with .NET 8, featuring encrypted vaults, Console and MAUI apps, recovery keys, biometric unlock, QR import, and RTL-friendly UI.
