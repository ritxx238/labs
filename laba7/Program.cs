using Lab7_ORM;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();
db.Database.EnsureCreated();

Console.WriteLine("1. создание начальных данных");
var books = new Category { Name = "книги" };
var toys = new Category { Name = "игрушки" };

var book1 = new Product { Name = "война и мир", Price = 1200, Category = books };
var toy1 = new Product { Name = "кукла", Price = 500, Category = toys };

db.Categories.AddRange(books, toys);
db.Products.AddRange(book1, toy1);
db.SaveChanges();

Console.WriteLine($"Добавлена категория: {books.Name}, ID = {books.Id}");
Console.WriteLine($"Добавлена категория: {toys.Name}, ID = {toys.Id}");

Console.WriteLine("\n2. чтение продуктов по категориям");
var catFromDb = db.Categories
    .Include(c => c.Products)
    .FirstOrDefault(c => c.Id == books.Id);

if (catFromDb != null)
{
    Console.WriteLine($"категория: {catFromDb.Name}");
    foreach (var p in catFromDb.Products)
    {
        Console.WriteLine($" - {p.Name}, цена: {p.Price}");
    }
}

Console.WriteLine("\n3. обновление категории у продукта");
var productToUpdate = db.Products.FirstOrDefault(p => p.Name == "кукла");
if (productToUpdate != null)
{
    var newCat = new Category { Name = "детские товары" };
    db.Categories.Add(newCat);
    db.SaveChanges();

    productToUpdate.CategoryId = newCat.Id;
    db.SaveChanges();
    Console.WriteLine("продукт 'кукла' перемещен в категорию 'Детские товары'.");
}

Console.WriteLine("\n4. удаление категории и всех её продуктов");
var catToDelete = db.Categories
    .Include(c => c.Products)
    .FirstOrDefault(c => c.Name == "книги");

if (catToDelete != null)
{
    Console.WriteLine($"удаляем категорию: {catToDelete.Name}");
    Console.WriteLine($"количество продуктов в ней до удаления: {catToDelete.Products.Count}");

    db.Categories.Remove(catToDelete);
    db.SaveChanges();
    Console.WriteLine("Категория 'книги' и её продукты удалены.");
}

Console.WriteLine("\n5. остаток в базе:");
var remaining = db.Products.ToList();
foreach (var p in remaining)
{
    Console.WriteLine($" - {p.Name} (CategoryId: {p.CategoryId})");
}
