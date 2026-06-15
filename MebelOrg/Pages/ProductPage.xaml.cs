using MebelOrg.DBcontext;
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

namespace MebelOrg.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Вывод ФИО или Гость
            if (ConnectionClass.CurrentUser != null)
                txtFIO.Text = $"{ConnectionClass.CurrentUser.FIO}";
            else
                txtFIO.Text = "Гость";

            if (ConnectionClass.CurrentUser.id_role == 1 || ConnectionClass.CurrentUser.id_role == 2)
            {
                AdminPanel.Visibility = Visibility.Visible;
                btnAdd.Visibility = Visibility.Visible;    // Кнопка добавления товара
                btnOrders.Visibility = Visibility.Visible; // Кнопка заказов
            }
            else
            {
                AdminPanel.Visibility = Visibility.Collapsed;
                btnAdd.Visibility = Visibility.Collapsed;
                btnOrders.Visibility = Visibility.Collapsed;
            }
            // Загрузка данных
            LoadData();
            cbSort.SelectedIndex = 0;
            cbFilter.SelectedIndex = 0;
            Refresh(null, null); // Первый запуск
            // Пример разграничения прав
            if (ConnectionClass.CurrentUser.id_role == 1)
            {
                btnAdd.Visibility = Visibility.Visible;
            }
        }

        private void Refresh(object sender, EventArgs e)
        {
            var list = ConnectionClass.connect.Tovar.ToList();

            // ПОИСК (склеиваем три поля в одну строку и ищем в ней)
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                list = list.Where(p => (p.name_tovar + p.opisanie + p.articul).ToLower().Contains(search)).ToList();
            }

            // ФИЛЬТРАЦИЯ (по индексам комбобокса)
            if (cbFilter.SelectedIndex == 1) list = list.Where(p => p.Sale < 11).ToList();
            if (cbFilter.SelectedIndex == 2) list = list.Where(p => p.Sale >= 11 && p.Sale < 15).ToList();
            if (cbFilter.SelectedIndex == 3) list = list.Where(p => p.Sale >= 15).ToList();

            // СОРТИРОВКА
            if (cbSort.SelectedIndex == 1) list = list.OrderBy(p => p.price).ToList();
            if (cbSort.SelectedIndex == 2) list = list.OrderByDescending(p => p.price).ToList();
            if (cbSort.SelectedIndex == 3) list = list.OrderBy(p => p.kolvo).ToList();
            if (cbSort.SelectedIndex == 4) list = list.OrderByDescending(p => p.kolvo).ToList();

            LBox.ItemsSource = list;
        }
        private void LoadData()
        {
            LBox.ItemsSource = ConnectionClass.connect.Tovar.ToList();
        }

        private void BtnEdit_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConnectionClass.CurrentUser.id_role == 1) (sender as Button).Visibility = Visibility.Visible;
        }

        private void BtnDelete_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConnectionClass.CurrentUser.id_role == 1) (sender as Button).Visibility = Visibility.Visible;
        }
        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            ConnectionClass.CurrentUser = null;
            NavigationService.Navigate(new LoginPage());
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPage(null));
        }
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button).DataContext as Tovar;
            NavigationService.Navigate(new AddEditPage(item));
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e) 
        {
            var item = (sender as Button).DataContext as Tovar; // Получаем товар из строки
            if (MessageBox.Show("Удалить этот товар?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                ConnectionClass.connect.Tovar.Remove(item);
                ConnectionClass.connect.SaveChanges();
                LBox.ItemsSource = ConnectionClass.connect.Tovar.ToList(); // Обновляем список
            }
        }
        private void btnOrders_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new OrderPage());
    }
}