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
using System.Windows.Shapes;
using QLNet.Models;

namespace QLNet
{
    /// <summary>
    /// Interaction logic for OrderQuantityWindow.xaml
    /// </summary>
    public partial class OrderQuantityWindow : Window
    {
        private VatPham _item;
        public int ConfirmedQuantity { get; private set; } = 0;

        public OrderQuantityWindow(VatPham itemToOrder)
        {
            InitializeComponent();
            _item = itemToOrder;

            // Hiển thị thông tin
            tbItemName.Text = $"Vật phẩm: {_item.TenVatPham}";
            tbStock.Text = $"{_item.SoLuong ?? 0} (Đơn giá: {_item.DonGia:N0} VND)";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Tự động focus vào ô số lượng
            txtQuantity.Focus();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra số lượng nhập vào
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (lớn hơn 0).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Kiểm tra tồn kho
            int tonKho = _item.SoLuong ?? 0;
            if (quantity > tonKho)
            {
                MessageBox.Show($"Số lượng mua ({quantity}) vượt quá tồn kho ({tonKho}).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Lưu số lượng và đóng
            ConfirmedQuantity = quantity;
            this.DialogResult = true;
            this.Close();
        }
    }
}
