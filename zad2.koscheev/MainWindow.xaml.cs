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

namespace zad2.koscheev
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Shop sh;
        private Playlist pl;
        public MainWindow()
        {
            InitializeComponent();
            sh = new Shop();
            sh.Create("кола", 85, 10);
            sh.Create("чипсы", 65, 5);
            sh.Create("шоколад", 120, 3);
            pl = new Playlist();
            pl.AddS("песня сани", "trigger");
            pl.AddS("ногами вверх", "goddamn");
            pl.AddS("сыр", "migas");
            UpdateShopDisplay();
            UpdatePlaylistDisplay();
        }
        //Magazin
        private void BtnAddProduct_click(object sender, RoutedEventArgs e)
        {
            try
            {
                string n = txtProductName.Text.Trim();
                if (string.IsNullOrEmpty(n))
                {
                    MessageBox.Show("введите название товара");
                    return;
                }
                if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
                {
                    MessageBox.Show("введите корректную цену");
                    return;
                }
                if (!int.TryParse(txtProductCount.Text, out int count) || count <= 0)
                {
                    MessageBox.Show("введите корректное количество");
                    return;
                }
                sh.Create(n, price, count);
                txtProductCount.Text = " ";
                txtProductName.Text = " ";
                txtProductPrice.Text = " ";
                UpdateShopDisplay();
                MessageBox.Show("товар добавлен");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }
        private void BtnSell_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string n = txtSellName.Text.Trim();
                if (string.IsNullOrEmpty(n))
                {
                    MessageBox.Show("введите название товара для продажи");
                    return;
                }
                string res = sh.Sell(n);
                MessageBox.Show(res);
                txtSellName.Text = " ";
                UpdateShopDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void UpdateShopDisplay()
        {
            txtShopList.Text = sh.FetAllP();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            UpdateShopDisplay();
        } 
        
        //Playlist

        private void UpdatePlaylistDisplay()
        {
            txtPlaylist.Text = pl.GAS();
        }

        private void BtnAddSong_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string a = txtAuthor.Text.Trim();
                string t = txtTitle.Text.Trim();
                if (String.IsNullOrEmpty(a) || string.IsNullOrEmpty(t))
                {
                    MessageBox.Show("введите автора и название песни");
                    return;
                }
                pl.AddS(a, t);
                txtAuthor.Text = " ";
                txtTitle.Text = " ";
                UpdatePlaylistDisplay();
                MessageBox.Show("песня добавлена");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                pl.PS();
                UpdatePlaylistDisplay();
                MessageBox.Show(pl.GCI());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                pl.Next();
                UpdatePlaylistDisplay();
                MessageBox.Show(pl.GCI());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                pl.GTS();
                UpdatePlaylistDisplay();
                MessageBox.Show(pl.GCI());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnGoTo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIndex.Text, out int index) || index <= 0)
                {
                    MessageBox.Show("введите корректный номер");
                    return;
                }
                pl.GTI(index - 1);
                UpdatePlaylistDisplay();
                MessageBox.Show(pl.GCI());
                txtIndex.Text = " ";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIndex.Text, out int index) || index <= 0)
                {
                    MessageBox.Show("введите корректный номер для удаления");
                    return;
                }
                if (pl.RA(index - 1))
                {
                    UpdateDefaultStyle();
                    MessageBox.Show("песня удалена");
                }
                else MessageBox.Show("неверный номер");
                txtIndex.Text = " ";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex}");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("очистить весь плейлист?", "да", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                pl.Clear();
                UpdatePlaylistDisplay();
                MessageBox.Show("плейлист очищен");
            }
        }
    }
}
