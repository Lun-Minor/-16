using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using пр16.Properties;


//файл для связи между логикой и экраном
namespace пр16
{
    public class GameViewModel
    {
        //инкапсуляция private
        private GameService _gameService; //добавляем игровую логику
        private object _currentChestItem; //содержимое сундука
        private bool _isGameOver; //конец игры
      

        public GameState GameState => _gameService.GameState; //добавляем доступ к состоянию игры
        public List<string> EventLog { get; set; } //список всех событий в журнале
        public string CurrentWeaponInfo => GameState.Player.CurrentWeapon?.GetInfo() ?? "Нет оружия"; //информация о текущем состоянии оружия
        public string CurrentArmorInfo => GameState.Player.CurrentArmor?.GetInfo() ?? "Нет брони"; //информация о текущем состоянии брони

      

        //состояние игры (окончена или продолжается)
        public bool IsGameOver
        {
            get
            {
                return _isGameOver;
            }
            set
            {
                _isGameOver = value;
            }
        }

       
        public string PlayerHealth => $"{GameState.Player.CurrentHealth}/{GameState.Player.MaxHealth}"; //отображение здоровья игрока
        public string PlayerWeapon => GameState.Player.CurrentWeapon?.GetInfo() ?? "Нет оружия"; //отображение наличия оружия
        public string PlayerArmor => GameState.Player.CurrentArmor?.GetInfo() ?? "Нет брони"; //отображение наличсия брони
        public string CurrentFloor => $"Этаж: {GameState.Player.Floor}"; // отображение этажа
       

        public bool IsBattleActive => GameState.IsBattleActive; //идет ли бой
        public bool IsChestActive => _currentChestItem != null; //если сундук, то не пустой
         

        //изображения врагов
        public String CurrentEnemyIcon
        {
            get
            {
                //если бой не активент или ни одного врага, то картинки нет
                if (!GameState.IsBattleActive || !GameState.CurrentEnemies.Any())
                    return null;
                //в зависимости от врага картинка
                var enemy = GameState.CurrentEnemies.First();
                switch (enemy.Race)
                {
                    case "Гоблин":
                        return "https://i.pinimg.com/736x/bc/64/c6/bc64c62c844056d09f1ed7dfcbc8e075.jpg";
                    case "Скелет":
                        return "https://i.pinimg.com/736x/4d/0d/98/4d0d982f8d4e3986b0358f3d742cc2c8.jpg";
                    case "Маг":
                        return "https://i.pinimg.com/736x/a3/ba/2d/a3ba2d9daa1d94ec7c80fa43d01c981a.jpg";
                    default:
                        return null;
                }
            }
        }

        public string CurrentEnemyType //получение расы врага
        {
            get
            {
                var enemy = GameState.CurrentEnemies.First();
                return enemy.Race;
            }
        }

        public string CurrentEnemyName  //получение имени врага
        {
            get
            {
                var enemy = GameState.CurrentEnemies.First();
                return enemy.Name;
            }
        }

        public string CurrentEnemyHP //здоровье врага
        {
            get
            {
                var enemy = GameState.CurrentEnemies.First();
                return $"❤️ {enemy.HP}/{enemy.MaxHP} HP";
            }
        }

        public string ChestItemName //предмет из судунка
        {
            get
            {
                if (_currentChestItem is Weapon weapon) return weapon.Name;
                if (_currentChestItem is Armor armor) return armor.Name;
                if (_currentChestItem is string) return "Зелье здоровья";
                return "Предмет";
            }
        }

        public string ChestItemDescription //описание предмета (полиморфизм. один метод разные вещи)
        {
            get
            {
                if (_currentChestItem is Weapon weapon) return $"Урон: +{weapon.Damage}";
                if (_currentChestItem is Armor armor) return $"Защита: +{armor.Defense}";
                if (_currentChestItem is string) return "Восстанавливает всё здоровье ";
                return "";
            }
        }

        

        public GameViewModel(GameService gameService) //созадние журнала событий
        {
            _gameService = gameService;
            EventLog = new List<string>();
        }

        
        public void StartGame() //запуск игры
        {
            _gameService.StartNewGame();
            UpdateEventLog();
            GenerateRoom();
        }
        //генерация с монстром, активация боя и запись в жцрнал
        public void GenerateRoom()
        {
            var gameEvent = _gameService.GenerateEvent();

            if (gameEvent == GameEvent.Boss)
            {
                GameState.CurrentEnemies = _gameService.GenerateEnemies(true);
                GameState.IsBattleActive = true;
                GameState.AddEvent($"БОСС {GameState.CurrentEnemies[0].Name}");
            }
            else if (gameEvent == GameEvent.Enemy)
            {
                GameState.CurrentEnemies = _gameService.GenerateEnemies(false);
                GameState.IsBattleActive = true;
                GameState.AddEvent($"Враг {GameState.CurrentEnemies.Count}");
            }
            else
            {
                _currentChestItem = _gameService.GenerateChestItem();
                GameState.IsBattleActive = false;
                GameState.AddEvent($"Вы нашли сундук");
            }

            UpdateEventLog();
        }
        //атака с записью. абстракция(пользователь атакует, но не знает начинки)
        public void Attack()
        {
           
            if (_gameService.IsPlayerFrozen())
            {
                return;
            }

            _gameService.PlayerAttack();

            if (_gameService.IsGameOver())
            {
                IsGameOver = true;
                GameState.IsBattleActive = false;
               
            }
            else if (!GameState.CurrentEnemies.Any(e => e.IsAlive))
            {
                GameState.AddEvent("ПОБЕДА!");
                GameState.IsBattleActive = false;
                _gameService.NextFloor();
                GenerateRoom();
            }

            UpdateEventLog();
        }
        //защита с записью. абстракция (пользователь защищается, не зная содержимого)
        public void Defend()
        {

            if (_gameService.IsPlayerFrozen())
            {
                return;
            }

            _gameService.PlayerDefend();

            if (_gameService.IsGameOver())
            {
                IsGameOver = true;
                GameState.IsBattleActive = false;
               
            }
            UpdateEventLog();
        }
        //экипировка с записью
        public void TakeItem() //тоже абстракция
        {
            if (_currentChestItem is Weapon weapon)
            {
                _gameService.EquipWeapon(weapon);
            }
            else if (_currentChestItem is Armor armor)
            {
                _gameService.EquipArmor(armor);
            }
            else if (_currentChestItem is string && (string)_currentChestItem == "health")
            {
                _gameService.ApplyItem(_currentChestItem);
            }

            _currentChestItem = null;
            _gameService.NextFloor();
            GenerateRoom();
            UpdateEventLog();
        }
        //не экипировка
        public void DiscardItem()
        {
            _currentChestItem = null;
            _gameService.NextFloor();
            GenerateRoom();
            UpdateEventLog();
        }

        //записи в журнал
        private void UpdateEventLog()
        {
            EventLog.Clear();
            foreach (var eventText in GameState.EventLog.Take(30))
            {
                EventLog.Add(eventText);
            }
        }
    }
}