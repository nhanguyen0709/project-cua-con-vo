using System.Windows;
using System.Windows.Controls;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Services;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Views.Pages
{
    /// <summary>
    /// Trang tính toán: gom dữ liệu từ DesignSession thành bảng,
    /// bấm nút Tính để ra kết quả theo CircularColumnCalculator.
    /// Mỗi lần tính được lưu tạm vào DesignSession.Results và hiển thị
    /// trên tab "Tổng hợp" dạng bảng kiểu ETABS.
    /// </summary>
    public partial class TinhToanPage : Page
    {
        public TinhToanPage()
        {
            InitializeComponent();
        }

        // Khi mở trang, đổ dữ liệu đầu vào vào bảng + bind lich sử
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshInputTable();
            BindResultsGrid();
        }

        private void RefreshInputTable()
        {
            var s = DesignSession.Current;

            tblConcrete.Text = s.Concrete != null ? s.Concrete.Grade : "— chưa chọn —";
            tblRb.Text = s.Concrete != null ? s.Concrete.Rb.ToString("F1") : "";
            tblEb.Text = s.Concrete != null ? s.Concrete.Eb.ToString("F0") : "";
            tblSteel.Text = s.Steel != null ? s.Steel.Grade : "— chưa chọn —";
            tblRs.Text = s.Steel != null ? s.Steel.Rs.ToString("F0") : "";

            tblD.Text = s.D > 0 ? s.D.ToString("F0") : "— chưa nhập —";
            tblA.Text = s.Cover > 0 ? s.Cover.ToString("F0") : "— chưa nhập —";
            tblLo.Text = s.Lo > 0 ? s.Lo.ToString("F0") : "— chưa nhập —";
            tblAs.Text = s.As > 0 ? s.As.ToString("F0") : "— chưa nhập —";
            tblN.Text = s.N != 0 ? s.N.ToString("F2") : "— chưa nhập —";
            tblM.Text = s.M != 0 ? s.M.ToString("F2") : "— chưa nhập —";
        }

        /// <summary>Gắn nguồn dữ liệu cho bảng tổng hợp.</summary>
        private void BindResultsGrid()
        {
            dgTongHop.ItemsSource = DesignSession.Current.Results;
            UpdateTongHopGhiChu();
        }

        /// <summary>Cập nhật ghi chú dưới bảng tổng hợp.</summary>
        private void UpdateTongHopGhiChu()
        {
            int count = DesignSession.Current.Results.Count;
            txtTongHopGhiChu.Text = count == 0
                ? "Chưa có lần tính nào. Bấm nút “Tính toán” để thêm bản ghi vào bảng."
                : $"Đã lưu {count} lần tính toán (lưu tạm trong phiên, tắt ứng dụng sẽ mất).";
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            RefreshInputTable();
        }

        private void BtnTinhToan_Click(object sender, RoutedEventArgs e)
        {
            // Đảm bảo bảng mới nhất (trường hợp người dùng chỉnh rồi chuyển trang)
            RefreshInputTable();

            var s = DesignSession.Current;

            if (s.Concrete == null || s.Steel == null)
            {
                MessageBox.Show("Vui lòng chọn vật liệu ở trang 'Vật liệu' trước.",
                                "Thiếu vật liệu",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (s.D <= 0 || s.Lo <= 0 || s.As < 0)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ kích thước cột ở trang 'Kích thước'.",
                                "Thiếu kích thước",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (s.N == 0 && s.M == 0)
            {
                MessageBox.Show("Vui lòng nhập nội lực ở trang 'Nội lực'.",
                                "Thiếu nội lực",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ColumnInput input = new ColumnInput()
            {
                Concrete = s.Concrete,
                Steel = s.Steel,
                D = s.D,
                Cover = s.Cover,
                Lo = s.Lo,
                As = s.As,
                N = s.N,
                M = s.M,
                ML = 0,
                ML1 = 0
            };

            ColumnResult result = CircularColumnCalculator.Calculate(input);

            txtE1.Text = $"{result.E1:F2}";
            txtEa.Text = $"{result.Ea:F2}";
            txtE0.Text = $"{result.E0:F2}";
            txtLambda.Text = $"{result.Lambda:F2}";
            txtEta.Text = $"{result.Eta:F3}";
            txtNcr.Text = $"{result.Ncr:F2}";
            txtMEd.Text = $"{result.MEd:F2}";
            txtXiPhi.Text = $"ξ = {result.XiCir:F4}    φ = {result.Phi:F4}";
            txtMRd.Text = $"{result.MomentCapacity:F2}";

            if (result.IsOK)
            {
                txtConclusion.Text = "ĐẠT";
                txtConclusion.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                txtConclusion.Text = "KHÔNG ĐẠT";
                txtConclusion.Foreground = System.Windows.Media.Brushes.Red;
            }

            // Lưu tạm bản ghi và cập nhật bảng tổng hợp
            DesignSession.Current.AddResult(input, result);
            UpdateTongHopGhiChu();
        }

        /// <summary>Xóa toàn bộ lich sử tính toán (chỉ xóa bản ghi, không đổi dữ liệu đầu vào).</summary>
        private void BtnXoaLichSu_Click(object sender, RoutedEventArgs e)
        {
            if (DesignSession.Current.Results.Count == 0)
                return;

            var ans = MessageBox.Show(
                "Xóa toàn bộ lịch sử tính toán?",
                "Xác nhận",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (ans == MessageBoxResult.Yes)
            {
                DesignSession.Current.ClearResults();
                UpdateTongHopGhiChu();
            }
        }
    }
}

