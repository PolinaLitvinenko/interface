using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Food : Item, IUsable, IStackable
    {
        private int value;
        private int count;
        public Food(string name, string description, int value, Inventory inventory, int count) : base(name, description, inventory)
        {
            this.value = value;
            this.count = count;
        }
        public int Count
        {
            get { return count; }
            set { count = value; }
        }
        
        public void Use(Character user)
        {
            Console.WriteLine($"Вы съели {Name}");
            user.AddEnergy(value);
            RemoveOne();
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"{name} x{count} - {description}");
        }
        public void AddOne()
        {
            count++;
            if(count > 10)
            {
                Console.WriteLine($"Место закончилось, нельзя добавить еще один предмет - {Name}");
                count--;
            }
        }
        public void RemoveOne()
        {
            count--;
            if (count == 0)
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
