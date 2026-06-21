using System.Collections.Generic;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Data
{
    /// <summary>
    /// Thư viện mác bê tông và cốt thép theo TCVN.
    /// </summary>
    public static class MaterialLibrary
    {
        public static List<ConcreteMaterial> Concretes =
            new List<ConcreteMaterial>()
            {
                new ConcreteMaterial()
                {
                    Grade = "B20",
                    Rb = 11.5,
                    Eb = 27000
                },

                new ConcreteMaterial()
                {
                    Grade = "B25",
                    Rb = 14.5,
                    Eb = 30000
                },

                new ConcreteMaterial()
                {
                    Grade = "B30",
                    Rb = 17.0,
                    Eb = 32500
                },

                new ConcreteMaterial()
                {
                    Grade = "B35",
                    Rb = 19.5,
                    Eb = 34500
                },

                new ConcreteMaterial()
                {
                    Grade = "B40",
                    Rb = 22.0,
                    Eb = 36000
                }
            };

        public static List<SteelMaterial> Steels =
            new List<SteelMaterial>()
            {
                new SteelMaterial()
                {
                    Grade = "CB300-V",
                    Rs = 260,
                    Rsc = 260,
                    Es = 200000
                },

                new SteelMaterial()
                {
                    Grade = "CB400-V",
                    Rs = 355,
                    Rsc = 355,
                    Es = 200000
                },

                new SteelMaterial()
                {
                    Grade = "CB500-V",
                    Rs = 435,
                    Rsc = 435,
                    Es = 200000
                }
            };
    }
}
