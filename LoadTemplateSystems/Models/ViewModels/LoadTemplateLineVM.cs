namespace LoadTemplateSystems.Models.ViewModels
{
    public class LoadTemplateLineVM
    {
        public string UID { get; set; } = "";
        public string SKUCode { get; set; } = "";
        public string SKUName { get; set; } = "";
        public string UOMCode { get; set; } = "";
        public string UOMName { get; set; } = "";

        public decimal MonQty { get; set; } = 0m;
        public decimal TueQty { get; set; } = 0m;
        public decimal WedQty { get; set; } = 0m;
        public decimal ThuQty { get; set; } = 0m;
        public decimal FriQty { get; set; } = 0m;
        public decimal SatQty { get; set; } = 0m;
        public decimal SunQty { get; set; } = 0m;
    }
}
