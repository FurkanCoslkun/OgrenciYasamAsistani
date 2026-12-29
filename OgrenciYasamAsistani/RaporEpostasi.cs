using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace OgrenciYasamAsistani;

internal static class RaporEpostasi
{
    // Tek bir açık adres kabul edilir. Adres listesi ve görünen ad kullanılamaz.
    internal static MailAddress Adres(string metin)
    {
        string adres = metin.Trim();
        if (metin.Contains('\r') || metin.Contains('\n') ||
            !MailAddress.TryCreate(adres, out var sonuc) || sonuc.Address != adres ||
            !sonuc.Host.Contains('.') || sonuc.Host.EndsWith('.'))
            throw new FormatException("Tek bir geçerli e-posta adresi gir.");
        return sonuc;
    }

    internal static MailMessage Hazirla(MailAddress gonderen, MailAddress alici,
        string konu, string mesaj, string dosyaAdi, byte[] pdf)
    {
        var posta = new MailMessage(gonderen, alici)
        {
            Subject = konu, Body = mesaj, IsBodyHtml = false,
            SubjectEncoding = Encoding.UTF8, BodyEncoding = Encoding.UTF8
        };
        // İleti kapatıldığında PDF akışı da kapanır.
        posta.Attachments.Add(new Attachment(new MemoryStream(pdf, writable: false), dosyaAdi, "application/pdf"));
        return posta;
    }

    internal static async Task GonderAsync(MailMessage posta, string uygulamaSifresi)
    {
        using var istemci = new SmtpClient("smtp.gmail.com", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(posta.From!.Address, uygulamaSifresi)
        };
        using var sure = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await istemci.SendMailAsync(posta, sure.Token);
    }
}
