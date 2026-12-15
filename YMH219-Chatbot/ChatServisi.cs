using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    public record SohbetMesaji(string Role, string Content, DateTime Zaman);

    public class ChatServisi
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        };

        private readonly List<SohbetMesaji> _gecmis = new List<SohbetMesaji>();
        private string _sistemTalimati = "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir Türkçe sohbet botusun.";

        public string ModelAdi { get; set; } = "wikipedia-tr-api";

        public string SistemTalimati
        {
            get => _sistemTalimati;
            set => _sistemTalimati = string.IsNullOrWhiteSpace(value)
                ? "Sen Türkçe konuşan yardımcı bir sohbet botusun."
                : value.Trim();
        }

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

        static ChatServisi()
        {
            if (!Http.DefaultRequestHeaders.Contains("User-Agent"))
            {
                Http.DefaultRequestHeaders.Add("User-Agent", "YMH219-Chatbot/1.0");
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public async Task<string> MesajGonderAsync(
            string kullaniciMesaji,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Lütfen boş olmayan bir mesaj girin.");

            string temizMesaj = kullaniciMesaji.Trim();
            string botYaniti = await YanitUretAsync(temizMesaj, cancellationToken).ConfigureAwait(false);

            DateTime simdi = DateTime.Now;
            _gecmis.Add(new SohbetMesaji("user", temizMesaj, simdi));
            _gecmis.Add(new SohbetMesaji("assistant", botYaniti, simdi));

            return botYaniti;
        }

        private async Task<string> YanitUretAsync(string mesaj, CancellationToken cancellationToken)
        {
            string kucuk = mesaj.ToLowerInvariant();

            if (kucuk.Contains("selam") || kucuk.Contains("merhaba"))
            {
                return "Merhaba! YMH 219 sohbet botuna hoş geldin. Bir konu sorabilir veya önceki mesajlarımız üzerinden devam edebiliriz.";
            }

            if (kucuk.Contains("nasılsın") || kucuk.Contains("naber"))
            {
                return "Teşekkür ederim, hazırım! Sana C#, nesne tabanlı programlama veya merak ettiğin bir konuda nasıl yardımcı olabilirim?";
            }

            if (kucuk.Contains("ne sordum") || kucuk.Contains("önceki mesaj") || kucuk.Contains("hatırlıyor"))
            {
                for (int i = _gecmis.Count - 1; i >= 0; i--)
                {
                    if (_gecmis[i].Role == "user")
                    {
                        return $"Az önce bana şu mesajı göndermiştin: \"{_gecmis[i].Content}\"";
                    }
                }
                return "Henüz geçmişte kayıtlı bir mesajın bulunmuyor.";
            }

            string anahtarKonu = KonuAyikla(mesaj);
            string url = $"https://tr.wikipedia.org/api/rest_v1/page/summary/{Uri.EscapeDataString(anahtarKonu)}";

            using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"\"{anahtarKonu}\" için servisten geçerli bir yanıt alınamadı.");
            }

            string json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("extract", out JsonElement extractEl))
            {
                string ozet = (extractEl.GetString() ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(ozet))
                {
                    return ozet;
                }
            }

            throw new InvalidOperationException("Sohbet servisinden geçerli bir yanıt alınamadı.");
        }

        private static string KonuAyikla(string mesaj)
        {
            string sade = mesaj.Trim().TrimEnd('?', '!', '.');
            string[] ekler = { " nedir", " kimdir", " ne demek", " hakkında bilgi ver", " anlat" };
            string dusuk = sade.ToLowerInvariant();

            foreach (string ek in ekler)
            {
                int idx = dusuk.IndexOf(ek, StringComparison.Ordinal);
                if (idx > 0)
                {
                    sade = sade.Substring(0, idx).Trim();
                    break;
                }
            }

            return string.IsNullOrWhiteSpace(sade) ? mesaj.Trim() : sade;
        }

        public void GecmisiDosyayaKaydet(string dosyaYolu)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Sistem Talimatı: {_sistemTalimati}");
            sb.AppendLine($"Model/Servis: {ModelAdi}");
            sb.AppendLine(new string('=', 50));

            foreach (var m in _gecmis)
            {
                string etiket = m.Role == "user" ? "Kullanıcı" : "Bot";
                sb.AppendLine($"[{m.Zaman:yyyy-MM-dd HH:mm:ss}] {etiket}:");
                sb.AppendLine(m.Content);
                sb.AppendLine(new string('-', 40));
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
        }
    }
}