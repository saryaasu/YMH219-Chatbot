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
            Timeout = TimeSpan.FromSeconds(45)
        };

        private readonly List<SohbetMesaji> _gecmis = new List<SohbetMesaji>();
        private string _sistemTalimati = "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı bir sohbet botusun. Her zaman Türkçe, kısa ve anlaşılır cevap ver.";

        public string ModelAdi { get; set; } = "openai";

        public string SistemTalimati
        {
            get => _sistemTalimati;
            set => _sistemTalimati = string.IsNullOrWhiteSpace(value)
                ? "Sen Türkçe konuşan yardımcı bir sohbet botusun."
                : value.Trim();
        }

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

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

            var mesajListesi = new List<object>
            {
                new { role = "system", content = _sistemTalimati }
            };

            foreach (var item in _gecmis)
            {
                mesajListesi.Add(new { role = item.Role, content = item.Content });
            }

            mesajListesi.Add(new { role = "user", content = temizMesaj });

            var payload = new
            {
                model = string.IsNullOrWhiteSpace(ModelAdi) ? "openai" : ModelAdi.Trim(),
                messages = mesajListesi
            };

            string jsonGonderilen = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonGonderilen, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await Http
                .PostAsync("https://text.pollinations.ai/", content, cancellationToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            string yanitMetni = (await response.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false)).Trim();

            if (string.IsNullOrWhiteSpace(yanitMetni))
                throw new InvalidOperationException("Modelden boş yanıt döndü.");

            if (yanitMetni.StartsWith("{"))
            {
                using JsonDocument doc = JsonDocument.Parse(yanitMetni);
                if (doc.RootElement.TryGetProperty("choices", out JsonElement choices) &&
                    choices.GetArrayLength() > 0 &&
                    choices[0].TryGetProperty("message", out JsonElement msgEl) &&
                    msgEl.TryGetProperty("content", out JsonElement contentEl))
                {
                    yanitMetni = (contentEl.GetString() ?? string.Empty).Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(yanitMetni))
                throw new InvalidOperationException("Model yanıtı boş geldi.");

            DateTime simdi = DateTime.Now;
            _gecmis.Add(new SohbetMesaji("user", temizMesaj, simdi));
            _gecmis.Add(new SohbetMesaji("assistant", yanitMetni, simdi));

            return yanitMetni;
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