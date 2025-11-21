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
    /// Interaction logic for AddItemWindow.xaml
    /// </summary>
    public partial class AddItemWindow : Window
    {
        public AddItemWindow()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra đầu vào
            if (string.IsNullOrWhiteSpace(txtTenVatPham.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Tên vật phẩm, Đơn giá và Số lượng không được để trống.");
                return;
            }

            try
            {
                var newItem = new VatPham
                {
                    TenVatPham = txtTenVatPham.Text,
                    LoaiVatPham = txtLoaiVatPham.Text,
                    MoTa = txtMoTa.Text,
                    DonGia = decimal.Parse(txtDonGia.Text),
                    SoLuong = int.Parse(txtSoLuong.Text),
                    NgayTao = System.DateTime.Now
                };

                using (var db = new DbModel())
                {
                    db.VatPhams.Add(newItem);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm vật phẩm thành công!");
                this.DialogResult = true; // Báo hiệu thành công
                this.Close();
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu vật phẩm: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false; // Báo hiệu thất bại/hủy
            this.Close();
        }
    }
}
