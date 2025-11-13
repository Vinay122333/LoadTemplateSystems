namespace LoadTemplateSystems.Models
{
    public class LoadTemplate
    {
        public int Id { get; set; }
        public string UID { get; set; } = Guid.NewGuid().ToString("N");
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";
        public decimal ItemCount { get; set; }
    }
}
