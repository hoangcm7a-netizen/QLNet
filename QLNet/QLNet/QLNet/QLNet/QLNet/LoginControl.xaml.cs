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
    /// Interaction logic for LoginControl.xaml
    /// </summary>
    public partial class LoginControl : UserControl
    {
        public LoginControl()

        {

            InitializeComponent();

        }
        private IContentSwitcher _switcher;

        // Constructor nhận IContentSwitcher
        public LoginControl(IContentSwitcher switcher)
        {
            InitializeComponent();
            _switcher = switcher;
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new DbModel())
                {
                    string username = txtUsername.Text;
                    string password = txtPassword.Password;

                    // Tìm quản lý theo TenDangNhap và MatKhau trong bảng QuanLy
                    var manager = db.QuanLies.FirstOrDefault(q => q.TenDangNhap == username && q.MatKhau == password);

                    if (manager != null)
                    {
                        MessageBox.Show($"Đăng nhập thành công! Xin chào, {manager.HoVaTen}.", "Thành Công", MessageBoxButton.OK, MessageBoxImage.Information);
                        DashboardWindow qLNet = new DashboardWindow();
                        qLNet.Show();
                        Window.GetWindow(this).Close();
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác.", "Lỗi Đăng Nhập", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu: {ex.Message}", "Lỗi Hệ Thống", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            // Đóng toàn bộ ứng dụng (Window cha)
            Window.GetWindow(this).Close();
        }

        private void Hyperlink_Register_Click(object sender, RoutedEventArgs e)
        {
            // Yêu cầu chuyển sang Form Đăng ký
            _switcher.Switch(new RegisterControl(_switcher));
        }

        private void Hyperlink_ForgotPassword_Click(object sender, RoutedEventArgs e)
        {
            // Yêu cầu chuyển sang Form Quên mật khẩu
            _switcher.Switch(new ForgotPasswordControl(_switcher));
        }
    }
}
