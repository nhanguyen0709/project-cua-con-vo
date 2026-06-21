namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Vật liệu bê tông: cấp đá độ chịu nén Rb và môđun đàn hồi Eb (MPa).
    /// </summary>
    public class ConcreteMaterial
    {
        public string Grade { get; set; }

        public double Rb { get; set; }

        public double Eb { get; set; }

        public override string ToString()
        {
            return Grade;
        }
    }
}
