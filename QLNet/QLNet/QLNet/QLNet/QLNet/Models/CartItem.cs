using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace QLNet.Models
{
    // 1. Triển khai (implement) interface INotifyPropertyChanged
    public class CartItem : INotifyPropertyChanged
    {
        public int MaVatPham { get; set; }
        public string TenVatPham { get; set; }
        public decimal DonGia { get; set; }

        // 2. Chuyển SoLuong thành một "full property"
        private int _soLuong;
        public int SoLuong
        {
            get { return _soLuong; }
            set
            {
                if (_soLuong != value)
                {
                    _soLuong = value;
                    OnPropertyChanged(); // Báo cho UI biết "SoLuong" đã thay đổi
                    OnPropertyChanged(nameof(ThanhTien)); // Báo cho UI biết "ThanhTien" CŨNG đã thay đổi
                }
            }
        }

        // 3. Thuộc tính "ThanhTien" (không cần thay đổi)
        public decimal ThanhTien
        {
            get { return SoLuong * DonGia; }
        }

        // 4. Hàm triển khai của INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
