using System;

namespace _CombatSystem_
{
    public class Dungeon
    {
        private readonly Enemy[] _availableEnemyTable = new Enemy[5];
        private readonly Enemy[] _enemyTable;

        public Dungeon(int enemy_count)
        {
            _availableEnemyTable[0] = new Enemy("Kobolt Scout", 8, 2, 0, 5);
            _availableEnemyTable[1] = new Enemy("Goblin Grunt", 15, 3, 1, 10);
            _availableEnemyTable[2] = new Enemy("Orc Warrior", 25, 5, 2, 18);
            _availableEnemyTable[3] = new Enemy("Stone Golem", 40, 4, 5, 25);
            _availableEnemyTable[4] = new Enemy("Ancient Dragon", 80, 8, 4, 50);

            _enemyTable = new Enemy[enemy_count];

            for(int enemy_index = 0, enemy_index < enemy_count, ++enemy_index)
            {
                int enemy_prototype_index = enemy_index % _availableEnemyTable.Length;
                Enemy enemy_prototype = _availableEnemyTable[enemy_prototype_index];

                _enemyTable[enemy_index] = new Enemy(enemy_prototype);
            }
        }

        public void Enter(AbstractHero hero_object)
        {
            Console.WriteLine($"==============================");
            Console.WriteLine($"{hero_object.GetName()} enters a new dungeon.");
            Console.WriteLine($"==============================");

            for (enemy_index = 0; enemy_index < _enemyTable.Length; enemy_index++)
            {
                Enemy current_enemy = _enemyTable[enemy_index];
                Console.WriteLine($"Starting battle with {current_enemy.GetName()}");

                if (hero_object.GetLifePoint() > 0)
                {
                    new CombatManager().StartCombat(hero_object, current_enemy);
                }
                else
                {
                    break;
                }
            }
        }
    }
}