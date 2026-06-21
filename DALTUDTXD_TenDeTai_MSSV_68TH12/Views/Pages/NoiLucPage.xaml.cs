using System.Windows;
using System.Windows.Controls;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Views.Pages
{
    /// <summary>
    /// Trang nhập nội lực N, M.
    /// Giá trị được lưu vào DesignSession khi rời焦点 ô nhập.
    /// </summary>
    public partial class NoiLucPage : Page
    {
        public NoiLucPage()
        {
            InitializeComponent();

            var s = DesignSession.Current;
            txtN.Text = s.N != 0 ? s.N.ToString() : "";
            txtM.Text = s.M != 0 ? s.M.ToString() : "";
        }

        private void Txt_LostFocus(object sender, RoutedEventArgs e)
        {
            double.TryParse(txtN.Text, out double n);
            double.TryParse(txtM.Text, out double m);

            var s = DesignSession.Current;
            s.N = n;
            s.M = m;

            lblThongBao.Text = "Đã lưu nội lực.";
        }
    }
}
