## Proje Özeti: 
No-Code Talep ve Onay Yönetim Sistemi (kod değiştirmeden yeni form tanımlama özelliği).
### Teknoloji Yığını & Mimari: 
.NET 10 Web API (4 Katmanlı Clean Architecture), EF Core 10, PostgreSQL 17 (jsonb), Angular 20 (Standalone + Signals + Dynamic Reactive Forms), JWT + BCrypt, xUnit.
### Ön Koşullar: 
.NET 10 SDK, Node.js (20/22/24), Docker Desktop.
### Kurulum ve Çalıştırma (3 adım):
docker compose up -d
cd backend && dotnet run --project src/NoCodeRequests.Api (ilk açılışta migration ve seed otomatik çalışır; API: http://localhost:5033, Scalar UI: http://localhost:5033/scalar/v1)
cd frontend && npm install && npm start (UI: http://localhost:4200)
### Hazır Demo Kullanıcıları Tablosu:
Admin: admin@demo.com / Admin123!
Çalışan: calisan@demo.com / Calisan123!
Yönetici: yonetici@demo.com / Yonetici123!
### Testleri Çalıştırma: 
cd backend && dotnet test ve api-tests.http kullanımı.
### API Uç Noktaları Özeti: 

İnteraktif API dokümantasyonu geliştirme ortamında **`http://localhost:5033/scalar/v1`** adresinde, çalıştırılabilir örnek istekler ise **`api-tests.http`** dosyasında yer alır.

### Kimlik Doğrulama (`/api/auth`)
| Metod | Endpoint | Yetki | Açıklama |
| --- | --- | --- | --- |
| `POST` | `/api/auth/login` | Herkese Açık | E-posta ve şifre ile giriş yapar, JWT token ve kullanıcı bilgisi döner |
| `GET` | `/api/auth/me` | Giriş Yapmış | Aktif kullanıcının profil ve rol bilgisini döner |

### Dinamik Form Yönetimi (`/api/forms`)
| Metod | Endpoint | Yetki | Açıklama |
| --- | --- | --- | --- |
| `GET` | `/api/forms` | Giriş Yapmış | Formları listeler (`Admin` tümünü, diğer roller sadece aktif formları görür) |
| `GET` | `/api/forms/{id}` | Giriş Yapmış | Form detayını ve dinamik alan metadata'sını (`fields`) döner |
| `POST` | `/api/forms` | `Admin` | Yeni dinamik form tanımı oluşturur ve `SchemaJson` olarak saklar |
| `PUT` | `/api/forms/{id}` | `Admin` | Mevcut formun adını, aktiflik durumunu ve alanlarını günceller |

### Talepler ve Onay Süreci (`/api/submissions`)
| Metod | Endpoint | Yetki | Açıklama |
| --- | --- | --- | --- |
| `GET` | `/api/submissions` | Giriş Yapmış | Rol bazlı görünürlükle talepleri listeler (`?search=&formId=&status=` destekli) |
| `GET` | `/api/submissions/{id}` | Giriş Yapmış | Talep detayını, alan şemasını ve kronolojik işlem geçmişini döner |
| `POST` | `/api/submissions` | Giriş Yapmış | Yeni talep oluşturur (`saveAsDraft: true` → Taslak, `false` → Onay Bekliyor) |
| `PUT` | `/api/submissions/{id}` | Talep Sahibi | Yalnızca `Draft` durumundaki kendi talebini günceller |
| `POST` | `/api/submissions/{id}/submit` | Talep Sahibi | Talebi doğrulayıp `Draft → PendingApproval` durumuna geçirir |
| `POST` | `/api/submissions/{id}/approve` | `Manager` | `PendingApproval` talebini `Approved` yapar ve işlem geçmişine yazar |
| `POST` | `/api/submissions/{id}/reject` | `Manager` | `PendingApproval` talebini zorunlu red nedeni ile `Rejected` yapar |