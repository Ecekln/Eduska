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

## 2. hafta isterleri
- ViewComponent: `StudyGoals` (ViewComponents/StudyGoalsViewComponent.cs).
  Öğrenci panelinde tüm hedefleri, eğitim detay sayfasında yalnızca o eğitimin hedeflerini gösterir.
- PartialView: `_CourseCard` (Ana sayfa, Eğitimler, Eğitimlerim) ve `_GoalItem` (hedef listeleri).
- Form ve veri aktarımı: /Student/NewGoal formu HtmlHelper'larla (`Html.BeginForm`, `LabelFor`,
  `DropDownListFor`, `TextBoxFor`, `TextAreaFor`, `ValidationMessageFor`) oluşturulur.
  Kaydedilen hedef /Student/Dashboard ve /Courses/Details/{id} sayfalarında görünür.
  Her hedef kartındaki "Düzenle" linki /Student/EditGoal/{id} formunu açar; NewGoal ve EditGoal
  aynı `_GoalForm` partial'ını kullanır.

## Veritabanı ve sunum

Çalışma hedeflerini ekleme, güncelleme ve silme işlemleri SQLite üzerinde çalışır. Uygulama ilk açılışta `App_Data/eduska.db` dosyasını oluşturur. Hedefler uygulama kapatılıp açıldığında da saklanır.

Uygulamayı çalıştırın ve [Öğrenci Paneli](http://localhost:5180/Student/Dashboard) sayfasını açın. Proje klasöründeki ikinci terminalde Python 3 ile şu izleyiciyi çalıştırın:

```powershell
python scripts/watch_goals.py
```

İzleyici aynı SQLite dosyasını salt okunur açar, `StudyGoals` tablosunu her saniye sorgular ve sonuç değiştiğinde yeni satırları yazdırır. Uygulama ve terminali yan yana açarak şunları gösterin:

1. **Hedef ekle** ile “Sunum hedefi” başlıklı, haftalık 3 saatlik bir hedef kaydedin. Terminalde yeni satırı ve kimliğini gösterin.
2. **Düzenle** ile haftalık süreyi 5 saate çıkarın. Terminalde aynı kimliğe sahip satırın güncellendiğini gösterin.
3. **Sil** düğmesine basıp onaylayın. Terminalde hedefin satırlardan çıktığını gösterin.

## Yapı
Controllers isteği alır, Models veriyi tanımlar, Views HTML ve Razor ile sayfayı üretir.
CourseCatalog şimdilik bellekte örnek veri sağlar. Öğrenci paneli örnektir; giriş, kayıt,
ders izleme ve kalıcı ilerleme henüz uygulanmamıştır.
Sonraki haftalarda kullanıcı rolleri eklenebilir.

## Kontrol adresleri
/, /Home/About, /Courses, /Courses/Details/1, /Student/Dashboard, /Student/MyCourses, /Student/NewGoal, /Student/EditGoal/{id}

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
