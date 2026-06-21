using System.Windows.Controls;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Data;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Views.Pages
{
    /// <summary>
    /// Trang nhập/chọn vật liệu bê tông & cốt thép.
    /// Lựa chọn được lưu ngay vào DesignSession.
    /// </summary>
    public partial class VatLieuPage : Page
    {
        public VatLieuPage()
        {
            InitializeComponent();

            cmbConcrete.ItemsSource = MaterialLibrary.Concretes;
            cmbSteel.ItemsSource = MaterialLibrary.Steels;

            // Phục hồi lựa chọn từ phiên hiện tại
            cmbConcrete.SelectedItem = DesignSession.Current.Concrete;
            cmbSteel.SelectedItem = DesignSession.Current.Steel;

            UpdateLabels();
        }

        private void CmbConcrete_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var concrete = cmbConcrete.SelectedItem as ConcreteMaterial;
            if (concrete != null)
            {
                DesignSession.Current.Concrete = concrete;
                lblThongBao.Text = $"Đã chọn bê tông {concrete.Grade}.";
            }
            UpdateLabels();
        }

        private void CmbSteel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var steel = cmbSteel.SelectedItem as SteelMaterial;
            if (steel != null)
            {
                DesignSession.Current.Steel = steel;
                lblThongBao.Text = $"Đã chọn cốt thép {steel.Grade}.";
            }
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            var concrete = cmbConcrete.SelectedItem as ConcreteMaterial;
            var steel = cmbSteel.SelectedItem as SteelMaterial;

            lblRb.Text = concrete != null ? concrete.Rb.ToString("F1") : "";
            lblEb.Text = concrete != null ? concrete.Eb.ToString("F0") : "";
            lblRs.Text = steel != null ? steel.Rs.ToString("F0") : "";
            lblRsc.Text = steel != null ? steel.Rsc.ToString("F0") : "";
            lblEs.Text = steel != null ? steel.Es.ToString("F0") : "";
        }
    }
}
