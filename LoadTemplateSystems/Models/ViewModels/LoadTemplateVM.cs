using System.Collections.Generic;

namespace LoadTemplateSystems.Models.ViewModels
{
    public class LoadTemplateVM
    {
        public string UID { get; set; } = "";
        public string TemplateName { get; set; } = "";
        public string TemplateDescription { get; set; } = "";

        // All lines (Edit page will display all lines; no paging here per your choice A)
        public List<LoadTemplateLineVM> Lines { get; set; } = new();

        // For Index display (total)
        public decimal ItemCount { get; set; } = 0m;
    }
}
