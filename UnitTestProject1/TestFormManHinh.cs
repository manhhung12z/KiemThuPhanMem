using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormManHinh
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;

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
            if (driver != null) { driver.Quit(); driver = null; }
        }

        private WindowsElement FindID(string id) => driver.FindElementByAccessibilityId(id);

        private void DieuHuongToiFormManHinh()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();


            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);

            var itemBanPhim = driver.FindElementByName("Màn hình");
            itemBanPhim.Click();

            System.Threading.Thread.Sleep(2000);
        }

        [TestMethod]
        //Check UI
        public void TC01_GiaoDien_HienThiDayDu()
        {
            DieuHuongToiFormManHinh();
            Assert.IsTrue(FindID("dgvManHinh").Displayed);

            Assert.IsTrue(FindID("txtMaManHinh").Displayed);

            Assert.IsTrue(FindID("cbMaCoMH").Displayed); 

            Assert.IsTrue(FindID("btnThem").Displayed);
            Assert.IsTrue(FindID("btnSua").Displayed);
            Assert.IsTrue(FindID("btnXoa").Displayed);
        }

        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormManHinh();

            var dgv = FindID("dgvManHinh");

            var allItems = dgv.FindElementsByXPath(".//*");

            //Check for data
            Assert.IsTrue(allItems.Count > 1, "Lỗi: Grid trống, không hiển thị dữ liệu nào.");

            //Check for key BP
            bool timThayMaBP = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("MH"))
                {
                    timThayMaBP = true;
                    break;
                }
            }
            Assert.IsTrue(timThayMaBP, "Lỗi: Không tìm thấy mã bàn phím (BP...) nào trong Grid.");
        }

        [TestMethod]
        //Add data
        public void TC03_ThemManHinh_ThanhCong()
        {
            DieuHuongToiFormManHinh();
            var dgv = FindID("dgvManHinh");

            FindID("btnThem").Click();
            string maMoi = "MH" + DateTime.Now.ToString("mmss");

            var txtMa = FindID("txtMaManHinh");
            txtMa.Click();
            txtMa.Clear();
            txtMa.SendKeys(maMoi);
            FindID("txtTenManHinh").SendKeys("Màn Hình Test");

            //Select in cbo
            var cb = FindID("cbMaCoMH");
            cb.Click();
            cb.SendKeys(OpenQA.Selenium.Keys.Down);
            cb.SendKeys(OpenQA.Selenium.Keys.Enter);

            FindID("btnLuu").Click();

            //Handle popup
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                if (driver.WindowHandles.Count > 1) driver.SwitchTo().Window(driver.WindowHandles.Last());
                wait.Until(d => d.FindElement(By.Name("OK"))).Click();
                driver.SwitchTo().Window(driver.WindowHandles.First());
            }
            catch { Assert.Fail("Lỗi Popup."); }

            // Reset grid
            FindID("btnBoQua").Click();
            System.Threading.Thread.Sleep(1500);
            dgv = FindID("dgvManHinh"); 

            //Move to the bottom of dgv
            dgv.Click();
            System.Threading.Thread.Sleep(500);
            dgv.SendKeys(OpenQA.Selenium.Keys.Control + OpenQA.Selenium.Keys.End); 
            System.Threading.Thread.Sleep(500);

            bool timThay = false;
            int maxScan = 20;

            var actions = new OpenQA.Selenium.Interactions.Actions(driver);

            for (int i = 0; i < maxScan; i++)
            {
                //Take the chosen value
                var rowDangChon = driver.SwitchTo().ActiveElement();

                //Click on chosen value
                try
                {
                    actions.MoveToElement(rowDangChon).Click().Perform();
                }
                catch
                {
                    //Handle move error
                    rowDangChon.Click();
                }

                System.Threading.Thread.Sleep(800); 

                //Check value in textbox
                string txtHienTai = FindID("txtMaManHinh").Text.Trim();
                Console.WriteLine($"Dòng {i}: Đã click vào row. Textbox hiện: '{txtHienTai}'");

                if (txtHienTai == maMoi)
                {
                    timThay = true;
                    break;
                }

                //Move to the next value
                rowDangChon.SendKeys(OpenQA.Selenium.Keys.Up);

                System.Threading.Thread.Sleep(200);
            }

            Assert.IsTrue(timThay, $"Không tìm thấy mã '{maMoi}' sau khi Click quét {maxScan} dòng.");
        }

        [TestMethod]
        public void TC04_ThemMoi_ThieuDuLieu_ChiTiet()
        {
            DieuHuongToiFormManHinh();

            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                System.Threading.Thread.Sleep(500);
            }

            FindID("btnThem").Click();

            FindID("txtMaManHinh").SendKeys("MH_TEST_ERR");
            FindID("txtTenManHinh").Clear();

            FindID("btnLuu").Click();

            bool isPopup1 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup1, "Lỗi: Hệ thống không báo lỗi khi nhập Mã mà thiếu Tên.");

            var txtMa = FindID("txtMaManHinh");
            txtMa.Click();
            txtMa.Clear();

            FindID("txtTenManHinh").SendKeys("Màn hình thiếu mã");

            FindID("btnLuu").Click();

            bool isPopup2 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup2, "Lỗi: Hệ thống không báo lỗi khi nhập Tên mà thiếu Mã.");

            FindID("btnBoQua").Click();
        }

        private bool CheckPopupLoiXuatHien()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3)); 
            try
            {
                if (driver.WindowHandles.Count > 1)
                {
                    driver.SwitchTo().Window(driver.WindowHandles.Last());
                }

                var btnOK = wait.Until(d => d.FindElement(By.Name("OK")));
                btnOK.Click();

                driver.SwitchTo().Window(driver.WindowHandles.First());
                return true; 
            }
            catch
            {
                driver.SwitchTo().Window(driver.WindowHandles.First());
                return false;
            }
        }

        [TestMethod]
        public void TC05_XoaManHinh_ThanhCong()
        {
            DieuHuongToiFormManHinh();
            var dgv = FindID("dgvManHinh");

            //Create data to delete
            try { FindID("btnBoQua").Click(); } catch { } 
            System.Threading.Thread.Sleep(1000);

            FindID("btnThem").Click();

            string maRac = "MH" + DateTime.Now.ToString("mmss");

            FindID("txtMaManHinh").SendKeys(maRac);
            FindID("txtTenManHinh").SendKeys("Màn Hình Delete");

            //Choose value in cbo
            var cb = FindID("cbMaCoMH");
            cb.Click();
            cb.SendKeys(OpenQA.Selenium.Keys.Down);
            cb.SendKeys(OpenQA.Selenium.Keys.Enter);

            FindID("btnLuu").Click();

            //Handle popup
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try { wait.Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }
            System.Threading.Thread.Sleep(2000);

            //Reset form
            FindID("btnBoQua").Click();
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvManHinh");

            //Look and delete that data
            dgv.Click();

            //Move to the bottom
            for (int k = 0; k < 15; k++) { dgv.SendKeys(OpenQA.Selenium.Keys.PageDown); System.Threading.Thread.Sleep(50); }
            dgv.SendKeys(OpenQA.Selenium.Keys.End);
            System.Threading.Thread.Sleep(500);

            //Move cursor to the first row
            for (int k = 0; k < 5; k++) dgv.SendKeys(OpenQA.Selenium.Keys.Left);

            //Scan for value and click
            bool daTimThay = false;
            OpenQA.Selenium.Interactions.Actions actions = new OpenQA.Selenium.Interactions.Actions(driver);
            int maxTry = 50;

            for (int i = 0; i < maxTry; i++)
            {
                //Click on chosen data
                try
                {
                    var cell = driver.SwitchTo().ActiveElement();
                    actions.MoveToElement(cell).Click().Build().Perform();
                    System.Threading.Thread.Sleep(200);
                }
                catch { dgv.SendKeys(OpenQA.Selenium.Keys.Enter); }

                string txtHienTai = FindID("txtMaManHinh").Text.Trim();
                Console.WriteLine($"Check: {txtHienTai}");

                if (txtHienTai == maRac)
                {
                    daTimThay = true;
                    Console.WriteLine("-> TÌM THẤY!");
                    break;
                }

                //Move to the next value
                dgv.SendKeys(OpenQA.Selenium.Keys.Up);
                dgv.SendKeys(OpenQA.Selenium.Keys.Left);
                System.Threading.Thread.Sleep(100);
            }

            if (!daTimThay) Assert.Fail($"Lỗi: Không tìm thấy dòng '{maRac}' để xóa.");

            //Delete
            if (!FindID("btnXoa").Enabled) dgv.Click(); 
            FindID("btnXoa").Click();

            //Handle popup
            try
            {
                var popupConfirm = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                try { popupConfirm.FindElement(By.Name("Yes")).Click(); } catch { popupConfirm.FindElement(By.Name("Có")).Click(); }

                var popupSuccess = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                popupSuccess.FindElement(By.Name("OK")).Click();
            }
            catch (Exception ex) { Assert.Fail("Lỗi Popup: " + ex.Message); }

            //Verify in dgv
            System.Threading.Thread.Sleep(2000);
            dgv = FindID("dgvManHinh");
            var rows = dgv.FindElementsByXPath("//DataItem");
            bool vanCon = false;
            foreach (var r in rows)
            {
                if (r.Text.Contains(maRac)) { vanCon = true; break; }
            }
            Assert.IsFalse(vanCon, "Lỗi: Dữ liệu vẫn còn trong Grid sau khi xóa.");
        }

        [TestMethod]
        public void TC06_XoaManHinh_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormManHinh();
            var dgv = FindID("dgvManHinh");

            string maBiRangBuoc = "MH01";

            Console.WriteLine($"--- START TC05: CHECK DELETE CONSTRAINT '{maBiRangBuoc}' ---");

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvManHinh");

            dgv.Click();
            dgv.SendKeys(OpenQA.Selenium.Keys.Home);

            bool timThay = false;
            var actions = new OpenQA.Selenium.Interactions.Actions(driver);
            int maxScan = 30;

            for (int i = 0; i < maxScan; i++)
            {
                var rowDangChon = driver.SwitchTo().ActiveElement();

                try
                {
                    actions.MoveToElement(rowDangChon).Click().Perform();
                }
                catch
                {
                    rowDangChon.Click();
                }

                System.Threading.Thread.Sleep(500);

                string maHienTai = FindID("txtMaManHinh").Text.Trim();

                if (maHienTai == maBiRangBuoc)
                {
                    timThay = true;
                    break;
                }

                rowDangChon.SendKeys(OpenQA.Selenium.Keys.Down);
                System.Threading.Thread.Sleep(200);
            }

            if (!timThay)
            {
                Assert.Fail($"FAIL: Không tìm thấy mã '{maBiRangBuoc}' trên Grid.");
            }

            FindID("btnXoa").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            try
            {
                var popupConfirm = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                try
                {
                    popupConfirm.FindElement(By.Name("Yes")).Click();
                }
                catch
                {
                    popupConfirm.FindElement(By.Name("Có")).Click();
                }
            }
            catch
            {
                Assert.Fail("FAIL: Không hiện popup Confirm.");
            }

            try
            {
                var popupError = wait.Until(d => d.FindElement(By.ClassName("#32770")));

                string noiDungLoi = "";
                try
                {
                    foreach (var t in popupError.FindElements(By.XPath("//Text"))) noiDungLoi += t.Text + " ";
                }
                catch { }

                Console.WriteLine("Nội dung lỗi: " + noiDungLoi);

                popupError.FindElement(By.Name("OK")).Click();

                bool laLoiHopLe = noiDungLoi.Contains("REFERENCE") ||
                                  noiDungLoi.Contains("conflicted") ||
                                  noiDungLoi.Contains("DELETE") ||
                                  noiDungLoi.Contains("foreign key") ||
                                  noiDungLoi.Contains("lỗi") ||
                                  noiDungLoi.Contains("không thể xóa");

                Assert.IsTrue(laLoiHopLe, $"FAIL: Nội dung lỗi không đúng chuẩn SQL. Actual: {noiDungLoi}");
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail("FAIL: Không hiện popup lỗi SQL sau khi bấm Yes.");
            }

            System.Threading.Thread.Sleep(1000);

            string maSauKhiXoa = FindID("txtMaManHinh").Text.Trim();

            Assert.AreEqual(maBiRangBuoc, maSauKhiXoa, "FAIL: Dữ liệu bị thay đổi sau thao tác xóa lỗi.");
        }

        [TestMethod]
        public void TC07_SuaManHinh_ThanhCong()
        {
            DieuHuongToiFormManHinh();
            var dgv = FindID("dgvManHinh");

            System.Threading.Thread.Sleep(1000);

            //Click on the top of dgv
            dgv.Click();

            //Home key to move to first value
            dgv.SendKeys(OpenQA.Selenium.Keys.Home);
            System.Threading.Thread.Sleep(500);

            //Take value to click
            var rowDauTien = driver.SwitchTo().ActiveElement();
            var actions = new OpenQA.Selenium.Interactions.Actions(driver);
            actions.MoveToElement(rowDauTien).Click().Perform();

            System.Threading.Thread.Sleep(1000);

            //Start to fix
            string maCu = FindID("txtMaManHinh").Text;
            string tenMoi = "Fixed" ;

            var txtTen = FindID("txtTenManHinh");
            txtTen.Click();
            txtTen.Clear(); 
            txtTen.SendKeys(tenMoi); 

            FindID("btnSua").Click();

            //Handle popup
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                if (driver.WindowHandles.Count > 1) driver.SwitchTo().Window(driver.WindowHandles.Last());
                wait.Until(d => d.FindElement(By.Name("OK"))).Click();
                driver.SwitchTo().Window(driver.WindowHandles.First());
            }
            catch
            {
                Assert.Fail("Lỗi: Không thấy thông báo sửa thành công hoặc click OK thất bại.");
            }

            //Verify value after fix
            FindID("btnBoQua").Click();
            System.Threading.Thread.Sleep(1500);

            dgv = FindID("dgvManHinh");

            //Choose the first row
            dgv.Click();
            dgv.SendKeys(OpenQA.Selenium.Keys.Home);
            System.Threading.Thread.Sleep(500);

            //Click to select the value
            rowDauTien = driver.SwitchTo().ActiveElement();
            actions.MoveToElement(rowDauTien).Click().Perform();
            System.Threading.Thread.Sleep(1000);

            //Read data from textbox
            string tenSauKhiSua = FindID("txtTenManHinh").Text;
            string maSauKhiSua = FindID("txtMaManHinh").Text;


            //Check the name
            Assert.AreEqual(tenMoi, tenSauKhiSua, "Lỗi: Tên màn hình chưa được cập nhật sau khi sửa.");

            //Check monitorId
            Assert.AreEqual(maCu, maSauKhiSua, "Lỗi: Mã màn hình bị thay đổi sai lệch.");
        }
    }
}