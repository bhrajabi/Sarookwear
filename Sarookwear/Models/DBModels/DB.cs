namespace Sarookwear.Models.DBModels
{
    using Microsoft.AspNet.Identity.EntityFramework;
    using Sarookwear.Models.DBModels.Support;
    using System.Configuration;
    using System.Data.Entity;

    public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<ApplicationDbContext, Migrations.Configuration>());
        }
        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }

        public virtual DbSet<SysLog> SysLogs { get; set; }
        public virtual DbSet<tblProductCategory> ProductCategories { get; set; }
        public virtual DbSet<tblProductDownload> tblProductDownloads { get; set; }
        public virtual DbSet<tblProductMoreImage> tblProductMoreImages { get; set; }
        public virtual DbSet<tblProduct> Products { get; set; }
        public virtual DbSet<tblSetting> tblSettings { get; set; }
        public virtual DbSet<tblShippingMethod> tblShippingMethods { get; set; }
        public virtual DbSet<CategorySpecification> CategorySpecifications { get; set; }
        public virtual DbSet<CategorySpecificationItem> CategorySpecificationItems { get; set; }
        public virtual DbSet<ProductOption> ProductOptions { get; set; }
        public virtual DbSet<Discount> Discounts { get; set; }
        public virtual DbSet<ProductComment> ProductComments { get; set; }
        public virtual DbSet<ProductCommentLike> CommentLikes { get; set; }
        public virtual DbSet<Cart> Carts { get; set; }
        public virtual DbSet<CartProductMapping> CartProductMappings { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItems> OrderItems { get; set; }
        public virtual DbSet<OrderStatus> OrderStatus { get; set; }
        public virtual DbSet<StateProvince> StateProvinces { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<ProductFavorite> ProductFavorites { get; set; }
        public virtual DbSet<ProductBell> ProductBell { get; set; }
        public virtual DbSet<ColorSizeStock> ColorSizeStocks { get; set; }
        public virtual DbSet<SlideShow> SlideShows { get; set; }
        public virtual DbSet<SMSOutbox> SMSOutboxes { get; set; }
        public virtual DbSet<UserLog> UserLogs { get; set; }
        public virtual DbSet<UserPayment> UserPayments { get; set; }

        protected override void OnModelCreating(DbModelBuilder mb)
        {

            mb.Entity<ProductComment>().Property(c => c.VotNumber).HasPrecision(18, 1);

            mb.Entity<tblProductCategory>()
                .HasMany(e => e.Childrens)
                .WithOptional(e => e.Parent)
                .HasForeignKey(e => e.fpid);

            mb.Entity<tblProductCategory>()
                .HasMany(e => e.Products)
                .WithOptional(e => e.tblProductCategory)
                .HasForeignKey(e => e.categoryId);

            mb.Entity<tblProduct>()
                .HasMany(e => e.tblProductMoreImages)
                .WithRequired(e => e.tblProduct)
                .HasForeignKey(e => e.productId);

            mb.Entity<tblSetting>()
                .Property(e => e.SmtpServer)
                .IsUnicode(false);

            mb.Entity<tblSetting>()
                .Property(e => e.Email)
                .IsUnicode(false);

            mb.Entity<tblSetting>()
                .Property(e => e.EmailPassword)
                .IsUnicode(false);

            mb.Entity<ApplicationUser>()
              .HasMany(e => e.ProductComments)
              .WithRequired(e => e.User)
              .HasForeignKey(e => e.UserId)
              .WillCascadeOnDelete(true);

            base.OnModelCreating(mb);
        }

    }
}
