namespace LoadTemplateSystems.Models.Api
{
    public class TemplateListItemDto
    {
        public string UID { get; set; } = "";
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";
        public int TotalQuantity { get; set; } = 0; // Mon..Sun sum as integer
        public int ItemCount { get; set; } = 0; // number of distinct SKUs
    }

    public class TemplateDetailDto
    {
        public string UID { get; set; } = "";
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";
        public List<TemplateLineDto> Lines { get; set; } = new();
    }

    public class CreateTemplateRequest
    {
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";
    }

    public class UpdateTemplateRequest
    {
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";
    }
}
