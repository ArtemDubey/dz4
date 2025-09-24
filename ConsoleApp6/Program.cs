using ConsoleApp6.Models;
Console.OutputEncoding = System.Text.Encoding.UTF8;
Cart cart = new Cart();

while (true)
{
    Console.WriteLine("Меню товарів:");
    Console.WriteLine("1 - Молоко (30 грн)");
    Console.WriteLine("2 - Хліб (25 грн)");
    Console.WriteLine("3 - Сир (50 грн)");
    Console.WriteLine("4 - Яблуко (15 грн)");
    Console.WriteLine("5 - Кава (80 грн)");
    Console.WriteLine("0 - Завершити покупку");

    Console.Write("Виберіть товар: ");
    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            cart.AddProduct(new Product("Молоко", 30, 3, 2, 5));
            break;
        case "2":
            cart.AddProduct(new Product("Хліб", 25, 6, 1, 45));
            break;
        case "3":
            cart.AddProduct(new Product("Сир", 50, 20, 15, 1));
            break;
        case "4":
            cart.AddProduct(new Product("Яблуко", 15, 0, 0, 20));
            break;
        case "5":
            cart.AddProduct(new Product("Кава", 80, 1, 0, 2));
            break;
        case "0":
            cart.ShowCart();
            Console.WriteLine("Дякуємо за покупку!");
            return;
        default:
            Console.WriteLine("Невідомий вибір.");
            break;
    }
}




public struct Product
{
    public string name;
    public int price;
    public int protein;   
    public int fat;       
    public int carbs;     

    public int Calories => protein * 4 + fat * 9 + carbs * 4;

    public Product(string name, int price, int protein, int fat, int carbs)
    {
        this.name = name;
        this.price = price;
        this.protein = protein;
        this.fat = fat;
        this.carbs = carbs;
    }

    public void Print()
    {
        Console.WriteLine($"{name} - {price} грн ");
    }
}

