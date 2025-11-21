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
using QLNet.Models;

namespace QLNet
{
    /// <summary>
    /// Interaction logic for RegisterControl.xaml
    /// </summary>
    public partial class RegisterControl : UserControl
    {
        public RegisterControl()
        {
            InitializeComponent();
        }
        private IContentSwitcher _switcher;

        public RegisterControl(IContentSwitcher switcher)
        {
            InitializeComponent();
            _switcher = switcher;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Giả sử bạn có các TextBox sau trong file .xaml:
            // txtNewUsername, txtFullName, txtEmail, txtNewPassword, txtConfirmPassword
            string username = txtNewUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim(); // Cần thêm TextBox này vào XAML
            string email = txtEmail.Text.Trim(); // Cần thêm TextBox này vào XAML
            string password = txtNewPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            // 1. KIỂM TRA ĐẦU VÀO
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Lỗi đăng ký", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi đăng ký", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. TẠO DỮ LIỆU VÀO CSDL
            try
            {
                using (var db = new DbModel()) // Sử dụng DbModel của bạn
                {
                    // a. Kiểm tra trùng tên đăng nhập hoặc email
                    if (db.QuanLies.Any(q => q.TenDangNhap == username))
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi đăng ký", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (db.QuanLies.Any(q => q.Email == email)) // Giả sử bạn đã thêm cột Email
                    {
                        MessageBox.Show("Email đã được sử dụng. Vui lòng chọn email khác.", "Lỗi đăng ký", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // b. Tạo đối tượng QuanLy mới
                    var newManager = new QuanLy
                    {
                        TenDangNhap = username,
                        HoVaTen = fullName,
                        Email = email, // Giả sử bạn đã thêm cột Email
                        // Quan trọng: Trong thực tế, phải HASH mật khẩu trước khi lưu.
                        MatKhau = password
                    };

                    db.QuanLies.Add(newManager);
                    db.SaveChanges();

                    MessageBox.Show("Đăng ký tài khoản quản lý thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Chuyển về màn hình đăng nhập
                    _switcher.Switch(new LoginControl(_switcher));
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Đăng ký thất bại: {ex.InnerException?.Message ?? ex.Message}", "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // Yêu cầu chuyển về màn hình đăng nhập
            _switcher.Switch(new LoginControl(_switcher));
        }
    }
}
