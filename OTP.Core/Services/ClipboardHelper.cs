using System;
using System.Threading;
using System.Windows.Forms;

namespace OTP.Core.Services
{
    public static class ClipboardHelper
    {
        public static void SetText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            // کپی در کلیپ‌بورد در ویندوز نیاز به مود STA دارد
            var thread = new Thread(() =>
            {
                try
                {
                    Clipboard.SetText(text);
                }
                catch (Exception)
                {
                    // در صورت بروز خطای سیستمی، عملیات نادیده گرفته می‌شود
                }
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
        }
    }
}
