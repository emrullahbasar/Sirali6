🏁 Sıralı6 – ASP.NET Core ve Onion Architecture ile Geliştirilen Otomobil & Motor Sporları Blog Platformu

Sıralı6, ismini sıralı şekilde dizilmiş 6 adet silindir bulunan ve otomobil dünyasına büyük adımlar attıran sıralı 6 motor bloğundan almış, benim gibi petrol kafaların ortak bir çatı altında toplanıp kaliteli bilgiler edinebilecekleri bir platformdur. 
Otomobil kültürü ve motor sporlarına odaklanan; modern yazılım mimarileri kullanılarak geliştirilmiş, kullanıcı vitrin paneli ve yönetici (admin) paneli içeren tam kapsamlı bir blog ve içerik yönetim platformudur.

Proje, ASP.NET Core altyapısı ve Onion Architecture (Soğan Mimarisi) prensipleri esas alınarak inşa edilmiştir.
Amaç; sadece içerik yayınlayan bir blog değil, aynı zamanda kurumsal yazılım mimarisi, katmanlı yapı, API–UI entegrasyonu ve güvenlik konularını gerçek bir senaryo üzerinde uygulamaktır.

🎯 Projenin Amacı

Sıralı6 projesi ile hedeflenenler:

Kurumsal standartlarda temiz ve sürdürülebilir bir mimari kurmak

API, MVC ve veri katmanlarının birlikte nasıl çalıştığını uygulamalı olarak göstermek

Otomobil ve motor sporları odaklı dinamik, yönetilebilir bir içerik platformu geliştirmek

Gerçek hayatta kullanılabilir bir admin paneli oluşturmak

Bu proje, hem teknik yetkinlik göstergesi hem de geliştirilmeye açık bir temel olarak tasarlanmıştır.

🧱 Mimari Yapı ve Katmanlar

Projede Onion Architecture uygulanmış, bağımlılıklar merkeze doğru azaltılarak test edilebilir ve sürdürülebilir bir yapı oluşturulmuştur.

1️⃣ Domain Layer (Varlık Katmanı)

Blog, kategori, yazar, yorum vb. tüm entity sınıfları bu katmanda yer alır

Veritabanı tablolarının temel yapısı burada tanımlanmıştır

Hiçbir dış katmana bağımlılık bulunmaz

2️⃣ Application Layer (Uygulama Katmanı)

CQRS (Command / Query) yaklaşımı uygulanmıştır

MediatR ile katmanlar arası iletişim sağlanmıştır

İş kuralları ve uygulama mantığı bu katmanda toplanmıştır

FluentValidation ile doğrulama işlemleri merkezi hale getirilmiştir

3️⃣ Infrastructure Layer (Altyapı Katmanı)

Entity Framework Core ile veritabanı işlemleri gerçekleştirilmiştir

Repository Pattern kullanılarak veri erişimi soyutlanmıştır

JWT token üretimi ve güvenlik işlemleri bu katmanda yer alır

4️⃣ WebUI / Presentation Layer (Sunum Katmanı)

ASP.NET Core MVC ile geliştirilmiştir

Razor View, PartialView ve ViewComponent yapıları kullanılmıştır

Bootstrap 5 ile responsive ve modern bir arayüz oluşturulmuştur

Kullanıcıların blog yazılarını okuyabildiği vitrin alanı bu katmandadır

5️⃣ API Layer (Web API Katmanı)

RESTful API yapısı kullanılmıştır

Swagger ile uç noktalar dokümante edilmiştir

WebUI katmanı, verileri API üzerinden tüketmektedir

İleride mobil uygulama entegrasyonuna uygundur

6️⃣ DTO Layer (Veri Aktarım Katmanı)

Katmanlar arası veri transferi DTO’lar üzerinden sağlanır

AutoMapper ile Entity–DTO dönüşümleri otomatik hale getirilmiştir

Gereksiz veri taşınmasının önüne geçilmiştir

🔐 Kimlik Doğrulama ve Yetkilendirme

JWT (JSON Web Token) tabanlı kimlik doğrulama uygulanmıştır

Admin ve kullanıcı erişimleri rol bazlı olarak ayrılmıştır

Güvenli giriş, oturum ve yetkilendirme mekanizması kurulmuştur

⚙️ Kullanılan Teknolojiler ve Kütüphaneler
Kategori	Teknolojiler
🧩 Back-End	ASP.NET Core, MVC, Web API, Entity Framework Core
🧱 Mimari	Onion Architecture, CQRS, Repository Pattern
🔒 Güvenlik	JWT, FluentValidation
🧠 Veri Transferi	DTO, AutoMapper
🧪 Dokümantasyon	Swagger
🖥️ Front-End	HTML5, CSS3, Bootstrap 5, JavaScript
💾 Veritabanı	Microsoft SQL Server (MSSQL)
🖥️ Proje Bölümleri
👤 Vitrin (Kullanıcı Tarafı)

Blog yazılarını listeleme ve detay görüntüleme

Kategorilere göre filtreleme

Dinamik ve kullanıcı dostu arayüz

🧑‍💼 Yönetici Paneli (Admin)

Blog, kategori ve içerik yönetimi

CRUD işlemleri

Genişletilebilir ve modüler admin yapısı

🚀 Geliştirilebilir Alanlar

Yorum sistemi

SEO optimizasyonları

SignalR ile anlık bildirimler

Mobil uygulama entegrasyonu

📌 Sonuç

Sıralı6, sadece bir blog projesi değil;
aynı zamanda modern .NET mimarilerinin, temiz kod prensiplerinin ve kurumsal yazılım yaklaşımının uygulandığı bir örnek projedir.

“İyi yazılmış kod, sadece çalışan değil; sürdürülebilir ve geliştirilebilir olandır.”
