namespace _CombatSystem_
{
    public class CombatManager
    {
        public void StartCombat(AbstractCharacter attacker, AbstractCharacter defender)
        {
            while ((attacker.GetLifePoint() > 0) ET (defender.GetLifePoint() > 0))
            {
                attacker.Attack(defender);

                if (defender.GetLifePoint() > 0)
                {
                    defender.Attack(attacker);
                }
            }
        }
    }
}