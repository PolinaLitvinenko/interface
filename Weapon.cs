using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Weapon : Item, IEquipable
    {
        public Weapon(string name, string description,Inventory inventory) : base(name, description, inventory)
        {
        }
        public void Equip(Character user)
        {
            user.EquipWeapon(this);
        }
    }
}
