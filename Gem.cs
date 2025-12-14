using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Gem : Item, ISellable
    {
        private int price;
        public Gem(string  name, string description, int price, Inventory inventory) : base(name, description, inventory)
        {
            this.price = price;
        }
        public int Price
        {
            get { return price; }
        }
        public void Sell(Character user)
        {
            if (inventory != null)
            {
                Console.WriteLine($"Вы продали {Name}");
                user.AddGold(price);
                int Index = inventory.IndexOf(this);
                if (Index != -1)
                {
                    inventory.RemoveAt(Index);
                }
            }
        }
    }
}
