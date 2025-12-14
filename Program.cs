using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя персонажа");
            string name = StrInput();
            Console.WriteLine("Введите максимальное количество здоровья персонажа");
            int MaxHealth = IntInput();
            Console.WriteLine("Введите максимальное количество энергии персонажа");
            int MaxEnergy = IntInput();
            int Gold = 0;
            List<Weapon> EquippedWeapon = new List<Weapon>();
            List<Armor> EquippedArmor = new List<Armor>();
            List<MagicRing> magicRings = new List<MagicRing>();
            List<Item> inventoryItem = new List<Item>();
            Inventory inventory = new Inventory(inventoryItem, 10);
            Character User = new Character(name, MaxHealth-20, MaxHealth, MaxEnergy-20, MaxEnergy, Gold, EquippedArmor, EquippedWeapon, magicRings);
            inventory.Add(new Food("курица", "горячая, вкусная", 5, inventory, 3));
            inventory.Add(new Food("картошка", "отравленная", -10, inventory, 3));
            inventory.Add(new HealthPotion(inventory, 4));
            inventory.Add(new OldBoot(inventory));
            inventory.Add(new Weapon("железная броня", "уменьшает нанесённый урон", inventory));
            inventory.Add(new Armor("алмазный меч", "редкий меч, наносит 10 единиц урона", inventory));
            inventory.Add(new MagicRing("волшебное кольцо", "увеличивает силу в 2 раза", 100, inventory));
            inventory.Add(new Gem("изумруд", "драгоценный камень", 20, inventory));
            inventory.ShowInventory();
            int n = 0;
            int k = 0;
            int ind = 0;
            bool t = true;
            while (t == true)
            {
                User.ShowInfo();
                inventory.ShowInventory();
                Console.WriteLine("1 - использовать предмет");
                Console.WriteLine("2 - экипировать предмет");
                Console.WriteLine("3 - продать предмет");
                Console.WriteLine("4 - выбросить предмет");
                Console.WriteLine("0 - выход");
                Console.WriteLine("Выберете действие");
                n = IntInput();
                if (n < 0 || n > 4)
                {
                    Console.WriteLine("Такого действия нет");
                    continue;
                }
                else if (n == 0)
                {
                    t = false;
                    Console.WriteLine($"{k} действий выполнено");
                    Console.WriteLine("Выход из программы");
                    continue;
                }
                else if (n == 1)
                {
                    k++;
                    Console.WriteLine("Введите индекс предмета");
                    ind = IntInput();
                    Item item = inventory.GetItem(ind);
                    if (item != null)
                    {
                        if (item is IUsable)
                        {
                            IUsable usable = (IUsable)item;
                            usable.Use(User);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя использовать");
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
                else if (n == 2)
                {
                    k++;
                    Console.WriteLine("Введите индекс предмета");
                    ind = IntInput();
                    Item item = inventory.GetItem(ind);
                    if (item != null)
                    {
                        if (item is IEquipable)
                        {
                            IEquipable equipable = (IEquipable)item;
                            equipable.Equip(User);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя экипировать");
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
                else if(n==3)
                {
                    k++;
                    Console.WriteLine("Введите индекс предмета");
                    ind = IntInput();
                    Item item = inventory.GetItem(ind);
                    if (item != null)
                    {
                        if (item is ISellable)
                        {
                            ISellable sellable = (ISellable)item;
                            sellable.Sell(User);
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя продать");
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
                else if(n == 4)
                {
                    k++;
                    Console.WriteLine("Введите индекс предмета");
                    ind = IntInput();
                    Item item = inventory.GetItem(ind);
                    if (item != null)
                    {
                        if (item is IDiscardable)
                        {
                            IDiscardable discardable = (IDiscardable)item;
                            discardable.Discard();
                        }
                        else
                        {
                            Console.WriteLine("Этот предмет нельзя выбросить");
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            Console.ReadKey();
        }
        static int IntInput()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int IntNum))
                {
                    return IntNum;
                }
                else
                {
                    Console.WriteLine("Вы ввели неверный формат, введите число");
                }

            }
        }
        static string StrInput()
        {
            while (true)
            {
                string str = Console.ReadLine().Trim();
                if (str.Length > 0)
                {
                    return str;
                }
                else
                {
                    Console.WriteLine("Введен неверный формат, введите строку");
                }
            }
        }
    }
}
