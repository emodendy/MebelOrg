using MebelOrg.DBcontext;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MebelOrg.Pages
{
    public partial class AddEditOrderPage : Page
    {
        private Zakaz _currentZakaz;
        private bool _isNew = false;

        public AddEditOrderPage(Zakaz selectedZakaz)
        {
            InitializeComponent();

            // Загружаем данные для комбобоксов из твоей БД
            ComboStatus.ItemsSource = ConnectionClass.connect.Status.ToList();
            ComboPynkt.ItemsSource = ConnectionClass.connect.Pynkt_vidachi.ToList();

            if (selectedZakaz == null)
            {
                // Если добавление нового заказа
                _currentZakaz = new Zakaz
                {
                    date_zakaza = DateTime.Now,
                    date_dostavka = DateTime.Now.AddDays(3),
                    id_user = ConnectionClass.CurrentUser.id_user, // Кто создал заказ                 
                };
                _isNew = true;
            }
            else
            {
                // Если редактирование существующего
                _currentZakaz = selectedZakaz;
            }

            // Привязываем объект к форме
            DataContext = _currentZakaz;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Простая проверка
                if (_currentZakaz.Id_status == 0 || _currentZakaz.id_pynkt == 0)
                {
                    MessageBox.Show("Выберите статус и пункт выдачи!");
                    return;
                }

                if (_isNew)
                    ConnectionClass.connect.Zakaz.Add(_currentZakaz);

                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ успешно сохранен!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}