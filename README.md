
# Proje ve Görev Yönetim API

## Proje Hakkında

Bu projeyi Uygulama Programı Arayüzü dersi kapsamında
16 numaralı proje konusu için hazırladım.

Projemin amacı kullanıcıların kendi projelerini oluşturması,
projelerine görev eklemesi ve bu görevleri takip edebilmesidir.

Projeyi geliştirirken derste öğrendiğimiz konuları
uygulamaya çalıştım.

## Kullandığım Teknolojiler

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- Redis
- Docker
- JWT
- Swagger
- Visual Studio 2026

## Projede Yapılan İşlemler

- Kullanıcı kayıt ve giriş işlemleri
- Proje ekleme, silme, güncelleme ve listeleme
- Görev ekleme, silme, güncelleme ve listeleme
- Görev durumunu değiştirme
- Admin ve User yetkilendirmesi
- JWT ile giriş kontrolü
- Hash ve Salt ile şifrelerin saklanması
- Soft Delete işlemi
- Redis ile önbellekleme
- DTO ve Migration kullanımı

## Veritabanı

Veritabanı olarak SQL Server kullandım.

Veritabanımda dört tablo bulunmaktadır:

- Users
- Projects
- ProjectTasks
- CacheVersions

Bir kullanıcı birden fazla proje oluşturabilir.
Bir projeye de birden fazla görev eklenebilir.

## Kullanıcı Yetkileri

Projede Admin ve User olmak üzere iki farklı rol bulunmaktadır.

Admin bütün aktif projeleri, görevleri ve kullanıcıları
görüntüleyebilir. Kullanıcıları pasif hale getirebilir.

Normal kullanıcı ise sadece kendi projeleri ve görevleri
üzerinde işlem yapabilir.

## Görev Durumları

Görevler üç farklı durumda olabilir:

- ToDo: Yapılacak
- InProgress: Devam ediyor
- Done: Tamamlandı

## Redis Kullanımı

Proje listeleme işlemlerinde Redis kullandım.
Proje bilgileri Redis üzerinde 5 dakika tutulmaktadır.

Veri Redis'ten gelirse HIT, veritabanından gelirse
MISS sonucu alınmaktadır.

Proje eklendiğinde, silindiğinde veya güncellendiğinde
eski cache bilgilerinin kullanılmaması için sürüm
kontrolü ekledim.

Redis kapalı olduğunda da proje listeleme işleminin
devam ettiğini test ettim.

## Projeyi Çalıştırmak İçin

1. Proje Visual Studio ile açılır.
2. NuGet paketleri yüklenir.
3. SQL Server bağlantı ayarları kontrol edilir.
4. User Secrets kısmından JWT ayarları yapılır.

   Jwt:Key için rastgele ve güvenli bir anahtar oluşturulur.
   Jwt:Issuer değeri ProjectTaskAPI olarak girilir.
   Jwt:Audience değeri ProjectTaskAPIUsers olarak girilir.

5. Paket Yöneticisi Konsolu'na şu komut yazılır:

   Update-Database

6. Docker Desktop açılır ve Redis başlatılır.

   docker run --name projecttask-redis -p 127.0.0.1:6379:6379 -d redis:7

   Redis daha önce oluşturulduysa:

   docker start projecttask-redis

7. Developer PowerShell üzerinden proje çalıştırılır.

   dotnet run --launch-profile https --urls "https://localhost:7099"

8. Swagger üzerinden işlemler yapılır.

   https://localhost:7099/swagger

## Güvenlik

Kullanıcı şifreleri veritabanında açık şekilde
saklanmamaktadır. Hash ve Salt kullanılmıştır.

Kayıt olan kullanıcıya otomatik olarak User rolü verilir.
Admin rolü veritabanı üzerinden tanımlanabilir.

Şifre uzunluğu test kolaylığı için en az 5 karakter
olarak belirlenmiştir. Gerçek uygulamalarda daha uzun
ve güçlü şifreler kullanılmalıdır.

## Sonuç

Bu projeyi hazırlarken API geliştirme, veritabanı
bağlantısı, kullanıcı yetkilendirme ve Redis kullanımı
konularında uygulama yapma fırsatım oldu.

Projedeki işlemleri Swagger üzerinden test ettim.
