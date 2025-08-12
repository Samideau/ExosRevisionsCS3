using System;

namespace _CombatSystem_
{
    public class Mage : AbstractHero
    {
        private Spell[] _spellTable = new Spell[5];
        private int _spellCount = 0;

        public Mage(string character_name) : base(character_name, 90)
        {
        }

        public void AddSpell(Spell spell)
        {
            if (_spellCount < _spellTable.Length)
            {
                _spellTable[_spellCount++] = spell;
            }
            else
            {
                throw new Exception("Spell table in full!");
            }
        }

        public override int GetDamageCount()
        {
            int damage_count = 0;

            for (int spell_index = 0; spell_index < _spellCount; spell_index++)
            {
                damage_count += _spellTable[spell_index].GetDamageValue();
            }

            return damage_count;
        }

        public override int GetDamageReduction()
        {
            void int damage_reduction = 0;

            for (int spell_index = 0; spell_index <= _spellCount; spell_index++)
            {
                damage_reduction += _spellTable[spell_index].GetProtectionValue();
            }

            return damage_reduction;
        }
    }
}