/*using LoadTemplateSystems.Data;
using LoadTemplateSystems.Models;
using LoadTemplateSystems.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoadTemplateSystems.Controllers
{
    public class LoadTemplatesController : Controller
    {
        private readonly AppDbContext _db;

        public LoadTemplatesController(AppDbContext db)
        {
            _db = db;
        }

        // INDEX PAGE
        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 5;

            var query = _db.LoadTemplates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.TemplateName.Contains(search));

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var templates = await query
                .OrderBy(t => t.TemplateName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            foreach (var t in templates)
            {
                // Decimal → Integer Fix
                var totalQty = await _db.LoadTemplateLines
                    .Where(l => l.LoadTemplateUID == t.UID)
                    .SumAsync(l =>
                        l.MonQty + l.TueQty + l.WedQty +
                        l.ThuQty + l.FriQty + l.SatQty + l.SunQty
                    );

                t.ItemCount = (int)totalQty; // Always integer
            }

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(templates);
        }

        // CREATE PAGE
        public IActionResult Create()
        {
            return View(new LoadTemplateVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoadTemplateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var template = new LoadTemplate
            {
                UID = Guid.NewGuid().ToString("N"),
                TemplateName = vm.TemplateName,
                TemplateDescription = vm.TemplateDescription
            };

            _db.LoadTemplates.Add(template);
            await _db.SaveChangesAsync();

            return RedirectToAction("Edit", new { uid = template.UID });
        }

        // CANCEL EDIT (Back button logic)
        public async Task<IActionResult> CancelEdit(string uid)
        {
            if (uid == null)
                return RedirectToAction("Index");

            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == uid);
            if (template == null)
                return RedirectToAction("Index");

            bool hasItems = await _db.LoadTemplateLines.AnyAsync(l => l.LoadTemplateUID == uid);

            if (!hasItems)
            {
                var lines = _db.LoadTemplateLines.Where(l => l.LoadTemplateUID == uid);
                _db.LoadTemplateLines.RemoveRange(lines);
                _db.LoadTemplates.Remove(template);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // EDIT PAGE
        public async Task<IActionResult> Edit(string uid)
        {
            if (string.IsNullOrWhiteSpace(uid))
                return RedirectToAction("Index");

            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == uid);
            if (template == null)
                return NotFound();

            var lines = await _db.LoadTemplateLines
                .Where(l => l.LoadTemplateUID == uid)
                .ToListAsync();

            var skus = await _db.SKUs.ToListAsync();
            var uoms = await _db.SKUUOMs.ToListAsync();

            var vm = new LoadTemplateVM
            {
                UID = template.UID,
                TemplateName = template.TemplateName,
                TemplateDescription = template.TemplateDescription,
                Lines = lines.Select(l => new LoadTemplateLineVM
                {
                    UID = l.UID,
                    SKUCode = l.SKUCode,
                    SKUName = skus.FirstOrDefault(s => s.Code == l.SKUCode)?.Name ?? "",
                    UOMCode = l.UOMCode,
                    MonQty = (int)l.MonQty,
                    TueQty = (int)l.TueQty,
                    WedQty = (int)l.WedQty,
                    ThuQty = (int)l.ThuQty,
                    FriQty = (int)l.FriQty,
                    SatQty = (int)l.SatQty,
                    SunQty = (int)l.SunQty
                }).ToList()
            };

            ViewBag.SkuList = skus;
            ViewBag.UomList = uoms;

            return View(vm);
        }

        // SAVE CHANGES
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(LoadTemplateVM vm, string submit)
        {
            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == vm.UID);

            if (template == null)
            {
                template = new LoadTemplate
                {
                    UID = vm.UID ?? Guid.NewGuid().ToString("N")
                };
                _db.LoadTemplates.Add(template);
            }

            template.TemplateName = vm.TemplateName;
            template.TemplateDescription = vm.TemplateDescription;
            await _db.SaveChangesAsync();

            if (submit == "SaveHeader")
                return RedirectToAction("Index");

            if (submit == "SaveLines")
            {
                foreach (var lineVm in vm.Lines)
                {
                    var dbLine = await _db.LoadTemplateLines
                        .FirstOrDefaultAsync(l => l.UID == lineVm.UID);

                    if (dbLine != null)
                    {
                        dbLine.UOMCode = lineVm.UOMCode;
                        dbLine.MonQty = lineVm.MonQty;
                        dbLine.TueQty = lineVm.TueQty;
                        dbLine.WedQty = lineVm.WedQty;
                        dbLine.ThuQty = lineVm.ThuQty;
                        dbLine.FriQty = lineVm.FriQty;
                        dbLine.SatQty = lineVm.SatQty;
                        dbLine.SunQty = lineVm.SunQty;
                    }
                }

                await _db.SaveChangesAsync();
            }

            if (submit == "AddProducts")
            {
                var skuCodes = Request.Form["skuCodes"].ToArray();

                foreach (var code in skuCodes)
                {
                    if (!_db.LoadTemplateLines.Any(l => l.LoadTemplateUID == template.UID && l.SKUCode == code))
                    {
                        string defaultUom = await _db.SKUUOMs
                            .Where(u => u.SKUCode == code)
                            .Select(u => u.Code)
                            .FirstOrDefaultAsync() ?? "EA";

                        _db.LoadTemplateLines.Add(new LoadTemplateLine
                        {
                            UID = Guid.NewGuid().ToString("N"),
                            LoadTemplateUID = template.UID,
                            SKUCode = code,
                            UOMCode = defaultUom
                        });
                    }
                }

                await _db.SaveChangesAsync();
            }

            if (submit == "DeleteLines")
            {
                var selected = Request.Form["selectedLineUids"].ToArray();
                var toDelete = _db.LoadTemplateLines.Where(l => selected.Contains(l.UID));

                _db.LoadTemplateLines.RemoveRange(toDelete);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Edit", new { uid = template.UID });
        }

        // DELETE TEMPLATE
        [HttpPost]
        public async Task<IActionResult> DeleteTemplate(string uid)
        {
            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == uid);
            if (template == null)
                return RedirectToAction("Index");

            var lines = _db.LoadTemplateLines.Where(l => l.LoadTemplateUID == uid);
            _db.LoadTemplateLines.RemoveRange(lines);

            _db.LoadTemplates.Remove(template);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
} */

using LoadTemplateSystems.Data;
using LoadTemplateSystems.Models;
using LoadTemplateSystems.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoadTemplateSystems.Controllers
{
    public class LoadTemplatesController : Controller
    {
        private readonly AppDbContext _db;

        public LoadTemplatesController(AppDbContext db)
        {
            _db = db;
        }

        // -----------------------------------------
        // INDEX WITH PAGINATION
        // -----------------------------------------
        public async Task<IActionResult> Index(string search, int page = 1)
        {
            int pageSize = 5;

            var query = _db.LoadTemplates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(x => x.TemplateName.Contains(search));

            int total = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.TemplateName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            foreach (var t in items)
            {
                t.ItemCount = await _db.LoadTemplateLines
                    .Where(l => l.LoadTemplateUID == t.UID)
                    .SumAsync(l => l.MonQty + l.TueQty + l.WedQty +
                                   l.ThuQty + l.FriQty + l.SatQty + l.SunQty);
            }

            ViewBag.Page = page;
            ViewBag.Search = search;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            return View(items);
        }

        // -----------------------------------------
        // CREATE TEMPLATE
        // -----------------------------------------
        public IActionResult Create()
        {
            return View(new LoadTemplateVM());
        }

        [HttpPost]
        public async Task<IActionResult> Create(LoadTemplateVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var template = new LoadTemplate
            {
                UID = Guid.NewGuid().ToString("N"),
                TemplateName = vm.TemplateName,
                TemplateDescription = vm.TemplateDescription
            };

            _db.LoadTemplates.Add(template);
            await _db.SaveChangesAsync();

            return RedirectToAction("Edit", new { uid = template.UID });
        }

        // -----------------------------------------
        // EDIT TEMPLATE PAGE (GET)
        // -----------------------------------------
        public async Task<IActionResult> Edit(string uid)
        {
            if (uid == null) return RedirectToAction("Index");

            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == uid);
            if (template == null) return NotFound();

            var lines = await _db.LoadTemplateLines
                .Where(l => l.LoadTemplateUID == uid)
                .ToListAsync();

            var skus = await _db.SKUs.ToListAsync();
            var uoms = await _db.SKUUOMs.ToListAsync();

            var vm = new LoadTemplateVM
            {
                UID = template.UID,
                TemplateName = template.TemplateName,
                TemplateDescription = template.TemplateDescription,
                Lines = lines.Select(l => new LoadTemplateLineVM
                {
                    UID = l.UID,
                    SKUCode = l.SKUCode,
                    SKUName = skus.FirstOrDefault(s => s.Code == l.SKUCode)?.Name ?? "",
                    UOMCode = l.UOMCode,
                    UOMName = uoms.FirstOrDefault(u => u.SKUCode == l.SKUCode && u.Code == l.UOMCode)?.Name ?? "",
                    MonQty = l.MonQty,
                    TueQty = l.TueQty,
                    WedQty = l.WedQty,
                    ThuQty = l.ThuQty,
                    FriQty = l.FriQty,
                    SatQty = l.SatQty,
                    SunQty = l.SunQty
                }).ToList()
            };

            ViewBag.SkuList = skus;
            ViewBag.UomList = uoms;

            return View(vm);
        }

        // -----------------------------------------
        // EDIT TEMPLATE POST
        // -----------------------------------------
        [HttpPost]
        public async Task<IActionResult> Edit(LoadTemplateVM vm, string submit)
        {
            var template = await _db.LoadTemplates.FirstOrDefaultAsync(t => t.UID == vm.UID);

            if (template == null)
            {
                template = new LoadTemplate
                {
                    UID = vm.UID,
                    TemplateName = vm.TemplateName,
                    TemplateDescription = vm.TemplateDescription
                };
                _db.LoadTemplates.Add(template);
            }
            else
            {
                template.TemplateName = vm.TemplateName;
                template.TemplateDescription = vm.TemplateDescription;
            }

            await _db.SaveChangesAsync();

            // Save Lines
            if (submit == "SaveLines")
            {
                foreach (var lineVm in vm.Lines)
                {
                    var dbLine = await _db.LoadTemplateLines
                        .FirstOrDefaultAsync(l => l.UID == lineVm.UID);

                    if (dbLine != null)
                    {
                        dbLine.UOMCode = lineVm.UOMCode;
                        dbLine.MonQty = lineVm.MonQty;
                        dbLine.TueQty = lineVm.TueQty;
                        dbLine.WedQty = lineVm.WedQty;
                        dbLine.ThuQty = lineVm.ThuQty;
                        dbLine.FriQty = lineVm.FriQty;
                        dbLine.SatQty = lineVm.SatQty;
                        dbLine.SunQty = lineVm.SunQty;
                    }
                }
                await _db.SaveChangesAsync();
            }

            // Delete Lines
            if (submit == "DeleteLines")
            {
                var selected = Request.Form["selectedLineUids"].ToList();
                var toDelete = _db.LoadTemplateLines.Where(l => selected.Contains(l.UID));
                _db.LoadTemplateLines.RemoveRange(toDelete);
                await _db.SaveChangesAsync();
            }

            // Add Products
            if (submit == "AddProducts")
            {
                var skuCodes = Request.Form["skuCodes"].ToList();
                foreach (var code in skuCodes)
                {
                    if (!_db.LoadTemplateLines.Any(l => l.LoadTemplateUID == vm.UID && l.SKUCode == code))
                    {
                        var defaultUom = await _db.SKUUOMs
                            .Where(u => u.SKUCode == code)
                            .Select(u => u.Code)
                            .FirstOrDefaultAsync() ?? "EA";

                        _db.LoadTemplateLines.Add(new LoadTemplateLine
                        {
                            UID = Guid.NewGuid().ToString("N"),
                            LoadTemplateUID = vm.UID,
                            SKUCode = code,
                            UOMCode = defaultUom
                        });
                    }
                }
                await _db.SaveChangesAsync();
            }

            return RedirectToAction("Edit", new { uid = vm.UID });
        }


        // ---------------------------------------------------
        // DELETE TEMPLATE (GET) — FIX FOR 404
        // ---------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> Delete(string uid)
        {
            if (uid == null) return RedirectToAction("Index");

            var template = await _db.LoadTemplates.FirstOrDefaultAsync(x => x.UID == uid);
            if (template == null) return NotFound();

            // delete children
            var lines = _db.LoadTemplateLines.Where(l => l.LoadTemplateUID == uid);
            _db.LoadTemplateLines.RemoveRange(lines);
            _db.LoadTemplates.Remove(template);

            await _db.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        [HttpGet]
public IActionResult CancelEdit(string uid)
{
    // If user cancels an empty new template, delete it
    if (!string.IsNullOrEmpty(uid))
    {
        var template = _db.LoadTemplates.FirstOrDefault(t => t.UID == uid);
        if (template != null)
        {
            // If the user created a blank new template and left
            var hasLines = _db.LoadTemplateLines.Any(l => l.LoadTemplateUID == uid);
            if (!hasLines)
            {
                // delete orphan template
                _db.LoadTemplates.Remove(template);
                _db.SaveChanges();
            }
        }
    }

    return RedirectToAction("Index");
}

    }
}

