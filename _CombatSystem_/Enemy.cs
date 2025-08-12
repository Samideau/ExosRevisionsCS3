namespace _CombatSystem_
{
    public class Enemy : AbstractCharacter
    {
        private int _damageCount;
        private int _defenseValue;
        private int _deathXpReward;

        public Enemy(string character_name, int initial_life_point, int damage_count, int defense_value, int death_xp_reward) : this(character_name, initial_life_point)
        {
           _damageCount = damage_count;
           _defenseValue = defense_value;
           _deathXpReward = death_xp_reward;
        }
        public Enemy(Enemy enemy_prototype) : base(enemy_prototype)
        {
            _damageCount = enemy_prototype._damageCount;
            _defenseValue = enemy_prototype._defenseValue;
            _deathXpReward = enemy_prototype._deathXpReward;
        }

        public override int GetDamageCount()
        {
            return _damageCount;
        }

        public override int GetDamageReduction()
        {
            return _defenseValue;
        }
    }
}