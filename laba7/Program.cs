using Lab7_ORM;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();
db.Database.EnsureCreated();
using var transaction = db.Database.BeginTransaction();

Console.WriteLine("1. создание начальных данных");
var books = new Category { Name = "книги" };
var toys = new Category { Name = "игрушки" };

var book1 = new Product { Name = "Война и мир", Price = 1200, Category = books };
var book2 = new Product { Name = "Каштанка", Price = 350, Category = books };
var toy1 = new Product { Name = "кукла", Price = 500, Category = toys };

db.Categories.AddRange(books, toys);
db.Products.AddRange(book1, book2, toy1);
db.SaveChanges();

Console.WriteLine($"Добавлена категория: {books.Name}, ID = {books.Id}");
Console.WriteLine($"Добавлена категория: {toys.Name}, ID = {toys.Id}");

Console.WriteLine("\n2. чтение продуктов по категориям");
var categories = db.Categories
    .AsNoTracking()
    .Where(c => c.Id == books.Id || c.Id == toys.Id)
    .Include(c => c.Products)
    .OrderBy(c => c.Id)
    .ToList();

foreach (var category in categories)
{
    Console.WriteLine($"категория: {category.Name}");
    foreach (var p in category.Products.OrderBy(p => p.Id))
    {
        Console.WriteLine($" - {p.Name}, цена: {p.Price}");
    }
}

Console.WriteLine("\n3. обновление категории у продукта");
var newCat = new Category { Name = "детские товары" };
db.Categories.Add(newCat);
toy1.Category = newCat;
db.SaveChanges();
Console.WriteLine($"Товар «{toy1.Name}» теперь в категории «{newCat.Name}».");

Console.WriteLine("\n4. удаление категории и всех её продуктов");
// Удаляем только категорию. Связанные строки удалит PostgreSQL по ON DELETE CASCADE.
db.ChangeTracker.Clear();
var catToDelete = db.Categories.Single(c => c.Id == books.Id);
db.Categories.Remove(catToDelete);
db.SaveChanges();

if (db.Categories.Any(c => c.Id == books.Id) ||
    db.Products.Any(p => p.Id == book1.Id || p.Id == book2.Id))
    throw new InvalidOperationException("Каскадное удаление не сработало.");
Console.WriteLine("Категория «книги» и обе книги удалены.");

Console.WriteLine("\n5. проверка переноса товара");
var remaining = db.Products.Include(p => p.Category).Single(p => p.Id == toy1.Id);
if (remaining.CategoryId != newCat.Id)
    throw new InvalidOperationException("Категория товара не обновилась.");
Console.WriteLine($"{remaining.Name} — {remaining.Category.Name}");

if (args.Contains("--save"))
{
    transaction.Commit();
    Console.WriteLine("Изменения сохранены.");
}
else
{
    transaction.Rollback();
    Console.WriteLine("Демонстрационные изменения отменены. Для сохранения укажите --save.");
}
