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
    /// Interaction logic for SendMessageWindow.xaml
    /// </summary>
    public partial class SendMessageWindow : Window
    {
        public SendMessageWindow()
        {
            InitializeComponent();
        }
        private NguoiDung _account;

        public SendMessageWindow(NguoiDung account)
        {
            InitializeComponent();
            _account = account;
            tbRecipient.Text = $"Gửi tới: {_account.TenNguoiDung}";
        }

        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Vui lòng nhập nội dung tin nhắn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // --- BẮT ĐẦU LOGIC GỬI TIN NHẮN (GIẢ LẬP) ---
            //
            // Trong một ứng dụng thực tế, bạn sẽ cần một hệ thống 
            // (ví dụ: SignalR, Sockets, WCF) để gửi tin nhắn này
            // đến máy khách (client) đang được '_account' sử dụng.
            //
            // Logic đó sẽ được gọi ở đây.
            //
            // --- KẾT THÚC LOGIC GỬI TIN NHẮN (GIẢ LẬP) ---

            // Thông báo giả lập
            MessageBox.Show($"Đã gửi tin nhắn :\n'{message}'\ntới người dùng '{_account.TenNguoiDung}'", "Đã gửi", MessageBoxButton.OK, MessageBoxImage.Information);

            // Cửa sổ này không cần trả về DialogResult = true
            // vì nó không làm thay đổi dữ liệu trên DataGrid
            this.Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
