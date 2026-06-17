using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormMayTrong
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;

        [ClassInitialize]
        public static void SetUp(TestContext context)
        {
            //Turn on WinAppDriver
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

        private void DieuHuongToiFormMayTrong()
        {
            driver.FindElementByAccessibilityId("lblQuanLyThueMay").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radMayTrong = wait.Until(d => d.FindElement(By.Name("Máy trống")));
            radMayTrong.Click();
        }

        #region Test Cases

        [TestMethod]
        public void TC01_GiaoDien_KhoiTao_HienThiDungMacDinh()
        {
            DieuHuongToiFormMayTrong();

            //Controls check
            Assert.IsTrue(FindID("cbChonPhong").Displayed, "Combobox chọn phòng chưa hiện");
            Assert.IsTrue(FindID("dgvMayTrong").Displayed, "Grid máy trống chưa hiện");

            //Check default index
            var cbPhong = FindID("cbChonPhong");

            //Check text in cbo
            string phongHienTai = cbPhong.Text;
            Assert.IsTrue(phongHienTai.Contains("P01"), $"Mặc định phải chọn P01, thực tế là: {phongHienTai}");
        }

        [TestMethod]
        public void TC02_ChucNang_MacDinh_LaP01_Va_HienThiDungDuLieu()
        {
            DieuHuongToiFormMayTrong();

            //Check default cbo value
            var cbPhong = FindID("cbChonPhong");
            string textHienTai = cbPhong.Text;

            //Check include "P01"
            StringAssert.Contains(textHienTai, "P01", "Lỗi: Mặc định không phải là P01");

            //Check data in dgv
            var dgv = FindID("dgvMayTrong");

            System.Diagnostics.Debug.WriteLine(driver.PageSource);

            //Find all value
            var allChildren = dgv.FindElementsByXPath(".//*");

            //Print number of value
            //System.Diagnostics.Debug.WriteLine($"Tổng số phần tử con tìm thấy: {allChildren.Count}");

            //Check if more than 0 value
            Assert.IsTrue(allChildren.Count > 0, "Vẫn không tìm thấy bất kỳ dữ liệu nào trong Grid.");
        }
        [TestMethod]
        public void TC03_ChucNang_ChuyenPhongKhac_P03_CapNhatGrid()
        {
            DieuHuongToiFormMayTrong();

            //Switch to P03
            var cbPhong = FindID("cbChonPhong");
            cbPhong.Click();

            cbPhong.SendKeys(Keys.Down); 
            System.Threading.Thread.Sleep(200); 
            cbPhong.SendKeys(Keys.Down); 
            cbPhong.SendKeys(Keys.Enter); 

            System.Threading.Thread.Sleep(1000);

            //Check data in dgv
            var dgv = FindID("dgvMayTrong");
            System.Diagnostics.Debug.WriteLine(driver.PageSource);

            //Look for all 
            var allChildren = dgv.FindElementsByXPath(".//*");
            System.Diagnostics.Debug.WriteLine($"Tổng số con tìm thấy: {allChildren.Count}");


            //Check if data > 0
            Assert.IsTrue(allChildren.Count > 0);
        }

        #endregion
    }
}