using QLNet.Models;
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
using System.Text.RegularExpressions;

namespace QLNet
{
    /// <summary>
    /// Interaction logic for EditAccountWindow.xaml
    /// </summary>
    public partial class EditAccountWindow : Window
    {
        public EditAccountWindow()
        {
            InitializeComponent();
        }
        private NguoiDung _account;

        public EditAccountWindow(NguoiDung account)
        {
            InitializeComponent();
            _account = account;

            // Load dữ liệu hiện tại vào các ô
            txtUsername.Text = _account.TenNguoiDung;
            txtPhone.Text = _account.SoDienThoai;
            txtEmail.Text = _account.Email;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy dữ liệu
            string username = txtUsername.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim(); // Lấy email (có thể là "")
            string newPassword = txtNewPassword.Password;

            // 2. Kiểm tra bắt buộc
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Tên người dùng không được để trống.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Kiểm tra định dạng SĐT (Nếu có nhập)
            if (!string.IsNullOrEmpty(phone))
            {
                string phonePattern = @"^0\d{9}$";
                if (!Regex.IsMatch(phone, phonePattern))
                {
                    MessageBox.Show("Định dạng Số điện thoại không hợp lệ.\n(Yêu cầu: 10 chữ số, bắt đầu bằng 0).", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // 4. Kiểm tra định dạng Email (Yêu cầu 3: Nếu có nhập)
            if (!string.IsNullOrEmpty(email))
            {
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!Regex.IsMatch(email, emailPattern))
                {
                    MessageBox.Show("Định dạng Email không hợp lệ.", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            try
            {
                // 5. Cập nhật CSDL
                using (var db = new DbModel())
                {
                    var accountInDb = db.NguoiDungs.Find(_account.MaNguoiDung);
                    if (accountInDb == null)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để cập nhật.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    // Yêu cầu 1 & 2: Nếu chuỗi 'email' là rỗng (""), biến 'emailToSave' sẽ là 'null'.
                    string phoneToSave = string.IsNullOrEmpty(phone) ? null : phone;
                    string emailToSave = string.IsNullOrEmpty(email) ? null : email;
                    // ===================================

                    // KIỂM TRA 1: Tên người dùng (nếu có thay đổi) có bị trùng không?
                    if (accountInDb.TenNguoiDung != username &&
                        db.NguoiDungs.Any(u => u.TenNguoiDung == username))
                    {
                        MessageBox.Show("Tên người dùng này đã tồn tại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // KIỂM TRA 2: Email (Yêu cầu 4: Kiểm tra trùng lặp)
                    // Chỉ kiểm tra nếu 'emailToSave' KHÔNG PHẢI LÀ NULL
                    if (emailToSave != null &&
                        accountInDb.Email != emailToSave &&
                        db.NguoiDungs.Any(u => u.Email == emailToSave))
                    {
                        MessageBox.Show("Email này đã được đăng ký cho một tài khoản khác.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Cập nhật thông tin (sẽ lưu NULL nếu email bị bỏ trống)
                    accountInDb.TenNguoiDung = username;
                    accountInDb.SoDienThoai = phoneToSave;
                    accountInDb.Email = emailToSave;

                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        accountInDb.MatKhau = newPassword;
                    }

                    db.SaveChanges();
                }

                // 6. Thông báo và đóng
                MessageBox.Show("Cập nhật thông tin thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                string errorMessage = "Lỗi khi cập nhật tài khoản: \n";

                if (dbEx.InnerException != null && dbEx.InnerException.InnerException != null)
                {
                    errorMessage += "\nLỗi SQL gốc: " + dbEx.InnerException.InnerException.Message;
                }
                else if (dbEx.InnerException != null)
                {
                    errorMessage += "\nLỗi bên trong: " + dbEx.InnerException.Message;
                }
                else
                {
                    errorMessage += dbEx.Message;
                }

                MessageBox.Show(errorMessage, "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
