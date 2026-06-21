using DALTUDTXD_TenDeTai_MSSV_68TH12.Views.Pages;
using System.Windows;
using System.Windows.Controls;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Views.UserControls
{
    /// <summary>
    /// Điều hướng chính bằng Ribbon 3 tab:
    /// Dữ liệu thiết kế / Tính toán / Trợ giúp.
    /// </summary>
    public partial class UC_Ribbon : UserControl
    {
        //khai báo biến
        private Frame Mainframe;
        public UC_Ribbon(Frame mainFrame)
        {
            InitializeComponent();
            this.Mainframe = mainFrame;
        }

        // ---- Tab: Dữ liệu thiết kế ----
        private void rbt_VatLieu_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Content = new VatLieuPage();
        }

        private void rbt_KichThuoc_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Content = new KichThuocPage();
        }

        private void rbt_NoiLuc_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Content = new NoiLucPage();
        }

        private void rbt_KetNoiEtabs_Click(object sender, RoutedEventArgs e)
        {
            KetNoiEtabsView ketNoiEtabsView = new KetNoiEtabsView();
            ketNoiEtabsView.ShowDialog();
        }

        // ---- Tab: Tính toán ----
        private void rbt_TinhToan_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Content = new TinhToanPage();
        }

        // ---- Tab: Trợ giúp ----
        private void rbt_TroGiup_Click(object sender, RoutedEventArgs e)
        {
            Mainframe.Content = new TroGiupPage();
        }
    }
}
