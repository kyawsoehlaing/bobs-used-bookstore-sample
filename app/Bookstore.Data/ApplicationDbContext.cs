using Bookstore.Domain.Addresses;
using Bookstore.Domain.Books;
using Bookstore.Domain.Carts;
using Bookstore.Domain.Customers;
using Bookstore.Domain.Offers;
using Bookstore.Domain.Orders;
using Bookstore.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;

namespace Bookstore.Data
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Address> Address { get; set; }

        public DbSet<Book> Book { get; set; }

        public DbSet<Customer> Customer { get; set; }

        public DbSet<Order> Order { get; set; }

        public DbSet<ShoppingCart> ShoppingCart { get; set; }

        public DbSet<ShoppingCartItem> ShoppingCartItem { get; set; }

        public DbSet<OrderItem> OrderItem { get; set; }

        public DbSet<Offer> Offer { get; set; }

        public DbSet<ReferenceDataItem> ReferenceData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure case-insensitive comparison for PostgreSQL indices
            modelBuilder.Entity<Customer>().HasIndex(x => x.Sub).IsUnique()
                .HasMethod("btree") // Explicitly set the index method to btree
                .HasOperators("varchar_pattern_ops"); // Use pattern ops for case-insensitive comparison

            // Set up table mappings for PostgreSQL schema
            // Configure table names with proper schema according to mapping
            modelBuilder.Entity<Address>().ToTable("address", "bobsusedbookstore_dbo");
            modelBuilder.Entity<Book>().ToTable("book", "bobsusedbookstore_dbo");
            modelBuilder.Entity<Customer>().ToTable("customer", "bobsusedbookstore_dbo");
            modelBuilder.Entity<Order>().ToTable("\"Order\"", "bobsusedbookstore_dbo"); // Quote Order as it's a reserved keyword in PostgreSQL
            modelBuilder.Entity<ShoppingCart>().ToTable("shoppingcart", "bobsusedbookstore_dbo");
            modelBuilder.Entity<ShoppingCartItem>().ToTable("shoppingcartitem", "bobsusedbookstore_dbo");
            modelBuilder.Entity<OrderItem>().ToTable("orderitem", "bobsusedbookstore_dbo");
            modelBuilder.Entity<Offer>().ToTable("offer", "bobsusedbookstore_dbo");
            modelBuilder.Entity<ReferenceDataItem>().ToTable("referencedata", "bobsusedbookstore_dbo");
            
            // Set up foreign key relationships
            modelBuilder.Entity<Book>().HasOne(x => x.Publisher).WithMany().HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.BookType).WithMany().HasForeignKey(x => x.BookTypeId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>().HasOne(x => x.Condition).WithMany().HasForeignKey(x => x.ConditionId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Offer>().HasOne(x => x.Publisher).WithMany().HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.BookType).WithMany().HasForeignKey(x => x.BookTypeId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.Genre).WithMany().HasForeignKey(x => x.GenreId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Offer>().HasOne(x => x.Condition).WithMany().HasForeignKey(x => x.ConditionId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>().HasOne(x => x.Customer).WithMany().OnDelete(DeleteBehavior.Restrict);

            // Configure bool properties to use HasConversion<int> for PostgreSQL compatibility
            modelBuilder.Entity<Book>()
                .Property(e => e.IsInStock)
                .HasConversion<int>();

            modelBuilder.Entity<Book>()
                .Property(e => e.IsLowInStock)
                .HasConversion<int>();
                
            modelBuilder.Entity<Address>()
                .Property(e => e.IsActive)
                .HasConversion<int>();
                
            modelBuilder.Entity<ShoppingCartItem>()
                .Property(e => e.WantToBuy)
                .HasConversion<int>();
                
            PopulateDatabase(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }
    }
}