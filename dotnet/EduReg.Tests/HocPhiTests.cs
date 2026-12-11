using System.Globalization;
using EduReg.Core;
using NUnit.Framework;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiTests
{
    [Test]
    public void HP01_SoTinChiBangKhong_NemNgoaiLe()
    {
        Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(0, false, 'N'));
    }

    [Test]
    public void HP02_SoTinChiAm_NemNgoaiLe()
    {
        Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(-2, true, 'N'));
    }

    [Test]
    public void HP03_LyThuyet_DienThuong_TinhDungDonGia()
    {
        decimal kq = HocPhi.TinhHocPhi(3, false, 'N');
        Assert.That(kq, Is.EqualTo(1_500_000m));
    }

    [Test]
    public void HP04_ThucHanh_DienThuong_Tang20PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, true, 'N');
        Assert.That(kq, Is.EqualTo(1_800_000m));
    }

    [Test]
    public void HP05_LyThuyet_DienA_Mien100PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, false, 'A');
        Assert.That(kq, Is.EqualTo(0m));
    }

    [Test]
    public void HP06_ThucHanh_DienA_Mien100PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, true, 'A');
        Assert.That(kq, Is.EqualTo(0m));
    }

    [Test]
    public void HP07_LyThuyet_DienB_Giam50PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, false, 'B');
        Assert.That(kq, Is.EqualTo(750_000m));
    }

    [Test]
    public void HP08_ThucHanh_DienB_Giam50PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, true, 'B');
        Assert.That(kq, Is.EqualTo(900_000m));
    }

    [Test]
    public void HP09_LyThuyet_DienC_Giam30PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, false, 'C');
        Assert.That(kq, Is.EqualTo(999_000m)); // Intentional fail for TH 9.3 PR demo
    }

    [Test]
    public void HP10_ThucHanh_DienC_Giam30PhanTram()
    {
        decimal kq = HocPhi.TinhHocPhi(3, true, 'C');
        Assert.That(kq, Is.EqualTo(1_260_000m));
    }

    public static IEnumerable<TestCaseData> DocDuLieuCsv()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "hoc-phi.csv");
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            string[] parts = line.Split(',');
            int soTinChi = int.Parse(parts[0], CultureInfo.InvariantCulture);
            bool thucHanh = bool.Parse(parts[1]);
            char dien = parts[2][0];
            decimal mongDoi = decimal.Parse(parts[3], CultureInfo.InvariantCulture);

            yield return new TestCaseData(soTinChi, thucHanh, dien, mongDoi)
                .SetName($"CSV({soTinChi},{thucHanh},{dien})={mongDoi}");
        }
    }

    [TestCaseSource(nameof(DocDuLieuCsv))]
    public void TinhHocPhi_TuFileCsv_KhopVoiDacTa(
        int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }
}
