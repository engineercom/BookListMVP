
1-Bağımlılık Akışı
Web  →  API  →  Application  →  Infrastructure  →  Domain

2- Katmanların Sorumlulukları
Web: Kullanıcı arayüzü ve kullanıcı deneyimi ile ilgilenir. API çağrılarını yapar ve sonuçları kullanıcıya sunar.
API: Web katmanından gelen istekleri alır, iş mantığını uygular ve sonuçları döner. Genellikle RESTful API'ler kullanılır.
Application: İş mantığını içerir ve API katmanına hizmet eder. Veritabanı işlemleri, iş kuralları ve diğer uygulama mantığını burada yönetir.
Infrastructure: Veritabanı erişimi, dosya sistemi, ağ iletişimi gibi düşük seviyeli işlemleri yönetir. Application katmanına hizmet eder.
Domain: Uygulamanın temel iş mantığını ve kurallarını içerir. Diğer katmanlardan bağımsızdır ve genellikle Entity, Value Object, Repository gibi kavramları içerir.
3- Katmanlar Arası İletişim
Web katmanı, API katmanına HTTP istekleri gönderir. 
API katmanı, Application katmanına iş mantığını uygulamak için çağrılar yapar. 
Application katmanı, Infrastructure katmanına veritabanı işlemleri veya diğer altyapı hizmetleri için çağrılar yapar.
Domain katmanı, Application katmanına iş mantığını sağlamak için kullanılır ve diğer katmanlardan bağımsızdır.
4- Bağımlılıkların Yönetimi
Bağımlılıkların yönetimi, genellikle Dependency Injection (DI) prensipleri kullanılarak yapılır.
Bu, katmanlar arasındaki bağımlılıkları azaltır ve test edilebilirliği artırır.
5- Test Edilebilirlik
Bu katmanlı mimari, her katmanın bağımsız olarak test edilebilmesini sağlar.
Web katmanı, kullanıcı arayüzü testleri için test edilebilir.
API katmanı, entegrasyon testleri için test edilebilir.
Application katmanı, birim testleri için test edilebilir.
Infrastructure katmanı, entegrasyon testleri için test edilebilir.
Domain katmanı, birim testleri için test edilebilir.
6- Esneklik ve Bakım Kolaylığı
Bu mimari, her katmanın bağımsız olarak geliştirilmesine ve değiştirilmesine olanak tanır.
Bu, uygulamanın esnekliğini artırır ve bakımını kolaylaştırır.
7- Performans
Bu mimari, her katmanın kendi sorumluluklarına odaklanmasını sağlar, bu da performansı artırabilir.
Ancak, katmanlar arasındaki iletişim maliyetini de göz önünde bulundurmak önemlidir.
8- Sonuç
Bu katmanlı mimari, uygulamanın modüler, test edilebilir ve bakım kolaylığı sağlayan bir yapıya sahip olmasını sağlar. Her katmanın kendi sorumluluklarına odaklanması, uygulamanın esnekliğini artırır ve performansını optimize eder. Bu mimari, büyük ve karmaşık uygulamalar için özellikle faydalıdır.

a-Dört katlı bir yapı oluşturulmuştur: Web, API, Application, Infrastructure ve Domain.
BookListSolution
│
├── BookList.API
├── BookList.Web (MVC)
├── BookList.Application
├── BookList.Infrastructure
└── BookList.Domain

1️ BookList.Domain

🎯 Sadece Entity class’ları

2 BookList.Application
İş kuralları + DTO + Interface
Mapping

Ortalama puan hesaplama

Filtreleme mantığı
3 BookList.Infrastructure
Veri erişim katmanı

İçerik:

Context/

AppDbContext

Repositories/

GenericRepository

BookRepository

Burada:

EF Core

DbSet’ler

Migration

Veritabanı ile konuşan katman 💾