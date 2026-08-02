# Multi-Tenant Task & Team Management System API

Bu proje; kurumsal yazılım standartlarına uygun, SOLID prensiplerini temel alan ve **Clean Architecture (Temiz Mimari)** deseniyle tasarlanmış çoklu şirket (Multi-Tenant) destekli bir Görev ve Ekip Yönetim backend RESTful API'sidir. 

Proje, yerel makinenizde herhangi bir veritabanı veya .NET SDK kurulumu gerektirmeden, **Docker** ve **Docker Compose** yardımıyla tek bir komutla ayağa kaldırılıp test edilebilecek şekilde yapılandırılmıştır.

---

## 🚀 Öne Çıkan Özellikler

* **Clean Architecture Mimari Yapısı:** Kodlar sorumluluklarına göre 4 ana katmana (`Core`, `Application`, `Infrastructure`, `API`) ayrılmıştır.
* **Multi-Tenancy (Çoklu Şirket Desteği):** Tek bir veritabanı ve API üzerinde, şirketlerin (tenants) verileri **EF Core Global Query Filters** (Küresel Sorgu Filtreleri) kullanılarak otomatik olarak izole edilmiştir.
* **Güvenlik & Rol Tabanlı Yetkilendirme (RBAC):** JWT (JSON Web Token) tabanlı kimlik doğrulama sistemi. Rol tanımlamaları (`Admin`, `TeamLead`, `Developer`, `Intern`) ile uç nokta (endpoint) bazlı erişim kısıtlamaları.
* **Timing Attack Koruması:** `PasswordHasher` sınıfında timing attack'ları önlemek için sabit zamanlı karakter karşılaştırması (`CryptographicOperations.FixedTimeEquals`) kullanılmıştır.
* **Girdi Kontrolü (FluentValidation):** API'ye gelen tüm istek modelleri, iş mantığına girmeden önce otomatik olarak doğrulanır.
* **Global Hata Yönetimi (Exception Handling Middleware):** Hatalar merkezi bir middleware ile yakalanarak istemciye temiz ve açıklayıcı JSON formatında hata detayları döner.
* **Konteynerleştirme (Docker & Docker Compose):** PostgreSQL 15 ve API uygulaması tek komutla orkestre edilir.

---

## 📂 Klasör Yapısı

```text
MultiTenantTaskManagement/
│
├── MultiTenantTaskManagement.Core/          # Domain Varlıkları, Enum'lar ve Repository Arayüzleri (En iç katman)
├── MultiTenantTaskManagement.Application/   # İş Mantığı (Services), DTO'lar, FluentValidation ve DI Kayıtları
├── MultiTenantTaskManagement.Infrastructure/# EF Core DbContext, Repositories, Migrations, Şifreleme ve JWT Servisleri
├── MultiTenantTaskManagement.API/           # Controller Sınıfları, Middleware'ler ve Program.cs (Giriş katmanı)
│
├── docker-compose.yml                       # Docker Çoklu Konteyner Orkestrasyonu
├── client.html                              # Test için hazırlanan basit ve şık HTML Arayüzü (Client)
└── README.md                                # Proje Tanıtım Dokümanı
```

---

## 🛠️ Kullanılan Teknolojiler

* **Framework:** .NET 8 / ASP.NET Core Web API
* **Veritabanı & ORM:** PostgreSQL / Entity Framework Core (Code-First)
* **Kimlik Doğrulama:** JWT Bearer / Microsoft.AspNetCore.Authentication.JwtBearer
* **Validasyon:** FluentValidation
* **Konteyner:** Docker / Docker Compose

---

## 🏁 Sistemi Çalıştırma Kılavuzu

Proje dizinine terminal üzerinden giderek aşağıdaki komutları çalıştırabilirsiniz:

### 1. Docker ile Tek Komutta Başlatma (Tavsiye Edilen)
```bash
docker-compose up --build -d
```
Bu komut PostgreSQL veritabanını ve API servisini Docker üzerinde ayağa kaldırır. API, **http://localhost:8080** portundan yayına başlar.

### 2. Swagger Developer Ekranına Erişim
Tarayıcınızdan şu adrese giderek tüm endpoint'leri test edebilirsiniz:
👉 **[http://localhost:8080/swagger](http://localhost:8080/swagger)**

---

## 🧪 Örnek Test Senaryosu

1. **Şirket & Yönetici Kaydı:**
   `POST /api/auth/register` ucuna giderek yeni şirket adı, yönetici adı, e-posta ve şifrenizi gönderin. Dönen yanıttaki `"token"` değerini kopyalayın.
2. **Kimlik Doğrulama (Login):**
   Swagger ekranında sağ üstteki **Authorize** butonuna tıklayın. Kutucuğa `Bearer KOPYALANAN_TOKEN` yazıp kilitleyin.
3. **Yeni Çalışan Ekleme:**
   `POST /api/auth/register-user` ucundan sisteminize yeni bir `Developer` veya `TeamLead` ekleyin.
4. **Proje Oluşturma:**
   `POST /api/projects` ucundan yeni bir proje oluşturun ve dönen proje `"id"` değerini kopyalayın.
5. **Görev Atama:**
   `POST /api/tasks` ucundan oluşturduğunuz proje ID'sini girerek çalışanlara görev atayın.
6. **Durum Güncelleme:**
   `PUT /api/tasks/{id}/status` ucundan görevlerin durumlarını (`Todo`, `InProgress`, `Review`, `Done`) güncelleyin.
