using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace пр16
{
    public partial class GamePage : Window
    {
        //инкапсуляция
        private GameService _gameService;
        private GameViewModel _viewModel;

        public GamePage()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            _gameService = new GameService(); //создаем игровой сервис
            _viewModel = new GameViewModel(_gameService); //передаем сервис в модель
            _viewModel.StartGame(); //запуск игры
            DataContext = _viewModel; //самое первый экран (начальный)

        }
        //обновление данных на экране
        private void UpdateBinding()
        {
            DataContext = null; //очищаем данные на экране
            DataContext = _viewModel; //получаем новые данные на экран
        }


        private void Attack_Click(object sender, RoutedEventArgs e)
        {
           
            _viewModel.Attack(); //делаем атаку
            UpdateBinding(); //обновляем здоровье врага

            if (_viewModel.IsGameOver)  //если во время аттак здоровье <= 0, то вызываем метод проигрыша
            {
                OnGameOver();
            }
        }

        private void Defend_Click(object sender, RoutedEventArgs e)
        {
           
            _viewModel.Defend();
            UpdateBinding();

            if (_viewModel.IsGameOver)  //если во время защиты здоровье <= 0, то вызываем метод проигрыша
            {
                OnGameOver();
            }
        }

        private void TakeItem_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.TakeItem(); //получаем предмет
            UpdateBinding(); //обновляем данные
        }

        private void DiscardItem_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.DiscardItem(); //выбрасываем предмет и обновляем данные
            UpdateBinding();
        }

     //проигрыш
        private void OnGameOver()
        {
            var result = MessageBox.Show( "ВЫ ПОГИБЛИ В ПОДЗЕМЕЛЬЕ\n" +
                $"Вы прошли {_viewModel.GameState.Player.Floor} этажей\n" +
                "Хотите начать заново?", "Игра окончена",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                RestartGame(); //перезапуск
            }
            else
            {
                Application.Current.Shutdown();  //выход из игры
            }

        }

        private void RestartGame()
        {
            _gameService = new GameService(); //новый сервис
            _viewModel = new GameViewModel(_gameService); //новый экран с сервисом
            DataContext = _viewModel; //новые данные
            _viewModel.StartGame(); //новый запуск игры
            UpdateBinding(); //обновляется вся игиа на game page
        }
    }
}