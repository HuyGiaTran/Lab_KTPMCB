# Lab 09 – COMP1307: Kiểm thử đơn vị với JUnit 5 (Java) & NUnit 4 (.NET 8)

- **Sinh viên:** Trần Nguyễn Gia Huy (`49.01.104.059`) – Lớp `2611COMP130702` – Nhóm 4
- **Nhánh:** `lab09` *(nhánh `main` dùng cho Lab 10)*

## Cấu trúc nhánh `lab09`
- `java/edureg-java/`: Dự án Maven + JUnit 5 + Mockito + JaCoCo (`XepLoaiTest`, `DangKyServiceTest`, `HocPhiTest`, `HocLucTest` — 41 ca).
- `dotnet/`: Solution `.NET 8 / NUnit 4` (`EduReg.Core` + `EduReg.Tests`: `HocPhiTests` 10 ca + `hoc-phi.csv` 20 dòng + `DiemTBTests` 6 ca — 36 ca).
- `.github/workflows/ci.yml`: Chạy song song `java-tests` và `dotnet-tests`, lưu báo cáo Surefire/JaCoCo & `.trx`/Coverlet làm Artifacts.
