namespace EduReg.Core;

public static class DiemTB
{
    public static double TinhDiemTB(double[] diem, int[] tinChi)
    {
        if (diem == null)
        {
            throw new ArgumentNullException(nameof(diem));
        }
        if (tinChi == null)
        {
            throw new ArgumentNullException(nameof(tinChi));
        }
        if (diem.Length != tinChi.Length)
        {
            throw new ArgumentException("Hai mảng điểm và tín chỉ phải có cùng độ dài");
        }
        if (diem.Length == 0)
        {
            return 0.0;
        }

        double tong = 0.0;
        int tongTC = 0;
        for (int i = 0; i < diem.Length; i++)
        {
            tong += diem[i] * tinChi[i];
            tongTC += tinChi[i];
        }

        if (tongTC == 0)
        {
            return 0.0;
        }

        return Math.Round(tong / tongTC, 2, MidpointRounding.AwayFromZero);
    }
}
