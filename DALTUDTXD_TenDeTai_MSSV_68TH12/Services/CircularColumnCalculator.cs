using System;
using DALTUDTXD_TenDeTai_MSSV_68TH12.Models;

namespace DALTUDTXD_TenDeTai_MSSV_68TH12.Services
{
    /// <summary>
    /// Tính toán cột tròn BTCT chịu nén lệch tâm theo TCVN.
    /// </summary>
    public static class CircularColumnCalculator
    {
        public static ColumnResult Calculate(
            ColumnInput input)
        {
            ColumnResult result =
                new ColumnResult();

            //--------------------------------------------------
            // ĐỔI ĐƠN VỊ
            //--------------------------------------------------

            double N =
                input.N * 1000.0;         // kN -> N

            double M =
                input.M * 1000000.0;      // kNm -> Nmm

            //--------------------------------------------------
            // HÌNH HỌC
            //--------------------------------------------------

            double D = input.D;

            double Ab =
                Math.PI * D * D / 4.0;

            double As =
                input.As;

            double r =
                D / 2.0;

            double rs =
                r - input.Cover;

            //--------------------------------------------------
            // ĐỘ LỆCH TÂM
            //--------------------------------------------------

            double e1 =
                M / N;

            double ea =
                Math.Max(
                    input.Lo / 600.0,
                    Math.Max(D / 30.0, 10));

            double e0 =
                e1 + ea;

            //--------------------------------------------------
            // ĐỘ MẢNH
            //--------------------------------------------------

            double i =
                0.25 * D;

            double lambda =
                input.Lo / i;

            //--------------------------------------------------
            // φL
            //--------------------------------------------------

            double phiL = 1.0;

            if (input.ML > 0)
            {
                phiL =
                    1.0 +
                    input.ML1 / input.ML;
            }

            //--------------------------------------------------
            // δe
            //--------------------------------------------------

            double deltaE =
                e0 / D;

            deltaE =
                Math.Max(
                    0.15,
                    Math.Min(deltaE, 1.5));

            //--------------------------------------------------
            // kb, ks
            //--------------------------------------------------

            double kb =
                0.15 /
                (
                    phiL *
                    (0.3 + deltaE)
                );

            double ks = 0.7;

            //--------------------------------------------------
            // Ib
            //--------------------------------------------------

            double Ib =
                Math.PI *
                Math.Pow(D, 4)
                / 64.0;

            //--------------------------------------------------
            // Is
            //--------------------------------------------------

            double Is =
                As *
                rs *
                rs;

            //--------------------------------------------------
            // ĐỘ CỨNG
            //--------------------------------------------------

            double stiffness =
                kb *
                input.Concrete.Eb *
                Ib
                +
                ks *
                input.Steel.Es *
                Is;

            //--------------------------------------------------
            // NCR
            //--------------------------------------------------

            double Ncr =
                Math.PI *
                Math.PI *
                stiffness
                /
                (
                    input.Lo *
                    input.Lo
                );

            //--------------------------------------------------
            // ETA
            //--------------------------------------------------

            double eta = 1.0;

            if (lambda > 14)
            {
                if (N < Ncr)
                {
                    eta =
                        1.0 /
                        (
                            1.0 -
                            N / Ncr
                        );
                }
                else
                {
                    eta = 999.0;
                }
            }

            //--------------------------------------------------
            // MOMENT THIẾT KẾ
            //--------------------------------------------------

            double MEd =
                N * eta * e0;

            //--------------------------------------------------
            // ξcir
            //--------------------------------------------------

            double xi =
                SolveXiCir(
                    N,
                    input.Concrete.Rb,
                    Ab,
                    input.Steel.Rs,
                    As);

            //--------------------------------------------------
            // φ
            //--------------------------------------------------

            double phi =
                CalculatePhi(
                    N,
                    input.Concrete.Rb,
                    Ab,
                    input.Steel.Rs,
                    As,
                    xi);

            //--------------------------------------------------
            // MRd
            //--------------------------------------------------

            double MRd =
                CalculateMomentResistance(
                    input.Concrete.Rb,
                    Ab,
                    r,
                    input.Steel.Rs,
                    As,
                    rs,
                    xi,
                    phi);

            //--------------------------------------------------
            // KẾT LUẬN
            //--------------------------------------------------

            bool isOK =
                MEd <= MRd;

            //--------------------------------------------------
            // OUTPUT
            //--------------------------------------------------

            result.E1 = e1;
            result.Ea = ea;
            result.E0 = e0;

            result.Lambda = lambda;
            result.Eta = eta;

            result.Ncr =
                Ncr / 1000.0;

            result.MEd =
                MEd / 1000000.0;

            result.XiCir = xi;

            result.Phi = phi;

            result.MomentCapacity =
                MRd / 1000000.0;

            result.IsOK = isOK;

            return result;
        }

        //--------------------------------------------------
        // ξcir
        //--------------------------------------------------

        private static double SolveXiCir(
            double N,
            double Rb,
            double Ab,
            double Rs,
            double As)
        {
            double limit =
                0.77 * Rb * Ab +
                0.645 * Rs * As;

            double xi = 0.5;

            for (int i = 0; i < 100; i++)
            {
                double xiNew;

                if (N <= limit)
                {
                    xiNew =
                        (
                            N +
                            Rb * Ab *
                            Math.Sin(2 * Math.PI * xi)
                            / (2 * Math.PI)
                        )
                        /
                        (
                            Rb * Ab +
                            Rs * As
                        );
                }
                else
                {
                    xiNew =
                        (
                            N +
                            (
                                Rs * As +
                                Rb * Ab *
                                Math.Sin(2 * Math.PI * xi)
                                / (2 * Math.PI)
                            )
                        )
                        /
                        (
                            Rb * Ab +
                            2.55 * Rs * As
                        );
                }

                if (Math.Abs(xiNew - xi) < 1e-6)
                    return xiNew;

                xi = xiNew;
            }

            return xi;
        }

        //--------------------------------------------------
        // φ
        //--------------------------------------------------

        private static double CalculatePhi(
            double N,
            double Rb,
            double Ab,
            double Rs,
            double As,
            double xi)
        {
            double limit =
                0.77 * Rb * Ab +
                0.645 * Rs * As;

            if (N > limit)
                return 0.0;

            double phi =
                1.6 *
                (1 - 1.55 * xi)
                * xi;

            return Math.Min(phi, 1.0);
        }

        //--------------------------------------------------
        // MRd
        //--------------------------------------------------

        private static double CalculateMomentResistance(
            double Rb,
            double Ab,
            double r,
            double Rs,
            double As,
            double rs,
            double xi,
            double phi)
        {
            double concretePart =
                (2.0 / 3.0)
                * Rb
                * Ab
                * r
                * Math.Pow(
                    Math.Sin(Math.PI * xi),
                    3)
                / Math.PI;

            double steelPart =
                Rs
                * As
                *
                (
                    Math.Sin(Math.PI * xi)
                    / Math.PI
                    + phi
                )
                * rs;

            return steelPart;
        }
    }
}
