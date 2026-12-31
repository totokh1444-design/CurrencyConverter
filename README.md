# Currency Converter (C# Windows Forms, .NET Framework 4.7.2)
تسجيل الدخول: Admin / 123

## الأصناف
- DailyRates: أسعار يوم واحد (Encapsulation)
- IRateReader / JsonRateReader: قراءة JSON والتحقق منه (Interface)
- RateArchive: أرشيف الأيام. Converter: معادلة التحويل. Favorites: المفضلة
- PageForm (abstract) وترث منه: HomePage, RatesPage, ConvertPage, FavoritesPage, HistoryPage (Inheritance, Polymorphism)
- LoginForm, MainForm, Ui

## تراكيب البيانات
Dictionary للأسعار، SortedList للأرشيف، List<Tuple> للمفضلة ولنقاط الرسم.

الواجهات مبنية برمجياً داخل ملفات الأصناف (بدون Designer).

## حالات الاختبار
| الاختبار | المتوقع |
|---|---|
| Admin / 1234 | رفض ومسح كلمة المرور |
| ILS بتاريخ 2026-12-01 ثم 2026-12-05 | 3.2482 ثم 3.2839 |
| إضافة USD→ILS مرتين | صف واحد |
| تحليل ILS من 12-01 إلى 12-05 | 5 نقاط، أعلى 3.2904 |
| تسجيل الخروج | تُمسح المفضلة |

## المصادر
- https://learn.microsoft.com/dotnet/desktop/winforms/
- مساعدة الذكاء الاصطناعي Claude في كتابة الكود
