using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6.Models
{
    public class Cart
    {
        private Product[] products;
        private int count;
        private const int MaxProtein = 150;
        private const int MaxFat = 100;
        private const int MaxCarbs = 300;
        private const int MaxCalories = 2500;

        public Cart()
        {
            products = new Product[20];
            count = 0;
        }

        public void AddProduct(Product p)
        {
            if (count < products.Length)
            {
                products[count] = p;
                count++;
                Console.WriteLine($"Додано: {p.name} ({p.price} грн)");
                CheckNutrition();
            }
            else
            {
                Console.WriteLine("Корзина заповнена!");
            }
        }

        public int GetTotalPrice()
        {
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                total += products[i].price;
            }
            return total;
        }

        public (int protein, int fat, int carbs, int calories) GetNutritionTotals()
        {
            int protein = 0, fat = 0, carbs = 0, calories = 0;

            for (int i = 0; i < count; i++)
            {
                protein += products[i].protein;
                fat += products[i].fat;
                carbs += products[i].carbs;
                calories += products[i].Calories;
            }

            return (protein, fat, carbs, calories);
        }

        private void CheckNutrition()
        {
            var (protein, fat, carbs, calories) = GetNutritionTotals();

            if (protein > MaxProtein)
                Console.WriteLine("забагато білків!");
            if (fat > MaxFat)
                Console.WriteLine("Увага: забагато жирів!");
            if (carbs > MaxCarbs)
                Console.WriteLine("Увага: забагато вуглеводів!");
            if (calories > MaxCalories)
                Console.WriteLine("Увага: забагато калорій!");
        }

        public void ShowCart()
        {
            Console.WriteLine("Ваша корзина:");
            for (int i = 0; i < count; i++)
            {
                products[i].Print();
            }

            Console.WriteLine($"Загальна сума: {GetTotalPrice()} грн");

            var (protein, fat, carbs, calories) = GetNutritionTotals();
            Console.WriteLine($"Білки: {protein}г, Жири: {fat}г, Вуглеводи: {carbs}г, Калорії: {calories}");

            Console.WriteLine($"Дата покупки: {DateTime.Now:dd.MM.yyyy HH:mm}");
        }
    }
}
