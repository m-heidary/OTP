# 🛡️ OTP Vault (Professional TOTP Authenticator)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET Version](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)
[![Console Interface](https://img.shields.io/badge/UI-Spectre.Console-cyan.svg)](https://spectreconsole.net/)

**OTP Vault** یک نرم‌افزار مدیریت کدهای تایید دو مرحله‌ای (TOTP) حرفه‌ای و امن است که با استفاده از .NET 8 و رابط کاربری قدرتمند کنسول (Spectre.Console) توسعه یافته است. این برنامه با امنیت بالا، امکان مدیریت چندین کیف پول (Vault) و تولید لایو کدهای OTP را فراهم می‌کند.

---

## ✨ قابلیت‌های کلیدی

- 🗃️ **Multi-Vault Support:** امکان ساخت و مدیریت چندین فایل Vault مجزا (شخصی، کاری، کلاینت‌ها).
- 🔐 **امنیت پیشرفته:** رمزنگاری داده‌ها با الگوریتم AES و حفاظت از کلیدها با استفاده از Saltهای تصادفی.
- 🔑 **Master Password & Recovery Key:** دسترسی به حساب‌ها با رمز عبور اصلی و امکان بازیابی از طریق Recovery Key اختصاصی.
- 🕒 **Live OTP Monitor:** نمایش زنده کدهای OTP به همراه نوار زمان (Remaining Time) و نوسازی خودکار.
- 🔍 **جستجوی هوشمند:** قابلیت جستجو در میان اکانت‌ها بر اساس نام سایت یا یوزرنیم.
- 💾 **ذخیره‌سازی استاندارد:** ذخیره اطلاعات در مسیر `%AppData%` برای دسترسی سریع و امنیت سیستم‌عامل.
- 📋 **Copy to Clipboard:** کپی سریع کدها تنها با فشردن یک کلید.
- 🎨 **رابط کاربری مدرن:** بهره‌گیری از Spectre.Console برای تجربه کاربری عالی در محیط ترمینال.

---

## 🚀 راه اندازی سریع (Quick Start)

### پیش‌نیازها
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### نصب و اجرا
۱. مخزن را کلون کنید:
```bash
git clone https://github.com/yourusername/otp-vault.git
۲. به پوشه پروژه بروید:
bash
cd OTP.ConsoleApp
۳. برنامه را اجرا کنید:
bash
dotnet run

---

## 🛠️ ساختار فنی پروژه (Architecture)

این پروژه از معماری چند لایه برای جداسازی منطق بیزینس از رابط کاربری استفاده می‌کند:

- **OTP.Core:** شامل مدل‌های داده، سرویس‌های رمزنگاری (AES) و منطق تولید TOTP (RFC 6238).
- **OTP.ConsoleApp:** رابط کاربری مبتنی بر کنسول، مدیریت منوها و نمایش بصری داده‌ها.
- **OTP.Storage:** مدیریت فایل‌های JSON، عملیات CRUD روی Vaultها و امنیت فایل‌های فیزیکی.

---

## 🔐 امنیت و مسیر ذخیره‌سازی

- **مسیر فایل‌ها:** کیف پول‌ها در مسیر زیر ذخیره می‌شوند:
  `%AppData%\OTPVault\Vaults\`
- **رمزنگاری:** داده‌های حساس با Master Password شما و یک Salt اختصاصی مشتق می‌شوند. هیچ رمزی به صورت Plain-text ذخیره نمی‌شود.
- **بازیابی:** در هنگام ساخت هر Vault، یک کد بازیابی به شما داده می‌شود که توصیه می‌شود آن را در محلی امن (یا فایل TXT پیشنهادی برنامه) ذخیره کنید.

---

## 📸 اسکرین‌شات‌ها

| منوی انتخاب Vault | نمایش زنده OTPها |
| :---: | :---: |
| ![Vault Selection](https://via.placeholder.com/400x250?text=Vault+Selection+UI) | ![Live Codes](https://via.placeholder.com/400x250?text=Live+OTP+Table) |

---

## 🛠️ تکنولوژی‌های استفاده شده

- **C# 12 / .NET 8**
- **Spectre.Console:** برای طراحی UI کنسول.
- **System.Security.Cryptography:** برای عملیات AES و RNG.
- **Newtonsoft.Json:** جهت مدیریت فایل‌های ذخیره‌سازی.

---

## 🤝 مشارکت (Contributing)

مشارکت‌ها همیشه مورد استقبال قرار می‌گیرند!
۱. پروژه را Fork کنید.
۲. یک Feature Branch بسازید.
۳. تغییرات خود را Commit کنید.
۴. یک Pull Request ارسال کنید.

---

## ⚖️ لایسنس

این پروژه تحت لایسنس **MIT** منتشر شده است. برای اطلاعات بیشتر فایل `LICENSE` را مطالعه کنید.

---

**ساخته شده با ❤️ برای امنیت بیشتر.**
