# 📩 Mail Template API

Bu proje, HTML formatındaki e-posta şablonlarını yönetmek, düzenlemek ve dinamik olarak içeriğini güncelleyip göndermek (fake/simüle) için geliştirilmiş **ASP.NET Core Minimal API** tabanlı bir uygulamadır.

---

## 🚀 Özellikler

- ✨ **Mail Template Ekleme**: HTML içeriğiyle birlikte yeni bir e-posta şablonu oluşturur.  
- 📝 **Mail Template Güncelleme**: Şablonun içeriğini veya dosya adını değiştirir, eski versiyonu siler.  
- 💾 **Fiziksel Kayıt**: Şablonları `wwwroot/templates` klasöründe `.html` dosyası olarak kaydeder.  
- 🔄 **Dinamik İçerik Desteği**: `{{Name}}`, `{{ActivationLink}}`, `{{Company}}` gibi değişkenleri runtime’da doldurabilir.  
- 🧪 **Fake Mail Gönderimi**: Gönderim işlemini simüle eder ve çıktı olarak kaydeder.  
- 📊 **Açılma Takibi (Future Feature)**: Mail açılma istatistiğini izlemek için tracking pixel mantığı planlanmıştır.

---

## 🧱 Mimari

Proje, **Dapper** tabanlı repository yapısı ile basit, hafif bir altyapı sağlar.

