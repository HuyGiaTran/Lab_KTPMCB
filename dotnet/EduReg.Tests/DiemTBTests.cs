using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class DiemTBTests
{
    [Test]
    public void TinhDiemTB_MangRong_TraVeKhong()
    {
        double kq = DiemTB.TinhDiemTB([], []);
        Assert.That(kq, Is.EqualTo(0.0).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_MotPhanTu_TraVeChinhDiemDo()
    {
        double kq = DiemTB.TinhDiemTB([8.5], [3]);
        Assert.That(kq, Is.EqualTo(8.5).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_HaiPhanTu_TinhDungTrongSo()
    {
        // (8.0 * 3 + 6.0 * 1) / (3 + 1) = 30.0 / 4 = 7.5
        double kq = DiemTB.TinhDiemTB([8.0, 6.0], [3, 1]);
        Assert.That(kq, Is.EqualTo(7.5).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_NhieuPhanTu_LamTronHaiChuSo()
    {
        // (8.5*3 + 7.0*4 + 9.0*2 + 6.5*3 + 8.0*2) / (3+4+2+3+2) = 107.0 / 14 = 7.642857 -> 7.64
        double kq = DiemTB.TinhDiemTB([8.5, 7.0, 9.0, 6.5, 8.0], [3, 4, 2, 3, 2]);
        Assert.That(kq, Is.EqualTo(7.64).Within(1e-9));
    }

    [Test]
    public void TinhDiemTB_HaiMangKhacDoDai_NemArgumentException()
    {
        Assert.Throws<ArgumentException>(() => DiemTB.TinhDiemTB([8.0, 7.0], [3]));
    }

    [Test]
    public void TinhDiemTB_TongTinChiBangKhong_TraVeKhong()
    {
        double kq = DiemTB.TinhDiemTB([8.0, 7.0], [0, 0]);
        Assert.That(kq, Is.EqualTo(0.0).Within(1e-9));
    }
}
