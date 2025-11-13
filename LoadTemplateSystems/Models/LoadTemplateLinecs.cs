namespace LoadTemplateSystems.Models
{
    public class LoadTemplateLine
    {
        public int Id { get; set; }
        public string UID { get; set; } = Guid.NewGuid().ToString("N");
        public string LoadTemplateUID { get; set; } = "";
        public string SKUCode { get; set; } = "";
        public string UOMCode { get; set; } = "EA";

        public decimal MonQty { get; set; }
        public decimal TueQty { get; set; }
        public decimal WedQty { get; set; }
        public decimal ThuQty { get; set; }
        public decimal FriQty { get; set; }
        public decimal SatQty { get; set; }
        public decimal SunQty { get; set; }
    }
}
