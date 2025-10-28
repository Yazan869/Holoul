using Microsoft.AspNetCore.SignalR;

namespace Holoul.Hubs
{
    public class SolutionHub : Hub
    {
        // هذه الطريقة لإرسال الرسائل على شكل أجزاء
        public async Task SendMessage(string fullText)
        {
            // تقسيم النص إلى جمل باستخدام SplitBySentences
            var sentences = SplitBySentences(fullText);

            foreach (var sentence in sentences)
            {
                // إرسال كل جملة مباشرة إلى جميع العملاء المتصلين
                await Clients.All.SendAsync("ReceiveMessage", sentence);
            }
        }

        // دالة لتقسيم النص إلى جمل
        private IEnumerable<string> SplitBySentences(string text)
        {
            return text.Split(new[] { ". ", "? ", "! " }, StringSplitOptions.RemoveEmptyEntries)
                       .Select(s => s.Trim() + ".");
        }
    }



}
