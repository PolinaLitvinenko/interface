using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Inventory
    {
        private List<Item> inventory;
        private int maxitems;
        public Inventory(List<Item> inventory, int maxitems)
        {
            this.inventory = new List<Item>();
            this.maxitems = maxitems;
        }
        public int Maxitems
        {
            get { return maxitems; }
        }
        public virtual void Add(Item item)
        {
            if (item is IStackable)
            {
                IStackable stackable = (IStackable)item;
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].GetType() == stackable.GetType())
                    {
                        if (inventory[i].Name == item.Name)
                        {
                            IStackable stackable1 = (IStackable)inventory[i];
                            for (int j = 0; j < stackable.Count; j++)
                            {
                                stackable1.AddOne();
                            }
                            return;
                        }
                    }
                }
                if (inventory.Count >= maxitems)
                {
                    Console.WriteLine($"Нет места в инвентаре, {item.Name} не добавлен");
                }
                else
                {
                    inventory.Add(item);
                    Console.WriteLine($"{item.Name} добавлен в инвентарь");
                }
            }
            else
            {
                if (inventory.Count >= maxitems)
                {
                    Console.WriteLine($"Нет места в инвентаре, {item.Name} не добавлен");
                }
                else
                {
                    inventory.Add(item);
                    Console.WriteLine($"{item.Name} добавлен в инвентарь");
                }
            }
            
        }
        public void RemoveAt(int index)
        {
            if(inventory.Count != 0)
            {
                if(index >= 0 && index < inventory.Count)
                {
                    inventory.RemoveAt(index);
                    Console.WriteLine("Предмет удалён из инвентаря");
                }
                else
                {
                    Console.WriteLine("Предмет с таким индексом не найден");
                }
            }
            else
            {
                Console.WriteLine("В Инвентаре нет предметов");
            }
        }
        public Item GetItem(int index)
        {
            if (inventory.Count != 0)
            {
                if (index >= 0 && index < inventory.Count)
                {
                    return inventory[index];
                }
                else
                {
                    Console.WriteLine("Предмет с таким индексом не найден");
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        public int IndexOf(Item item)
        {
            if(inventory != null)
            {
                for(int i = 0; i < inventory.Count;i++)
                {
                    if (inventory[i] == item)
                    {
                        return i;
                    }
                }
                return -1;
            }
            else
            {
                return -1;
            }
        }
        public void ShowInventory()
        {
            Console.WriteLine("----- Инвентарь -----");
            if (inventory.Count > 0)
            {
                for (int i = 0; i < inventory.Count; i++)
                {
                    Console.Write($"[{i}] ");
                    inventory[i].ShowInfo();
                }
            }
            else
            {
                Console.WriteLine("В инвентаре нет предметов");
            }
            Console.WriteLine("---------------------");
        }
    }
}
