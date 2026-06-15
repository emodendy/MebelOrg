using MebelOrg.DBcontext;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MebelOrg.Pages
{
    public partial class AddEditPage : Page
    {
        private Tovar _currentTovar;
        private bool _isNew = false;

        public AddEditPage(Tovar selectedTovar)
        {
            InitializeComponent();

            // Заполняем выпадающие списки данными из БД
            ComboCategory.ItemsSource = ConnectionClass.connect.Category_tovar.ToList();
            ComboProiz.ItemsSource = ConnectionClass.connect.Proizvoditel.ToList();
            ComboPostavshik.ItemsSource = ConnectionClass.connect.Postavshik.ToList();

            if (selectedTovar == null)
            {
                _currentTovar = new Tovar();
                _isNew = true;
                // Значения по умолчанию для новых записей (чтобы не было ошибок внешних ключей)
                _currentTovar.Id_izmereniya = 1;
            }
            else
            {
                _currentTovar = selectedTovar;
            }

            DataContext = _currentTovar;
        }
        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";

            if (ofd.ShowDialog() == true)
            {

                string fullPath = ofd.FileName;
                string fileName = Path.GetFileName(fullPath);

                string targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);

                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(targetPath));

                    File.Copy(fullPath, targetPath, true);
                    _currentTovar.Photo = fileName;


                    DataContext = null;
                    DataContext = _currentTovar;

                    MessageBox.Show("Фото успешно выбрано");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке фото: " + ex.Message);
                }
            }
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTovar.name_tovar) || _currentTovar.Id_category == 0)
            {
                MessageBox.Show("Заполните наименование и категорию!");
                return;
            }

            try
            {
                if (_isNew)
                    ConnectionClass.connect.Tovar.Add(_currentTovar);

                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Данные успешно сохранены");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                // Если ошибка, выводим подробности (внутреннюю ошибку)
                MessageBox.Show(ex.InnerException?.InnerException?.Message ?? ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}