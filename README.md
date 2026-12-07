# StokTakip API

Küçük bir işletmenin **ürün, kategori ve stok giriş-çıkışlarını** yöneten REST API.
C#, ASP.NET Core ve Entity Framework Core ile yazıldı; veriler ilişkisel bir SQL veritabanında (SQLite) tutuluyor.

## Kullanılan teknolojiler

- **C# / .NET 10**, ASP.NET Core Web API (Controller yapısı)
- **Entity Framework Core** + **SQLite** (ilişkisel veritabanı, 1-N ilişkiler, unique index)
- **Swagger** ile tarayıcıdan test edilebilen API dokümantasyonu
- **xUnit** birim testleri
- Katmanlı yapı: Controller → Service (iş kuralları) → DbContext
- Dependency Injection, DTO'lar, model doğrulama (Data Annotations), merkezi hata yönetimi (ProblemDetails)

## Özellikler

| İstek | Ne yapar |
|---|---|
| `GET /api/products?categoryId=&search=` | Ürünleri listeler, kategoriye ve isme/stok koduna göre filtreler |
| `GET /api/products/{id}` | Tek ürün |
| `POST /api/products` | Yeni ürün ekler (stok kodu benzersiz olmalı) |
| `PUT /api/products/{id}` | Ürün bilgilerini günceller |
| `DELETE /api/products/{id}` | Ürünü siler |
| `POST /api/products/{id}/stock-in` | Stok girişi |
| `POST /api/products/{id}/stock-out` | Stok çıkışı (**stok eksiye düşemez**, düşerse 409 döner) |
| `GET /api/products/critical` | Stoğu kritik seviyedeki ürünler |
| `GET /api/products/{id}/movements` | Ürünün stok hareket geçmişi |
| `GET/POST/DELETE /api/categories` | Kategori işlemleri (içinde ürün olan kategori silinemez) |

Hata cevapları standart **ProblemDetails** biçimindedir: kayıt yoksa `404`, iş kuralı ihlalinde `409`, geçersiz veri gönderilirse `400`.

## Çalıştırma

Gereken: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet run --project src/StokTakip.Api
```

Sonra tarayıcıda `http://localhost:5080/swagger` adresini aç. İlk açılışta örnek kategoriler ve ürünler otomatik eklenir.

Testleri çalıştırmak için:

```bash
dotnet test
```

## Proje yapısı

```
src/StokTakip.Api
├── Controllers/      HTTP isteklerini karşılar
├── Services/         İş kuralları (stok kontrolü vb.)
├── Data/             EF Core DbContext + örnek veri
├── Models/           Veritabanı tabloları (Category, Product, StockMovement)
├── Dtos/             API'nin aldığı/verdiği veri yapıları
└── Infrastructure/   Merkezi hata yönetimi
tests/StokTakip.Tests  xUnit testleri
```

## Geliştirilebilecekler

- SQL Server veya PostgreSQL'e geçiş (sadece `UseSqlite` satırı ve bağlantı cümlesi değişir)
- EF Core migrations
- JWT ile kullanıcı girişi
- Basit bir web arayüzü
