using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Armor : Item, IEquipable
    {
        public Armor(string name, string description, Inventory inventory) : base(name, description, inventory)
        {
        }
        public void Equip(Character user)
        {
            user.EquipArmor(this);
        }
    }
}
