# Lab 10 – COMP1307: Kiểm thử tự động Swag Labs (Playwright TypeScript)

[![Playwright Smoke Tests](https://github.com/HuyGiaTran/Lab_KTPMCB/actions/workflows/playwright.yml/badge.svg)](https://github.com/HuyGiaTran/Lab_KTPMCB/actions/workflows/playwright.yml)

- **Sinh viên:** Trần Nguyễn Gia Huy
- **MSSV:** `49.01.104.059`
- **Lớp:** `2611COMP130702`
- **Nhóm:** Nhóm 4
- **Học phần:** COMP1307 – Kiểm thử phần mềm cơ bản (Phiếu bài tập Buổi 10: TH 10.1 & TH 10.3)

---

## Cấu trúc dự án

```text
Lab_KTPMCB/
├── .github/workflows/
│   └── playwright.yml        # GitHub Actions CI chạy 8 ca trên Chromium, Firefox, WebKit & lưu artifact HTML
├── pages/                    # Page Object Model (locator ổn định theo data-test)
│   ├── LoginPage.ts
│   ├── InventoryPage.ts
│   ├── CartPage.ts
│   └── CheckoutPage.ts
├── tests/
│   └── smoke.spec.ts         # 8 ca smoke test Swag Labs
├── playwright.config.ts
├── package.json
├── tsconfig.json
└── .env.example
```

---

## Cài đặt và chạy kiểm thử

```bash
# 1. Cài đặt thư viện
npm install

# 2. Cài đặt trình duyệt Playwright (Chromium, Firefox, WebKit)
npx playwright install

# 3. Chạy toàn bộ 8 ca trên cả 3 trình duyệt (24 test)
npm test

# 4. Chạy mở rộng với tài khoản problem_user (Chromium)
npm run test:problem-user

# 5. Mở báo cáo HTML sau khi chạy
npm run report
```
