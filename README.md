# HRProject — İnsan Kaynakları Yönetim Sistemi

ASP.NET Core MVC ile geliştirilmiş, sigorta sektörüne yönelik kapsamlı bir İnsan Kaynakları Yönetim Sistemi. Admin ve Çalışan olmak üzere iki ayrı kullanıcı paneli içermektedir.

---

## Özellikler

### Admin Paneli
- Personel yönetimi (ekleme, düzenleme, pasife alma)
- Departman ve pozisyon yönetimi
- İzin talebi onay/red sistemi
- Devam ve mesai kaydı takibi
- Otomatik bordro hesaplama (fazla mesai ve devamsızlık dahil)
- Performans değerlendirme
- Eğitim atama ve takibi
- Şirket duyuruları yönetimi
- PDF ve Excel rapor çıktısı (Personel, Bordro, İzin)

### Çalışan Paneli
- Kişisel bilgiler ve istatistik özeti
- İzin talebi oluşturma ve takip etme
- Mesai kayıtlarını görüntüleme
- Bordro geçmişini görüntüleme
- Performans değerlendirmelerini görüntüleme
- Eğitimlere erişim ve sertifika yükleme
- Şirket duyurularını görüntüleme

---

## Kullanılan Teknolojiler

- ASP.NET Core 9.0 MVC
- Entity Framework Core 9.0
- SQL Server
- ASP.NET Core Identity
- Repository Pattern + Unit of Work
- ClosedXML (Excel raporlama)
- QuestPDF (PDF raporlama)
- Tabler Icons

---

## Kurulum

### Gereksinimler
- Visual Studio 2026 (Insiders) veya Visual Studio 2022 Preview
- .NET 9.0 SDK
- SQL Server veya SQL Server Express

### Adımlar

1. Repoyu klonlayın
2. appsettings.json dosyasında baglanti dizesini guncelleyin
3. Veritabanını olusturun
4. Projeyi calistirin
5. Tarayicida acin

---

## Ekran Goruntuleri

### Giris Sayfasi
![Login](screenshots/login-page.png)

### Admin Dashboard
![Admin Dashboard](screenshots/admin-dashboard.png)

### Calisan Bordro
![Employee Payroll](screenshots/employee-payroll.png)

---

## Varsayılan Giris Bilgileri

### Admin
- E-posta: admin@hrproject.com
- Sifre: Admin123!

### Calisan
- Yeni calisan eklendiginde admin tarafindan belirlenen e-posta ve sifre kullanilir
- Sifre kurallari: En az 6 karakter, buyuk/kucuk harf ve ozel karakter icermeli. Ornek: Ahmet123!

---

## Proje Yapisi

HRProject.slnx
HRProject/
Areas/
Admin/              - Admin paneli (Controllers + Views)
Employee/           - Calisan paneli (Controllers + Views)
Identity/           - Kimlik dogrulama sayfalari
ViewModels/           - ViewModel siniflari
wwwroot/              - Statik dosyalar (CSS, JS, resimler)
HRProject.Data/
Repository/           - Repository, UnitOfWork, ApplicationDbContext
Migrations/           - Veritabani migration dosyalari
HRProject.Model/
Entities/             - Veritabani entity siniflari

