namespace JobMarketApp.Models
{
    public class AdzunaResponse
    {
        public List<AdzunaJobResult> Results { get; set; }
    }

    public class AdzunaJobResult
    {
        public string Title { get; set; }
        public AdzunaCompany Company { get; set; }
        public string? Description { get; set; }
        public string Full_Description { get; set; }
        public double? Salary_Min { get; set; }
        public double? Salary_Max { get; set; }
    }

    public class AdzunaCompany
    {
        public string Display_Name { get; set; }
    }
}
