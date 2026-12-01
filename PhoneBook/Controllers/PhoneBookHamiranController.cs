using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Controllers
{
    public class PhoneBookHamiranController : Controller
    {
        private readonly PhoneBookHamiranDbContext _db;
        public PhoneBookHamiranController(PhoneBookHamiranDbContext db) { _db = db; }

        // ۱. صفحه اصلی و پاسخ AJAX هر دو از یک پرس وجوی EF استفاده می کنند.
        [HttpGet]
        public async Task<IActionResult> Index(PhoneBookHamiranListViewModel filter)
        { return View(await ListAsync(filter)); }

        [HttpGet]
        public async Task<IActionResult> Grid(PhoneBookHamiranListViewModel filter)
        { return PartialView("_Grid", await ListAsync(filter)); }

        private async Task<PhoneBookHamiranListViewModel> ListAsync(PhoneBookHamiranListViewModel f, bool export = false, string[] ids = null)
        {
            f.PageSize = new[] { 10, 20, 50, 100 }.Contains(f.PageSize) ? f.PageSize : 20;
            f.Page = Math.Max(1, f.Page);
            IQueryable<PhoneBookHamiranEntry> q = _db.Entries.AsNoTracking().Where(x => !x.IsDeleted);
            if (export && ids != null && ids.Length > 0) q = q.Where(x => ids.Contains(x.Id));
            else {
            // ۲. تمام فیلترها قبل از شمارش و صفحه بندی به SQL می رسند.
            if (!string.IsNullOrWhiteSpace(f.FirstName)) { var s = f.FirstName.Trim(); q = q.Where(x => x.FirstName.Contains(s)); }
            if (!string.IsNullOrWhiteSpace(f.LastName)) { var s = f.LastName.Trim(); q = q.Where(x => x.LastName.Contains(s)); }
            if (!string.IsNullOrWhiteSpace(f.Unit)) { var s = f.Unit.Trim(); q = q.Where(x => x.Unit.Contains(s)); }
            if (!string.IsNullOrWhiteSpace(f.InternalPhone)) { var s = f.InternalPhone.Trim(); q = q.Where(x => x.InternalPhone.Contains(s)); }
            if (!string.IsNullOrWhiteSpace(f.PhoneNumber)) { var s = f.PhoneNumber.Trim(); q = q.Where(x => x.PhoneNumber.Contains(s)); }
            if (!string.IsNullOrWhiteSpace(f.MobileNumber)) { var s = f.MobileNumber.Trim(); q = q.Where(x => x.MobileNumber.Contains(s)); }
            }
            f.TotalCount = await q.CountAsync();
            f.Page = Math.Min(f.Page, f.TotalPages);
            // ۳. کلیدهای Sort مجاز هستند؛ ترتیب دوم Id نتیجه را بین صفحات پایدار می کند.
            switch (f.Sort)
            {
                case "first_asc": q = q.OrderBy(x => x.FirstName).ThenBy(x => x.Id); break;
                case "first_desc": q = q.OrderByDescending(x => x.FirstName).ThenBy(x => x.Id); break;
                case "last_desc": q = q.OrderByDescending(x => x.LastName).ThenBy(x => x.Id); break;
                case "unit_asc": q = q.OrderBy(x => x.Unit).ThenBy(x => x.Id); break;
                case "unit_desc": q = q.OrderByDescending(x => x.Unit).ThenBy(x => x.Id); break;
                case "internal_asc": q = q.OrderBy(x => x.InternalPhone).ThenBy(x => x.Id); break;
                case "internal_desc": q = q.OrderByDescending(x => x.InternalPhone).ThenBy(x => x.Id); break;
                case "phone_asc": q = q.OrderBy(x => x.PhoneNumber).ThenBy(x => x.Id); break;
                case "phone_desc": q = q.OrderByDescending(x => x.PhoneNumber).ThenBy(x => x.Id); break;
                case "mobile_asc": q = q.OrderBy(x => x.MobileNumber).ThenBy(x => x.Id); break;
                case "mobile_desc": q = q.OrderByDescending(x => x.MobileNumber).ThenBy(x => x.Id); break;
                default: f.Sort = "last_asc"; q = q.OrderBy(x => x.LastName).ThenBy(x => x.Id); break;
            }
            f.Entries = export ? await q.ToListAsync() : await q.Skip((f.Page - 1) * f.PageSize).Take(f.PageSize).ToListAsync();
            return f;
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Export(PhoneBookHamiranListViewModel filter, string[] ids, string[] columns)
        {
            var keys = new[] { "first", "last", "unit", "internal", "phone", "mobile" };
            var headers = new[] { "نام", "نام خانوادگی", "واحد", "داخلی", "تلفن", "موبایل" };
            var indexes = Enumerable.Range(0, keys.Length).Where(i => columns != null && columns.Contains(keys[i])).ToArray();
            if (indexes.Length == 0) return BadRequest();
            var data = await ListAsync(filter, true, ids);
            using (var stream = new System.IO.MemoryStream())
            {
                using (var zip = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Create, true))
                {
                    Action<string,string> add = (name, text) => { using (var w = new System.IO.StreamWriter(zip.CreateEntry(name).Open())) w.Write(text); };
                    add("[Content_Types].xml", "<Types xmlns='http://schemas.openxmlformats.org/package/2006/content-types'><Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/><Default Extension='xml' ContentType='application/xml'/><Override PartName='/xl/workbook.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml'/><Override PartName='/xl/worksheets/sheet1.xml' ContentType='application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml'/></Types>");
                    add("_rels/.rels", "<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument' Target='xl/workbook.xml'/></Relationships>");
                    add("xl/workbook.xml", "<workbook xmlns='http://schemas.openxmlformats.org/spreadsheetml/2006/main' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships'><sheets><sheet name='دفترچه تلفن' sheetId='1' r:id='rId1'/></sheets></workbook>");
                    add("xl/_rels/workbook.xml.rels", "<Relationships xmlns='http://schemas.openxmlformats.org/package/2006/relationships'><Relationship Id='rId1' Type='http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet' Target='worksheets/sheet1.xml'/></Relationships>");
                    const string ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                    using (var w = System.Xml.XmlWriter.Create(zip.CreateEntry("xl/worksheets/sheet1.xml").Open(), new System.Xml.XmlWriterSettings { CloseOutput = true }))
                    {
                        w.WriteStartElement("worksheet", ns); w.WriteStartElement("sheetViews", ns); w.WriteStartElement("sheetView", ns); w.WriteAttributeString("workbookViewId", "0"); w.WriteAttributeString("rightToLeft", "1"); w.WriteEndElement(); w.WriteEndElement();
                        w.WriteStartElement("sheetData", ns);
                        Action<string[]> row = values => { w.WriteStartElement("row", ns); foreach (var i in indexes) { w.WriteStartElement("c", ns); w.WriteAttributeString("t", "inlineStr"); w.WriteStartElement("is", ns); w.WriteStartElement("t", ns); w.WriteString(values[i] ?? ""); w.WriteEndElement(); w.WriteEndElement(); w.WriteEndElement(); } w.WriteEndElement(); };
                        row(headers);
                        foreach (var e in data.Entries) row(new[] { e.FirstName, e.LastName, e.Unit, e.InternalPhone, e.PhoneNumber, e.MobileNumber });
                        w.WriteEndElement(); w.WriteEndElement();
                    }
                }
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "PhoneBook.xlsx");
            }
        }

        // ۴. GET ثبت: بدنه فرم در مودال باز می شود.
        [HttpGet]
        public async Task<IActionResult> Create()
        { await LoadOptionsAsync(); return PartialView("_CreateModal", new PhoneBookHamiranCreateViewModel()); }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhoneBookHamiranCreateViewModel model)
        {
            if (!ModelState.IsValid) return await CreateError(model);
            var user = await _db.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == model.UserId);
            var unit = await _db.Units.AsNoTracking().SingleOrDefaultAsync(x => x.Id == model.UnitId.Value);
            if (user == null || unit == null || string.IsNullOrWhiteSpace(user.FirstName) || string.IsNullOrWhiteSpace(user.LastName))
            { ModelState.AddModelError("", "شخص یا واحد معتبر نیست."); return await CreateError(model); }
            if (await _db.Entries.AnyAsync(x => x.Id == user.Id))
            { ModelState.AddModelError("", "این شخص قبلاً در دفترچه ثبت شده است."); return await CreateError(model); }
            var unitName = string.IsNullOrWhiteSpace(unit.Title) ? unit.FullName : unit.Title;
            var internalPhone = model.InternalPhone?.Trim();
            if (user.FirstName.Length > 100 || user.LastName.Length > 100 ||
                (unitName != null && unitName.Length > 150) || string.IsNullOrWhiteSpace(internalPhone) || internalPhone.Length > 20)
            { ModelState.AddModelError("", "نام، واحد یا شماره داخلی معتبر نیست."); return await CreateError(model); }
            _db.Entries.Add(new PhoneBookHamiranEntry
            {
                Id = user.Id, FirstName = user.FirstName, LastName = user.LastName,
                Unit = unitName, InternalPhone = internalPhone,
                PhoneNumber = model.PhoneNumber?.Trim(), MobileNumber = model.MobileNumber?.Trim(),
                IsDeleted = false, Version = 1, CreatedAt = DateTime.UtcNow, CreatedByUserId = null
            });
            await _db.SaveChangesAsync();
            return Json(new { ok = true });
        }

        // ۵. GET/POST ویرایش شماره ها با تشخیص تداخل نسخه.
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var e = await _db.Entries.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (e == null) return NotFound();
            return PartialView("_EditModal", new PhoneBookHamiranEditViewModel
            { Id=e.Id, Version=e.Version, FirstName=e.FirstName, LastName=e.LastName, Unit=e.Unit,
              InternalPhone=e.InternalPhone, PhoneNumber=e.PhoneNumber, MobileNumber=e.MobileNumber });
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PhoneBookHamiranEditViewModel model)
        {
            if (!ModelState.IsValid) { await FillEditLabels(model); return PartialView("_EditModal", model); }
            var e = await _db.Entries.SingleOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);
            if (e == null) return NotFound();
            var internalPhone = model.InternalPhone?.Trim();
            if (string.IsNullOrWhiteSpace(internalPhone))
            { ModelState.AddModelError("InternalPhone", "شماره داخلی الزامی است."); CopyLabels(model,e); return PartialView("_EditModal", model); }
            _db.Entry(e).Property(x => x.Version).OriginalValue = model.Version.Value;
            e.InternalPhone = internalPhone; e.PhoneNumber = model.PhoneNumber?.Trim(); e.MobileNumber = model.MobileNumber?.Trim();
            e.Version = model.Version.Value + 1;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            { ModelState.AddModelError("", "این رکورد تغییر کرده است؛ مودال را ببندید و دوباره باز کنید."); CopyLabels(model,e); return PartialView("_EditModal", model); }
            return Json(new { ok = true });
        }

        // ۶. تأیید حذف در مودال؛ رکورد فقط از لیست مخفی می شود.
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            var e = await _db.Entries.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (e == null) return NotFound();
            return PartialView("_DeleteModal", e);
        }
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id, long? version)
        {
            if (string.IsNullOrWhiteSpace(id) || !version.HasValue) return BadRequest();
            var e = await _db.Entries.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (e == null) return NotFound();
            _db.Entry(e).Property(x => x.Version).OriginalValue = version.Value;
            e.IsDeleted = true; e.Version = version.Value + 1;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            { return Json(new { ok = false, message = "رکورد تغییر کرده است؛ لیست را تازه کنید." }); }
            return Json(new { ok = true });
        }

        // ۷. پس از خطای ثبت باید گزینه های ViewBag برای همان فرم دوباره خوانده شوند.
        private async Task<IActionResult> CreateError(PhoneBookHamiranCreateViewModel model)
        { await LoadOptionsAsync(); return PartialView("_CreateModal", model); }
        private async Task LoadOptionsAsync()
        {
            ViewBag.Users = await _db.Users.AsNoTracking().Where(x => x.FirstName != null && x.LastName != null)
                .OrderBy(x => x.FirstName).ThenBy(x => x.LastName).ToListAsync();
            ViewBag.Units = await _db.Units.AsNoTracking().Where(x => x.Title != null || x.FullName != null)
                .OrderBy(x => x.Title).ToListAsync();
        }
        private async Task FillEditLabels(PhoneBookHamiranEditViewModel model)
        {
            var e = await _db.Entries.AsNoTracking().SingleOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);
            if (e != null) CopyLabels(model,e);
        }
        private static void CopyLabels(PhoneBookHamiranEditViewModel m, PhoneBookHamiranEntry e)
        { m.FirstName=e.FirstName; m.LastName=e.LastName; m.Unit=e.Unit; }
    }
}
