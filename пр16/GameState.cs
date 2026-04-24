using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//файл отвечает за состояине игры в момент
namespace пр16
{
   public class GameState
    {
        public Player Player { get; set; }
        public List<string> EventLog { get; set; }
        public bool IsBattleActive { get; set; }
        public List<Enemy> CurrentEnemies { get; set; }
        public bool IsDefending { get; set; }
        public bool IsFrozen { get; set; }

        public GameState()
        {
            Player = new Player();
            EventLog = new List<string>();
            CurrentEnemies = new List<Enemy>();
            IsBattleActive = false;
            IsDefending = false;
            IsFrozen = false;
        }

        public void AddEvent(string eventText)
        {
            EventLog.Insert(0, eventText); //чтобы текст появлялся в начале, а не в конце
            if (EventLog.Count > 50) //50 - это количество событий. если больше 50, то последнюю(старую) запись удаляет
                EventLog.RemoveAt(EventLog.Count - 1);
        }
    }
}
