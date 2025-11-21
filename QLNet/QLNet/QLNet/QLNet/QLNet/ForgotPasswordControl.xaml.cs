using QLNet.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace QLNet
{
    /// <summary>
    /// Interaction logic for ForgotPasswordControl.xaml
    /// </summary>
    public partial class ForgotPasswordControl : UserControl
    {
        public ForgotPasswordControl()
        {
            InitializeComponent();
        }
        private IContentSwitcher _switcher;

        private QuanLy _userToReset; // Biến để lưu người dùng cần reset

        public ForgotPasswordControl(IContentSwitcher switcher)
        {
            InitializeComponent();
            _switcher = switcher;
        }

        private void btnRecover_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string email = txtEmail.Text.Trim();

            // 1. Kiểm tra đầu vào
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Email.", "Thông tin thiếu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new DbModel())
                {
                    // 2. Tìm tài khoản khớp với cả Tên đăng nhập VÀ Email
                    _userToReset = db.QuanLies.FirstOrDefault(q => q.TenDangNhap == username && q.Email == email);

                    if (_userToReset != null)
                    {
                        // 3. Nếu tìm thấy, hiển thị cửa sổ con để nhập mật khẩu mới
                        ShowNewPasswordDialog();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc Email không chính xác. Không tìm thấy tài khoản.", "Không tìm thấy", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowNewPasswordDialog()
        {
            // Tạo một cửa sổ dialog đơn giản để nhập mật khẩu mới
            var dialog = new Window
            {
                Title = "Đặt lại mật khẩu",
                Width = 300,
                Height = 180,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = new StackPanel { Margin = new Thickness(20) }
            };

            var newPasswordLabel = new Label { Content = "Mật khẩu mới:" };
            var newPasswordBox = new PasswordBox { Margin = new Thickness(0, 0, 0, 10) };

            var confirmPasswordLabel = new Label { Content = "Xác nhận mật khẩu mới:" };
            var confirmPasswordBox = new PasswordBox { Margin = new Thickness(0, 0, 0, 10) };

            var saveButton = new Button { Content = "Lưu Mật khẩu", IsDefault = true };

            saveButton.Click += (s, args) =>
            {
                if (string.IsNullOrWhiteSpace(newPasswordBox.Password))
                {
                    MessageBox.Show("Mật khẩu không được để trống.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (newPasswordBox.Password != confirmPasswordBox.Password)
                {
                    MessageBox.Show("Mật khẩu xác nhận không khớp.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Cập nhật mật khẩu và đóng dialog
                UpdatePasswordInDatabase(newPasswordBox.Password);
                dialog.Close();
            };

            ((StackPanel)dialog.Content).Children.Add(newPasswordLabel);
            ((StackPanel)dialog.Content).Children.Add(newPasswordBox);
            ((StackPanel)dialog.Content).Children.Add(confirmPasswordLabel);
            ((StackPanel)dialog.Content).Children.Add(confirmPasswordBox);
            ((StackPanel)dialog.Content).Children.Add(saveButton);

            dialog.ShowDialog();
        }

        private void UpdatePasswordInDatabase(string newPassword)
        {
            try
            {
                using (var db = new DbModel())
                {
                    // Tìm lại đối tượng trong context hiện tại để cập nhật
                    var userInDb = db.QuanLies.FirstOrDefault(q => q.MaQuanLy == _userToReset.MaQuanLy);
                    if (userInDb != null)
                    {
                        userInDb.MatKhau = newPassword; // Cập nhật mật khẩu mới
                        db.SaveChanges();

                        MessageBox.Show("Cập nhật mật khẩu thành công! Vui lòng đăng nhập lại.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                        _switcher.Switch(new LoginControl(_switcher)); // Quay về đăng nhập
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật mật khẩu: {ex.Message}", "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // Yêu cầu chuyển về màn hình đăng nhập
            _switcher.Switch(new LoginControl(_switcher));
        }
    }
}
