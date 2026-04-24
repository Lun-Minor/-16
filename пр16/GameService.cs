using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//файл отвечает за логику игры
namespace пр16
{ 
    public enum GameEvent //перечисление категорий, что может попасться 
    {
        Enemy,
        Chest,
        Boss
    }
    public class GameService 
                             
    {
        private GameState _gameState; //инкапсуляция
        private CombatService _combatService; //инкапсуляция

        public GameState GameState => _gameState;

        public GameService()
        {
            StartNewGame();
        }

        public void StartNewGame()
        {
            _gameState = new GameState(); // создается игра
            _combatService = new CombatService(_gameState); //создается ссервис с этой игрой
            _gameState.AddEvent("Игра начата! Добро пожаловать в подземелье!");
        }

        public GameEvent GenerateEvent()
        {
            //проверка появился ли босс, если этаж делится на 10
            bool isBossBattle = _gameState.Player.Floor % 10 == 0 && _gameState.Player.Floor > 0;
            //появление босса
            if (isBossBattle)
            {
                return GameEvent.Boss;
            }
            //возвращение врага или сундук
            return RandomService.Chance(0.5) ? GameEvent.Enemy : GameEvent.Chest;
        }
        //создание врага
        public List<Enemy> GenerateEnemies(bool isBoss = false)
        {//получаем список врагов
            var enemies = new List<Enemy>();
            //если это босс, создаем босса
            if (isBoss)
            {
                enemies.Add(GenerateBoss());
            }
            else
            {
                // иначе определяем количество врагов и создаем
                int enemyCount = RandomService.Next(1, 4);
                for (int i = 0; i < enemyCount; i++)
                {
                    enemies.Add(GenerateRandomEnemy());
                }
            }
            return enemies;
        }
        //создание рандомного врага
        private Enemy GenerateRandomEnemy()
        {
            int type = RandomService.Next(1, 4); //рандомный враг

            switch (type)
            {
                case 1:
                    return new Enemy("Гоблин", "Гоблин", 30, 12, 3, 0.2, 0, false);
                case 2:
                    return new Enemy("Скелет", "Скелет", 40, 10, 5, 0, 0, true);
                case 3:
                    return new Enemy("Маг", "Маг", 25, 15, 2, 0, 0.15, false);
                default:
                    return new Enemy("Гоблин", "Гоблин", 30, 12, 3, 0.2, 0, false);
            }
        }
        //генерация рандомного босса
        private Boss GenerateBoss()
        {
            int type = RandomService.Next(1, 5);

            switch (type)
            {
                case 1:
                    return new Boss("ВВГ", "Гоблин", (int)(30 * 2.0), (int)(12 * 1.5), (int)(3 * 1.2), 0.3, 0, false, "+10% к шансу крита");
                case 2:
                    return new Boss("Ковальский", "Скелет", (int)(40 * 2.5), (int)(10 * 1.3), (int)(5 * 1.4), 0, 0, true, "—");
                case 3:
                    return new Boss("Архимаг C++", "Маг", (int)(25 * 1.8), (int)(15 * 1.6), (int)(2 * 1.1), 0, 0.25, false, "+10% к шансу заморозки");
                case 4:
                    return new Boss("Пестов C—", "Скелет", (int)(40 * 1.3), (int)(10 * 1.8), (int)(5 * 0.6), 0, 0.3, true, "+15% шанс заморозки");
                default:
                    return new Boss("ВВГ", "Гоблин", 60, 18, 3, 0.3, 0, false, "+10% к шансу крита");
            }
        }
        //генерация предмета
        public object GenerateChestItem()
        {
            int type = RandomService.Next(1, 6);

            switch (type)
            {
                case 1:
                    return new Weapon("Стальной меч", RandomService.Next(5, 15));
                case 2:
                    return new Weapon("Алмазный меч", RandomService.Next(30, 70));
                case 3:
                    return new Armor("Стальная броня", RandomService.Next(3, 10));
                case 4:
                    return new Armor("Алмазная броня", RandomService.Next(20, 50));
                case 5:
                    return "health";
                default:
                    return null;
            }
        }
        //какой предмет
        public void ApplyItem(object item) //полиморфизм (единный метод для разных объектов)
        {
            if (item is Weapon weapon)
            {
                _gameState.AddEvent($"Найдено оружие: {weapon.GetInfo()}");
            }
            else if (item is Armor armor)
            {
                _gameState.AddEvent($"Найдена броня: {armor.GetInfo()}");
            }
            else if (item is string && (string)item == "health")
            {
                _gameState.Player.HealFull();
                _gameState.AddEvent($"Найдено зелье здоровья. Вы полностью вылечены.");
            }
        }
        //экипировка оружия
        public void EquipWeapon(Weapon weapon)
        {
            if (_gameState.Player.CurrentWeapon != null)
            {
                _gameState.AddEvent($"Заменено: {_gameState.Player.CurrentWeapon.GetInfo()} на {weapon.GetInfo()}");
            }
            else
            {
                _gameState.AddEvent($"Экипировано: {weapon.GetInfo()}");
            }
            _gameState.Player.CurrentWeapon = weapon;
        }
        //экипировка брони
        public void EquipArmor(Armor armor)
        {
            if (_gameState.Player.CurrentArmor != null)
            {
                _gameState.AddEvent($"Заменено: {_gameState.Player.CurrentArmor.GetInfo()} на {armor.GetInfo()}");
            }
            else
            {
                _gameState.AddEvent($"Экипировано: {armor.GetInfo()}");
            }
            _gameState.Player.CurrentArmor = armor;
        }
        //переход на следующий этаж
        public void NextFloor()
        {
            _gameState.Player.Floor++;
            _gameState.AddEvent($"- Переход на этаж {_gameState.Player.Floor} -");
        }
        //атака игрока
        public void PlayerAttack()
        {
            if (_gameState.CurrentEnemies.Any(e => e.IsAlive)) //если хоть какой то враг жив
            {
                //берем за цель первого живого врага
                var target = _gameState.CurrentEnemies.First(e => e.IsAlive);
                _combatService.PlayerAttack(target);
                //если враг повержен
                if (!target.IsAlive)
                {
                    _gameState.AddEvent($"{target.Name} повержен");
                    _gameState.CurrentEnemies.Remove(target);
                }
                //если враг/враги живы 
                if (_gameState.CurrentEnemies.Any(e => e.IsAlive))
                {
                    //для каждого врага который жив
                    foreach (var enemy in _gameState.CurrentEnemies.Where(e => e.IsAlive))
                    {
                        //атакуем врага
                        _combatService.EnemyAttack(enemy);
                        //если игрок умер, то цикл закрывается
                        if (!_gameState.Player.IsAlive) break;
                    }
                }
            }
        }
        //защита игрока
        public void PlayerDefend()
        {
            //если игрок решил выбрать защиту
            _gameState.IsDefending = true;
            _gameState.AddEvent("Вы встали в защитную стойку");
            //урон каждого живого врага
            foreach (var enemy in _gameState.CurrentEnemies.Where(e => e.IsAlive))
            {
                _combatService.EnemyAttack(enemy);
                //если игрок умер, то цикл закрывается
                if (!_gameState.Player.IsAlive) break;
            }
        }
        //заморозка
        public bool IsPlayerFrozen()
        {
            return _combatService.CheckFrozen();
        }
        //конец игры 
        public bool IsGameOver()
        {
            return !_gameState.Player.IsAlive;
        }
    }

    
}