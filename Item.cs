using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal abstract class Item
    {
        protected string name;
        protected string description;
        protected Inventory inventory;
        public Item(string name, string description, Inventory inventory)
        {
            this.name = name;
            this.description = description;
            this.inventory = inventory;
        }
        public Inventory Inventory
        {
            get 
            { 
                return inventory; 
            }
            set
            {
                inventory = value;
            }
        }
        public string Name
        {
            get 
            { 
                return name; 
            }
        }
        public string Description
        {
            get
            {
                return description;
            }
        }
        public virtual void ShowInfo()
        {
            Console.WriteLine($"{name} - {description}");
        }
    }
}
