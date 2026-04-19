using dotnet_smrs_web_app.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ==========================
        // DbSets
        // ==========================
        public DbSet<UserMaster> UserMasters { get; set; }
        public DbSet<PatientMaster> PatientMasters { get; set; }
        public DbSet<AllCity> AllCities { get; set; }
        public DbSet<AllState> AllStates { get; set; }
        public DbSet<PinCode> PinCodes { get; set; }
        public DbSet<ItemMaster> ItemMasters { get; set; }
        public DbSet<OrderMaster> OrderMasters { get; set; } = null!;       
        public DbSet<OrderDetails> OrderDetails { get; set; } = null!;
        public DbSet<Unit> Units { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<DispatchedDetails> DispatchedDetails { get; set; }


        public DbSet<InvoiceMaster> InvoiceMasters { get; set; }
        
public DbSet<InvoiceDetails> InvoiceDetails { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ==========================
            // USER MASTER
            // ==========================
            modelBuilder.Entity<UserMaster>(entity =>
            {
                entity.ToTable("tbl_usermaster");
                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId).HasColumnName("userid");
                entity.Property(e => e.Name).HasColumnName("name").HasColumnType("nvarchar(200)");
                entity.Property(e => e.UserType).HasColumnName("usertype");
                entity.Property(e => e.PhNo).HasColumnName("phno");
                entity.Property(e => e.UName).HasColumnName("uname");
                entity.Property(e => e.Pwd).HasColumnName("pwd");
                entity.Property(e => e.CreatedOn).HasColumnName("CreatedOn");
                entity.Property(e => e.CreatedBy).HasColumnName("CreatedBy");
                entity.Property(e => e.ModifiedOn).HasColumnName("ModifiedOn");
                entity.Property(e => e.ModifiedBy).HasColumnName("ModifiedBy");

                entity.Property(e => e.IsDelete)
                      .HasColumnName("Isdelete")
                      .HasDefaultValue(false);
            });

            // ==========================
            // PATIENT / CUSTOMER MASTER
            // ==========================
            modelBuilder.Entity<PatientMaster>(entity =>
            {
                entity.ToTable("tbl_customer_mst");
                entity.HasKey(e => e.CustomerId);

                entity.Property(e => e.CustomerId).HasColumnName("CustomerId");

                entity.Property(e => e.Name)
                      .HasColumnName("Name")
                      .HasColumnType("nvarchar(200)");

                entity.Property(e => e.Phone)
                      .HasColumnName("Phone")
                      .HasColumnType("nvarchar(20)");

                entity.Property(e => e.Email)
                      .HasColumnName("Email")
                      .HasColumnType("nvarchar(200)");

                // ✅ STATE CODE (not name)
                entity.Property(e => e.State)
                      .HasColumnName("State")
                      .HasColumnType("nvarchar(20)");

                entity.Property(e => e.Pin)
                      .HasColumnName("Pin")
                      .HasColumnType("nvarchar(20)");

                entity.Property(e => e.City)
                      .HasColumnName("City")
                      .HasColumnType("nvarchar(200)");

                entity.Property(e => e.Address)
                      .HasColumnName("Address")
                      .HasColumnType("nvarchar(max)");

                entity.Property(e => e.UserName)
                      .HasColumnName("UserName")
                      .HasColumnType("nvarchar(100)");

                entity.Property(e => e.Password)
                      .HasColumnName("Password")
                      .HasColumnType("nvarchar(100)");

                entity.Property(e => e.Status)
                      .HasColumnName("Status")
                      .HasColumnType("nvarchar(50)");

                entity.Property(e => e.Rating)
                      .HasColumnName("Rating")
                      .HasColumnType("nvarchar(20)");

                entity.Property(e => e.CreationDate)
                      .HasColumnName("CreationDate");

                entity.Property(e => e.CreatedBy)
                      .HasColumnName("CreatedBy");

                entity.Property(e => e.UserType)
                      .HasColumnName("UserType")
                      .HasColumnType("nvarchar(10)");

                entity.Property(e => e.GSTNo)
                      .HasColumnName("GSTNo")
                      .HasColumnType("nvarchar(50)");

                entity.Property(e => e.postoffice)
                      .HasColumnName("postoffice")
                      .HasColumnType("nvarchar(200)");

                entity.Property(e => e.village)
                      .HasColumnName("village")
                      .HasColumnType("nvarchar(200)");

                entity.Property(e => e.AadhaarNo)
                      .HasColumnName("AadhaarNo")
                      .HasColumnType("nvarchar(20)");

                entity.Property(e => e.PanNo)
                      .HasColumnName("PanNo")
                      .HasColumnType("nvarchar(20)");
            });

            // ==========================
            // ITEM MASTER
            // ==========================
            modelBuilder.Entity<ItemMaster>(entity =>
            {
                entity.ToTable("tbl_Item_mst");
                entity.HasKey(e => e.Item_Id);

                entity.Property(e => e.Item_Id).HasColumnName("Item_Id");
                entity.Property(e => e.Category_Id).HasColumnName("Category_Id");
                entity.Property(e => e.Unit_Id).HasColumnName("Unit_Id");
                entity.Property(e => e.Item_Name).HasColumnName("Item_Name");
                entity.Property(e => e.Item_Desc).HasColumnName("Item_Desc");
                entity.Property(e => e.Item_Price).HasColumnName("Item_Price");
                entity.Property(e => e.Item_Creation_Date).HasColumnName("Item_Creation_Date");
                entity.Property(e => e.Item_CreatedBy).HasColumnName("Item_CreatedBy");
                entity.Property(e => e.Item_Modify_Date).HasColumnName("Item_Modify_Date");
                entity.Property(e => e.Item_Status).HasColumnName("Item_Status");
            });

            // ==========================
            // ALL STATES
            // ==========================
            modelBuilder.Entity<AllState>(entity =>
            {
                entity.ToTable("all_states");
                entity.HasKey(e => e.state_code);

                entity.Property(e => e.state_code).HasColumnName("state_code");
                entity.Property(e => e.state_name).HasColumnName("state_name");
                entity.Property(e => e.country_code).HasColumnName("country_code");
            });

            // ==========================
            // ALL CITIES
            // ==========================
            modelBuilder.Entity<AllCity>(entity =>
            {
                entity.ToTable("all_cities");
                entity.HasKey(e => e.city_code);

                entity.Property(e => e.city_code).HasColumnName("city_code");
                entity.Property(e => e.city_name).HasColumnName("city_name");
                entity.Property(e => e.state_code).HasColumnName("state_code");
            });

            // ==========================
            // PIN CODE
            // ==========================
            modelBuilder.Entity<PinCode>(entity =>
            {
                entity.ToTable("Pin$");
                entity.HasKey(e => e.Pincode);

                entity.Property(e => e.Pincode)
                      .HasColumnName("pincode")
                      .HasColumnType("float");

                entity.Property(e => e.OfficeName)
                      .HasColumnName("officename");
            });

            // ==========================
            // UNIT MASTER
            // ==========================
            modelBuilder.Entity<Unit>(entity =>
            {
                entity.ToTable("tbl_Unit_mst");
                entity.HasKey(e => e.Unit_id);

                entity.Property(e => e.Unit_id).HasColumnName("Unit_id");
                entity.Property(e => e.Unit_Name).HasColumnName("Unit_Name");
                entity.Property(e => e.Unit_CreationDate).HasColumnName("Unit_CreationDate");
                entity.Property(e => e.Unit_CreatedBy).HasColumnName("Unit_CreatedBy");
                entity.Property(e => e.Unit_Status).HasColumnName("Unit_Status");
            });

            // ==========================
            // CATEGORY MASTER
            // ==========================
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("tbl_Category_mst");
                entity.HasKey(e => e.Cat_Id);

                entity.Property(e => e.Cat_Id).HasColumnName("Cat_Id");
                entity.Property(e => e.Cat_Name).HasColumnName("Cat_Name");
                entity.Property(e => e.Creation_Date).HasColumnName("Creation_Date");
                entity.Property(e => e.Created_By).HasColumnName("Created_By");
                entity.Property(e => e.Status).HasColumnName("Status");
            });



            // ==========================
            // Order MASTER
            // ==========================

            modelBuilder.Entity<OrderMaster>(entity =>
            {
                  entity.ToTable("tbl_Order_mst");

                  entity.HasKey(e => e.Order_Id);

                  entity.Property(e => e.Order_Id).HasColumnName("Order_Id");
                  entity.Property(e => e.Order_Date).HasColumnName("Order_Date");
                  entity.Property(e => e.Customer_Id)
                         .HasColumnName("Customer_Id")
                         .HasColumnType("nvarchar(50)");

                  entity.Property(e => e.Order_Delete_Status).HasColumnName("Order_Delete_Status");
                  entity.Property(e => e.Order_Approve_Status).HasColumnName("Order_Approve_Status");
                  entity.Property(e => e.Customer_Type).HasColumnName("Customer_Type");
                  entity.Property(e => e.Order_CreatedBy).HasColumnName("Order_CreatedBy");
                  entity.Property(e => e.Remark).HasColumnName("Remark");
                  entity.Property(e => e.PaymentStatus).HasColumnName("PaymentStatus");
                  entity.Property(e => e.Order_Discount_Amt).HasColumnName("Order_Discount_Amt");
                  entity.Property(e => e.Order_Creation_Date).HasColumnName("Order_Creation_Date");
                  entity.Property(e => e.Shipping_Charges).HasColumnName("Shipping_Charges");
                  entity.Property(e => e.Gst_Type).HasColumnName("Gst_Type");
                  entity.Property(e => e.Payment_status).HasColumnName("Payment_status");
                  entity.Property(e => e.return_Status).HasColumnName("return_Status");
                  entity.Property(e => e.Status_Update_Date).HasColumnName("Status_Update_Date");
                  entity.Property(e => e.return_remark).HasColumnName("return_remark");
                  entity.Property(e => e.CancelStatus).HasColumnName("CancelStatus");
                  entity.Property(e => e.CancelReason).HasColumnName("CancelReason");
            });

            // ==========================
            // Keyless DTOs
            // ==========================
            modelBuilder.Entity<OrderMasterDto>().HasNoKey();
            modelBuilder.Entity<ItemDetailDto>().HasNoKey();
            modelBuilder.Entity<BankAccountDto>().HasNoKey();
            modelBuilder.Entity<AmountDto>().HasNoKey();
            modelBuilder.Entity<PaymentSearchRowDto>().HasNoKey();
            modelBuilder.Entity<InvoiceMasterPrintDto>().HasNoKey();
            modelBuilder.Entity<InvoiceDetailPrintDto>().HasNoKey();
            modelBuilder.Entity<InvoiceDropdownVM>().HasNoKey();



            // ==========================
            // Order Details
            // ==========================

            modelBuilder.Entity<OrderDetails>(entity =>
            {
            entity.ToTable("tbl_Order_Details");

            entity.HasKey(e => e.Order_Details_Id);

            entity.Property(e => e.Order_Details_Id).HasColumnName("Order_Details_Id");
            entity.Property(e => e.Order_Id).HasColumnName("Order_Id");
            entity.Property(e => e.Order_details_Date).HasColumnName("Order_details_Date");
            entity.Property(e => e.Item_Id).HasColumnName("Item_Id");
            entity.Property(e => e.Item_Quantity).HasColumnName("Item_Quantity");
            entity.Property(e => e.Item_Price).HasColumnName("Item_Price");
            entity.Property(e => e.Item_Prescription).HasColumnName("Item_Prescription");
            entity.Property(e => e.Item_Gst_Per).HasColumnName("Item_Gst_Per");
            entity.Property(e => e.Item_Igst_Per).HasColumnName("Item_Igst_Per");

            entity.Property(e => e.ptr).HasColumnName("ptr");
            entity.Property(e => e.cdper).HasColumnName("cdper");
            entity.Property(e => e.srate).HasColumnName("srate");
            entity.Property(e => e.value).HasColumnName("value");
            entity.Property(e => e.tdper).HasColumnName("tdper");
            entity.Property(e => e.salesvalue).HasColumnName("salesvalue");
            });


            // ==========================
            // DISPATCHED DETAILS
            // ==========================
            modelBuilder.Entity<DispatchedDetails>(entity =>
            {
            entity.ToTable("tbl_Dispatched_Details"); // ✅ REAL TABLE NAME
            entity.HasKey(e => e.D_Id);               // ✅ PRIMARY KEY

            entity.Property(e => e.D_Id).HasColumnName("D_Id");
            entity.Property(e => e.Order_Id).HasColumnName("Order_Id");
            entity.Property(e => e.D_Date).HasColumnName("D_Date");
            entity.Property(e => e.Creation_Date).HasColumnName("Creation_Date");

            entity.Property(e => e.Send_By)
                  .HasColumnName("Send_By")
                  .HasColumnType("nvarchar(100)");

            entity.Property(e => e.Sender_Name)
                  .HasColumnName("Sender_Name")
                  .HasColumnType("nvarchar(200)");

            entity.Property(e => e.consignment_No)
                  .HasColumnName("consignment_No")
                  .HasColumnType("nvarchar(100)");

            entity.Property(e => e.Sender_Url)
                  .HasColumnName("Sender_Url")
                  .HasColumnType("nvarchar(max)");

            entity.Property(e => e.Remark)
                  .HasColumnName("Remark")
                  .HasColumnType("nvarchar(max)");

            entity.Property(e => e.Created_by)
                  .HasColumnName("Created_by")
                  .HasColumnType("nvarchar(100)");
            });




            modelBuilder.Entity<InvoiceMaster>(entity =>
            {
            entity.ToTable("tbl_Invoice_mst");
            entity.HasKey(e => e.Inv_Id);
            });

            modelBuilder.Entity<InvoiceDetails>(entity =>
            {
            entity.ToTable("tbl_Invoice_details");
            entity.HasKey(e => e.Inv_Detail_Id);
            });

            

            base.OnModelCreating(modelBuilder);
        }
    }
}
