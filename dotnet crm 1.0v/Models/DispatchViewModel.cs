using dotnet_smrs_web_app.Models;

namespace dotnet_smrs_web_app.Models
{
    public class DispatchViewModel
    {
        public int? D_Id { get; set; }

        public string CustomerType { get; set; }

        public string Order_Id { get; set; }

        public DateTime D_Date { get; set; }

        public string Send_By { get; set; }
        public string Sender_Name { get; set; }
        public string consignment_No { get; set; }
        public string Sender_Url { get; set; }
        public string Remark { get; set; }

        public List<OrderMaster>? Orders { get; set; }
        public List<DispatchedDetails>? DispatchList { get; set; }
        public List<DispatchListItem>? DispatchListItems { get; set; }

        // Pagination properties
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; }
        public string SelectedCustomerType { get; set; }
    }

    public class DispatchListItem
    {
        public int D_Id { get; set; }
        public string Order_Id { get; set; }
        public string CustomerType { get; set; }
        public string Name { get; set; }
        public DateTime D_Date { get; set; }
        public string Send_By { get; set; }
        public string Sender_Name { get; set; }
        public string Sender_Url { get; set; }
        public string Consignment_No { get; set; }
        public string Remark { get; set; }
    }
}
