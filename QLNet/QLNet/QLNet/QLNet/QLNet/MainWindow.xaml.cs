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
using static QLNet.MainWindow;

namespace QLNet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IContentSwitcher
    {
        public MainWindow()
        {
            InitializeComponent();

            // Khởi tạo và gán Form Đăng nhập làm nội dung mặc định
            LoginControl initialControl = new LoginControl(this);
            MainContentControl.Content = initialControl;

            // Thiết lập kích thước Window cho phù hợp với form đăng nhập
            this.Title = "Đăng nhập";
            this.Width = 350;
            this.Height = 300;
        }

        // Hàm Switch để thay đổi User Control bên trong ContentControl
        public void Switch(UserControl newContent)
        {
            // Đảm bảo kích thước cửa sổ phù hợp nếu các form có kích thước khác nhau
            // Ví dụ: this.Height = newContent.Height + 50; 

            MainContentControl.Content = newContent;
        }
    }
}
