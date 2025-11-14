// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<string, (double price, int qty)> medicines =
        new Dictionary<string, (double, int)>
    {
        {"Парацетамол", (35, 10)},
        {"Ібупрофен", (55, 7)},
        {"Активоване вугілля", (25, 15)},
        {"Септефрил", (48, 6)}
    };
    
    static Dictionary<string, int> cart = new Dictionary<string, int>();

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ShowMainMenu();
    }
    static void ShowMainMenu()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("===== АПТЕКА =====");
        Console.ResetColor();

        Console.WriteLine("1. Перегляд ліків");
        Console.WriteLine("2. Купити ліки");
        Console.WriteLine("3. Інформація про аптеку");
        Console.WriteLine("4. Перевірка взаємодії ліків");
        Console.ResetColor();

        Console.WriteLine("0. Вихід");
        Console.Write("Ваш вибір: ");

        int choice = SafeInput();

        switch (choice)
        {
            case 1: ShowMedicines(); break;
            case 2: PurchaseMenu(); break;
            case 3: PharmacyInfo(); break;
            case 4: DrugInteraction(); break;
            case 0:
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Вихід з програми...");
                Console.ResetColor();
                return;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірний вибір!");
                Console.ResetColor();
                break;
        }

        Console.WriteLine("\nНатисніть клавішу...");
        Console.ReadKey();
        ShowMainMenu();
    }
    
    static int SafeInput()
    {
        int x;
        if (int.TryParse(Console.ReadLine(), out x)) return x;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Помилка! Введіть число!");
        Console.ResetColor();

        return -1;
    }
    
    static void ShowMedicines()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== Список ліків (ціна / кількість) ===");
        Console.ResetColor();

        foreach (var m in medicines)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{m.Key}");
            Console.ResetColor();

            Console.Write($" — {m.Value.price} грн — ");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{m.Value.qty} шт");
            Console.ResetColor();
        }
    }
    
    static void PurchaseMenu()
    {
        while (true)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== КУПІВЛЯ ЛІКІВ ===");
            Console.ResetColor();

            ShowMedicines();

            Console.WriteLine("\n1 — додати товар");
            Console.WriteLine("2 — видалити товар");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("3 — оформити покупку");
            Console.ResetColor();

            Console.WriteLine("0 — назад");
            Console.Write("Ваш вибір: ");

            int choice = SafeInput();

            if (choice == 0) return;

            switch (choice)
            {
                case 1: AddToCart(); break;
                case 2: RemoveFromCart(); break;
                case 3: Checkout(); return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Невірно!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nНатисніть клавішу...");
            Console.ReadKey();
        }
    }
    
    static void AddToCart()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Додавання товару");
        Console.ResetColor();

        Console.Write("Введіть назву ліків: ");
        string name = Console.ReadLine();

        if (!medicines.ContainsKey(name))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Такого товару нема!");
            Console.ResetColor();
            return;
        }

        Console.Write("Скільки штук? ");
        int qty = SafeInput();

        if (qty <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Невірна кількість!");
            Console.ResetColor();
            return;
        }

        if (medicines[name].qty < qty)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("На складі недостатньо!");
            Console.ResetColor();
            return;
        }

        if (!cart.ContainsKey(name)) cart[name] = 0;
        cart[name] += qty;

        medicines[name] = (medicines[name].price, medicines[name].qty - qty);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Додано {qty} шт {name}");
        Console.ResetColor();
    }

    
    static void RemoveFromCart()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Видалення товару");
        Console.ResetColor();

        Console.Write("Введіть назву товару: ");
        string name = Console.ReadLine();

        if (!cart.ContainsKey(name))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Цього товару нема у кошику!");
            Console.ResetColor();
            return;
        }

        Console.Write("Скільки повернути? ");
        int qty = SafeInput();

        if (qty <= 0 || qty > cart[name])
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Невірна кількість!");
            Console.ResetColor();
            return;
        }

        cart[name] -= qty;
        if (cart[name] == 0) cart.Remove(name);

        medicines[name] = (medicines[name].price, medicines[name].qty + qty);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Повернено {qty} шт {name}");
        Console.ResetColor();
    }

    
    static void Checkout()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("=== ОФОРМЛЕННЯ ПОКУПКИ ===");
        Console.ResetColor();

        if (cart.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Кошик порожній!");
            Console.ResetColor();
            return;
        }

        double total = 0;

        foreach (var item in cart)
        {
            double price = medicines[item.Key].price;
            total += price * item.Value;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write($"{item.Key}: ");
            Console.ResetColor();

            Console.WriteLine($"{item.Value} шт × {price} грн");
        }

        double discount = total * 0.05;
        double finalSum = total - discount;

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Сума: {total} грн");
        Console.WriteLine($"Знижка 5%: {discount} грн");
        Console.WriteLine($"До оплати: {finalSum} грн");
        Console.ResetColor();

        cart.Clear();
    }
    
    static void PharmacyInfo()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Інформація про аптеку ===");
        Console.ResetColor();

        Console.WriteLine("Аптека 'Подорожник'");
        Console.WriteLine("Адреса: вул. Шевченка, 12");
        Console.WriteLine("Графік: 8:00 – 21:00");
    }

   
    static void DrugInteraction()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("=== Перевірка взаємодії ===");
        Console.ResetColor();

        Console.Write("Введіть перший препарат: ");
        string a = Console.ReadLine();

        Console.Write("Введіть другий препарат: ");
        string b = Console.ReadLine();
        
        if ((a == "Ібупрофен" && b == "Парацетамол") ||
            (b == "Ібупрофен" && a == "Парацетамол"))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ Можна приймати разом.");
            Console.ResetColor();
            return;
        }

        if ((a == "Ібупрофен" && b == "Септефрил") ||
            (b == "Ібупрофен" && a == "Септефрил"))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⚠ Обережно! Не рекомендовано без консультації.");
            Console.ResetColor();
            return;
        }

        if ((a == "Парацетамол" && b == "Активоване вугілля") ||
            (b == "Парацетамол" && a == "Активоване вугілля"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("⚠ Вугілля може знизити дію препарату.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("ℹ Даних про взаємодію не знайдено.");
        Console.ResetColor();
    }
}