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
using System.Text.RegularExpressions;

namespace QLNet
{
    /// <summary>
    /// Interaction logic for AddAccountWindow.xaml
    /// </summary>
    public partial class AddAccountWindow : Window
    {
        public AddAccountWindow()
        {
            InitializeComponent();
        }
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy dữ liệu
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            // 2. Kiểm tra dữ liệu bắt buộc (Chỉ Tên và Mật khẩu)
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Tên người dùng và mật khẩu là bắt buộc.", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!string.IsNullOrEmpty(phone))
            {
                string phonePattern = @"^0\d{9}$";
                if (!Regex.IsMatch(phone, phonePattern))
                {
                    MessageBox.Show("Định dạng Số điện thoại không hợp lệ.\n(Yêu cầu: 10 chữ số, bắt đầu bằng 0).", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            // 4. Kiểm tra định dạng Email (Nếu có nhập)
            if (!string.IsNullOrEmpty(email))
            {
                // Đây là một mẫu regex đơn giản để kiểm tra email
                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                // Hoặc mẫu phức tạp hơn một chút: @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"

                if (!Regex.IsMatch(email, emailPattern))
                {
                    MessageBox.Show("Định dạng Email không hợp lệ.", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            try
            {
                // 3. Tạo đối tượng
                NguoiDung newAccount = new NguoiDung
                {
                    TenNguoiDung = username,
                    MatKhau = password, // !!! Nhắc lại: Cần HASH mật khẩu này trong thực tế

                    // Nếu phone là chuỗi rỗng, gán là null (để CSDL hiểu là optional)
                    SoDienThoai = string.IsNullOrEmpty(phone) ? null : phone,

                    // Nếu email là chuỗi rỗng, gán là null
                    Email = string.IsNullOrEmpty(email) ? null : email,

                    Tien = 0,
                    NgayTao = DateTime.Now
                };

                // 4. Kiểm tra và Lưu vào CSDL
                using (var db = new DbModel())
                {
                    // KIỂM TRA 1: Tên người dùng đã tồn tại chưa (bắt buộc)
                    if (db.NguoiDungs.Any(u => u.TenNguoiDung == username))
                    {
                        MessageBox.Show("Tên người dùng này đã tồn tại.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // KIỂM TRA 2: Email (optional, nhưng nếu có thì phải unique)
                    // Chỉ kiểm tra nếu người dùng CÓ nhập email
                    if (!string.IsNullOrEmpty(email))
                    {
                        if (db.NguoiDungs.Any(u => u.Email == email))
                        {
                            MessageBox.Show("Email này đã được đăng ký cho một tài khoản khác.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    // Nếu mọi thứ ổn, thêm vào CSDL
                    db.NguoiDungs.Add(newAccount);
                    db.SaveChanges();
                }

                // 5. Thông báo và đóng cửa sổ
                MessageBox.Show("Tạo tài khoản thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            // 6. Bắt lỗi CSDL chi tiết (ví dụ: lỗi UNIQUE constraint nếu logic ở trên bị sai)
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                string errorMessage = "Lỗi khi tạo tài khoản: \n";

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
