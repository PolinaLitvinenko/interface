using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace dz3
{
    internal class HealthPotion : Item, IUsable, IStackable
    {
        private int count;
        private int value;
        public HealthPotion(Inventory inventory,int count, string name = "Зелье здоровья", string description = "восстанавливает здоровье на 5 единиц", int value = 5): base(name, description, inventory)
        {
            this.count = count;
            this.value = value;
        }
        public int Count
        {
            get { return count; }
            set { count = value; }
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"{name} x{count} - {description}");
        }
        public void Use(Character user)
        {
            Console.WriteLine($"Вы выпили {Name}");
            user.AddHealth(value);
            RemoveOne();
        }
        public void AddOne()
        {
            count++;
            if (count > 5)
            {
                Console.WriteLine($"Место закончилось, нельзя добавить еще один предмет - {Name}");
                count--;
            }
        }
        public void RemoveOne()
        {
            count--;
            if (count <= 0)
            {
                if (inventory != null)
                {
                    int Index = inventory.IndexOf(this);
                    if (Index != -1)
                    {
                        {
                            inventory.RemoveAt(Index);
                        }
                    }
                }
            }
        }
    }
}
