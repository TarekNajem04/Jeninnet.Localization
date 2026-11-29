<div dir="rtl">

# ملاحظات الإصدار (release notes)

هذه الصفحة سجل الإصدار الموجه للمستخدم. ويبقى <code dir="ltr">CHANGELOG.md</code> يوميات
التطوير؛ أما هذه الصفحة فتلخّص ما يحتويه الإصدار وما يجوز للمستهلك الاعتماد عليه.

## الحالة الحالية

**الإصدار المستقر: <code dir="ltr">1.0.0</code> (2026-11-28).** الحزم الأربع والأربعون مُصدَرة
معاً؛ وNuGet وGitHub Releases هما المصدر المعتمد للإصدار والملاحظات المنشورة.
و<code dir="ltr">1.0.0</code> هو أول عقد مستقر. وحزم المعاينة متروكة؛ ثبّت
<code dir="ltr">1.0.0</code> وراجع <code dir="ltr">CHANGELOG.md</code> قبل الترقية.

- [أحدث إصدار على GitHub](https://github.com/TarekNajem04/Jeninnet.Localization/releases)
- [حزم NuGet](https://www.nuget.org/packages/Jeninnet.Localization.Core)
- [دليل الترحيل](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md)

## 1.0.0 — أول إصدار مستقر (2026-11-28)

<code dir="ltr">1.0.0</code> هو أول عقد مستقر ولا يضيف نطاق ميزات جديداً. يحذف أعضاء الكتابة
الخام الستة من <code dir="ltr">ILocalizationResourceSet</code>
(<code dir="ltr">Add</code>/<code dir="ltr">Update</code>/<code dir="ltr">Delete</code>، بإدخال
واحد وقابل للتعداد). وعقد مجموعة الموارد للقراءة فقط؛ وتمر كل كتابة عبر
<code dir="ltr">IResourceAdminStore</code> مع التحقق والإبلاغ عن التعارضات والتدقيق والتاريخ.
ويحتوي السطح المستقر على **صفر** أعضاء <code dir="ltr">[Obsolete]</code> عامة.

### ما تم شحنه

- **44 حزمة** بإصدار واحد: 42 حزمة عابرة للمنصات، إضافة إلى تكاملي مضيفي MAUI وWinUI،
  وكلها مبنية من الكود نفسه لـ <code dir="ltr">net10.0</code> (LTS) و
  <code dir="ltr">net11.0</code> (STS).
- سطح المزوّدين والتبادل والترجمة والتكاملات والمحللات والمولّد والأدوات كاملاً كما في
  [خريطة الحزم](../appendix/02-package-map.md)؛ ولم تُحذف أي حزمة.
- حزمة اكتشاف واحدة <code dir="ltr">Jeninnet.Localization</code> تشير إلى
  <code dir="ltr">Abstractions</code> و<code dir="ltr">Core</code> و
  <code dir="ltr">Storage</code>؛ وقاعدة المزوّد الواحد ما زالت سارية.

### العقد المستقر

- خطوط أساس الواجهة الأربعة والأربعون الملتزم بها هي بوابة الإصدار. وتغيير أي توقيع عام حدث
  مُراجَع يتطلب تحديث خط الأساس وملاحظة ترحيل ومراجعة رسم الحزم.
- إصدارات التصحيح متوافقة مع الإصدارات السابقة. والتغيير العام الكاسر يتطلب قرار إصدار رئيسي
  وفق [سياسة التوافق](07-compatibility-and-versions.md).
- خط أساس المحللات صفر الرسائل، والبناء يعامل التحذيرات كأخطاء، وبوابات المحلل والنمط والتنسيق
  تعمل عند مستوى info.

### التحقق

- بناء الحلين بـ **0 تحذير / 0 خطأ**. اختبارات المكتبة: **2,123 ناجحاً / 6 متجاوزاً** لكل إطار؛
  وتكاملات المضيفين: **3 ناجحة / 1 متجاوز**.
- خطوط أساس الواجهة: **44/44** متطابقة؛ وأعضاء CRUD الخام المحذوفة هي التغيير العام الكاسر
  الوحيد منذ <code dir="ltr">preview.3</code>.
- التحقق من الحزم: **44 <code dir="ltr">.nupkg</code> و42 <code dir="ltr">.snupkg</code>**؛
  ومجموعة المستهلك تنجح **11/11** لكل إطار من الموجز المحزوم، ومسارات الكونسول وASP.NET Core
  والمنصات تمر.
- Native AOT: نُشر <code dir="ltr">win-x64</code> وعمل على الهدفين؛ وAOT على Linux هو بوابة CI.
  وSQLite متحقَّق في مجموعة ما بعد الإزالة؛ أما تشغيلات SQL Server وMySQL وPostgreSQL بعد
  الإزالة فموسومة كغير متحقَّقة في هذه البيئة، بينما كانت تشغيلات
  <code dir="ltr">preview.3</code> خضراء.
- أُعيد تحديث أدلة الأداء في 2026-11-28؛ ولم ينحدر أي مسار فوق غلاف ضجيج التشغيل. ومراجعة
  الأمان: صفر حزم ضعيفة أو مهجورة، وصفر تنبيهات مفتوحة في Dependabot وفحص الكود وفحص الأسرار
  والإرشادات.
- الوثائق: 1,043 رابطاً نسبياً عبر 172 مستنداً، وبوابتا النص العربي وادعاءات README خضراوان،
  ويُبنى DocFX بلا تحذيرات. وتُثبت عينة تفويض الإدارة سلوك الفشل المغلق بالاستجابتين 401 و403.
- تحديث خدمة قبل النشر: انتقل <code dir="ltr">Microsoft.WindowsAppSDK</code> من
  <code dir="ltr">1.8.260529003</code> إلى <code dir="ltr">1.8.260921001</code> ضمن خط 1.8 نفسه،
  وأُعيد تشغيل مصفوفة CI الكاملة وبروفة الإصدار المستقر على الشجرة النهائية. وتُقلّم شجرة النشر
  مجموعة الأحمال المثبّتة، وتولّد SBOM بصيغة SPDX من مجلد الحزم المحزوم النظيف، وتسجّل حزم
  المعاينة كحزم متروكة لصالح <code dir="ltr">1.0.0</code>.

### الترقية من 1.0.0-preview.3

- **التغيير العام الكاسر الوحيد:** أعضاء الكتابة الخام الستة لمجموعة الموارد اختفت. استبدل البذر
  والاختبارات وكود الإدارة بـ <code dir="ltr">IResourceAdminStore</code> (أو
  <code dir="ltr">ResourceSynchronizer</code> للبذر المجمّع). وجدول الاستبدال في
  [دليل الترحيل](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md).
- **لا يلزم أي تغيير مصدري آخر.** سطح واجهة <code dir="ltr">preview.3</code> محفوظ فيما عدا ذلك؛
  ثبّت إصدار حزمة <code dir="ltr">1.0.0</code> وأعد البناء.
- **لا تخلط حزم المعاينة والمستقرة** في استعادة واحدة. امسح ذاكرة الحزم المؤقتة أو استخدم مجلد
  حزم جديداً بعد الترقية.

### الدعم

<code dir="ltr">1.0.0</code> هو خط الإصدار المستقر المدعوم حالياً؛ وحزم المعاينة متروكة. وتُبلَّغ
الثغرات الأمنية عبر GitHub Security Advisories. والأطر المدعومة وأهداف الاستجابة وفرز المشكلات
وعملية إصدار التصحيحات مسجّلة في [الإصدارات والدعم](07-compatibility-and-versions.md) و
[<code dir="ltr">SECURITY.md</code>](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/.github/SECURITY.md).

## 1.0.0-preview.3 — مرشّح التثبيت

لا يضيف هذا الإصدار واجهة عامة جديدة. بل يجمّد السطح ويزيل مخاطر الإصدار قبل <code dir="ltr">1.0.0</code>.

- **تجميد الواجهة.** كانت خطوط الأساس الأربعة والأربعون متطابقة في المحتوى مع شجرة
  <code dir="ltr">preview.3</code>؛ وكانت أعضاء <code dir="ltr">[Obsolete]</code> الستة المتعمدة
  للـ CRUD الخام موجودة حينها. ويحذفها <code dir="ltr">1.0.0</code>؛ راجع القسم أعلاه. ولم يُقرّ
  <code dir="ltr">api-compat</code> إلا بإعادة التسمية المسجّلة أدناه.
- **بوابات المحللات والجودة.** حُلّت 21 رسالة IDE على مستوى info، وسجل رسائل المحللات صفر،
  ويفرض CI الآن تشخيصات النمط والمحللات على مستوى info. وبوابة Sonar خضراء وبتكرار جديد 0%.
- **حداثة التبعيات.** SonarAnalyzer 10.37 وWindows SDK BuildTools 10.0.28000 وتصحيح Npgsql 10.0.4
  داخل الخط وAvalonia 12.2.0. وخمس ترقيات كبرى مؤجلة بشروط خروج مسجّلة.
- **خدمة .NET 11.** SDK/runtime <code dir="ltr">11.0.100</code>/<code dir="ltr">11.0.0</code>
  وتوافق Roslyn <code dir="ltr">5.12</code> ودخان Native AOT أخضر على الهدفين
  (<code dir="ltr">win-x64</code>، و<code dir="ltr">linux-x64</code> في CI).
- **الأدلة.** تسجّل صفحة التوافق المصفوفة المتحقَّقة لنظام التشغيل × الإطار × AOT × المضيف ×
  قاعدة البيانات، بما فيها عمليات بحث حقيقية على SQL Server 2025 وMySQL 9 وPostgreSQL 17.
- **الأداء.** أعاد تحديث <code dir="ltr">2026-11-23</code> قياس كل مسار ساخن موثّق. وقد اكتُشف
  انحدار في إصابة المخزن المؤقت أحدثته إعادة هيكلة إزالة التكرار في هذا الإصدار وأُصلح: قيست
  إصابات المخزن المؤقت في الذاكرة عند <code dir="ltr">86–100 ns</code> قبل الإصلاح و
  <code dir="ltr">68–72 ns</code> بعده، عودة إلى نطاق
  <code dir="ltr">preview.2</code>. والظروف والنتائج مسجّلة في
  [أدلة الأداء](../04-operations/07-performance-evidence.md).
- **سلسلة التوريد.** يُرفق كل إصدار SBOM بصيغة SPDX 2.2 مولَّداً من الحزم المحزومة، وإثبات منشأ
  بناء من GitHub. والحزم غير موقّعة بشهادة؛ وسلسلة التحقق وقرار التوقيع المؤجل موثّقان في
  [الأمان](../04-operations/02-security.md).

### الترقية من 1.0.0-preview.2

- **كاسر (نطاق المعاينة):** أصبح <code dir="ltr">ProviderFeature</code> هو
  <code dir="ltr">ProviderFeatures</code>. حدّث مراجع النوع؛ وأسماء الأعضاء وقيمها لم تتغيّر.
- **إضافي:** خيارات المزوّدين ترث الآن القاعدة المشتركة المجردة
  <code dir="ltr">TranslationProviderOptions</code>. واستخدام الخصائص الحالي متوافق مع المصدر،
  ويستمر ربط الإعدادات في العمل.
- **السلوك:** لم يتغيّر أي بحث أو ارتداد أو تنسيق أو اختيار مزوّد. والمجموعة الكاملة
  (2139 ناجحاً / 1 متجاوزاً لكل إطار مع تشغيل خدمات قواعد البيانات) هي الدليل.
- **الحزم:** ثبّت <code dir="ltr">1.0.0-preview.3</code>؛ ويبقى
  <code dir="ltr">1.0.0-preview.2</code> متاحاً كمعاينة سابقة.

## 1.0.0-preview.2 — عمق المنظومة

- **44 حزمة**، بإضافة حزمة الاكتشاف <code dir="ltr">Jeninnet.Localization</code> ومزوّدي INI وTOML
  ومزوّد DeepL للترجمة الآلية وعقد TMS المحايد مع موصّلي Crowdin وWeblate ومزوّد التركيب
  ومغلّفات التخزين المؤقت لمزوّدي الرسائل.
- **مصفوفة التشغيل:** <code dir="ltr">net10.0</code> (LTS) و<code dir="ltr">net11.0</code> (STS)
  من الكود نفسه؛ ويبقى MAUI على <code dir="ltr">net10.0</code> وWinUI على
  <code dir="ltr">net10.0-windows10.0.19041.0</code>.
- **الجودة:** قُبلت مديونية تكرار بنسبة 22.7% عند قطع المعاينة ثم أُزيلت بعدها؛ وبوابة Sonar خضراء
  على الفرع الرئيسي الحالي، وسجل رسائل المحللات أصبح إلزامياً في CI.

## 1.0.0-preview.1 — أول إصدار عام

يتضمن الإصدار الأول المكتبة الكاملة التي يصفها هذا الكتاب:

- **خط الأنابيب الأساسي والعقود** — <code dir="ltr">Jeninnet.Localization.Abstractions</code>
  و<code dir="ltr">Core</code> و<code dir="ltr">Storage</code>: مزوّدون مطابقون تماماً، وارتداد
  ثقافة بمالك واحد، وتنسيق، ودعم الجمع وICU، وجسر
  <code dir="ltr">IStringLocalizer</code> المسنود بالمخزن، والتسجيل.
- **مزوّدو الرسائل** — Memory وJSON وXML وResX وSatellite وPO/MO (Machine Object) وPseudo وSQL Server
  وPostgreSQL وMySQL وSQLite، ومخزن مجموعات موارد EF Core.
- **مزوّدو الترجمة** — Azure Translator v3 وGoogle Cloud Translation، مع التخزين المؤقت والتجميع
  والمسارد وذاكرة الترجمة والمرونة في جهة Azure.
- **تكاملات الإطار** — ثقافة مضيف Avalonia وMAUI وWinUI، وتعريب طلب ASP.NET Core، وتحقق MVC وتعريب العرض، وDataAnnotations، وBlazor
  (نطاق الدائرة والساكن)، وتسليم JavaScript، والتشخيص وفحوص الصحة.
- **التبادل** — صيغ CSV وPO وResX وXLIFF مع مفاتيح وحالات وملاحظات مترجم مشتركة.
- **الأدوات** — مولّد المفاتيح وقت الترجمة، ومحلل <code dir="ltr">JLNLOC001</code> وإصلاح
  الكود، وأداة التكافؤ <code dir="ltr">jeninnet-localization-keys</code>.
- **العينات وتطبيق المرجع** — تطبيق BookStore المرجعي عبر ستة مضيفات، والعينة الكلاسيكية بنمط
  <code dir="ltr">ResourceManager</code>.

جرد الحزم الكامل والتبعيات وإرشاد "أي حزمة أحتاج؟" في
[خريطة الحزم](../appendix/02-package-map.md).

## التثبيت

سير عمل النشر هو:

<div dir="ltr">

```powershell
dotnet add package Jeninnet.Localization.Core --version 1.0.0-preview.1
dotnet add package Jeninnet.Localization.Providers.Json --version 1.0.0-preview.1
```

</div>

للتطوير المحلي من الشجرة المصدرية، احزم الحل في الموجز المحلي وأضف
<code dir="ltr">--source</code>:

<div dir="ltr">

```powershell
dotnet pack Jeninnet.Localization.slnx -c Release
dotnet add package Jeninnet.Localization.Core --source ..\artifacts
```

</div>

توثّق ملفات README للحزم التسجيل والخيارات والسلوك لكل حزمة.
ويغطي [فصل التثبيت](../01-getting-started/02-installation.md) إعداد المشروع وأول تسجيل.

## الأطر والإصدارات المدعومة

- تستهدف مكتبات وقت التشغيل <code dir="ltr">net10.0</code> (LTS) و
  <code dir="ltr">net11.0</code> (STS) من الكود نفسه دون فروع شرطية لكل إطار؛ وإصدار لغة C# هو 15.0. (شحن
  <code dir="ltr">1.0.0-preview.1</code> مصفوفة <code dir="ltr">net8.0</code>/<code dir="ltr">net9.0</code>/<code dir="ltr">net10.0</code>؛
  وتقاعدت المصفوفة الثلاثية بعد نهاية دعم الإطارين الأقدم في نوفمبر 2026.)
- تستهدف أدوات Roslyn وقت البناء <code dir="ltr">netstandard2.0</code> لأنها تعمل في المترجم.
- تستهدف أداة التكافؤ <code dir="ltr">net10.0</code> وهي مغلّفة كأداة .NET.
- تحافظ تكاملات المضيفين على أهداف أحادية الإطار خاصة بها (MAUI <code dir="ltr">net10.0</code>، وWinUI
  <code dir="ltr">net10.0-windows10.0.19041.0</code>)؛ وتبقى العينات على <code dir="ltr">net10.0</code>.
- موقف AOT (Ahead-of-Time) والتقليص، بما فيه استبعاد EF Core وأسطح الانعكاس الموسومة، موثّق في
  [AOT والتقليص](../aot-and-trimming.md) و
  [الإصدارات والدعم](07-compatibility-and-versions.md).

## موقف التحقق

يخضع الإصدار لبوابة أدلة المستودع، لا لرقم إصدار:

- مجموعة الاختبارات الكاملة، بما فيها اختبارات البنية والعقود والمزوّدين والتكامل والتبادل
  والمحلل.
- 44 خط أساس عاماً للواجهة، وكلها ملتزمة به، واحد لكل تجميعة قابلة للتغليف.
- التحقق من الحزم وحل المستهلك، الذي يستعيد من الموجز المحزوم لا من مراجع المشروع.
- مستهلك اختبار الدخان Native AOT في CI.
- تطبيق المرجع عبر API وMVC وBlazor Server وWinForms وWPF وBlazor Hybrid.

تتغير الأعداد الدقيقة مع نمو المجموعة؛ و<code dir="ltr">CHANGELOG.md</code> ومشروع الاختبارات
هما مصدر الحقيقة.

## سياسة التغيير

<code dir="ltr">1.0.0</code> هو أول مجموعة حزم مستقرة. والسطح العام مجمّد: إصدار التصحيح متوافق
مع الإصدارات السابقة، والتغيير العام الكاسر يتطلب قرار إصدار رئيسي وتحديث خط الأساس وملاحظة
ترحيل ومراجعة رسم الحزم. ويُسجَّل كل تغيير عام مقصود في
<code dir="ltr">CHANGELOG.md</code>؛ وتفرض خطوط أساس الواجهة الملتزم بها العقد الموصوف في
[الإصدارات والدعم](07-compatibility-and-versions.md).

ويبقى تاريخ المعاينة أدناه. وكان <code dir="ltr">1.0.0-preview.1</code> أول مجموعة حزم منشورة،
لذا لا توجد حزمة Jeninnet سابقة للترقية منها؛ وحزم المعاينة متروكة لصالح
<code dir="ltr">1.0.0</code>.

## القيود المعروفة

الحدود التي يجب أن يقرأها المقيّم قبل اعتماد المكتبة مجموعة في
[القيود المعروفة](10-known-limitations.md). وهي خيارات تصميم متعمدة، لا قائمة
أخطاء.

## توثيق ذو صلة

- [التثبيت وأول تسجيل](../01-getting-started/02-installation.md)
- [الإصدارات والدعم](07-compatibility-and-versions.md)
- [القيود المعروفة](10-known-limitations.md)
- [خريطة الحزم](../appendix/02-package-map.md)
- [النشر](../04-operations/01-deployment.md)
- [دليل الترحيل](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/MIGRATION.md)
- [سجل تغييرات المستودع](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/CHANGELOG.md)
- [README المستودع](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/README.md)

## الترخيص

MIT — راجع [LICENSE](https://github.com/TarekNajem04/Jeninnet.Localization/blob/main/LICENSE).

</div>
