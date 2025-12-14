using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class OldBoot : Item, IDiscardable
    {
        public OldBoot(Inventory inventory, string name = "Старый ботинок", string description = "никому не нужен") : base(name, description, inventory)
        {
        }
        public void Discard()
        {
            if (inventory != null)
            {
                Console.WriteLine("Вы выбросили ботинок");
                int Index = inventory.IndexOf(this);
                if (Index != -1)
                {
                    inventory.RemoveAt(Index);
                }
            }
        }
    }
}
