using BakuElectronicsApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BakuElectronicsApp.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Slider> Sliders { get; set; }
        public DbSet<InfoCard> InfoCards { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<YoutubeReview> YoutubeReviews { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<CorporateSales> CorporateSales { get; set; }
        public DbSet<CorporateSalesPhone> CorporateSalesPhones { get; set; }
        public DbSet<CorporateSalesEmail> CorporateSalesEmails { get; set; }
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Partner> Partners { get; set; }
        public DbSet<BuyerProtection> BuyerProtections { get; set; }
        public DbSet<CustomerCard> CustomerCards { get; set; }
        public DbSet<GuaranteePage> GuaranteePages { get; set; }
        public DbSet<GuaranteeItem> GuaranteeItems { get; set; }
        public DbSet<Installment> Installments { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductSpecification> ProductSpecifications { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<DeliveryPaymentPage> DeliveryPaymentPages { get; set; }
        public DbSet<DeliveryPaymentItem> DeliveryPaymentItems { get; set; }
        public DbSet<News> News { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>(entity =>
            {
                entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Slug).IsRequired().HasMaxLength(150);
                entity.Property(x => x.Icon).HasMaxLength(250);

                entity.HasIndex(x => x.Name).IsUnique();
                entity.HasIndex(x => x.Slug).IsUnique();
            });

            builder.Entity<SubCategory>(entity =>
            {
                entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Slug).IsRequired().HasMaxLength(150);

                entity.HasIndex(x => x.Slug).IsUnique();

                entity.HasOne(x => x.Category)
                      .WithMany(x => x.SubCategories)
                      .HasForeignKey(x => x.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Product>(entity =>
            {
                entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
                entity.Property(x => x.Slug).IsRequired().HasMaxLength(250);
                entity.Property(x => x.Description).IsRequired();
                entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
                entity.Property(x => x.OldPrice).HasColumnType("decimal(18,2)");

                entity.HasIndex(x => x.Slug).IsUnique();

                entity.HasOne(x => x.Category)
                      .WithMany()
                      .HasForeignKey(x => x.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.SubCategory)
                      .WithMany(x => x.Products)
                      .HasForeignKey(x => x.SubCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ProductImage>(entity =>
            {
                entity.Property(x => x.ImagePath).IsRequired().HasMaxLength(300);

                entity.HasOne(x => x.Product)
                      .WithMany(x => x.Images)
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProductSpecification>(entity =>
            {
                entity.Property(x => x.Name).IsRequired().HasMaxLength(150);
                entity.Property(x => x.Value).IsRequired().HasMaxLength(500);

                entity.HasOne(x => x.Product)
                      .WithMany(x => x.Specifications)
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProductReview>(entity =>
            {
                entity.Property(x => x.Comment).IsRequired().HasMaxLength(1000);

                entity.HasOne(x => x.Product)
                      .WithMany(x => x.Reviews)
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.AppUser)
                      .WithMany()
                      .HasForeignKey(x => x.AppUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<WishlistItem>(entity =>
            {
                entity.HasIndex(x => new { x.AppUserId, x.ProductId }).IsUnique();

                entity.HasOne(x => x.AppUser)
                      .WithMany()
                      .HasForeignKey(x => x.AppUserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                      .WithMany(x => x.WishlistItems)
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BasketItem>(entity =>
            {
                entity.HasIndex(x => new { x.AppUserId, x.ProductId }).IsUnique();

                entity.HasOne(x => x.AppUser)
                      .WithMany()
                      .HasForeignKey(x => x.AppUserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                      .WithMany(x => x.BasketItems)
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Order>(entity =>
            {
                entity.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Email).IsRequired().HasMaxLength(150);
                entity.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(30);
                entity.Property(x => x.Address).IsRequired().HasMaxLength(500);
                entity.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(x => x.TotalDiscount).HasColumnType("decimal(18,2)");

                entity.HasOne(x => x.AppUser)
                      .WithMany()
                      .HasForeignKey(x => x.AppUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<OrderItem>(entity =>
            {
                entity.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
                entity.Property(x => x.ProductImage).IsRequired().HasMaxLength(300);
                entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
                entity.Property(x => x.OldPrice).HasColumnType("decimal(18,2)");
                entity.Property(x => x.TotalPrice).HasColumnType("decimal(18,2)");

                entity.HasOne(x => x.Order)
                      .WithMany(x => x.OrderItems)
                      .HasForeignKey(x => x.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Product)
                      .WithMany()
                      .HasForeignKey(x => x.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<News>(entity =>
            {
                entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
                entity.Property(x => x.Slug).IsRequired().HasMaxLength(250);
                entity.Property(x => x.Subtitle).IsRequired().HasMaxLength(300);
                entity.Property(x => x.CoverImage).IsRequired().HasMaxLength(300);
                entity.Property(x => x.Description).IsRequired();

                entity.HasIndex(x => x.Slug).IsUnique();
            });
        }
    }
}
