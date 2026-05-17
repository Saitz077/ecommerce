# 🛒 Ecommerce MVC Project (.NET 8 MVC)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512bd4?style=for-the-badge&logo=dotnet)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-blue?style=for-the-badge&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-red?style=for-the-badge&logo=microsoft-sql-server)
![AutoMapper](https://img.shields.io/badge/AutoMapper-Enabled-orange?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952b3?style=for-the-badge&logo=bootstrap)

Bu proje, modern bir e-ticaret platformunun backend ve frontend süreçlerini kapsayan, **N-Layer (Katmanlı) Mimari** prensiplerine sadık kalarak geliştirdiğim profesyonel bir çalışmadır. Sistem, yüksek ölçeklenebilirlik, performans ve sürdürülebilirlik için modern tasarım desenleri (Design Patterns) üzerine inşa edilmiştir.

---

## 🚀 Öne Çıkan Özellikler

- **Esnek Kimlik Yönetimi:** Varsayılan string ID yapısı yerine performans odaklı `int` tipinde bir **Custom Identity** yapısı kurgulandı.
- **Mimari Disiplin:** Proje; **Entities, Repositories, Services ve Presentation** katmanlarına ayrılarak "Separation of Concerns" (Sorumlulukların Ayrımı) prensibi uygulandı.
- **Generic Repository & Unit of Work:** Veri erişim katmanında kod tekrarını önleyen, yönetimi kolaylaştıran ve işlem bütünlüğünü garanti altına alan desenler uygulandı.
- **Gelişmiş Yönetim Paneli:** Adminlerin ürün, kategori, kullanıcı ve sipariş süreçlerini uçtan uca yönetebileceği kapsamlı bir dashboard hazırlandı.
- **Modern UI/UX:** Frontend tarafında Bootstrap 5'in yanı sıra, sayfa geçişlerini ve kullanıcı etkileşimini artırmak için **AOS (Animate On Scroll)** kütüphanesi kullanıldı.
- **Arama Optimizasyonu:** MS SQL Server üzerinde SQL seviyesinde optimize edilmiş, hızlı sonuç veren dinamik ürün arama motoru.

---

## 🛠️ Teknoloji Yığını (Tech Stack)

| Katman | Teknoloji / Kütüphane | Amaç |
|---|---|---|
| **Backend** | .NET 8.0 (ASP.NET Core MVC) | Ana uygulama framework'ü |
| **Veritabanı** | MS SQL Server 2022 | İlişkisel veri depolama |
| **ORM** | Entity Framework Core 8 | Veritabanı yönetim ve sorgulama |
| **Mapping** | AutoMapper | Nesne dönüşümleri (Entity <-> DTO) |
| **Frontend** | Bootstrap 5 + jQuery | Duyarlı ve dinamik arayüz |
| **Efektler** | AOS (Animate On Scroll) | Akıcı sayfa animasyonları |
| **İkonlar** | Remix Icons | Modern görsel dil |

---

## 📐 Sistem Mimarisi

Aşağıdaki diyagram, projenin katmanlı yapısını ve veri akışını temsil etmektedir:

```mermaid
flowchart TD
    subgraph UI_Layer["🖥️ UI & Presentation"]
        Views["MVC Views / UI"]
        EcomApp["Presentation Layer (EcomApp)"]
        Ctrl["Controllers"]
    end

    subgraph Business_Layer["⚙️ Business Logic"]
        Svc["Service Layer (Managers / Logic)"]
        Contracts["Service Contracts (Interfaces)"]
    end

    subgraph Data_Layer["💾 Data Access"]
        Repo["Repositories (Generic)"]
        UoW["Unit of Work"]
        Ctx["DbContext / RepositoryContext"]
    end

    subgraph DB_Layer["🗄️ Infrastructure"]
        Infra["Infrastructure (Migrations)"]
        SQL[("SQL Database")]
    end

    Models["🏗️ Entities / Models"]

    %% Relationships
    Views -- "HTTP requests" --> EcomApp
    Ctrl -- "invoke" --> EcomApp
    Ctrl -- "call" --> Svc
    Ctrl -- "call" --> Models
    Ctrl -- "access" --> Infra
    
    EcomApp -- "call" --> Svc
    EcomApp -- "call" --> Contracts
    
    Svc -- "transform" --> Models
    Contracts -- "implement" --> Repo
    
    Repo -- "query" --> Ctx
    UoW -- "manage" --> Ctx
    Repo -- "part of" --> UoW

    Models -- "map" --> Ctx
    Infra -- "provision" --> SQL
    SQL -- "mapping" --> Ctx
```

---

## 📂 Proje Yapısı

```text
Ecommerce/
├── EcomApp/               # MVC Uygulaması (Controller, Views, Configuration)
├── Services/              # İş mantığı ve Manager sınıfları
├── Repositories/          # Veritabanı işlemleri, Context ve Repository desenleri
├── Entities/              # Veritabanı modelleri, DTO'lar ve yapılandırmalar
├── Presentation/          # Yardımcı sunum kütüphanesi
└── Ecommerce.sln          # Solution dosyası
```

---

## 🔧 Kurulum (Installation)

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1. **Projeyi Klonlayın:**
   ```bash
   git clone https://github.com/Saitz077/ecommerce.git
   cd Ecommerce
   ```

2. **Veritabanı Bağlantısını Ayarlayın:**
   `EcomApp/appsettings.json` dosyasını açın ve `ConString` alanını kendi SQL Server bağlantı dizenizle güncelleyin.
   ```json
   "ConnectionStrings": {
     "ConString": "Server=YOUR_SERVER;Database=EcommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Veritabanını Oluşturun (Migration):**
   Terminal veya Package Manager Console üzerinden:
   ```bash
   dotnet ef database update --project EcomApp
   ```

4. **Uygulamayı Çalıştırın:**
   ```bash
   dotnet run --project EcomApp
   ```

---

## 📄 Lisans

Bu proje MIT lisansı ile korunmaktadır.
