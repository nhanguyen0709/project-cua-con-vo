using System.Collections.Generic;
using System.Collections.ObjectModel;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Data;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Models
{
    /// <summary>
    /// Trạng thái thiết kế dùng chung giữa các trang (Vật liệu, Kích thước,
    /// Nội lực, Tính toán). Mỗi trang ghi vào đây, trang Tính toán đọc ra.
    /// Dùng singleton vì ứng dụng chỉ có một phiên thiết kế tại một thời điểm.
    /// </summary>
    public sealed class DesignSession
    {
        private static readonly DesignSession _current = new DesignSession();
        public static DesignSession Current => _current;

        public ConcreteMaterial Concrete { get; set; }
        public SteelMaterial Steel { get; set; }

        // Hình học (mm)
        public double D { get; set; }
        public double Cover { get; set; }
        public double Lo { get; set; }
        public double As { get; set; }

        // Nội lực (N: kN, M: kNm)
        public double N { get; set; }
        public double M { get; set; }

        /// <summary>
        /// Danh sách lưu trữ tạm các lần tính toán (lịch sử phiên).
        /// Observable để DataGrid tự cập nhật khi Add/Clear.
        /// </summary>
        public ObservableCollection<CalculationRecord> Results { get; }
            = new ObservableCollection<CalculationRecord>();

        /// <summary>Counter cho STT, tăng dần theo từng lần tính.</summary>
        private int _sttCounter;

        /// <summary>
        /// Thêm một bản ghi kết quả vào lịch sử phiên.
        /// Trả về bản ghi vừa thêm.
        /// </summary>
        public CalculationRecord AddResult(ColumnInput input, ColumnResult result)
        {
            _sttCounter++;
            var rec = CalculationRecord.FromSession(input, result, _sttCounter);
            Results.Add(rec);
            return rec;
        }

        /// <summary>Xóa toàn bộ lịch sử tính toán (và reset STT).</summary>
        public void ClearResults()
        {
            Results.Clear();
            _sttCounter = 0;
        }

        // Giá trị mặc định hợp lý để thử nhanh
        private DesignSession()
        {
            Concrete = MaterialLibrary.Concretes[2]; // B30
            Steel = MaterialLibrary.Steels[1];       // CB400-V
            D = 300;
            Cover = 30;
            Lo = 3000;
            As = 0;
            N = 0;
            M = 0;
        }
    }
}

