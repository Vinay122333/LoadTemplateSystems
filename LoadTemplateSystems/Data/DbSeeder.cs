using LoadTemplateSystems.Models;

namespace LoadTemplateSystems.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.SKUs.Any()) return;

           
            var skus = new List<SKU>
            {
                new SKU { Code = "1001", Name = "Dairy Milk 1L" },
                new SKU { Code = "1002", Name = "Dairy Milk 2L" },
                new SKU { Code = "1003", Name = "Fresh Curd 1Kg" },
                new SKU { Code = "1004", Name = "Paneer 500g" },
                new SKU { Code = "1005", Name = "Butter 100g" },
                new SKU { Code = "1006", Name = "Ghee 500ml" },
                new SKU { Code = "1007", Name = "Flavored Milk 200ml" },
                new SKU { Code = "1008", Name = "Buttermilk 1L" },
                new SKU { Code = "1009", Name = "Cheese Slices Pack" },
                new SKU { Code = "1010", Name = "Yogurt Cup" }
            };

            db.SKUs.AddRange(skus);
            db.SaveChanges();

           
            var uoms = new List<SKUUOM>();
            foreach (var s in skus)
            {
                uoms.Add(new SKUUOM { SKUCode = s.Code, Code = "EA", Name = "Each" });
                uoms.Add(new SKUUOM { SKUCode = s.Code, Code = "CT", Name = "Carton" });
            }

            db.SKUUOMs.AddRange(uoms);
            db.SaveChanges();

            
            var t1 = new LoadTemplate { UID = "T001", TemplateName = "Daily Milk Route", TemplateDescription = "Morning milk delivery", ItemCount = 0 };
            var t2 = new LoadTemplate { UID = "T002", TemplateName = "Evening Route", TemplateDescription = "Evening supplies", ItemCount = 0 };
            var t3 = new LoadTemplate { UID = "T003", TemplateName = "Bakery Supply", TemplateDescription = "Cheese & Butter", ItemCount = 0 };

            db.LoadTemplates.AddRange(t1, t2, t3);
            db.SaveChanges();

           
            db.LoadTemplateLines.AddRange(
                new LoadTemplateLine { LoadTemplateUID = "T001", SKUCode = "1001", UOMCode = "EA", MonQty = 10, TueQty = 11, WedQty = 9, ThuQty = 10, FriQty = 8, SatQty = 12, SunQty = 14 },
                new LoadTemplateLine { LoadTemplateUID = "T001", SKUCode = "1002", UOMCode = "EA", MonQty = 8, TueQty = 7, WedQty = 6, ThuQty = 10, FriQty = 9, SatQty = 11, SunQty = 13 },

                new LoadTemplateLine { LoadTemplateUID = "T002", SKUCode = "1004", UOMCode = "EA", MonQty = 5, TueQty = 5, WedQty = 5, ThuQty = 6, FriQty = 6, SatQty = 7, SunQty = 7 },
                new LoadTemplateLine { LoadTemplateUID = "T002", SKUCode = "1006", UOMCode = "EA", MonQty = 2, TueQty = 2, WedQty = 3, ThuQty = 3, FriQty = 3, SatQty = 4, SunQty = 4 },

                new LoadTemplateLine { LoadTemplateUID = "T003", SKUCode = "1005", UOMCode = "EA", MonQty = 20, TueQty = 20, WedQty = 20, ThuQty = 22, FriQty = 22, SatQty = 25, SunQty = 25 }
            );

            db.SaveChanges();
        }
    }
}
