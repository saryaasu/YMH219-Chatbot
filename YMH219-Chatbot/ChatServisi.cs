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
            Timeout = TimeSpan.FromSeconds(60)
        };

        private readonly List<SohbetMesaji> _gecmis = new List<SohbetMesaji>();
        private string _sistemTalimati = "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı, açık ve anlaşılır bir sohbet asistanısın.";

        public string EndpointUrl { get; set; } = "http://localhost:11434/api/chat";
        public string ModelAdi { get; set; } = "llama3.2";

        public string SistemTalimati
        {
            get => _sistemTalimati;
            set => _sistemTalimati = string.IsNullOrWhiteSpace(value)
                ? "Sen yardımcı bir sohbet asistanısın."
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
                model = ModelAdi.Trim(),
                messages = mesajListesi,
                stream = false
            };

            string jsonGonderilen = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonGonderilen, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await Http.PostAsync(EndpointUrl.Trim(), content, cancellationToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            string jsonYanit = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using JsonDocument doc = JsonDocument.Parse(jsonYanit);

            JsonElement root = doc.RootElement;
            if (root.TryGetProperty("message", out JsonElement messageElement) &&
                messageElement.TryGetProperty("content", out JsonElement contentElement))
            {
                string botYaniti = contentElement.GetString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(botYaniti))
                    throw new InvalidOperationException("Modelden boş yanıt döndü.");

                DateTime simdi = DateTime.Now;
                _gecmis.Add(new SohbetMesaji("user", temizMesaj, simdi));
                _gecmis.Add(new SohbetMesaji("assistant", botYaniti, simdi));

                return botYaniti;
            }

            throw new InvalidOperationException("Model yanıtı beklenen JSON formatında değil.");
        }

        public void GecmisiDosyayaKaydet(string dosyaYolu)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Sistem Talimatı: {_sistemTalimati}");
            sb.AppendLine($"Model: {ModelAdi}");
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