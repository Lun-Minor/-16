using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//файл отвечает за расчеты атаки, защиты, замороки
namespace пр16
{
    public class CombatService
    {
        //инкапсуляция (данные скрыты)
        private GameState _gameState;

        public CombatService(GameState gameState)
        {
            _gameState = gameState;
        }

        public int CalculatePlayerDamage()
        {
            //начальный урон игрока
            int damage = 15;
            //урон игрока с оружием
            if (_gameState.Player.CurrentWeapon != null) {
                damage += _gameState.Player.CurrentWeapon.Damage;
            }
            return damage;
        }

        public int CalculateEnemyDamage(Enemy enemy)
        {
            int damage = enemy.Attack;
            //считаем крит урон врага
            if (RandomService.Chance(enemy.CritChance))
            {
                damage *= 2;
                _gameState.AddEvent($"крит {enemy.Name} наносит {damage} урона");
                return damage;
            }
            return damage;
        }
        //урон по монстру
        public void PlayerAttack(Enemy enemy)
        {
            int damage = CalculatePlayerDamage();
            int actualDamage = damage - enemy.Defense;

            if (actualDamage < 1)
            {
                actualDamage = 1;
            }

            enemy.HP -= actualDamage;
            _gameState.AddEvent($"Вы атаковали {enemy.Name} и нанесли {actualDamage} урона.");
        }


        public void EnemyAttack(Enemy enemy)
        {
            //если игрок выбрал защиту
            if (_gameState.IsDefending)
            {
                //шанс уклона от атаки
                if (RandomService.Chance(0.4))
                {
                    _gameState.AddEvent($"Вы уклонились от атаки {enemy.Name}");
                    _gameState.IsDefending = false;
                    return;
                }

                double blockReduction = RandomService.Range(0.7, 1.0);
                int rawDamage = CalculateEnemyDamage(enemy);
                //если не удался уклон
                if (enemy.IgnoresArmor && _gameState.Player.CurrentArmor != null)
                {
                    _gameState.AddEvent($"{enemy.Name} игнорирует вашу броню");
                }
                //если есть броня
                else if (_gameState.Player.CurrentArmor != null)
                {
                    rawDamage = (int)(rawDamage * (1 - blockReduction));
                }

                if (rawDamage < 1)
                {
                    rawDamage = 1;
                }
                _gameState.Player.CurrentHealth -= rawDamage;
                _gameState.AddEvent($"Вы заблокировали атаку, но получили {rawDamage} урона.");
                _gameState.IsDefending = false;
            }
            //если игрок не выбрал защиту
            else
            {
                int damage = CalculateEnemyDamage(enemy);
                //если враг не игнорирует броню и если броня есть у игрока
                if (!enemy.IgnoresArmor && _gameState.Player.CurrentArmor != null)
                {
                    damage = damage - _gameState.Player.CurrentArmor.Defense;
                    if (damage < 1)
                    {
                        damage = 1;
                    }
                }

                _gameState.Player.CurrentHealth -= damage;
                _gameState.AddEvent($"{enemy.Name} атакует и наносит {damage} урона");
            }
            //игрок в заморозке
            if (RandomService.Chance(enemy.FreezeChance))
            {
                _gameState.IsFrozen = true;
                _gameState.AddEvent($"{enemy.Name} заморозил вас. Вы пропускаете следующий ход.");
            }
        }
        //заморозка прошла
        public bool CheckFrozen()
        {
            if (_gameState.IsFrozen)
            {
                _gameState.IsFrozen = false;
                _gameState.AddEvent("Вы оттаили и можете действовать");
                return true;
            }
            return false;
        }
    }
}