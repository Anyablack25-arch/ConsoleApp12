using System;

// ==========================================
// ЗАДАНИЕ 1: Работа с классами и объектами
// ==========================================
Console.WriteLine("=== ЗАДАНИЕ 1 ===");

BankAccount acc1 = new BankAccount("Иван", 1000m);
BankAccount acc2 = new BankAccount("Мария", 500m);

acc1.Deposit(300m);
acc2.Withdraw(200m);

if (!acc2.Withdraw(1000m))
{
    Console.WriteLine("Недостаточно средств");
}

acc1.PrintInfo();
acc2.PrintInfo();

// ==========================================
// ЗАДАНИЕ 2: Наследование
// ==========================================
Console.WriteLine("\n=== ЗАДАНИЕ 2 ===");

Employee emp = new Employee { Name = "Алексей", BaseSalary = 50000m };
Manager mgr = new Manager { Name = "Елена", BaseSalary = 50000m };
Developer dev = new Developer { Name = "Дмитрий", BaseSalary = 50000m };

emp.PrintInfo();
mgr.PrintInfo();
dev.PrintInfo();

// ==========================================
// ЗАДАНИЕ 3: Инкапсуляция
// ==========================================
Console.WriteLine("\n=== ЗАДАНИЕ 3 ===");

Product product = new Product("Ноутбук", 100m, 10);

product.Price = -50m; // Цена не изменится, так как -50 <= 0
Console.WriteLine($"Цена после попытки задать -50: {product.Price}");

product.Sell(3);

if (!product.Sell(20))
{
    Console.WriteLine("Недостаточно товара");
}

product.PrintInfo();

// product.Stock = 100; 
// Ошибка компиляции: свойство Stock доступно только для чтения (имеет только get-аксессор, без set).

// ==========================================
// ЗАДАНИЕ 4: Полиморфизм
// ==========================================
Console.WriteLine("\n=== ЗАДАНИЕ 4 ===");

Character[] heroes =
{
    new Warrior { Name = "Воин", Health = 120 },
    new Mage { Name = "Маг", Health = 80 },
    new Archer { Name = "Лучник", Health = 100 }
};

Character boss = new Character { Name = "Дракон", Health = 100 };
int rounds = 0;

while (boss.Health > 0)
{
    rounds++;
    foreach (Character hero in heroes)
    {
        if (boss.Health <= 0) break;

        int damage = hero.Attack();
        boss.Health -= damage;
        if (boss.Health < 0) boss.Health = 0;

        Console.WriteLine($"{hero.Name} атаковал ({damage} урона). У босса {boss.Name} осталось здоровья: {boss.Health}");
    }
}

Console.WriteLine($"Бой окончен! Потребовалось раундов: {rounds}");

// ==========================================
// ЗАДАНИЕ 5: Абстракция и Интерфейсы
// ==========================================
Console.WriteLine("\n=== ЗАДАНИЕ 5 ===");

IOrderItem[] order =
{
    new Drink { Name = "Кофе", Volume = 200 },
    new Drink { Name = "Чай", Volume = 300 },
    new Food { Name = "Сэндвич", Weight = 250 }
};

decimal totalSum = 0m;

foreach (IOrderItem item in order)
{
    item.PrintInfo();
    totalSum += item.GetPrice();
}

Console.WriteLine($"Общая сумма заказа: {totalSum:F2}");

// ==========================================
// ОБЪЯВЛЕНИЕ ВСЕХ КЛАССОВ И ИНТЕРФЕЙСОВ
// ==========================================

// --- Классы для Задания 1 ---
class BankAccount
{
    public string Owner { get; set; }
    public decimal Balance { get; set; }

    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        Balance = initialBalance;
    }

    public void Deposit(decimal sum)
    {
        Balance += sum;
    }

    public bool Withdraw(decimal sum)
    {
        if (Balance >= sum)
        {
            Balance -= sum;
            return true;
        }
        return false;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Владелец: {Owner}, Баланс: {Balance}");
    }
}

// --- Классы для Задания 2 ---
class Employee
{
    public string Name { get; set; } = "";
    public decimal BaseSalary { get; set; }

    public virtual decimal GetSalary()
    {
        return BaseSalary;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name}, зарплата: {GetSalary()}");
    }
}

class Manager : Employee
{
    public override decimal GetSalary()
    {
        return BaseSalary * 1.5m;
    }
}

class Developer : Employee
{
    public override decimal GetSalary()
    {
        return BaseSalary * 1.2m;
    }
}

// --- Классы для Задания 3 ---
class Product
{
    private decimal _price;
    private int _stock;

    public string Name { get; private set; }

    public decimal Price
    {
        get { return _price; }
        set
        {
            if (value > 0)
            {
                _price = value;
            }
        }
    }

    public int Stock
    {
        get { return _stock; }
    }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        _stock = stock;
    }

    public bool Sell(int count)
    {
        if (_stock >= count)
        {
            _stock -= count;
            return true;
        }
        return false;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, Цена: {Price}, Остаток: {Stock}");
    }
}

// --- Классы для Задания 4 ---
class Character
{
    public string Name { get; set; } = "";
    public int Health { get; set; }

    public virtual int Attack()
    {
        return 10;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}, Здоровье: {Health}");
    }
}

class Warrior : Character
{
    public override int Attack()
    {
        return 15;
    }
}

class Mage : Character
{
    public override int Attack()
    {
        return 20;
    }
}

class Archer : Character
{
    public override int Attack()
    {
        return 12;
    }
}

// --- Классы и интерфейс для Задания 5 ---
interface IOrderItem
{
    decimal GetPrice();
    void PrintInfo();
}

abstract class MenuItem
{
    public string Name { get; set; } = "";
    public abstract decimal GetPrice();
}

class Drink : MenuItem, IOrderItem
{
    public int Volume { get; set; }

    public override decimal GetPrice()
    {
        return Volume * 0.05m;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}

class Food : MenuItem, IOrderItem
{
    public int Weight { get; set; }

    public override decimal GetPrice()
    {
        return Weight * 0.02m;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, Цена: {GetPrice():F2}");
    }
}