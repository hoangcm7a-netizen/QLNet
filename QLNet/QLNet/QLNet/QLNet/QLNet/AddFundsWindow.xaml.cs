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
    /// Interaction logic for AddFundsWindow.xaml
    /// </summary>
    public partial class AddFundsWindow : Window
    {
        public AddFundsWindow()
        {
            InitializeComponent();
        }
        private NguoiDung _account; // Lưu tài khoản cần nạp tiền

        public AddFundsWindow(NguoiDung account)
        {
            InitializeComponent();
            _account = account;

            // Hiển thị thông tin
            tbAccountInfo.Text = $"Nạp tiền cho: {_account.TenNguoiDung}";
            tbCurrentBalance.Text = $"Số dư hiện tại: {_account.Tien:N0} VND";
        }
        private void QuickAddButton_Click(object sender, RoutedEventArgs e)
        {
            // Lấy Button đã được nhấn
            Button clickedButton = sender as Button;
            if (clickedButton == null) return;

            // Lấy số tiền từ thuộc tính Tag
            string amountString = clickedButton.Tag.ToString();

            // Cập nhật số tiền vào ô TextBox
            txtAmount.Text = amountString;
        }
        private void btnConfirm_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy và kiểm tra số tiền
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền hợp lệ (lớn hơn 0).", "Số tiền không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Lưu lại số dư cũ để hiển thị
            decimal soDuHienTai = _account.Tien ?? 0;

            try
            {
                // 2. Cập nhật CSDL
                using (var db = new DbModel())
                {
                    var accountInDb = db.NguoiDungs.Find(_account.MaNguoiDung);
                    if (accountInDb == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        this.DialogResult = false;
                        return;
                    }

                    // Cộng tiền
                    accountInDb.Tien = (accountInDb.Tien ?? 0) + amount; // Xử lý nếu Tien là null

                    // 3. Tạo log lịch sử nạp tiền
                    LichSuNapTien log = new LichSuNapTien
                    {
                        MaNguoiDung = accountInDb.MaNguoiDung,
                        ThoiGian = DateTime.Now,
                        SoTienNap = amount,
                        SoDuMoi = accountInDb.Tien.Value // Ghi lại số dư mới sau khi nạp
                    };
                    db.LichSuNapTiens.Add(log);

                    // 4. Lưu thay đổi (lưu cả tiền nạp và log)
                    db.SaveChanges();
                }

                // 5. Thông báo và đóng
                MessageBox.Show($"Đã nạp thành công {amount:N0} VND.\nSố dư mới: {(soDuHienTai + amount):N0} VND", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nạp tiền: " + ex.Message, "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
