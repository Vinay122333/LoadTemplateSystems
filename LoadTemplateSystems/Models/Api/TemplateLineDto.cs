namespace LoadTemplateSystems.Models.Api
{
    public class TemplateLineDto
    {
        public string UID { get; set; } = "";
        public string SKUCode { get; set; } = "";
        public string SKUName { get; set; } = "";
        public string UOMCode { get; set; } = "";
        public int MonQty { get; set; }
        public int TueQty { get; set; }
        public int WedQty { get; set; }
        public int ThuQty { get; set; }
        public int FriQty { get; set; }
        public int SatQty { get; set; }
        public int SunQty { get; set; }
    }

    public class AddTemplateLinesRequest
    {
        public List<string> SKUCodes { get; set; } = new();
    }

    public class UpdateTemplateLineRequest
    {
        public string UID { get; set; } = "";
        public string UOMCode { get; set; } = "";
        public int MonQty { get; set; }
        public int TueQty { get; set; }
        public int WedQty { get; set; }
        public int ThuQty { get; set; }
        public int FriQty { get; set; }
        public int SatQty { get; set; }
        public int SunQty { get; set; }
    }
}
