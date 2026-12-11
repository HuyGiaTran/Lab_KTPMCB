import { expect, test } from '@playwright/test';
import { CartPage } from '../pages/CartPage';
import { CheckoutPage } from '../pages/CheckoutPage';
import { InventoryPage } from '../pages/InventoryPage';
import { LoginPage } from '../pages/LoginPage';

const ACTIVE_USER = process.env.SAUCE_USER ?? 'standard_user';
const ACTIVE_PASS = process.env.SAUCE_PASS ?? 'secret_sauce';

test.describe('Swag Labs Smoke Tests', () => {
  test('TC01: Đăng nhập thành công', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);

    await expect(page).toHaveURL(/\/inventory\.html$/);
    await expect(inventoryPage.title).toHaveText('Products');
  });

  test('TC02: Tài khoản bị khóa bị từ chối', async ({ page }) => {
    const loginPage = new LoginPage(page);

    await loginPage.goto();
    await loginPage.loginAs('locked_out_user', ACTIVE_PASS);

    await expect(loginPage.errorBanner).toContainText(
      'Sorry, this user has been locked out.',
    );
  });

  test('TC03: Sai mật khẩu bị từ chối', async ({ page }) => {
    const loginPage = new LoginPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, 'wrong_password');

    await expect(loginPage.errorBanner).toContainText(
      'Username and password do not match',
    );
  });

  test('TC04: Sắp xếp giá thấp -> cao', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);
    await inventoryPage.sortBy('lohi');

    const prices = await inventoryPage.getPrices();
    expect(prices.length).toBeGreaterThan(0);
    const sorted = [...prices].sort((a, b) => a - b);
    expect(prices).toEqual(sorted);
  });

  test('TC05: Thêm 2 sản phẩm vào giỏ, giỏ hiện 2', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);
    await inventoryPage.addItem('sauce-labs-backpack');
    await inventoryPage.addItem('sauce-labs-bike-light');

    await expect(inventoryPage.cartBadge).toHaveText('2');
  });

  test('TC06: Xóa sản phẩm khỏi giỏ', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);
    const cartPage = new CartPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);
    await inventoryPage.addItem('sauce-labs-backpack');
    await inventoryPage.addItem('sauce-labs-bike-light');
    await inventoryPage.openCart();

    await cartPage.removeItem('sauce-labs-backpack');

    await expect(cartPage.cartBadge).toHaveText('1');
    await expect(cartPage.itemNames).toHaveText(['Sauce Labs Bike Light']);
  });

  test('TC07: Thanh toán thiếu Postal Code báo lỗi', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);
    const cartPage = new CartPage(page);
    const checkoutPage = new CheckoutPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);
    await inventoryPage.addItem('sauce-labs-backpack');
    await inventoryPage.openCart();
    await cartPage.checkout();

    await checkoutPage.fillInformation('Huy', 'Tran', '');
    await checkoutPage.clickContinue();

    await expect(checkoutPage.errorBanner).toContainText(
      'Error: Postal Code is required',
    );
  });

  test('TC08: Mua hàng đầu-cuối (Backpack + Bike Light)', async ({ page }) => {
    const loginPage = new LoginPage(page);
    const inventoryPage = new InventoryPage(page);
    const cartPage = new CartPage(page);
    const checkoutPage = new CheckoutPage(page);

    await loginPage.goto();
    await loginPage.loginAs(ACTIVE_USER, ACTIVE_PASS);
    await inventoryPage.addItem('sauce-labs-backpack');
    await inventoryPage.addItem('sauce-labs-bike-light');
    await inventoryPage.openCart();
    await cartPage.checkout();

    await checkoutPage.fillInformation('Huy', 'Tran', '700000');
    await checkoutPage.clickContinue();

    await expect(checkoutPage.subtotalLabel).toContainText('$39.98');
    await expect(checkoutPage.taxLabel).toContainText('$3.20');
    await expect(checkoutPage.totalLabel).toContainText('$43.18');

    await checkoutPage.clickFinish();
    await expect(checkoutPage.completeHeader).toHaveText(
      'Thank you for your order!',
    );
  });
});
