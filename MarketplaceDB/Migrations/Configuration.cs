namespace MarketplaceDB.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using TeamProject.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<TeamProject.DataLayer.ApplicationContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(TeamProject.DataLayer.ApplicationContext context)
        {
            context.Roles.AddOrUpdate(
r => r.Name_,
new Role { Name_ = "User" },
new Role { Name_ = "Admin" }
        );
            context.SaveChanges();

            var adminRole = context.Roles.First(r => r.Name_ == "Admin");
            var userRole = context.Roles.First(r => r.Name_ == "User");

            context.Users.AddOrUpdate(
                u => u.Login,
                new User
                {
                    Login = "admin",
                    Password = "admin123",
                    Email = "admin@gmail.com",
                    FullName = "Администратор",
                    RoleID = adminRole.ID
                }
            );
            context.SaveChanges();

            context.Categories.AddOrUpdate(
    c => c.Name_,
    new Category { Name_ = "Смартфоны" },
    new Category { Name_ = "Ноутбуки" },
    new Category { Name_ = "Телевизоры" },
    new Category { Name_ = "Планшеты" },
    new Category { Name_ = "Наушники" },
    new Category { Name_ = "Фотоаппараты" },
    new Category { Name_ = "Игровые приставки" },
    new Category { Name_ = "Мужская одежда" },
    new Category { Name_ = "Женская одежда" },
    new Category { Name_ = "Детская одежда" },
    new Category { Name_ = "Кроссовки" },
    new Category { Name_ = "Книги" },
    new Category { Name_ = "Мебель" },
    new Category { Name_ = "Косметика" }
);
            context.SaveChanges();

            var electronics = context.Categories.First(c => c.Name_ == "Электроника");
            var clothes = context.Categories.First(c => c.Name_ == "Одежда");
            var books = context.Categories.First(c => c.Name_ == "Книги");

            context.Products.AddOrUpdate(
                p => p.Name,
                new Product
                {
                    Name = "Смартфон Xiaomi",
                    Price = 25000,
                    Stock = 15,
                    ImageUrl = "xiaomi.jpg",
                    CategoryID = electronics.ID
                },
                new Product
                {
                    Name = "Ноутбук Lenovo",
                    Price = 55000,
                    Stock = 8,
                    ImageUrl = "lenovo.jpg",
                    CategoryID = electronics.ID
                },
                new Product
                {
                    Name = "Футболка хлопок",
                    Price = 1200,
                    Stock = 45,
                    ImageUrl = "tshirt.jpg",
                    CategoryID = clothes.ID
                },
                new Product
                {
                    Name = "Книга 'Преступление и наказание'",
                    Price = 500,
                    Stock = 30,
                    ImageUrl = "book.jpg",
                    CategoryID = books.ID
                }
            );
            context.SaveChanges();

            context.OrderStatuses.AddOrUpdate(
                s => s.Name_,
                new OrderStatus { Name_ = "Новый" },
                new OrderStatus { Name_ = "Выполнен" }
            );
            context.SaveChanges();
        }
    }
}
