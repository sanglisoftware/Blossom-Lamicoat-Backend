using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<GalleryFilter> GalleryFilters { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Salary> Salaries { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<RoleMenuPermission> RoleMenuPermissions { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<ProductNutrition> ProductNutritions { get; set; }
        public DbSet<Shop> Shop { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<Enquiry> Enquiry { get; set; }
        public DbSet<Chemical> Chemical { get; set; }
        public DbSet<Grade> Grade { get; set; }
        public DbSet<Colour> Colour { get; set; }
        public DbSet<UnitOfMeasurement> UnitOfMeasurements { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Supplier> Supplier { get; set; }
        public DbSet<Gramage> Gramage { get; set; }
        public DbSet<Width> Width { get; set; }
        public DbSet<PVCproductList> PVCproductList { get; set; }
        public DbSet<FGramage> FGramage { get; set; }
        public DbSet<FproductList> FproductList { get; set; }
        public DbSet<Quality> Quality { get; set; }
        public DbSet<GSM> GSM { get; set; }
        public DbSet<FinalProduct> FinalProduct { get; set; }
        public DbSet<FormulaMaster> FormulaMaster { get; set; }
        public DbSet<FormulaChemicalTransaction> FormulaChemicalTransaction { get; set; }
        public DbSet<MixtureForm> MixtureForms { get; set; }
        public DbSet<InspectionForm> InspectionForms { get; set; }
        public DbSet<LaminationForm> LaminationForms { get; set; }
        public DbSet<ClothRollingForm> ClothRollingForms { get; set; }

        public DbSet<ChemicalInward> ChemicalInward { get; set; }
        public DbSet<PVCInward> PVCInward { get; set; }
        public DbSet<FabricInward> FabricInward { get; set; }
        public DbSet<ChemicalStockReturn> ChemicalStockReturns { get; set; }
        public DbSet<FabricStockReturn> FabricStockReturns { get; set; }
        public DbSet<SalesInvoice> SalesInvoices { get; set; }
        public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------------- NEWS ----------------
            modelBuilder.Entity<News>(entity =>
            {
                entity.ToTable("m_news");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Href).HasColumnName("href");
                entity.Property(e => e.Img).HasColumnName("img");
                entity.Property(e => e.Card).HasColumnName("card");
                entity.Property(e => e.Card2).HasColumnName("card2");
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Para).HasColumnName("para");
                entity.Property(e => e.Views).HasColumnName("views");
                entity.Property(e => e.Comment).HasColumnName("comment");
                entity.Property(e => e.Date).HasColumnName("date");
                entity.Property(e => e.Video).HasColumnName("video");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            // ---------------- SHOP ----------------
            modelBuilder.Entity<Shop>(entity =>
            {
                entity.ToTable("m_shop");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.Href).HasColumnName("href");
                entity.Property(e => e.Mobile).HasColumnName("mobile");
                entity.Property(e => e.Address).HasColumnName("address");
                entity.Property(e => e.Latitude).HasColumnName("latitude");
                entity.Property(e => e.Longitude).HasColumnName("longitude");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            // ---------------- PRODUCT NUTRITION ----------------
            modelBuilder.Entity<ProductNutrition>(entity =>
            {
                entity.ToTable("product_nutrition_transaction");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ProductId).HasColumnName("product_id");
                entity.Property(e => e.NutritionalValue).HasColumnName("nutritional_value");
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");
            });

            // ---------------- CATEGORY ----------------
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("m_category");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Name).HasColumnName("name");
                entity.Property(e => e.ImagePath).HasColumnName("image_path");
                entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            // ---------------- GALLERY ----------------
            modelBuilder.Entity<Gallery>(entity =>
            {
                entity.ToTable("m_gallery");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.Title).HasColumnName("title");
                entity.Property(e => e.FilterId).HasColumnName("filter_id");
                entity.Property(e => e.ImagePath).HasColumnName("image_path");
                entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");
                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity
                    .HasOne(e => e.GalleryFilter)
                    .WithMany()
                    .HasForeignKey(e => e.FilterId)
                    .HasConstraintName("FK_Gallery_Filter");
            });

            // ---------------- SLIDER ----------------
            modelBuilder.Entity<Slider>(entity =>
            {
                entity.ToTable("m_slider");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ImagePath).HasColumnName("image_path");
                entity.Property(e => e.SequenceNo).HasColumnName("sequence_no");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            // ---------------- USER ----------------
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("m_login");
                entity.HasKey(e => e.Username);
                entity.Property(e => e.Username).HasColumnName("username");
                entity.Property(e => e.Password).HasColumnName("password");
                entity.Property(e => e.Role).HasColumnName("role");
                entity.Property(e => e.LoginStatus).HasColumnName("login_status");
                entity.Property(e => e.LastLoginDate).HasColumnName("last_login_date");
            });

            // ---------------- SIZE ----------------
            modelBuilder.Entity<Size>(entity =>
            {
                entity.ToTable("m_size");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.SizeValue).HasColumnName("size");
            });

            // ---------------- ROLE ----------------
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("m_role");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.RoleValue).HasColumnName("name");
            });

            // ---------------- GALLERY FILTER ----------------
            modelBuilder.Entity<GalleryFilter>(entity =>
            {
                entity.ToTable("m_gallery_filter");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.FilterValue).HasColumnName("name");
            });

            // ---------------- PRODUCT ----------------
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("m_product");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100);
                entity.Property(e => e.CategoryId).HasColumnName("category_id");
                entity.Property(e => e.SizeId).HasColumnName("size_id");
                entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
                entity.Property(e => e.Gst).HasColumnName("gst").HasColumnType("decimal(10,2)");
                entity.Property(e => e.IsActive).HasColumnName("is_active");

                entity.HasOne<Category>().WithMany().HasForeignKey(e => e.CategoryId);

                entity.HasOne<Size>().WithMany().HasForeignKey(e => e.SizeId);
            });

            // ---------------- EMPLOYEE ----------------
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("m_employee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity
                    .Property(e => e.FirstName)
                    .HasColumnName("first_name")
                    .HasMaxLength(50)
                    .IsRequired();
                entity.Property(e => e.MiddleName).HasColumnName("middle_name").HasMaxLength(50);
                entity
                    .Property(e => e.LastName)
                    .HasColumnName("last_name")
                    .HasMaxLength(50)
                    .IsRequired();
                entity
                    .Property(e => e.Mobile)
                    .HasColumnName("mobile")
                    .HasMaxLength(15)
                    .IsRequired();
                entity.Property(e => e.DailySalary).HasColumnName("daily_salary").HasColumnType("decimal(18,2)");
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity
                    .Property(e => e.Username)
                    .HasColumnName("username")
                    .HasMaxLength(50)
                    .IsRequired();
                entity.Property(e => e.ActiveStatus).HasColumnName("active_status");
                entity.Property(e => e.Type).HasColumnName("type");
            });

            modelBuilder.Entity<Salary>(entity =>
            {
                entity.ToTable("m_salary");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
                entity.Property(e => e.Type).HasColumnName("type");
                entity.Property(e => e.Attendance).HasColumnName("attendance");
                entity.Property(e => e.ExtraHours).HasColumnName("extra_hours").HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalLate).HasColumnName("total_late").HasColumnType("decimal(10,2)");
                entity.Property(e => e.HalfDay).HasColumnName("half_day").HasColumnType("decimal(10,2)");
                entity.Property(e => e.TotalSalary).HasColumnName("total_salary").HasColumnType("decimal(18,2)");
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");

                entity.HasOne(e => e.Employee)
                    .WithMany()
                    .HasForeignKey(e => e.EmployeeId)
                    .HasConstraintName("FK_m_salary_m_employee");
            });

            // ---------------- MENU ----------------
            modelBuilder.Entity<Menu>(entity =>
            {
                entity.ToTable("m_menu");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ParentId).HasColumnName("parent_id");
                entity.Property(e => e.Icon).HasColumnName("icon").HasMaxLength(50);
                entity.Property(e => e.Pathname).HasColumnName("path_name").HasMaxLength(255);
                entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255);
                entity.Property(e => e.Sequence).HasColumnName("sequence").HasDefaultValue(0);
            });

            // ---------------- ROLE MENU PERMISSION ----------------
            modelBuilder.Entity<RoleMenuPermission>(entity =>
            {
                entity.ToTable("role_menu_permission_transaction");
                entity.HasKey(e => new { e.RoleId, e.MenuId });
                entity.Property(e => e.RoleId).HasColumnName("role_id");
                entity.Property(e => e.MenuId).HasColumnName("menu_id");
                entity
                    .Property(e => e.CreatePermission)
                    .HasColumnName("create_permission")
                    .HasDefaultValue(false);
                entity
                    .Property(e => e.UpdatePermission)
                    .HasColumnName("update_permission")
                    .HasDefaultValue(false);
                entity
                    .Property(e => e.DeletePermission)
                    .HasColumnName("delete_permission")
                    .HasDefaultValue(false);
            });

            modelBuilder.Entity<Enquiry>(entity =>
            {
                entity.ToTable("m_enquiry");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.Name).HasColumnName("Name").HasMaxLength(50).IsUnicode(true);

                entity
                    .Property(e => e.MobileNumber)
                    .HasColumnName("MobileNumber")
                    .HasMaxLength(13)
                    .IsUnicode(false);

                entity
                    .Property(e => e.Product)
                    .HasColumnName("Product")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity
                    .Property(e => e.PrimaryDiscussion)
                    .HasColumnName("PrimaryDiscussion")
                    .HasMaxLength(50)
                    .IsUnicode(true);

                entity.Property(e => e.status).HasColumnName("status");

                entity.Property(e => e.FollowupDate).HasColumnName("FollowupDate");

                entity
                    .Property(e => e.FeedBack)
                    .HasColumnName("FeedBack")
                    .HasMaxLength(50)
                    .IsUnicode(true);

                // This column exists in DB but is ignored in Entity
                entity.Ignore(e => e.EnquiryTakenBy);
            });

            modelBuilder.Entity<Chemical>(entity =>
            {
                entity.ToTable("m_chemical");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Type)
                    .HasColumnName("type")
                    .HasMaxLength(100)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Comment)
                    .HasColumnName("comment")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Grade>(entity =>
            {
                entity.ToTable("m_grade");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Colour>(entity =>
            {
                entity.ToTable("m_colour");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<UnitOfMeasurement>(entity =>
            {
                entity.ToTable("m_unit_of_measurement");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("m_customer");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Address)
                    .HasColumnName("address")
                    .HasMaxLength(255)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Mobile_No)
                    .HasColumnName("mobile_no")
                    .HasMaxLength(13)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(255)
                    .IsUnicode(true);

                entity
                    .Property(e => e.GST_No)
                    .HasColumnName("gst_no")
                    .HasMaxLength(15)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Supplier>(entity =>
            {
                entity.ToTable("m_supplier");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Address)
                    .HasColumnName("address")
                    .HasMaxLength(255)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Mobile_No)
                    .HasColumnName("mobile_no")
                    .HasMaxLength(13)
                    .IsUnicode(true);

                entity.Property(e => e.Pan).HasColumnName("pan").HasMaxLength(255).IsUnicode(true);

                entity
                    .Property(e => e.GST_No)
                    .HasColumnName("gst_no")
                    .HasMaxLength(15)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Gramage>(entity =>
            {
                entity.ToTable("m_gramage");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.GRM).HasColumnName("grm").HasMaxLength(200).IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<Width>(entity =>
            {
                entity.ToTable("m_width");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.GRM).HasColumnName("grm").HasMaxLength(200).IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<PVCproductList>(entity =>
            {
                entity.ToTable("m_pvcproducttable");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Comments)
                    .HasColumnName("comments")
                    .HasMaxLength(15)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<FGramage>(entity =>
            {
                entity.ToTable("m_fgramage");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.GRM).HasColumnName("grm").HasMaxLength(200).IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<FproductList>(entity =>
            {
                entity.ToTable("m_fproductlist");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200);

                entity
                    .Property(e => e.Comments)
                    .HasColumnName("comments")
                    .HasMaxLength(15)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");

            });

            modelBuilder.Entity<Quality>(entity =>
            {
                entity.ToTable("m_quality");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.Comments)
                    .HasColumnName("comments")
                    .HasMaxLength(15)
                    .IsUnicode(true);

                entity.Property(e => e.GSMGLMMasterId) .HasColumnName("gsmglm_master_id");

                entity.Property(e => e.ColourMasterId).HasColumnName("colour_master_id");
                
                entity.Property(e => e.IsActive).HasColumnName("is_active");

                   // Foreign Keys

                entity.HasOne(e => e.GSM).WithMany(s => s.gsmquality).HasForeignKey(e => e.GSMGLMMasterId);

                       entity.HasOne(e => e.Colour).WithMany(c => c.colourquality).HasForeignKey(e => e.ColourMasterId);
            });

            modelBuilder.Entity<GSM>(entity =>
            {
                entity.ToTable("m_gsm");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<FinalProduct>(entity =>
            {
                entity.ToTable("m_final_product");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.Final_Product)
                    .HasColumnName("final_product")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<FormulaMaster>(entity =>
            {
                entity.ToTable("m_formula_master");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity
                    .Property(e => e.FinalProductId)
                    .HasColumnName("final_product_id")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity
                    .Property(e => e.MixtureName)
                    .HasColumnName("mixture_name")
                    .HasMaxLength(200)
                    .IsUnicode(true);

                entity.Property(e => e.IsActive).HasColumnName("is_active");
            });

            modelBuilder.Entity<FormulaChemicalTransaction>(entity =>
            {
                entity.ToTable("m_formula_chemical_transaction");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.FormulaMasterId).HasColumnName("formula_master_id");

                entity.Property(e => e.ChemicalMasterId).HasColumnName("chemical_master_id");

                entity.Property(e => e.Qty).HasColumnName("qty");

                entity.Property(e => e.MixtureName)
                    .HasColumnName("mixture_name")
                    .HasMaxLength(200)
                    .IsUnicode(false);

                // Foreign Keys

                entity.HasOne(e => e.FormulaMaster).WithMany(f => f.formulaChemicalTransactions).HasForeignKey(e => e.FormulaMasterId);

                entity.HasOne(e => e.Chemical).WithMany(c => c.formulaChemicals).HasForeignKey(e => e.ChemicalMasterId);

            });

            modelBuilder.Entity<MixtureForm>(entity =>
            {
                entity.ToTable("m_mixtureform");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.FormulaMasterId).HasColumnName("formula_master_id");
                entity.Property(e => e.TotalMixture).HasColumnName("total_mixture");
                entity.Property(e => e.MixtureName)
                    .HasColumnName("mixture_name")
                    .HasMaxLength(200)
                    .IsUnicode(false);
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");

                entity
                    .HasOne(e => e.FormulaMaster)
                    .WithMany(f => f.MixtureForms)
                    .HasForeignKey(e => e.FormulaMasterId)
                    .HasConstraintName("FK_m_mixtureform_m_formula_master");
            });

            modelBuilder.Entity<SalesInvoice>(entity =>
            {
                entity.ToTable("m_sales_invoice"); entity.HasKey(x => x.Id);
                entity.Property(x => x.Id).HasColumnName("id").UseIdentityColumn(); entity.Property(x => x.InvoiceNo).HasColumnName("invoice_no");
                entity.Property(x => x.CustomerId).HasColumnName("customer_id"); entity.Property(x => x.InvoiceDate).HasColumnName("invoice_date"); entity.Property(x => x.TotalAmount).HasColumnName("total_amount").HasPrecision(18, 2);
                entity.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId);
            });
            modelBuilder.Entity<SalesInvoiceItem>(entity =>
            {
                entity.ToTable("m_sales_invoice_item"); entity.HasKey(x => x.Id); entity.Property(x => x.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(x => x.SalesInvoiceId).HasColumnName("sales_invoice_id"); entity.Property(x => x.InspectionFormId).HasColumnName("inspection_form_id");
                entity.Property(x => x.Mtr).HasColumnName("mtr").HasPrecision(18, 2); entity.Property(x => x.Rate).HasColumnName("rate").HasPrecision(18, 2); entity.Property(x => x.Amount).HasColumnName("amount").HasPrecision(18, 2);
                entity.HasOne(x => x.SalesInvoice).WithMany(x => x.Items).HasForeignKey(x => x.SalesInvoiceId); entity.HasOne(x => x.InspectionForm).WithMany().HasForeignKey(x => x.InspectionFormId);
            });

            modelBuilder.Entity<InspectionForm>(entity =>
            {
                entity.ToTable("m_inspectionform");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ManufacturedFabricProductId).HasColumnName("manufactured_fabric_product_id");
                entity.Property(e => e.LaminationFormId).HasColumnName("lamination_form_id");
                entity.Property(e => e.FinalProductId).HasColumnName("final_product_id");
                entity.Property(e => e.RollNo).HasColumnName("roll_no").HasMaxLength(100);
                entity.Property(e => e.RollType).HasColumnName("roll_type");
                entity.Property(e => e.GradeId).HasColumnName("grade_id");
                entity.Property(e => e.Mtr).HasColumnName("mtr").HasPrecision(18, 2);
                entity.Property(e => e.WastageMtr).HasColumnName("wastage_mtr").HasPrecision(18, 2);
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");

                entity.HasIndex(e => e.RollNo).IsUnique().HasFilter("[roll_no] IS NOT NULL");

                entity
                    .HasOne(e => e.ManufacturedFabricProduct)
                    .WithMany()
                    .HasForeignKey(e => e.ManufacturedFabricProductId)
                    .HasConstraintName("FK_m_inspectionform_m_fproductlist");

                entity
                    .HasOne(e => e.Grade)
                    .WithMany()
                    .HasForeignKey(e => e.GradeId)
                    .HasConstraintName("FK_m_inspectionform_m_grade");

                entity.HasOne(e => e.LaminationForm).WithMany()
                    .HasForeignKey(e => e.LaminationFormId)
                    .HasConstraintName("FK_m_inspectionform_m_laminationform");
                entity.HasOne(e => e.FinalProduct).WithMany()
                    .HasForeignKey(e => e.FinalProductId)
                    .HasConstraintName("FK_m_inspectionform_m_final_product");
            });

            modelBuilder.Entity<LaminationForm>(entity =>
            {
                entity.ToTable("m_laminationform");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.FinalProductId).HasColumnName("final_product_id");
                entity.Property(e => e.ClothRollingFormId).HasColumnName("cloth_roll_code_id");
                entity.Property(e => e.ClothRollBatchNo).HasColumnName("cloth_roll_batch_no");
                entity.Property(e => e.PVCMasterId).HasColumnName("pvc_master_id");
                entity.Property(e => e.PVCInwardId).HasColumnName("pvc_inward_id");
                entity.Property(e => e.PVCBatchNo).HasColumnName("pvc_batch_no");
                entity.Property(e => e.PVCQty).HasColumnName("pvc_qty");
                entity.Property(e => e.MixtureFormulaMasterId).HasColumnName("mixture_formula_master_id");
                entity.Property(e => e.MixtureQty).HasColumnName("mixture_qty");
                entity.Property(e => e.FinalProductQtyMtr).HasColumnName("final_product_qty_mtr");
                entity.Property(e => e.ChemicalId).HasColumnName("chemical_id");
                entity.Property(e => e.ChemicalQty).HasColumnName("chemical_qty");
                entity.Property(e => e.Bounding).HasColumnName("bounding");
                entity.Property(e => e.WorkerId).HasColumnName("worker_id");
                entity.Property(e => e.Temperature).HasColumnName("temperature");
                entity.Property(e => e.ProcessTime).HasColumnName("process_time");
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");

                entity
                    .HasOne(e => e.FinalProduct)
                    .WithMany()
                    .HasForeignKey(e => e.FinalProductId)
                    .HasConstraintName("FK_m_laminationform_m_final_product");

                entity
                    .HasOne(e => e.ClothRollingForm)
                    .WithMany()
                    .HasForeignKey(e => e.ClothRollingFormId)
                    .HasConstraintName("FK_m_laminationform_m_clothrollingform");

                entity
                    .HasOne(e => e.PVC)
                    .WithMany()
                    .HasForeignKey(e => e.PVCMasterId)
                    .HasConstraintName("FK_m_laminationform_m_pvcproducttable");

                entity
                    .HasOne(e => e.PVCInward)
                    .WithMany()
                    .HasForeignKey(e => e.PVCInwardId)
                    .HasConstraintName("FK_m_laminationform_m_pvc_inward");

                entity
                    .HasOne(e => e.MixtureFormulaMaster)
                    .WithMany()
                    .HasForeignKey(e => e.MixtureFormulaMasterId)
                    .HasConstraintName("FK_m_laminationform_m_formula_master");

                entity
                    .HasOne(e => e.Chemical)
                    .WithMany()
                    .HasForeignKey(e => e.ChemicalId)
                    .HasConstraintName("FK_m_laminationform_m_chemical");

                entity
                    .HasOne(e => e.Worker)
                    .WithMany()
                    .HasForeignKey(e => e.WorkerId)
                    .HasConstraintName("FK_m_laminationform_m_employee");
            });

            modelBuilder.Entity<ClothRollingForm>(entity =>
            {
                entity.ToTable("m_clothrollingform");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.FabricInwardId).HasColumnName("fabric_inward_id");
                entity.Property(e => e.RollNo).HasColumnName("roll_no").HasMaxLength(100);
                entity.Property(e => e.ProductName).HasColumnName("product_name");
                entity.Property(e => e.BatchNo)
                    .HasColumnName("batch_no")
                    .HasMaxLength(100);
                entity.Property(e => e.RollMtr).HasColumnName("roll_mtr").HasPrecision(18, 2);
                entity.Property(e => e.DefectMtr).HasColumnName("defect_mtr").HasPrecision(18, 2);
                entity.Property(e => e.CheckerName).HasColumnName("checker_name");
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.Property(e => e.CreatedDate).HasColumnName("created_date");
                entity.HasIndex(e => e.RollNo).IsUnique();
                entity.HasOne(e => e.FabricInward).WithMany().HasForeignKey(e => e.FabricInwardId);
            });
            

            modelBuilder.Entity<ChemicalInward>(entity =>
            {
                entity.ToTable("m_chemical_inword");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.ChemicalMasterId).HasColumnName("chemical_master_id");

                entity.Property(e => e.Qty).HasColumnName("qty");

                entity.Property(e => e.UnitOfMeasurementId).HasColumnName("unit_of_measurement_id");

                entity.Property(e => e.SupplierMasterId).HasColumnName("supplier_master_id");

                entity.Property(e => e.BatchNo)
                    .HasColumnName("batch_no")
                    .HasMaxLength(100);

                entity.Property(e => e.BillDate).HasColumnName("bill_date");

                entity.Property(e => e.ReceivedDate).HasColumnName("received_date");

                entity.Property(e => e.AttachedFile)
                    .HasColumnName("attached_file")
                    .HasMaxLength(500);

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                // Foreign Keys

                entity.HasOne(e => e.Supplier).WithMany(s => s.supplierInwards).HasForeignKey(e => e.SupplierMasterId);

                       entity.HasOne(e => e.Chemical).WithMany(c => c.chemicalInwards).HasForeignKey(e => e.ChemicalMasterId);

                entity.HasOne(e => e.UnitOfMeasurement)
                    .WithMany(u => u.ChemicalInwards)
                    .HasForeignKey(e => e.UnitOfMeasurementId)
                    .HasConstraintName("FK_m_chemical_inword_m_unit_of_measurement");

            });


            modelBuilder.Entity<ChemicalStockReturn>(entity =>
            {
                entity.ToTable("m_chemical_stock_return");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.ChemicalMasterId).HasColumnName("chemical_master_id");
                entity.Property(e => e.Qty).HasColumnName("qty");
                entity.Property(e => e.ReturnDate).HasColumnName("return_date");
                entity.Property(e => e.Remarks).HasColumnName("remarks").HasMaxLength(500);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.HasOne(e => e.Chemical)
                    .WithMany(e => e.StockReturns)
                    .HasForeignKey(e => e.ChemicalMasterId);
            });

            modelBuilder.Entity<FabricStockReturn>(entity =>
            {
                entity.ToTable("m_fabric_stock_return");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();
                entity.Property(e => e.FabricInwardId).HasColumnName("fabric_inward_id");
                entity.Property(e => e.QtyMtr).HasColumnName("qty_mtr");
                entity.Property(e => e.ReturnDate).HasColumnName("return_date");
                entity.Property(e => e.Remarks).HasColumnName("remarks").HasMaxLength(500);
                entity.Property(e => e.IsActive).HasColumnName("is_active");
                entity.HasOne(e => e.FabricInward).WithMany().HasForeignKey(e => e.FabricInwardId);
            });

              modelBuilder.Entity<PVCInward>(entity =>
            {
                entity.ToTable("m_pvc_inward");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.SupplierMasterId).HasColumnName("supplier_master_id");

                entity.Property(e => e.PVCMasterId).HasColumnName("pvc_master_id");

                entity.Property(e => e.New_RollNo).HasColumnName("new_rollno");

                entity.Property(e => e.BatchNo)
                    .HasColumnName("batch_no")
                    .HasMaxLength(100);

                entity.Property(e => e.Qty_kg).HasColumnName("qty_kg");

                entity.Property(e => e.Comments).HasColumnName("comments");

                entity.Property(e => e.GramageMasterId).HasColumnName("gramage_master_id");

                entity.Property(e => e.GramageName).HasColumnName("gramage_name");

                entity.Property(e => e.ColourMasterId).HasColumnName("colour_master_id");

                entity.Property(e => e.ColourName).HasColumnName("colour_name");

                entity.Property(e => e.BillDate).HasColumnName("bill_date");

                entity.Property(e => e.ReceivedDate).HasColumnName("received_date");

                entity.Property(e => e.AttachedFile)
                    .HasColumnName("attached_file")
                    .HasMaxLength(500);

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                // Foreign Keys

                entity.HasOne(e => e.Supplier).WithMany(s => s.supplierPVCInwards).HasForeignKey(e => e.SupplierMasterId);

                entity.HasOne(e => e.PVC).WithMany(c => c.pvcInwards).HasForeignKey(e => e.PVCMasterId);

            });


             modelBuilder.Entity<FabricInward>(entity =>
            {
                entity.ToTable("m_fabric_inward");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id").UseIdentityColumn();

                entity.Property(e => e.SupplierMasterId).HasColumnName("supplier_master_id");

                entity.Property(e => e.FabricMasterId).HasColumnName("fabric_master_id");

                entity.Property(e => e.FGramageMasterId).HasColumnName("grmmsterid");

                entity.Property(e => e.ColourMasterId).HasColumnName("colourmasterid");

                entity.Property(e => e.BatchNo)
                    .HasColumnName("batch_no")
                    .HasMaxLength(100);

                entity.Property(e => e.QtyMTR).HasColumnName("qty_mtr");

                entity.Property(e => e.Comments).HasColumnName("comments");

                entity.Property(e => e.AttachedFile)
                    .HasColumnName("attached_file")
                    .HasMaxLength(500);

                entity.Property(e => e.IsActive).HasColumnName("is_active");

                // Foreign Keys

                entity.HasOne(e => e.Supplier).WithMany(s => s.supplierFInwards).HasForeignKey(e => e.SupplierMasterId);

                entity.HasOne(e => e.Fabric).WithMany(c => c.fabricInwards).HasForeignKey(e => e.FabricMasterId);

                entity.HasOne(e => e.FGramage).WithMany().HasForeignKey(e => e.FGramageMasterId);

                entity.HasOne(e => e.Colour).WithMany().HasForeignKey(e => e.ColourMasterId);

            });
        }

        
    }
}
