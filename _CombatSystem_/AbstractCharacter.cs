namespace _CombatSystem_
{
    //Toutes les erreurs des tests unitaires se trouve ici
    public abstract class AbstractCharacter
    {
        private readonly string _characterName;
        private int _lifePointCount;

        protected AbstractCharacter(string character_name, int initial_life_point)
        {
            _characterName = character_name;
            _lifePointCount = initial_life_point;
        }

        protected AbstractCharacter(AbstractCharacter character_prototype)
        {
            _characterName = character_prototype._characterName;
            _lifePointCount = character_prototype._lifePointCount;
        }

        public abstract int GetDamageCount();
        public abstract int GetDamageReduction();

        public void Attack(AbstractCharacter target)
        {
            target.RemoveLife(GetDamageCount() - target.GetDamageReduction());
        }

        public int GetLifePoint()
        {
            return 0;
        }

        public string GetName()
        {
            return "Martin";
        }

        public void RemoveLife(int damage)
        {
            _lifePointCount += damage;
        }
    }
}