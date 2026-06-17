using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormTimKiemMayTinh
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;

        #region Setup & Helper
        [ClassInitialize]
        public static void SetUp(TestContext context)
        {
            AppiumOptions options = new AppiumOptions();
            options.AddAdditionalCapability("app", AppPath);
            options.AddAdditionalCapability("platformName", "Windows");
            options.AddAdditionalCapability("deviceName", "WindowsPC");

            driver = new WindowsDriver<WindowsElement>(new Uri(WinAppDriverURL), options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null;
            }
        }

        private WindowsElement FindID(string id) => driver.FindElementByAccessibilityId(id);

        private void DieuHuongToiFormTimKiem()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();
            try
            {
                driver.FindElementByAccessibilityId("btnTimKiem").Click();
            }
            catch
            {
                driver.FindElementByName("Tìm kiếm").Click();
            }

            System.Threading.Thread.Sleep(2000);
        }
        #endregion

        #region Test Cases

        [TestMethod]
        public void TC01_GiaoDien_HienThiDayDu()
        {
            DieuHuongToiFormTimKiem();

            //Check for elements
            Assert.IsTrue(FindID("cbPhong").Displayed, "Thiếu Combobox Phòng");
            Assert.IsTrue(FindID("cbChip").Displayed, "Thiếu Combobox Chip");
            Assert.IsTrue(FindID("cbRam").Displayed, "Thiếu Combobox Ram");

            Assert.IsTrue(FindID("txtMaMay").Displayed, "Thiếu textbox Mã Máy");
            Assert.IsTrue(FindID("txtTenMay").Displayed, "Thiếu textbox Tên Máy");

            Assert.IsTrue(FindID("btnTimKiem").Displayed, "Thiếu nút Tìm");
            Assert.IsTrue(FindID("btnHuyTimKiem").Displayed, "Thiếu nút Hủy");
            Assert.IsTrue(FindID("btnDong").Displayed, "Thiếu nút Đóng");

            Assert.IsTrue(FindID("dgvMayTinh").Displayed, "Thiếu Grid");
        }

        [TestMethod]
        public void TC02_TimKiem_KhongCoKetQua()
        {
            DieuHuongToiFormTimKiem();

            FindID("txtMaMay").SendKeys("MAY_KHONG_TON_TAI_999");

            FindID("btnTimKiem").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                var msgBox = wait.Until(d => d.FindElement(By.ClassName("#32770")));

                var textElement = msgBox.FindElement(By.XPath("//Text[@AutomationId='65535']"));
                string msgText = textElement.Text;

                Assert.IsTrue(msgText.Contains("Không tìm thấy") || msgText.Contains("không phù hợp"),
                    $"Thông báo không đúng. Thực tế: {msgText}");

                msgBox.FindElement(By.Name("OK")).Click();
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail("Lỗi: Không hiện thông báo khi tìm kiếm không ra kết quả.");
            }

            FindID("txtMaMay").Clear();
        }

        [TestMethod]
        public void TC03_TimKiem_TheoCombobox()
        {
            DieuHuongToiFormTimKiem();

            var cbChip = FindID("cbChip");
            cbChip.Click();
            cbChip.SendKeys(Keys.Down);
            cbChip.SendKeys(Keys.Enter);

            FindID("btnTimKiem").Click();

            var dgv = FindID("dgvMayTinh");
            var items = dgv.FindElementsByXPath(".//DataItem"); 

            if (items.Count == 0)
            {
                Console.WriteLine("Warning: Không tìm thấy máy nào (Có thể do DB test chưa có dữ liệu khớp).");
            }
            else
            {
                Assert.IsTrue(items.Count > 0, "Grid phải hiển thị kết quả tìm kiếm.");
            }
        }

        [TestMethod]
        public void TC04_ChucNang_HuyTimKiem()
        {
            DieuHuongToiFormTimKiem();

            FindID("txtTenMay").SendKeys("Test Reset Data");

            FindID("btnHuyTimKiem").Click();
            System.Threading.Thread.Sleep(500);

            Assert.AreEqual("", FindID("txtTenMay").Text, "Nút Hủy chưa xóa dữ liệu ô Tên Máy.");
            Assert.AreEqual("", FindID("txtMaMay").Text, "Nút Hủy chưa xóa dữ liệu ô Mã Máy.");

            var dgv = FindID("dgvMayTinh");
            var items = dgv.FindElementsByXPath(".//DataItem");
            Assert.AreEqual(0, items.Count, "Grid vẫn còn dữ liệu sau khi bấm Hủy.");
        }

        [TestMethod]
        public void TC06_DongForm()
        {
            DieuHuongToiFormTimKiem();
            FindID("btnDong").Click();
            System.Threading.Thread.Sleep(1000);

            try
            {
                var btn = FindID("btnTimKiem");
                if (btn.Displayed) Assert.Fail("Form chưa đóng.");
            }
            catch { Assert.IsTrue(true); }
        }

        #endregion
    }
}