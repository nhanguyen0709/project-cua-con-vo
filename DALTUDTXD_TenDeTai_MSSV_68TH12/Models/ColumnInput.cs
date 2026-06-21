namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Dữ liệu đầu vào cho bài toán thiết kế cột tròn BTCT chịu nén lệch tâm.
    /// </summary>
    public class ColumnInput
    {
        // Vật liệu
        public ConcreteMaterial Concrete { get; set; }

        public SteelMaterial Steel { get; set; }

        public double As { get; set; }

        // Hình học
        public double D { get; set; }

        public double Cover { get; set; }

        public double Lo { get; set; }

        // Nội lực
        public double N { get; set; }

        public double M { get; set; }

        // Tải dài hạn
        public double ML { get; set; }

        public double ML1 { get; set; }
    }
}
