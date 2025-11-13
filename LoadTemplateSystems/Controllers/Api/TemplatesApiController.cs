using LoadTemplateSystems.Data;
using LoadTemplateSystems.Models;
using LoadTemplateSystems.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoadTemplateSystems.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class TemplatesApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TemplatesApiController(AppDbContext db) => _db = db;

        // GET: api/templates?page=1&pageSize=5&search=term
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _db.LoadTemplates.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t => t.TemplateName.Contains(search));

            var total = await query.CountAsync();

            var items = await query
                .OrderBy(t => t.TemplateName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = new List<TemplateListItemDto>();
            foreach (var t in items)
            {
                var totalQty = await _db.LoadTemplateLines
                    .Where(l => l.LoadTemplateUID == t.UID)
                    .SumAsync(l => l.MonQty + l.TueQty + l.WedQty + l.ThuQty + l.FriQty + l.SatQty + l.SunQty);

                var itemCount = await _db.LoadTemplateLines.CountAsync(l => l.LoadTemplateUID == t.UID);

                result.Add(new TemplateListItemDto
                {
                    UID = t.UID,
                    TemplateName = t.TemplateName,
                    TemplateDescription = t.TemplateDescription,
                    TotalQuantity = (int)totalQty,
                    ItemCount = itemCount
                });
            }

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = total,
                Data = result
            });
        }

        // GET api/templates/{uid}
        [HttpGet("{uid}")]
        public async Task<IActionResult> GetByUid(string uid)
        {
            var t = await _db.LoadTemplates.FirstOrDefaultAsync(x => x.UID == uid);
            if (t == null) return NotFound();

            var lines = await _db.LoadTemplateLines.Where(x => x.LoadTemplateUID == uid).ToListAsync();
            var skus = await _db.SKUs.ToListAsync();

            var dto = new TemplateDetailDto
            {
                UID = t.UID,
                TemplateName = t.TemplateName,
                TemplateDescription = t.TemplateDescription,
                Lines = lines.Select(l =>
                {
                    var sku = skus.FirstOrDefault(s => s.Code == l.SKUCode);
                    return new TemplateLineDto
                    {
                        UID = l.UID,
                        SKUCode = l.SKUCode,
                        SKUName = sku?.Name ?? "",
                        UOMCode = l.UOMCode,
                        MonQty = (int)l.MonQty,
                        TueQty = (int)l.TueQty,
                        WedQty = (int)l.WedQty,
                        ThuQty = (int)l.ThuQty,
                        FriQty = (int)l.FriQty,
                        SatQty = (int)l.SatQty,
                        SunQty = (int)l.SunQty
                    };
                }).ToList()
            };

            return Ok(dto);
        }

        // POST api/templates
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTemplateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.TemplateName))
                return BadRequest("TemplateName is required.");

            var t = new LoadTemplate
            {
                UID = Guid.NewGuid().ToString("N"),
                TemplateName = req.TemplateName,
                TemplateDescription = req.TemplateDescription ?? ""
            };

            _db.LoadTemplates.Add(t);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByUid), new { uid = t.UID }, new { t.UID });
        }

        // PUT api/templates/{uid}
        [HttpPut("{uid}")]
        public async Task<IActionResult> UpdateHeader(string uid, [FromBody] UpdateTemplateRequest req)
        {
            var t = await _db.LoadTemplates.FirstOrDefaultAsync(x => x.UID == uid);
            if (t == null) return NotFound();

            t.TemplateName = req.TemplateName ?? t.TemplateName;
            t.TemplateDescription = req.TemplateDescription ?? t.TemplateDescription;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/templates/{uid}
        [HttpDelete("{uid}")]
        public async Task<IActionResult> DeleteTemplate(string uid)
        {
            var t = await _db.LoadTemplates.FirstOrDefaultAsync(x => x.UID == uid);
            if (t == null) return NotFound();

            var lines = _db.LoadTemplateLines.Where(l => l.LoadTemplateUID == uid);
            _db.LoadTemplateLines.RemoveRange(lines);
            _db.LoadTemplates.Remove(t);

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // POST api/templates/{uid}/lines  - add SKUs
        [HttpPost("{uid}/lines")]
        public async Task<IActionResult> AddLines(string uid, [FromBody] AddTemplateLinesRequest req)
        {
            if (req == null || req.SKUCodes == null || req.SKUCodes.Count == 0)
                return BadRequest("SKUCodes required.");

            var t = await _db.LoadTemplates.FirstOrDefaultAsync(x => x.UID == uid);
            if (t == null) return NotFound();

            var added = new List<string>();
            foreach (var code in req.SKUCodes.Distinct())
            {
                if (await _db.LoadTemplateLines.AnyAsync(x => x.LoadTemplateUID == uid && x.SKUCode == code))
                    continue;

                var defaultUom = await _db.SKUUOMs.Where(u => u.SKUCode == code).Select(u => u.Code).FirstOrDefaultAsync() ?? "EA";

                _db.LoadTemplateLines.Add(new LoadTemplateLine
                {
                    UID = Guid.NewGuid().ToString("N"),
                    LoadTemplateUID = uid,
                    SKUCode = code,
                    UOMCode = defaultUom,
                    MonQty = 0,
                    TueQty = 0,
                    WedQty = 0,
                    ThuQty = 0,
                    FriQty = 0,
                    SatQty = 0,
                    SunQty = 0
                });
                added.Add(code);
            }

            await _db.SaveChangesAsync();
            return Ok(new { Added = added });
        }

        // PUT api/templates/{uid}/lines/{lineUid} - update single line qty/UOM
        [HttpPut("{uid}/lines/{lineUid}")]
        public async Task<IActionResult> UpdateLine(string uid, string lineUid, [FromBody] UpdateTemplateLineRequest req)
        {
            var line = await _db.LoadTemplateLines.FirstOrDefaultAsync(l => l.UID == lineUid && l.LoadTemplateUID == uid);
            if (line == null) return NotFound();

            line.UOMCode = req.UOMCode ?? line.UOMCode;
            line.MonQty = req.MonQty;
            line.TueQty = req.TueQty;
            line.WedQty = req.WedQty;
            line.ThuQty = req.ThuQty;
            line.FriQty = req.FriQty;
            line.SatQty = req.SatQty;
            line.SunQty = req.SunQty;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/templates/{uid}/lines/{lineUid}
        [HttpDelete("{uid}/lines/{lineUid}")]
        public async Task<IActionResult> DeleteLine(string uid, string lineUid)
        {
            var line = await _db.LoadTemplateLines.FirstOrDefaultAsync(l => l.UID == lineUid && l.LoadTemplateUID == uid);
            if (line == null) return NotFound();

            _db.LoadTemplateLines.Remove(line);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
