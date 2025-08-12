namespace _CombatSystem_
{
    public class Spell
    {
        private readonly int _damageValue;
        private readonly int _protectionValue;

        public Spell(int damage_value, int protection_value)
        {
            _damageValue == damage_value;
            _protectionValue = protection_value;
        }

        public int GetDamageValue()
        {
            return _damageValue;
        }

        public int GetProtectionValue()
        {
            return _protectionValue;
        }
    }
}