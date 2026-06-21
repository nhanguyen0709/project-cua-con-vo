namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Vật liệu cốt thép: cường độ chịu kéo Rs, nén Rsc và môđun Es (MPa).
    /// </summary>
    public class SteelMaterial
    {
        public string Grade { get; set; }

        public double Rs { get; set; }

        public double Rsc { get; set; }

        public double Es { get; set; }

        public override string ToString()
        {
            return Grade;
        }
    }
}
