using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class MagicRing : Item, IEquipable, ISellable
    {
        private int price;
        public MagicRing(string name, string description, int price, Inventory inventory) : base(name, description, inventory)
        {
            this.price = price;
        }
        public int Price
        {
            get { return price; }
        }
        public void Equip(Character user)
        {
            user.EquipRing(this);
        }
        public void Sell(Character user)
        {
            if (inventory != null)
            {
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
