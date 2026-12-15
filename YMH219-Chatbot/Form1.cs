using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi = new ChatServisi();

        private readonly TextBox _txtModel = new TextBox();
        private readonly TextBox _txtSistemTalimati = new TextBox();
        private readonly RichTextBox _rtbSohbet = new RichTextBox();
        private readonly TextBox _txtMesaj = new TextBox();
        private readonly Button _btnGonder = new Button();
        private readonly Button _btnTemizle = new Button();
        private readonly Button _btnKaydet = new Button();
        private readonly Label _lblDurum = new Label();

        public Form1()
        {
            Text = "YMH219 - LLM ile Sohbet Botu";
            ClientSize = new Size(860, 620);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 560);

            ArayuzuOlustur();
            DurumGuncelle("Hazır. Ollama servisinin çalıştığından emin olun ve mesaj yazın.", Color.DarkSlateBlue);
        }

        private void ArayuzuOlustur()
        {
            var lblModel = new Label { Text = "Model:", Location = new Point(16, 18), Size = new Size(55, 22) };
            _txtModel.SetBounds(74, 15, 160, 26);
            _txtModel.Text = _chatServisi.ModelAdi;

            var lblSistem = new Label { Text = "Sistem Rolü:", Location = new Point(246, 18), Size = new Size(82, 22) };
            _txtSistemTalimati.SetBounds(330, 15, 512, 26);
            _txtSistemTalimati.Text = _chatServisi.SistemTalimati;

            _rtbSohbet.SetBounds(16, 52, 826, 395);
            _rtbSohbet.ReadOnly = true;
            _rtbSohbet.Font = new Font("Segoe UI", 10f);
            _rtbSohbet.BackColor = Color.White;

            var lblMesaj = new Label { Text = "Mesajınız:", Location = new Point(16, 456), Size = new Size(100, 22) };
            _txtMesaj.SetBounds(16, 480, 690, 62);
            _txtMesaj.Multiline = true;
            _txtMesaj.ScrollBars = ScrollBars.Vertical;
            _txtMesaj.Font = new Font("Segoe UI", 10f);

            _btnGonder.Text = "Gönder";
            _btnGonder.SetBounds(716, 480, 126, 62);
            _btnGonder.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            _btnGonder.Click += BtnGonder_Click;

            _btnTemizle.Text = "Geçmişi Temizle";
            _btnTemizle.SetBounds(16, 550, 145, 32);
            _btnTemizle.Click += BtnTemizle_Click;

            _btnKaydet.Text = "Sohbeti Kaydet (.txt)";
            _btnKaydet.SetBounds(171, 550, 175, 32);
            _btnKaydet.Click += BtnKaydet_Click;

            _lblDurum.SetBounds(358, 550, 484, 34);
            _lblDurum.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            Controls.AddRange(new Control[]
            {
                lblModel, _txtModel, lblSistem, _txtSistemTalimati,
                _rtbSohbet, lblMesaj, _txtMesaj, _btnGonder,
                _btnTemizle, _btnKaydet, _lblDurum
            });
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            string mesaj = _txtMesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(mesaj))
            {
                DurumGuncelle("Lütfen göndermek için bir mesaj yazın.", Color.Firebrick);
                return;
            }

            if (string.IsNullOrWhiteSpace(_txtModel.Text))
            {
                DurumGuncelle("Lütfen geçerli bir model adı girin.", Color.Firebrick);
                return;
            }

            _chatServisi.ModelAdi = _txtModel.Text.Trim();
            _chatServisi.SistemTalimati = _txtSistemTalimati.Text;

            try
            {
                _btnGonder.Enabled = false;
                _btnTemizle.Enabled = false;
                _txtMesaj.Clear();

                SohbeteEkle("Siz", mesaj, Color.DarkBlue);
                DurumGuncelle($"Yanıt bekleniyor ({_chatServisi.ModelAdi})...", Color.DarkOrange);

                string yanit = await _chatServisi.MesajGonderAsync(mesaj);
                SohbeteEkle("Bot", yanit, Color.DarkGreen);
                DurumGuncelle("Yanıt alındı. Bağlam korunuyor.", Color.DarkGreen);
            }
            catch (HttpRequestException)
            {
                DurumGuncelle("Servis bağlantı hatası: LLM/Ollama servisine erişilemedi.", Color.Firebrick);
                MessageBox.Show(
                    "LLM servisine bağlanılamadı. Servisin (ör. Ollama) çalıştığından ve adresin doğru olduğundan emin olun.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (TaskCanceledException)
            {
                DurumGuncelle("İstek zaman aşımına uğradı.", Color.Firebrick);
                MessageBox.Show(
                    "Model yanıtı zaman aşımına uğradı. Daha hafif bir model deneyebilir veya tekrar gönderebilirsiniz.",
                    "Zaman Aşımı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (JsonException)
            {
                DurumGuncelle("Yanıt JSON formatı çözümlenemedi.", Color.Firebrick);
                MessageBox.Show(
                    "Servisten dönen yanıt geçerli bir JSON formatında değil.",
                    "JSON Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DurumGuncelle($"Uyarı: {ex.Message}", Color.Firebrick);
                MessageBox.Show(ex.Message, "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _btnGonder.Enabled = true;
                _btnTemizle.Enabled = true;
                _txtMesaj.Focus();
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            _rtbSohbet.Clear();
            DurumGuncelle("Sohbet ve bağlam geçmişi temizlendi.", Color.DarkSlateBlue);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Sohbet Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = "sohbet_gecmisi.txt"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _chatServisi.GecmisiDosyayaKaydet(sfd.FileName);
                DurumGuncelle($"Sohbet '{Path.GetFileName(sfd.FileName)}' dosyasına kaydedildi.", Color.DarkGreen);
            }
            catch (Exception ex)
            {
                DurumGuncelle($"Kaydetme hatası: {ex.Message}", Color.Firebrick);
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SohbeteEkle(string gonderen, string metin, Color renk)
        {
            _rtbSohbet.SelectionStart = _rtbSohbet.TextLength;
            _rtbSohbet.SelectionLength = 0;
            _rtbSohbet.SelectionColor = renk;
            _rtbSohbet.SelectionFont = new Font(_rtbSohbet.Font, FontStyle.Bold);
            _rtbSohbet.AppendText($"[{DateTime.Now:HH:mm}] {gonderen}: ");

            _rtbSohbet.SelectionColor = Color.Black;
            _rtbSohbet.SelectionFont = new Font(_rtbSohbet.Font, FontStyle.Regular);
            _rtbSohbet.AppendText($"{metin}\n\n");
            _rtbSohbet.ScrollToCaret();
        }

        private void DurumGuncelle(string mesaj, Color renk)
        {
            _lblDurum.Text = $"Durum: {mesaj}";
            _lblDurum.ForeColor = renk;
        }
    }
}