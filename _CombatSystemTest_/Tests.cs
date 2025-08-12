#pragma warning disable NUnit2005

using System;
using _CombatSystem_;
using NUnit.Framework;

namespace _Tests_
{
    [TestFixture]
    public class Tests
    {
        [Test]
        public void WarriorVsDungeon()
        {
            Warrior warrior_instance = new Warrior("Alric");
            Dungeon dungeon_instance = new Dungeon(1);

            Assert.AreEqual(130, warrior_instance.GetLifePoint());

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(128, warrior_instance.GetLifePoint());

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(128, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(2);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(117, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(3);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(66, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(4);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(-1, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(5);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(-1, warrior_instance.GetLifePoint());
        }

        [Test]
        public void MageVsDungeon()
        {
            Mage mage_instance = new Mage("Elara");
            Dungeon dungeon_instance = new Dungeon(1);

            mage_instance.AddSpell(new Spell(7, 0));

            Assert.AreEqual(90, mage_instance.GetLifePoint());

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(88, mage_instance.GetLifePoint());

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(88, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(2);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(80, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(3);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(52, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(4);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(0, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(5);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(0, mage_instance.GetLifePoint());
        }

        [Test]
        public void WarriorWithArmorVsDungeon()
        {
            Warrior warrior_instance = new Warrior("Alric");
            Dungeon dungeon_instance = new Dungeon(1);

            warrior_instance.AddArmor(2);

            Assert.AreEqual(130, warrior_instance.GetLifePoint());

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(130, warrior_instance.GetLifePoint());

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(130, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(2);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(127, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(3);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(100, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(4);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(-1, warrior_instance.GetLifePoint());

            dungeon_instance = new Dungeon(5);

            dungeon_instance.Enter(warrior_instance);

            Assert.AreEqual(-1, warrior_instance.GetLifePoint());
        }

        [Test]
        public void MageWithDefenseVsDungeon()
        {
            Mage mage_instance = new Mage("Elara");
            Dungeon dungeon_instance = new Dungeon(1);

            mage_instance.AddSpell(new Spell(7, 0));
            mage_instance.AddSpell(new Spell(0, 1));

            Assert.AreEqual(90, mage_instance.GetLifePoint());

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(89, mage_instance.GetLifePoint());

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(89, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(2);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(84, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(3);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(63, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(4);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(0, mage_instance.GetLifePoint());

            dungeon_instance = new Dungeon(5);

            dungeon_instance.Enter(mage_instance);

            Assert.AreEqual(0, mage_instance.GetLifePoint());
        }


        [Test]
        public void Warrior_Attack_ReducesTargetLife()
        {
            Warrior warrior = new Warrior("Conan");
            Enemy enemy = new Enemy("Goblin", 50, 5, 0, 5);

            warrior.Attack(enemy);

            Assert.AreEqual(45, enemy.GetLifePoint());
        }

        [Test]
        public void Warrior_AddArmor_IncreasesDamageReduction()
        {
            Warrior warrior = new Warrior("Arthur");
            warrior.AddArmor(5);

            Assert.AreEqual(5, warrior.GetDamageReduction());
        }

        [Test]
        public void Warrior_Attack_WithArmor_ReducesDamageEffectively()
        {
            Warrior warrior = new Warrior("Thor");
            Enemy enemy = new Enemy("Troll", 50, 5, 2, 5);
            warrior.AddArmor(3);

            warrior.Attack(enemy);
            Assert.AreEqual(47, enemy.GetLifePoint());
        }

        [Test]
        public void Warrior_ArmorCanBeAddedMultipleTimes()
        {
            Warrior warrior = new Warrior("Hector");
            warrior.AddArmor(5);
            warrior.AddArmor(2);

            Assert.AreEqual(7, warrior.GetDamageReduction());
        }

        [Test]
        public void Warrior_DamageReductionNeverGoesBelowZero()
        {
            Warrior warrior = new Warrior("Achille");
            warrior.AddArmor(15);
            Enemy enemy = new Enemy("Centaur", 100, 5, 0, 5);
            warrior.Attack(enemy);

            Assert.AreEqual(95, enemy.GetLifePoint());
        }

        [Test]
        public void Mage_Attack_AddsUpSpellDamage()
        {
            Mage mage = new Mage("Merlin");
            mage.AddSpell(new Spell(10, 2));
            mage.AddSpell(new Spell(5, 1));
            Enemy enemy = new Enemy("Dragon", 100, 5, 0, 5);

            mage.Attack(enemy);

            Assert.AreEqual(85, enemy.GetLifePoint()); // (10 + 5) - 0 = 15 de dégâts
        }

        [Test]
        public void Mage_Attack_WithSpellProtection_ReducesDamageEffectively()
        {
            Mage mage = new Mage("Gandalf");
            mage.AddSpell(new Spell(10, 2));
            mage.AddSpell(new Spell(5, 3));
            Enemy enemy = new Enemy("Orc", 100, 5, 2, 5);

            mage.Attack(enemy);

            Assert.AreEqual(87, enemy.GetLifePoint());
        }

        [Test]
        public void Mage_NoSpells_DealsNoDamage()
        {
            Mage mage = new Mage("Morgana");
            Enemy enemy = new Enemy("Ghost", 100, 5, 0, 5);

            mage.Attack(enemy);

            Assert.AreEqual(100, enemy.GetLifePoint());
        }

        [Test]
        public void Mage_SpellProtectionCanBeAddedMultipleTimes()
        {
            Mage mage = new Mage("Radagast");
            mage.AddSpell(new Spell(1, 1));
            mage.AddSpell(new Spell(2, 2));
            mage.AddSpell(new Spell(3, 3));

            Assert.AreEqual(6, mage.GetDamageReduction());
        }

        [Test]
        public void Hero_Names()
        {
            Mage mage = new Mage("Radagast");
            Warrior warrior = new Warrior("Hector");

            Assert.AreEqual("Radagast", mage.GetName());
            Assert.AreEqual("Hector", warrior.GetName());
        }
    }
}