using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class PatientReportViewModel
    {
        public List<PatientMaster>? Patients { get; set; }
        public List<AllState>? States { get; set; }
        public List<AllCity>? Cities { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public string? SearchName { get; set; }
        public string? SearchPhone { get; set; }
        public string? SearchState { get; set; }
        public string? SearchCity { get; set; }
        public string? SearchPin { get; set; }
        public string? SearchEmail { get; set; }
        public string? SearchStatus { get; set; }
        public string? SearchRating { get; set; }
    }
}