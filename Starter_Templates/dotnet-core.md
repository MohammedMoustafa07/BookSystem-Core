# قالب: .NET نظيف (Clean Architecture)

## أول أمر

```
dotnet new sln -n MyApp
dotnet new classlib -n MyApp.Domain -o src/MyApp.Domain -f net10.0
dotnet new classlib -n MyApp.Application -o src/MyApp.Application -f net10.0
dotnet new xunit -n MyApp.Domain.Tests -o tests/MyApp.Domain.Tests -f net10.0
dotnet sln add src/MyApp.Domain/MyApp.Domain.csproj src/MyApp.Application/MyApp.Application.csproj tests/MyApp.Domain.Tests/MyApp.Domain.Tests.csproj
dotnet add src/MyApp.Application/MyApp.Application.csproj reference src/MyApp.Domain/MyApp.Domain.csproj
dotnet add tests/MyApp.Domain.Tests/MyApp.Domain.Tests.csproj reference src/MyApp.Domain/MyApp.Domain.csproj
dotnet build
```

## الهيكل

```
src/
  MyApp.Domain/         القواعد نفسها: أنواع القيمة، الكيانات، الاستثناءات
  MyApp.Application/    حالات الاستخدام: تسعير، تجميع مستند، خدمات
tests/
  MyApp.Domain.Tests/   اختبارات وحدة على القواعد
.github/workflows/ci.yml
```

## قواعد القالب

- **الدومين مش بيعرف حاجة عن قاعدة البيانات.** مفيش `DbContext` ولا `HttpClient` جواه.
- **أنواع القيمة بتتحقق من نفسها.** زي `Money` و`Quantity`: أي قيمة غلط بترمي استثناء في لحظة الإنشاء.
- **العمليات الحسابية `checked`.** التجاوز يوقف بدل ما يلف بصمت.
- **التقريب مرة واحدة.** في آخر خطوة، مش في نص الحساب.
- **كل قاعدة ليها اختبار.** مش اختبار إن الكود بيشتغل، اختبار إن القاعدة متطبقة.

## مثال حقيقي

`BookSystem-Core` في نفس الحساب مبني بالقالب ده بالظبط: أنواع قيمة للفلوس والكمية والتكلفة، واختبارات على كل قاعدة.

https://github.com/MohammedMoustafa07/BookSystem-Core

## قبل النشر

- `dotnet build -c Release` بدون تحذيرات.
- `dotnet test -c Release` كله ناجح.
- الـCI أخضر على آخر كوميت، ومتأكد بنفسك من صفحة Actions.
