# دفترچه تلفن حامیران — نسخه مودال و AJAX

این بسته فقط فایل‌های بخش PhoneBookHamiran را شامل می‌شود. مسیرها نسبت به ریشه پروژه ASP.NET Core هستند. فایل‌های هم‌نام را جایگزین و فایل‌های جدید را اضافه کنید. پروژه .NET Core 2.1، EF Core و DbContext فعلی شما حفظ می‌شود. از SQL دستی استفاده نشده است.

## ترتیب فایل‌ها و رفتار

1. Models/PhoneBookHamiranEntry.cs: نگاشت به TM_PhoneBookEntry و ConcurrencyCheck روی Version؛ کلید اصلی رشته‌ای است.
2. Models/PhoneBookHamiranListViewModel.cs: شش فیلتر مستقل، Sort، Page، PageSize، TotalCount و ردیف‌های صفحه. این کلاس جدول نیست.
3. Models/PhoneBookHamiranEditViewModel.cs: فیلدهای مجاز ویرایش شماره‌ها، Id و Version. نام و واحد فقط نمایش داده می‌شوند.
4. Controllers/PhoneBookHamiranController.cs: Index/Grid، فیلترها، مرتب‌سازی سفیدلیست‌شده، شمارش، صفحه‌بندی با Skip/Take، ثبت، ویرایش، حذف منطقی و کنترل نسخه؛ همه از EF استفاده می‌کنند.
5. Views/PhoneBookHamiran/Index.cshtml: قاب یکدست، AJAX با fetch، بارگذاری فرم‌های مودال، همگام‌سازی نشانی مرورگر، رفرش جدول بعد از ذخیره.
6. Views/PhoneBookHamiran/_Grid.cshtml: سرچ بالای تک‌تک ستون‌ها، سرستون مرتب‌شونده، منوی عملیات، صفحه‌بندی، هدر و ستون عملیات ثابت.
7. Views/PhoneBookHamiran/_CreateModal.cshtml، _EditModal.cshtml و _DeleteModal.cshtml: فرم‌های هم‌شکل که GET در مودال بارگیری و POST با AJAX ارسال می‌شوند. خطاهای اعتبارسنجی در همان مودال باقی می‌مانند.

## ادغام

- PhoneBookHamiranCreateViewModel، PhoneBookHamiranUser، PhoneBookHamiranUnit و PhoneBookHamiranDbContext فعلی شما حفظ شوند؛ Id واحد int و UnitId فرم int? باشد.
- Views/_ViewImports.cshtml باید `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` داشته باشد.
- Startup ثبت قبلی PhoneBookHamiranDbContext با UseSqlServer را نگه دارد.
- فایل Create.cshtml قدیمی برای مسیر مودال استفاده نمی‌شود؛ می‌توانید آن را کنار بگذارید. GET Create حالا PartialView برمی‌گرداند.
- برای شروع صفحه /PhoneBookHamiran را باز کنید. ثبت با دکمه بالا، ویرایش و حذف از منوی عملیات هر سطر باز می‌شوند.

## آزمایش

1. روی سرستون یک‌بار برای صعودی و دوباره برای نزولی کلیک کنید؛ نشان ↑/↓ تغییر کند.
2. برای تولید چند صفحه، اندازه صفحه ۱۰ را انتخاب کنید؛ اول/قبلی/بعدی/آخر را با فیلتر فعال تست کنید.
3. در هر ستون جستجو تایپ کنید؛ پس از مکث کوتاه، فقط جدول تغییر کند. چند فیلتر همزمان AND هستند.
4. فرم ثبت، ویرایش و حذف را باز و ارسال کنید؛ نتیجه بدون بارگذاری کامل صفحه در جدول نمایان شود.
5. در دو پنجره یک رکورد را ویرایش کنید؛ ذخیره دوم باید خطای تغییر همزمان بدهد.

## حدود و نکات داده‌ای

- این طرح مانند کد فعلی شما Id رکورد دفترچه را مساوی Id کاربر می‌گذارد؛ برای هر کاربر فقط یک رکورد ممکن است، حتی اگر رکورد قبلی حذف منطقی شده باشد.
- جدول TM_AllJobs در اسکریپت SQL ارسالی PRIMARY KEY صریح ندارد؛ یکتایی Job_ID را در دیتابیس بررسی کنید.
- محدودسازی دسترسی به ثبت/ویرایش/حذف در این بسته اضافه نشده؛ برای انتشار تیمی نقش‌های مجاز را در پروژه تعیین کنید.
- به‌دلیل نبود SDK دات‌نت در محیط تهیه، Build واقعی انجام نشد؛ نحو JavaScript بررسی شد. در Visual Studio پروژه Build و اجرا شود.
