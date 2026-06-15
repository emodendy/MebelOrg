using MebelOrg.DBcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity; // ОБЯЗАТЕЛЬНО ДОБАВЬ ЭТО для работы .Include()
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MebelOrg.Pages
{
    public partial class OrderPage : Page
    {
        public OrderPage() => InitializeComponent();

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Показываем кнопку добавления только админу (роль 1)
            if (ConnectionClass.CurrentUser.id_role == 1)
                btnAddOrder.Visibility = Visibility.Visible;
            else
                btnAddOrder.Visibility = Visibility.Collapsed;

            Refresh();
        }

        private void Refresh()
        {
            try
            {
                // Загружаем заказы со всей цепочкой связей
                LBoxOrders.ItemsSource = ConnectionClass.connect.Zakaz
                    .Include(z => z.Status)
                    .Include(z => z.Pynkt_vidachi.Street.City)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        // Этот метод теперь называется BtnEdit_Click, чтобы совпасть с ошибкой из XAML
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button).DataContext as Zakaz;
            if (item != null)
            {
                NavigationService.Navigate(new AddEditOrderPage(item));
            }
        }

        // Универсальный метод удаления
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button).DataContext as Zakaz;
            if (item == null) return;

            if (MessageBox.Show($"Удалить заказ №{item.code}?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    // 1. Удаляем состав заказа, чтобы не нарушать связи в БД
                    var sostav = ConnectionClass.connect.sostav_zakaza.Where(s => s.id_zakaz == item.Id_zakaza).ToList();
                    ConnectionClass.connect.sostav_zakaza.RemoveRange(sostav);

                    // 2. Удаляем сам заказ
                    ConnectionClass.connect.Zakaz.Remove(item);

                    ConnectionClass.connect.SaveChanges();
                    MessageBox.Show("Заказ успешно удален");
                    Refresh();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message);
                }
            }
        }

        // Проверка прав для кнопок внутри списка
        private void AdminBtn_Loaded(object sender, RoutedEventArgs e)
        {
            if (ConnectionClass.CurrentUser.id_role != 1)
                (sender as Button).Visibility = Visibility.Collapsed;
            else
                (sender as Button).Visibility = Visibility.Visible;
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage(null));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}