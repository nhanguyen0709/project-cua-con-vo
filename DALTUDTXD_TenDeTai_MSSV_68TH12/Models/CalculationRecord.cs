using System;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Một bản ghi lưu trữ tạm thời một lần tính toán cột tròn.
    /// Chứa ảnh chụp dữ liệu đầu vào + kết quả + thời điểm thực hiện.
    /// Dùng để hiển thị trong bảng tổng hợp kiểu ETABS.
    /// </summary>
    public class CalculationRecord
    {
        // ---- Thông tin phiên ----
        public int STT { get; set; }

        public DateTime ThoiGian { get; set; }

        // ---- Vật liệu (ảnh chụp) ----
        public string ConcreteGrade { get; set; }

        public double Rb { get; set; }   // MPa

        public string SteelGrade { get; set; }

        public double Rs { get; set; }   // MPa

        // ---- Hình học (ảnh chụp) ----
        public double D { get; set; }    // mm

        public double Cover { get; set; } // mm

        public double Lo { get; set; }   // mm

        public double As { get; set; }   // mm2

        // ---- Nội lực (ảnh chụp) ----
        public double N { get; set; }    // kN

        public double M { get; set; }    // kNm

        // ---- Kết quả ----
        public double E1 { get; set; }   // mm

        public double Ea { get; set; }   // mm

        public double E0 { get; set; }   // mm

        public double Lambda { get; set; }

        public double Eta { get; set; }

        public double Ncr { get; set; }  // kN

        public double MEd { get; set; }  // kNm

        public double XiCir { get; set; }

        public double Phi { get; set; }

        public double MRd { get; set; }  // kNm

        public bool IsOK { get; set; }

        /// <summary>Chuỗi "ĐẠT" / "KHÔNG ĐẠT".</summary>
        public string KetLuan => IsOK ? "ĐẠT" : "KHÔNG ĐẠT";

        /// <summary>
        /// Tạo bản ghi từ kết quả tính toán và dữ liệu đầu vào hiện tại.
        /// </summary>
        public static CalculationRecord FromSession(
            ColumnInput input,
            ColumnResult result,
            int stt)
        {
            return new CalculationRecord
            {
                STT = stt,
                ThoiGian = DateTime.Now,
                ConcreteGrade = input.Concrete?.Grade ?? "",
                Rb = input.Concrete?.Rb ?? 0,
                SteelGrade = input.Steel?.Grade ?? "",
                Rs = input.Steel?.Rs ?? 0,
                D = input.D,
                Cover = input.Cover,
                Lo = input.Lo,
                As = input.As,
                N = input.N,
                M = input.M,
                E1 = result.E1,
                Ea = result.Ea,
                E0 = result.E0,
                Lambda = result.Lambda,
                Eta = result.Eta,
                Ncr = result.Ncr,
                MEd = result.MEd,
                XiCir = result.XiCir,
                Phi = result.Phi,
                MRd = result.MomentCapacity,
                IsOK = result.IsOK
            };
        }
    }
}
