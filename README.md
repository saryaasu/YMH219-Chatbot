# YMH219 - LLM ile Sohbet Botu (Chatbot)

C# ve .NET Windows Forms kullanılarak geliştirilmiş, asenkron HTTP isteği (`HttpClient` + `async/await`) ile sohbet/bilgi servisine bağlanan, dönen JSON yanıtını `System.Text.Json` ile ayrıştırarak konuşma geçmişini tutan ve bağlamı koruyan masaüstü uygulamasıdır. Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler ve NuGet Paketleri
- C#
- .NET (`net10.0-windows`, Windows Forms)
- `System.Net.Http.HttpClient`
- `System.Text.Json`
- Sohbet / Bilgi Servisi: Ücretsiz ve API anahtarı gerektirmeyen genel web/bilgi API'si (anahtar kullanılmadığı için kaynak koda gizli anahtar gömülmemiştir)
- Visual Studio

## Kurulum ve Çalıştırma Adımları
1. Depoyu klonla: `git clone https://github.com/saryaasu/YMH219-Chatbot.git`
2. Çözüm veya proje dosyasını (`.sln` / `.slnx` / `.csproj`) Visual Studio ile aç
3. **F5** ile derleyip çalıştır (aktif internet bağlantısı gereklidir)

## Uygulamanın Temel Özellikleri
- **Mesajlaşma ve Sistem Rolü:** Kullanıcı mesaj yazıp gönderebilir, bota sistem rolü/talimatı verebilir ve model/servis adını düzenleyebilir
- **Asenkron İstek ve JSON Çözümleme:** `HttpClient` ve `async/await` ile arayüzü dondurmadan servise istek gönderme ve `System.Text.Json` ile dönen yanıtı ekranda gösterme
- **Bağlam Yönetimi (Konuşma Geçmişi):** Sohbet geçmişi koleksiyon içinde tutulur ve önceki mesajların bağlamı korunur
- **Durum ve Hata Yönetimi:** İnternet bağlantısı olmadığında, servise erişilemediğinde, istek zaman aşımına uğradığında veya boş girdi verildiğinde uygulama kapanmadan anlaşılır durum/uyarı mesajı gösterme
- **Geçmiş Temizleme ve Kaydetme:** Sohbet geçmişini tek tuşla temizleme ve konuşmaları `.txt` dosyasına kaydetme
- **Nesne Tabanlı Yapı:** Sohbet, bağlam yönetimi ve JSON ayrıştırma işlemleri `ChatServisi` sınıfı ve `SohbetMesaji` kaydı ile `Form1` arayüz sınıfı üzerinden kapsüllenmiştir

## Ekran Görüntüleri

### Başlangıç Ekranı
![Başlangıç Ekranı](screenshots/baslangic.png)

### Sohbet ve Bağlam Yanıtı
![Sohbet Ekranı](screenshots/sohbet_sonucu.png)

### Çevrimdışı / Servis Bağlantı Hatası Durumu
![Hata Durumu Ekranı](screenshots/hata_durumu.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama çevrimiçi istekler için aktif internet bağlantısına ve harici servisin erişilebilirliğine bağlıdır
- Ücretsiz genel web/bilgi servislerinde yoğunluk veya erişim kısıtları nedeniyle nadiren gecikme ya da bağlantı uyarısı görülebilir
- İleride yerel LLM (Ollama) veya farklı bulut LLM sağlayıcıları ile konuşma geçmişini dosyadan geri yükleme özelliği eklenebilir

## Öğrenci
Sarya Su Toğyıldız - 250542024