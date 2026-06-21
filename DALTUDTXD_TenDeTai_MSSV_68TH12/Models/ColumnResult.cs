namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Kết quả tính toán cột tròn BTCT chịu nén lệch tâm theo TCVN.
    /// </summary>
    public class ColumnResult
    {
        public double E1 { get; set; }

        public double Ea { get; set; }

        public double E0 { get; set; }

        public double Ncr { get; set; }

        public double Lambda { get; set; }

        public double Eta { get; set; }

        public double MEd { get; set; }

        public double XiCir { get; set; }

        public double Phi { get; set; }

        public double AsRequired { get; set; }

        public bool IsOK { get; set; }

        public double MomentCapacity { get; set; }
    }
}
