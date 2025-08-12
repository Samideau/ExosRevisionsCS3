namespace _CombatSystem_
{
    public class Warrior : AbstractHero
    {
        private int _meleeDamage = 5;
        private intt _armorValue = 0;

        public Warrior(string character_name) : base(character_name, 130)
        {

        }

        public void AddArmor( armor_value)
        {
            _armorValue += armor_value;
        }

        public override int GetDamageCount()
        {
            return _meleeDamage;
        }

        public override int GetDamageReduction()
        {
            return _armorValue
        }
    }
}