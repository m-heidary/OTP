using System;
using System.Text;

namespace OTP.ConsoleApp
{
    /// <summary>
    /// متدهای کمکی برای کار با کنسول و دریافت ورودی‌های حساس
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// خواندن پسورد از ورودی به صورت ستاره‌دار
        /// </summary>
        /// <param name="prompt">متنی که به کاربر نمایش داده می‌شود</param>
        /// <returns>پسورد وارد شده توسط کاربر</returns>
        public static string ReadPassword(string prompt)
        {
            if (prompt == null) prompt = "Password: ";

            Console.Write(prompt);

            StringBuilder sb = new StringBuilder();

            while (true)
            {
                // خواندن کلید بدون نمایش آن در کنسول (intercept: true)
                ConsoleKeyInfo key = Console.ReadKey(true);

                // پایان ورودی با کلید Enter
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                // مدیریت کلید Backspace برای اصلاح اشتباهات
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (sb.Length > 0)
                    {
                        sb.Remove(sb.Length - 1, 1);
                        // پاک کردن آخرین ستاره از صفحه کنسول
                        Console.Write("\b \b");
                    }
                }
                // نادیده گرفتن کلیدهای کنترلی و عملیاتی
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    // نمایش ستاره به جای کاراکتر واقعی
                    Console.Write("*");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// پاکسازی کنسول و تنظیم عنوان (اختیاری)
        /// </summary>
        public static void Initialize(string title = "OTP Vault")
        {
            try
            {
                Console.Clear();
                Console.Title = title;
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch
            {
                // در برخی محیط‌ها مثل ترمینال‌های خاص ممکن است خطا دهد
            }
        }
    }
}
