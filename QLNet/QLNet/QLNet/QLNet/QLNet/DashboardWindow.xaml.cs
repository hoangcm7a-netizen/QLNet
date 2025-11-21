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
using System.Data.Entity;
using System.Collections.ObjectModel;

namespace QLNet
{
    public partial class DashboardWindow : Window
    {
        private ObservableCollection<CartItem> shoppingCart; //Tạo một danh sách để lưu giỏ hàng (Observable) để tự động cập nhật khi thêm bớt vào giỏ
        public DashboardWindow()
        {
            InitializeComponent();
            shoppingCart = new ObservableCollection<CartItem>(); // Tạo một giỏ hàng rỗng
        }
        private void DashboardWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Tải tất cả dữ liệu khi cửa sổ được mở
            LoadAccounts();
            LoadItems();
            LoadOrderHistory();
            LoadComputers();
            LoadFundHistory();
            LoadStatistics();
            dgCart.ItemsSource = shoppingCart; //kết nối giao diện DataGrid giỏ hàng với giỏ hàng rỗng ta vừa tạo để lưu dữ liệu
        }
        // Tải lịch sử nạp tiền
        private void LoadFundHistory()
        {
            try
            {
                using (var db = new DbModel()) //mở kết nối CSDL tạm thời - tự động đóng khi xong.
                {
                    var history = db.LichSuNapTiens // lấy dữ liệu từ Bảng Lịch sử nạp tiền
                                    .Include(h => h.NguoiDung) //kèm theo thông tin người dùng
                                    .OrderByDescending(h => h.ThoiGian) //sắp xếp theo thời gian gần nhất
                                    .ToList();
                    dgFundHistory.ItemsSource = history; //cho dữ liệu hiển thị ở DataGird
                }
            }
            catch (System.Exception ex)
            {
                // Code này sẽ hiển thị lỗi chi tiết hơn
                string errorMessage = "Lỗi tải lịch sử nạp tiền: " + ex.Message;

                if (ex.InnerException != null)
                {
                    errorMessage += "\n\n=== LỖI BÊN TRONG (Inner Exception) ===\n" + ex.InnerException.Message;

                    // Lỗi SQL thường nằm sâu hơn 1 lớp
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += "\n\n=== LỖI GỐC TỪ SQL ===\n" + ex.InnerException.InnerException.Message;
                    }
                }

                MessageBox.Show(errorMessage, "Lỗi Chi Tiết", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        // Tải danh sách tài khoản người dùng
        private void LoadAccounts()
        {
            try
            {
                using (var db = new DbModel())
                {
                    var accounts = db.NguoiDungs
                                     .Where(u => u.DaVoHieuHoa == null || u.DaVoHieuHoa == false) //chọn những người chưa bị VoHieuHoa
                                     .ToList();

                    dgAccounts.ItemsSource = accounts;
                }

                // Vô hiệu hóa các nút sau khi tải lại
                btnAddFunds.IsEnabled = false;
                btnEditAccount.IsEnabled = false;
                btnDeleteAccount.IsEnabled = false;
                btnSendMessage.IsEnabled = false;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message);
            }
        }

        // Tải danh sách vật phẩm
        private void LoadItems()
        {
            try
            {
                using (var db = new DbModel())
                {
                    var items = db.VatPhams.ToList();

                    // Tải cho tab "Quản lý Vật phẩm"
                    dgItems.ItemsSource = items;

                    // Tải cho tab "Kiểm kê (Order)"
                    dgInventory.ItemsSource = items;
                }
                // Vô hiệu hóa nút khi tải lại
                btnEditItem.IsEnabled = false;
                btnDeleteItem.IsEnabled = false;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách vật phẩm: " + ex.Message);
            }
        }

        // Tải lịch sử đặt hàng
        private void LoadOrderHistory()
        {
            try
            {
                using (var db = new DbModel())
                {
                    // Dùng .Include() để tải thông tin liên quan từ các bảng khác
                    var history = db.LichSuDatHangs//lấy toàn bộ thông tin lịch sử đặt hàng
                                    .Include(h => h.NguoiDung)  //kèm theo thông tin người dùng
                                    .Include(h => h.VatPham) //và vật phẩm
                                    .OrderByDescending(h => h.ThoiGian) // Sắp xếp mới nhất lên đầu
                                    .ToList();
                    dgOrderHistory.ItemsSource = history;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử đặt hàng: " + ex.Message);
            }
        }
        private void LoadStatistics()
        {
            try
            {
                using (var db = new DbModel())
                {
                    // 1. Đặt mốc thời gian
                    DateTime todayStart = DateTime.Today; // 00:00:00 hôm nay
                    DateTime tomorrowStart = todayStart.AddDays(1); // 00:00:00 ngày mai
                    DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); // 00:00:00 ngày 1
                    DateTime nextMonthStart = monthStart.AddMonths(1); // 00:00:00 tháng sau

                    // 2. Tính doanh thu đặt hàng (từ LichSuDatHang)
                    decimal todayOrderRevenue = db.LichSuDatHangs
                        .Where(h => h.ThoiGian.HasValue && h.ThoiGian >= todayStart && h.ThoiGian < tomorrowStart)
                        .Sum(h => (decimal?)h.ThanhTien) ?? 0;

                    decimal monthOrderRevenue = db.LichSuDatHangs
                        .Where(h => h.ThoiGian.HasValue && h.ThoiGian >= monthStart && h.ThoiGian < nextMonthStart)
                        .Sum(h => (decimal?)h.ThanhTien) ?? 0;

                    // 3. Tính tiền nạp (từ LichSuNapTien)
                    decimal todayDeposits = db.LichSuNapTiens
                        .Where(h => h.ThoiGian >= todayStart && h.ThoiGian < tomorrowStart)
                        .Sum(h => (decimal?)h.SoTienNap) ?? 0;

                    decimal monthDeposits = db.LichSuNapTiens
                        .Where(h => h.ThoiGian >= monthStart && h.ThoiGian < nextMonthStart)
                        .Sum(h => (decimal?)h.SoTienNap) ?? 0;

                    // 4. Tìm vật phẩm bán chạy nhất (trong tháng)
                    var bestSellingItemQuery = db.LichSuDatHangs
                        .Where(h => h.ThoiGian.HasValue && h.ThoiGian >= monthStart && h.ThoiGian < nextMonthStart)
                        .GroupBy(h => h.MaVatPham)
                        .Select(g => new {
                            MaVP = g.Key,
                            TongSoLuong = g.Sum(h => h.SoLuong)
                        })
                        .OrderByDescending(g => g.TongSoLuong)
                        .FirstOrDefault();

                    // 5. Tìm người nạp nhiều nhất (trong tháng)
                    var topDepositorQuery = db.LichSuNapTiens
                        .Where(h => h.ThoiGian >= monthStart && h.ThoiGian < nextMonthStart)
                        .GroupBy(h => h.MaNguoiDung)
                        .Select(g => new {
                            MaND = g.Key,
                            TongTienNap = g.Sum(h => h.SoTienNap)
                        })
                        .OrderByDescending(g => g.TongTienNap)
                        .FirstOrDefault();

                    // 6. Cập nhật giao diện (UI)
                    tbTodayOrderRevenue.Text = $"Doanh thu đặt hàng hôm nay: {todayOrderRevenue:N0} VND";
                    tbMonthOrderRevenue.Text = $"Doanh thu đặt hàng tháng này: {monthOrderRevenue:N0} VND";
                    tbTodayDeposits.Text = $"Tiền nạp hôm nay: {todayDeposits:N0} VND";
                    tbMonthDeposits.Text = $"Tiền nạp tháng này: {monthDeposits:N0} VND";

                    // Cập nhật tên vật phẩm
                    if (bestSellingItemQuery != null && bestSellingItemQuery.TongSoLuong > 0)
                    {
                        var item = db.VatPhams.Find(bestSellingItemQuery.MaVP);
                        tbBestSellingItem.Text = $"Vật phẩm bán chạy nhất tháng: {item.TenVatPham} ({bestSellingItemQuery.TongSoLuong} lượt)";
                    }
                    else
                    {
                        tbBestSellingItem.Text = "Vật phẩm bán chạy nhất tháng: (Chưa có)";
                    }

                    // Cập nhật tên người nạp
                    if (topDepositorQuery != null && topDepositorQuery.TongTienNap > 0)
                    {
                        var user = db.NguoiDungs.Find(topDepositorQuery.MaND);
                        tbTopDepositor.Text = $"Tài khoản nạp nhiều nhất tháng: {user.TenNguoiDung} ({topDepositorQuery.TongTienNap:N0} VND)";
                    }
                    else
                    {
                        tbTopDepositor.Text = "Tài khoản nạp nhiều nhất tháng: (Chưa có)";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadComputers()
        {
            try
            {
                using (var db = new DbModel())
                {
                    // Tải TẤT CẢ các máy, sắp xếp theo tên
                    var computers = db.MayTinhs
                                      .OrderBy(c => c.MaMayTinh)
                                      .ToList();

                    icComputers.ItemsSource = computers;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách máy tính: " + ex.Message);
            }
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow addItemWindow = new AddItemWindow();
            // ShowDialog() sẽ khóa cửa sổ chính cho đến khi cửa sổ thêm mới được đóng
            var result = addItemWindow.ShowDialog();

            // Nếu việc thêm thành công (DialogResult = true), tải lại danh sách
            if (result == true)
            {
                LoadItems();
            }
        }
        private void btnCreateAccount_Click(object sender, RoutedEventArgs e)
        {
            AddAccountWindow addAccountWindow = new AddAccountWindow();
            var result = addAccountWindow.ShowDialog();

            // Nếu tạo tài khoản thành công, tải lại danh sách
            if (result == true)
            {
                LoadAccounts();
            }
        }
        private void btnAddFunds_Click(object sender, RoutedEventArgs e)
        {
            NguoiDung selectedAccount = dgAccounts.SelectedItem as NguoiDung;
            AddFundsWindow fundsWindow = new AddFundsWindow(selectedAccount);
            var result = fundsWindow.ShowDialog();

            // Nếu nạp tiền thành công, tải lại danh sách
            if (result == true)
            {
                LoadAccounts();
                LoadFundHistory();
                LoadStatistics();
            }
        }
        private void btnEditAccount_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy tài khoản đang được chọn
            NguoiDung selectedAccount = dgAccounts.SelectedItem as NguoiDung;

            // 2. Kiểm tra
            if (selectedAccount == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Mở cửa sổ sửa
            //    và truyền tài khoản đã chọn vào
            EditAccountWindow editWindow = new EditAccountWindow(selectedAccount);
            var result = editWindow.ShowDialog();

            // 4. Nếu sửa thành công, tải lại danh sách
            if (result == true)
            {
                LoadAccounts();
            }
        }
        private void btnDeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy tài khoản đang được chọn
            NguoiDung selectedAccount = dgAccounts.SelectedItem as NguoiDung;

            // 2. Kiểm tra
            if (selectedAccount == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Xác nhận xóa
            MessageBoxResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản '{selectedAccount.TenNguoiDung}' không? Hành động này không thể hoàn tác.",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new DbModel())
                    {
                        var accountInDb = db.NguoiDungs.Find(selectedAccount.MaNguoiDung);
                        if (accountInDb != null)
                        {
                            db.NguoiDungs.Remove(accountInDb);
                            db.SaveChanges();

                            MessageBox.Show("Xóa tài khoản thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                            // 6. Tải lại danh sách
                            LoadAccounts();
                        }
                    }
                }
                catch (System.Data.Entity.Infrastructure.DbUpdateException) 
                {
                    MessageBox.Show("Không thể xóa tài khoản này vì có dữ liệu liên quan (ví dụ: lịch sử đặt hàng).", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void btnSendMessage_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy tài khoản đang được chọn
            NguoiDung selectedAccount = dgAccounts.SelectedItem as NguoiDung;

            // 2. Kiểm tra
            if (selectedAccount == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để gửi tin nhắn.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            SendMessageWindow messageWindow = new SendMessageWindow(selectedAccount);
            messageWindow.ShowDialog();
        }
        private void btnEditItem_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy vật phẩm đang được chọn
            VatPham selectedItem = dgItems.SelectedItem as VatPham;
            if (selectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một vật phẩm để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Kiểm tra lại lịch sử để quyết định chế độ mở
            bool hasHistory = false;
            try
            {
                using (var db = new DbModel())
                {
                    hasHistory = db.LichSuDatHangs.Any(h => h.MaVatPham == selectedItem.MaVatPham);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch sử vật phẩm: " + ex.Message);
                return;
            }

            // 3. Mở cửa sổ sửa và truyền cờ "hasHistory" vào
            // (hasHistory = true => Chế độ chỉ sửa giá)
            EditItemWindow editWindow = new EditItemWindow(selectedItem, hasHistory);
            var result = editWindow.ShowDialog();

            // 4. Nếu sửa thành công, tải lại danh sách
            if (result == true)
            {
                LoadItems();
            }
        }
        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy vật phẩm đang được chọn
            VatPham selectedItem = dgItems.SelectedItem as VatPham;

            // 2. Kiểm tra
            if (selectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một vật phẩm để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Xác nhận xóa
            MessageBoxResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa vật phẩm '{selectedItem.TenVatPham}' không?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm == MessageBoxResult.Yes)
            {
                try
                {
                    // 4. Tạo context và xóa
                    using (var db = new DbModel())
                    {
                        var itemInDb = db.VatPhams.Find(selectedItem.MaVatPham);
                        if (itemInDb != null)
                        {
                            db.VatPhams.Remove(itemInDb);
                            db.SaveChanges();

                            MessageBox.Show("Xóa vật phẩm thành công.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

                            // 5. Tải lại danh sách
                            LoadItems();
                        }
                    }
                }
                // Bắt lỗi nếu vật phẩm này đã có trong Lịch sử đặt hàng
                catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
                {
                    string errorMessage = "Không thể xóa vật phẩm này vì có dữ liệu liên quan lịch sử đặt hàng.";
                    if (dbEx.InnerException != null && dbEx.InnerException.InnerException != null)
                    {
                        errorMessage += "\n\nChi tiết: " + dbEx.InnerException.InnerException.Message;
                    }
                    MessageBox.Show(errorMessage, "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa vật phẩm: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private MayTinh GetMayTinhFromMenuItem(object sender)
        {
            // Lấy MenuItem đã được click
            MenuItem menuItem = sender as MenuItem;
            if (menuItem == null) return null;

            // Lấy ContextMenu cha của nó
            ContextMenu contextMenu = menuItem.Parent as ContextMenu;
            if (contextMenu == null) return null;

            // Lấy đối tượng (cái Border) mà ContextMenu này đang phục vụ
            // DataContext của nó chính là đối tượng MayTinh
            return contextMenu.DataContext as MayTinh;
        }

        private void miOpenComputer_Click(object sender, RoutedEventArgs e)
        {
            MayTinh selectedComputer = GetMayTinhFromMenuItem(sender);
            if (selectedComputer == null) return;
            try
            {
                using (var db = new DbModel())
                {
                    var computerInDb = db.MayTinhs.Find(selectedComputer.MaMayTinh);
                    if (computerInDb != null && computerInDb.TrangThai == "Trống")
                    {
                        computerInDb.TrangThai = "Đang sử dụng";
                        db.SaveChanges();
                    }
                }
                LoadComputers(); // Tải lại danh sách để cập nhật UI
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở máy: " + ex.Message);
            }
        }
        private void miShutdownComputer_Click(object sender, RoutedEventArgs e)
        {
            MayTinh selectedComputer = GetMayTinhFromMenuItem(sender);
            if (selectedComputer == null) return;

            try
            {
                using (var db = new DbModel())
                {
                    var computerInDb = db.MayTinhs.Find(selectedComputer.MaMayTinh);
                    if (computerInDb != null && computerInDb.TrangThai == "Đang sử dụng")
                    {
                        computerInDb.TrangThai = "Trống";

                        // (Tùy chọn) Xóa người dùng đang đăng nhập khỏi máy
                        computerInDb.MaNguoiDung = null;

                        db.SaveChanges();
                    }
                }
                LoadComputers(); // Tải lại danh sách
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tắt máy: " + ex.Message);
            }
        }
        private void miCloseApp_Click(object sender, RoutedEventArgs e)
        {
            MayTinh selectedComputer = GetMayTinhFromMenuItem(sender);
            if (selectedComputer == null) return;

            // Đây là phần giả lập vì chúng ta không có kết nối tới máy trạm
            MessageBox.Show($"Đã đóng ứng dụng máy '{selectedComputer.MaMayTinh}'.",
                            "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void UpdateTotalPrice()
        {
            decimal total = shoppingCart.Sum(item => item.ThanhTien);
            tbTotalPrice.Text = $"Tổng tiền: {total:N0} VND";
        }
        private void dgInventory_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // 1. Lấy vật phẩm được chọn
            if (dgInventory.SelectedItem is VatPham selectedItem)
            {
                // 2. Kiểm tra tồn kho (nếu hết hàng thì không cho thêm)
                if ((selectedItem.SoLuong ?? 0) <= 0)
                {
                    MessageBox.Show("Vật phẩm này đã hết hàng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. Mở popup nhập số lượng
                OrderQuantityWindow popup = new OrderQuantityWindow(selectedItem);
                if (popup.ShowDialog() == true)
                {
                    int quantity = popup.ConfirmedQuantity;
                    if (quantity > 0)
                    {
                        // 4. Thêm vào giỏ hàng
                        // Kiểm tra xem vật phẩm đã có trong giỏ chưa
                        CartItem existingItem = shoppingCart.FirstOrDefault(item => item.MaVatPham == selectedItem.MaVatPham);

                        if (existingItem != null)
                        {
                            // Nếu đã có, chỉ tăng số lượng
                            existingItem.SoLuong += quantity;
                            // Phải refresh lại DataGrid để cột 'Thành Tiền' cập nhật
                            dgCart.Items.Refresh();
                        }
                        else
                        {
                            // Nếu chưa có, thêm mới
                            shoppingCart.Add(new CartItem
                            {
                                MaVatPham = selectedItem.MaVatPham,
                                TenVatPham = selectedItem.TenVatPham,
                                SoLuong = quantity,
                                DonGia = selectedItem.DonGia
                            });
                        }

                        // 5. Cập nhật tổng tiền
                        UpdateTotalPrice();
                    }
                }
            }
        }
        private void dgCart_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // Cập nhật tổng tiền (cần chạy sau khi UI đã cập nhật)
            Dispatcher.BeginInvoke(new Action(() => {
                UpdateTotalPrice();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }
        private void btnConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (shoppingCart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new DbModel())
                {
                    // 1. Tự động tìm ID của tài khoản "admin"
                    string tenNguoiDungTaiQuay = "admin";
                    var userTaiQuay = db.NguoiDungs.FirstOrDefault(u => u.TenNguoiDung == tenNguoiDungTaiQuay);

                    // 2. Kiểm tra xem tài khoản "admin" đã được tạo chưa
                    if (userTaiQuay == null)
                    {
                        MessageBox.Show($"Lỗi: Không tìm thấy tài khoản '{tenNguoiDungTaiQuay}'.\n" +
                                        "Vui lòng dùng tab 'Quản lý Tài khoản' để tạo một user với Tên người dùng chính xác là 'admin' trước.",
                                        "Lỗi Cấu hình", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Lấy ID tự động
                    int maNguoiDungTaiQuay = userTaiQuay.MaNguoiDung;
                    // 3. Trừ số lượng tồn kho và tạo log
                    foreach (var cartItem in shoppingCart)
                    {
                        var itemInDb = db.VatPhams.Find(cartItem.MaVatPham);
                        if (itemInDb != null)
                        {
                            // Trừ số lượng
                            itemInDb.SoLuong = (itemInDb.SoLuong ?? 0) - cartItem.SoLuong;

                            // Ghi lại lịch sử bán hàng
                            LichSuDatHang log = new LichSuDatHang
                            {
                                MaVatPham = cartItem.MaVatPham,
                                SoLuong = cartItem.SoLuong,
                                ThanhTien = cartItem.ThanhTien,
                                MaNguoiDung = maNguoiDungTaiQuay, // Dùng ID vừa tìm được
                                MaMayTinh = null, // Dùng null cho đơn hàng tại quầy
                                ThoiGian = DateTime.Now
                            };
                            db.LichSuDatHangs.Add(log);
                        }
                    }

                    // 4. Lưu tất cả thay đổi
                    db.SaveChanges();
                }

                // 5. Xóa giỏ hàng và cập nhật UI
                shoppingCart.Clear();
                UpdateTotalPrice();

                // 6. Tải lại danh sách (để cập nhật tồn kho)
                LoadItems();

                // 7. Tải lại lịch sử và thống kê (vì vừa có đơn hàng mới)
                LoadOrderHistory();
                LoadStatistics();

                MessageBox.Show("Đã thanh toán và cập nhật kho thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException dbEx)
            {
                string errorMessage = "Lỗi khi xác nhận thanh toán: \n";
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
                MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi CSDL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void dgAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 1. Lấy tài khoản được chọn
            NguoiDung selectedAccount = dgAccounts.SelectedItem as NguoiDung;

            // 2. Nếu không chọn gì (ví dụ: sau khi tải lại) -> vô hiệu hóa tất cả
            if (selectedAccount == null)
            {
                btnAddFunds.IsEnabled = false;
                btnEditAccount.IsEnabled = false;
                btnDeleteAccount.IsEnabled = false;
                btnSendMessage.IsEnabled = false;
                return;
            }

            // 3. Nếu đã chọn -> Kích hoạt các nút chung
            btnAddFunds.IsEnabled = true;
            btnEditAccount.IsEnabled = true;
            btnSendMessage.IsEnabled = true;

            // 4. Logic đặc biệt cho nút "Xóa"
            try
            {
                // Không cho xóa tài khoản "Khách lẻ"
                if (selectedAccount.TenNguoiDung == "Khách lẻ")
                {
                    btnDeleteAccount.IsEnabled = false;
                    return;
                }

                // Kiểm tra lịch sử giao dịch
                using (var db = new DbModel())
                {
                    int userId = selectedAccount.MaNguoiDung;

                    // Kiểm tra lịch sử đặt hàng
                    bool hasOrders = db.LichSuDatHangs.Any(h => h.MaNguoiDung == userId);

                    // Kiểm tra lịch sử nạp tiền
                    bool hasFunds = db.LichSuNapTiens.Any(h => h.MaNguoiDung == userId);

                    // Nếu có BẤT KỲ lịch sử nào -> KHÔNG cho xóa
                    if (hasOrders || hasFunds)
                    {
                        btnDeleteAccount.IsEnabled = false;
                    }
                    else
                    {
                        // Chỉ cho phép xóa nếu KHÔNG có lịch sử nào
                        btnDeleteAccount.IsEnabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch sử tài khoản: " + ex.Message);
                btnDeleteAccount.IsEnabled = false;
            }
        }
        private void dgItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 1. Lấy vật phẩm được chọn
            VatPham selectedItem = dgItems.SelectedItem as VatPham;

            // 2. Nếu không chọn gì -> vô hiệu hóa các nút
            if (selectedItem == null)
            {
                btnEditItem.IsEnabled = false;
                btnDeleteItem.IsEnabled = false;
                return;
            }

            // 3. Logic kiểm tra Lịch sử
            try
            {
                // Luôn cho phép Sửa (vì giờ chúng ta có 2 chế độ sửa)
                btnEditItem.IsEnabled = true;

                // Kiểm tra xem vật phẩm này đã từng được đặt hàng chưa
                using (var db = new DbModel())
                {
                    int itemId = selectedItem.MaVatPham;
                    bool hasHistory = db.LichSuDatHangs.Any(h => h.MaVatPham == itemId);

                    // Chỉ cho phép Xóa nếu vật phẩm "sạch", chưa có lịch sử
                    btnDeleteItem.IsEnabled = !hasHistory;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch sử vật phẩm: " + ex.Message);
                btnEditItem.IsEnabled = false;
                btnDeleteItem.IsEnabled = false;
            }
        }
    }
}
