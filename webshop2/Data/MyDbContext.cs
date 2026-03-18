using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using webshop2.Models;

namespace webshop2.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }

        // dbsets
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique Email for Account
            modelBuilder.Entity<Account>()
            .HasIndex(a => a.Email)
            .IsUnique();

            // Address - Account 1..N
            modelBuilder.Entity<Address>()
            .HasOne(a => a.Account)
            .WithMany(ac => ac.Addresses)
            .HasForeignKey(a => a.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

            // Account - Role 1..N
            modelBuilder.Entity<Account>()
            .HasOne(a => a.Role)
            .WithMany(r => r.Accounts)
            .OnDelete(DeleteBehavior.Restrict);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "User" },
            new Role { RoleId = 3, RoleName = "Guest" }
            );

            modelBuilder.Entity<CartItem>()
            .HasKey(ci => new { ci.BookId, ci.SessionId });

            // OrderDetail composite key
            modelBuilder.Entity<OrderDetail>()
            .HasKey(od => new { od.OrderId, od.BookId });

            // Order - OrderDetail 1..N, if an Order is deleted, its details are also deleted
            modelBuilder.Entity<OrderDetail>()
            .HasOne(od => od.Order)
            .WithMany(o => o.OrderDetails)
            .HasForeignKey(od => od.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

            // Book - Author many-to-many
            modelBuilder.Entity<Book>()
            .HasMany(b => b.Authors)
            .WithMany(a => a.Books)
            .UsingEntity<Dictionary<string, object>>(
                "AuthorBook",
                j => j.HasOne<Author>().WithMany().HasForeignKey("AuthorsAuthorId").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<Book>().WithMany().HasForeignKey("BooksBookId").OnDelete(DeleteBehavior.Cascade),
                j => j.ToTable("AuthorBook"));

            // Book - Category many-to-one, if a Category is deleted, its books are not deleted
            modelBuilder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
            .Property(b => b.Price)
            .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" },
                new Category { Id = 2, Name = "Non-Fiction" },
                new Category { Id = 3, Name = "Science" },
                new Category { Id = 4, Name = "History" },
                new Category { Id = 5, Name = "Biography" }
            );

            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "John", LastName = "Doe", ImagePath = "/img/AuthorDefault.jpg" },
                new Author { Id = 2, FirstName = "Jane", LastName = "Smith", ImagePath = "/img/AuthorDefault.jpg" },
                new Author { Id = 3, FirstName = "Emily", LastName = "Johnson", ImagePath = "/img/AuthorDefault.jpg" },
                new Author { Id = 4, FirstName = "Michael", LastName = "Brown", ImagePath = "/img/AuthorDefault.jpg" },
                new Author { Id = 5, FirstName = "Sarah", LastName = "Davis", ImagePath = "/img/AuthorDefault.jpg" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "The Great Gatsby", Pages = 180, Description = "A novel by F. Scott Fitzgerald", ImagePath = "/img/the-great-gatsby.jpg", PublicationDate = new DateTime(1925, 4, 10), Price = 10.99m, ISBN = "123-4-56-789011-9", CategoryId = 1, Language="Deutsch" },
                new Book { Id = 2, Title = "A Brief History of Time", Pages = 256, Description = "A book by Stephen Hawking", ImagePath = "/img/ABriefHistoryOfTime.jpg", PublicationDate = new DateTime(1988, 3, 1), Price = 15.99m, ISBN = "234-5-67-890176-7", CategoryId = 3, Language = "Deutsch" },
                new Book { Id = 3, Title = "Der Nachbar", Pages = 200, Description = "Ein Roman von Max Mustermann", ImagePath = "/img/DerNachbar.jpg", PublicationDate = new DateTime(2020, 1, 1), Price = 12.99m, ISBN = "234-5-65-890176-7", CategoryId = 1, Language = "Deutsch" },
                new Book { Id = 4, Title = "Die Geschichte der Welt", Pages = 300, Description = "Ein Buch von Anna Beispiel", ImagePath = "/img/geschichte-der-welt.jpg", PublicationDate = new DateTime(2018, 5, 15), Price = 18.99m, ISBN = "234-5-67-896176-7", CategoryId = 4 , Language = "Deutsch" },
                new Book { Id = 5, Title = "Die Biografie von Max Mustermann", Pages = 250, Description = "Ein Buch von Sarah Beispiel", ImagePath = "img/BookCoverDefault.jpg", PublicationDate = new DateTime(2019, 10, 20), Price = 14.99m, ISBN = "234-5-67-860176-9", CategoryId = 5 , Language = "Deutsch" }
                );

            base.OnModelCreating(modelBuilder);
        }
    }
}
