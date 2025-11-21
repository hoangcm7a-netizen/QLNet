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

    public partial class EditItemWindow : Window
    {
        private VatPham _item; // Vật phẩm cần sửa
        private bool _isPriceOnlyMode; // Cờ để xác định chế độ sửa
        public EditItemWindow(VatPham itemToEdit, bool isPriceOnly)
        {
            InitializeComponent();

            _item = itemToEdit;
            _isPriceOnlyMode = isPriceOnly;

            // 1. Tải dữ liệu cũ vào các ô
            LoadDataIntoFields();

            // 2. Thiết lập giao diện dựa trên chế độ
            SetupUiMode();
        }
        private void LoadDataIntoFields()
        {
            txtTenVatPham.Text = _item.TenVatPham;
            txtLoaiVatPham.Text = _item.LoaiVatPham;
            txtMoTa.Text = _item.MoTa;
            txtDonGia.Text = _item.DonGia.ToString();
            txtSoLuong.Text = _item.SoLuong.ToString();
        }
        private void SetupUiMode()
        {
            if (_isPriceOnlyMode)
            {
                // Nếu chỉ sửa giá, vô hiệu hóa mọi thứ TRỪ Đơn giá
                Title = "Cập nhật Đơn giá (Vật phẩm có lịch sử)";

                txtTenVatPham.IsEnabled = false;
                txtLoaiVatPham.IsEnabled = false;
                txtMoTa.IsEnabled = false;
                txtSoLuong.IsEnabled = false;

                // Cho phép sửa đơn giá
                txtDonGia.IsEnabled = true;
                txtDonGia.Focus(); // Tự động trỏ chuột vào ô đơn giá
            }
            else
            {
                // Chế độ sửa đầy đủ (mặc định)
                Title = "Sửa Vật Phẩm";
                // Tất cả các ô đều được bật (mặc định là true)
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. Kiểm tra Đơn giá (luôn cần kiểm tra ở cả 2 chế độ)
            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new DbModel())
                {
                    var itemInDb = db.VatPhams.Find(_item.MaVatPham);
                    if (itemInDb == null)
                    {
                        MessageBox.Show("Không tìm thấy vật phẩm để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // 2. Xử lý lưu theo chế độ
                    if (_isPriceOnlyMode)
                    {
                        // Chế độ chỉ sửa giá: Chỉ cập nhật đơn giá
                        itemInDb.DonGia = donGia;
                    }
                    else
                    {
                        // Chế độ sửa đầy đủ: Cập nhật mọi thứ

                        // Kiểm tra các trường bắt buộc khác
                        string tenVatPham = txtTenVatPham.Text.Trim();
                        if (string.IsNullOrEmpty(tenVatPham))
                        {
                            MessageBox.Show("Tên vật phẩm không được để trống.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
                        {
                            MessageBox.Show("Số lượng không hợp lệ.", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // Cập nhật tất cả các trường
                        itemInDb.TenVatPham = tenVatPham;
                        itemInDb.LoaiVatPham = txtLoaiVatPham.Text.Trim();
                        itemInDb.MoTa = txtMoTa.Text.Trim();
                        itemInDb.DonGia = donGia;
                        itemInDb.SoLuong = soLuong;
                    }

                    db.SaveChanges();
                }

                // 3. Thông báo và đóng cửa sổ
                MessageBox.Show("Cập nhật vật phẩm thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true; // Báo cho DashboardWindow tải lại
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật vật phẩm: " + ex.Message, "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}