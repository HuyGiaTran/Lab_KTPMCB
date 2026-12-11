namespace EduReg.Core;

public static class HocPhi
{
    public const decimal DonGia = 500_000m;

    public static decimal TinhHocPhi(int soTinChi, bool thucHanh, char dien)
    {
        if (soTinChi <= 0)
        {
            throw new ArgumentException("Số tín chỉ phải dương", nameof(soTinChi));
        }

        decimal hocPhi = soTinChi * DonGia;
        if (thucHanh)
        {
            hocPhi *= 1.2m;
        }

        if (dien == 'A')
        {
            hocPhi = 0m;
        }
        else if (dien == 'B')
        {
            hocPhi *= 0.5m;
        }
        else if (dien == 'C')
        {
            hocPhi *= 0.7m;
        }

        return hocPhi;
    }
}
