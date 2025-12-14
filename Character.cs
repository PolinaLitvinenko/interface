using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz3
{
    internal class Character
    {
        private string name;
        private int health;
        private int maxhealth;
        private int energy;
        private int maxenergy;
        private int gold;
        private List<MagicRing> equippedring;
        private List<Armor> equippedarmor;
        private List<Weapon> equippedweapon;
        public Character(string name, int health, int maxhealth, int energy, int maxenergy, int gold, List<Armor> equippedarmor, List<Weapon> equippedweapon, List<MagicRing> equippedring)
        {
            this.name = name;
            this.health = health;
            this.energy = energy;
            this.maxenergy = maxenergy;
            this.gold = gold;
            this.equippedring = new List<MagicRing>();
            this.equippedarmor = new List<Armor>();
            this.equippedweapon = new List<Weapon>();
        }
        public string Name
        {
            get { return name; }
        }
        public int Health
        { 
            get { return health; } 
        }
        public int MaxHealth
        { 
            get { return maxhealth; } 
        }
        public int MaxEnergy
        {
            get { return maxenergy; }
        }
        public int Gold
        {
            get { return gold; }
        }
        public void AddHealth(int value)
        {
            health += value;
            if (health > 0 || health < maxhealth)
            {
                Console.WriteLine($"Текущее здоровье: {health}");
            }
            else if (health > maxhealth)
            {
                health = maxhealth;
                Console.WriteLine($"Текущее здоровье: {health}");
            }
            else if(health < 0)
            {
                health = 0;
                Console.WriteLine($"Текущее здоровье: {health}");
            }
            
        }
        public void AddEnergy(int value)
        {
            energy += value;
            if (energy < 0)
            {
                energy = 0;
            }
            if (energy > maxenergy)
            {
                energy = maxenergy;
            }
            Console.WriteLine($"Текущее количество энергии: {energy}");
        }
        public void AddGold(int value)
        {
            gold += value;
            if (gold < 0)
            {
                gold = 0;
            }
            Console.WriteLine($"Текущее количество золота: {gold}");
        }
        public void EquipWeapon(Weapon weapon)
        {
            equippedweapon.Add(weapon);
            Console.WriteLine($"Добавлена новая броня: {weapon.Name}");
        }
        public void EquipArmor(Armor armor)
        {
            equippedarmor.Add(armor);
            Console.WriteLine($"Добавлено новое оружие: {armor.Name}");
        }
        public void UnequipWeapon(Weapon weapon)
        {
            equippedweapon.Remove(weapon);
            Console.WriteLine($"броня {weapon.Name}” снята");
        }
        public void EquipRing(MagicRing magicring)
        {
            equippedring.Add(magicring);
            Console.WriteLine($"Добавлено новое оружие: {magicring.Name}");
        }
        public void UnequipRing(MagicRing magicring)
        {
            equippedring.Remove(magicring);
            Console.WriteLine($"броня {magicring.Name}” снята");
        }
        public void UnequipArmor(Armor armor)
        {
            equippedarmor.Remove(armor);
            Console.WriteLine($"Oружие {armor.Name} убрано");
        }
        public void ShowInfo()
        {
            Console.WriteLine("----- Персонаж -----");
            Console.WriteLine($"{name}:");
            Console.WriteLine($"Текущее здоровье: {Health}");
            Console.WriteLine($"Текущее количество энергии: {energy}");
            Console.WriteLine($"Текущее количество золота: {gold}");
            if (equippedweapon.Count != 0)
            {
                Console.Write("Экипированная броня: ");
                for (int i = 0; i < equippedweapon.Count; i++)
                {
                    Console.Write(equippedweapon[i].Name + " ");
                }
                Console.WriteLine($"\n");
            }
            else
            {
                Console.WriteLine("Нет надетой брони");
            }
            if(equippedarmor.Count != 0)
            {
                Console.Write("Экипированное оружие: ");
                for (int i = 0; i < equippedarmor.Count; i++)
                {
                    Console.Write(equippedarmor[i].Name + " ");
                }
                Console.WriteLine($"\n");
            }
            else
            {
                Console.WriteLine("У персонажа нет оружия");
            }
            if(equippedring.Count != 0)
            {
                Console.Write("Экипированное кольцо: ");
                for (int i = 0; i < equippedring.Count; i++)
                {
                    Console.Write(equippedweapon[i].Name + " ");
                }
                Console.WriteLine($"\n");
            }
            else
            {
                Console.WriteLine("У персонажа нет кольца");
            }
            Console.WriteLine("--------------------");
        }
    }
    
}
