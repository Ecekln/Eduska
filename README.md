# Eduşka — Online Eğitim Platformu

ASP.NET Core MVC ve Razor ile hazırlanmış İleri Web Programlama dönem projesi.

## Çalıştırma
.NET 9 SDK gerekir. Bu klasörde terminal açın:

```powershell
dotnet restore
dotnet run --urls http://localhost:5180
```

Tarayıcı: http://localhost:5180

## Bu haftanın isterleri
- HomeController: Index, About
- CoursesController: Index, Details
- StudentController: Dashboard, MyCourses
- Altı Razor sayfası; kurs listeleri foreach ile C# modelinden üretilir.
- Mobil menü, responsive CSS, kurs arama ve kategori filtreleme.

## Yapı
Controllers isteği alır, Models veriyi tanımlar, Views HTML ve Razor ile sayfayı üretir.
CourseCatalog şimdilik bellekte örnek veri sağlar. Öğrenci paneli örnektir; giriş, kayıt,
ders izleme ve kalıcı ilerleme henüz uygulanmamıştır.
Sonraki haftalarda veritabanı ve kullanıcı rolleri eklenebilir.

## Kontrol adresleri
/, /Home/About, /Courses, /Courses/Details/1, /Student/Dashboard, /Student/MyCourses

## Ekip olarak calisma

Repoyu klonladiktan sonra proje klasorunde yukaridaki calistirma komutlarini uygulayin.
Her gelistirme icin ayri branch acin:

```powershell
git switch main
git pull
git switch -c feature/yeni-ozellik
```

Degisiklikleri kontrol edip kaydedin:

```powershell
dotnet build
git add .
git commit -m "Yeni ozellik eklendi"
git push -u origin feature/yeni-ozellik
```

GitHub uzerinden main dalina bir Pull Request acin. Bir ekip arkadasi
inceledikten sonra birlestirin. bin/ ve obj/ klasorleri Git'e eklenmez.
