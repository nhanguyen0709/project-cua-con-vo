using System.Windows;
using System.Windows.Controls;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Views.Pages
{
    /// <summary>
    /// Trang nhập kích thước hình học cột tròn.
    /// Giá trị được lưu vào DesignSession khi rời焦点 ô nhập.
    /// </summary>
    public partial class KichThuocPage : Page
    {
        public KichThuocPage()
        {
            InitializeComponent();

            // Phục hồi giá trị từ phiên hiện tại
            var s = DesignSession.Current;
            txtD.Text = s.D > 0 ? s.D.ToString() : "";
            txtA.Text = s.Cover > 0 ? s.Cover.ToString() : "";
            txtLo.Text = s.Lo > 0 ? s.Lo.ToString() : "";
            txtAs.Text = s.As > 0 ? s.As.ToString() : "";
        }

        private void Txt_LostFocus(object sender, RoutedEventArgs e)
        {
            double.TryParse(txtD.Text, out double d);
            double.TryParse(txtA.Text, out double a);
            double.TryParse(txtLo.Text, out double lo);
            double.TryParse(txtAs.Text, out double asArea);

            var s = DesignSession.Current;
            s.D = d;
            s.Cover = a;
            s.Lo = lo;
            s.As = asArea;

            lblThongBao.Text = "Đã lưu kích thước cột.";
        }
    }
}
