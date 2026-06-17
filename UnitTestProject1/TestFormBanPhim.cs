using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
using System;
using System.Security.Cryptography;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormBanPhim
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
            if (driver != null)
            {
                driver.Quit();
                driver = null;
            }
        }

        private WindowsElement FindID(string id) => driver.FindElementByAccessibilityId(id);
        private WindowsElement FindName(string name) => driver.FindElementByName(name);

        private void DieuHuongToiFormBanPhim()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();


            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);

            var itemBanPhim = driver.FindElementByName("Bàn phím");
            itemBanPhim.Click();

            System.Threading.Thread.Sleep(2000);
        }

        #region Test Cases - GIAO DIỆN & LOAD DATA

        [TestMethod]
        public void TC01_GiaoDien_HienThiDayDu()
        {
            DieuHuongToiFormBanPhim();

            //Check for element
            Assert.IsTrue(FindID("dgvBanPhim").Displayed, "Lưới chưa hiện");
            Assert.IsTrue(FindID("txtMaBanPhim").Displayed);
            Assert.IsTrue(FindID("txtTenBanPhim").Displayed);
            Assert.IsTrue(FindID("btnThem").Displayed);
            Assert.IsTrue(FindID("btnSua").Displayed);
            Assert.IsTrue(FindID("btnXoa").Displayed);
        }

        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormBanPhim();

            var dgv = FindID("dgvBanPhim");

            var allItems = dgv.FindElementsByXPath(".//*");

            //Check for data
            Assert.IsTrue(allItems.Count > 1, "Lỗi: Grid trống trơn, không hiển thị dữ liệu nào.");

            //Check for key BP
            bool timThayMaBP = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("BP"))
                {
                    timThayMaBP = true;
                    break;
                }
            }
            Assert.IsTrue(timThayMaBP, "Lỗi: Không tìm thấy mã bàn phím (BP...) nào trong Grid.");
        }

        #endregion

        #region Test Cases - CHỨC NĂNG THÊM

        [TestMethod]
        public void TC03_ThemMoi_ThanhCong()
        {
            DieuHuongToiFormBanPhim();

            FindID("btnThem").Click();

            string maMoi = "BP" + DateTime.Now.ToString("mmss"); 
            string tenMoi = "Ban phim Auto Test";

            FindID("txtMaBanPhim").SendKeys(maMoi);
            FindID("txtTenBanPhim").SendKeys(tenMoi);

            FindID("btnLuu").Click();

            //Handle popup
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                var btnOK = wait.Until(d => d.FindElement(By.Name("OK")));
                btnOK.Click();
            }
            catch
            {
                Console.WriteLine("Không bắt được MessageBox hoặc nó tự tắt.");
            }
            
            //Check for new data
            System.Threading.Thread.Sleep(2000);

            var dgv = FindID("dgvBanPhim");

            var allItems = dgv.FindElementsByXPath(".//*");

            bool timThay = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains(maMoi))
                {
                    timThay = true;
                    break;
                }
            }

            Assert.IsTrue(timThay, $"Lỗi: Đã thêm thành công nhưng không tìm thấy mã '{maMoi}' trong Grid.");
        }
        #endregion

        #region Test Cases - SỬA & XÓA & BỎ QUA

        [TestMethod]
        public void TC04_SuaDuLieu_ThanhCong()
        {
            DieuHuongToiFormBanPhim();

            var dgv = FindID("dgvBanPhim");

            var allItems = dgv.FindElementsByXPath(".//*");


            if (allItems.Count <= 1)
            {
                Console.WriteLine("Grid đang trống, tự động thêm dữ liệu mẫu để test Sửa...");

                FindID("btnThem").Click();
                FindID("txtMaBanPhim").SendKeys("BP_AUTO_FIX");
                FindID("txtTenBanPhim").SendKeys("Du Lieu Moi");
                FindID("btnLuu").Click();

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
                try { wait.Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }

                System.Threading.Thread.Sleep(2000);
                dgv = FindID("dgvBanPhim");
                allItems = dgv.FindElementsByXPath(".//*");
            }

            Assert.IsTrue(allItems.Count > 1, "Vẫn không có dữ liệu để sửa (Lỗi hệ thống).");

            bool daClickDuoc = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("BP"))
                {
                    item.Click();
                    daClickDuoc = true;
                    break;
                }
            }
            if (!daClickDuoc && allItems.Count > 1)
            {
                allItems[1].Click();
            }

            System.Threading.Thread.Sleep(1000);

            string tenMoi = "Ban Phim Edit " + DateTime.Now.ToString("mmss"); // Tên unique
            var txtTen = FindID("txtTenBanPhim");

            if (txtTen.Text == "")
            {
                Assert.Fail("Lỗi: Đã click vào Grid nhưng dữ liệu không đẩy lên TextBox (Sự kiện CellClick chưa chạy).");
            }

            txtTen.Clear();
            txtTen.SendKeys(tenMoi);

            FindID("btnSua").Click();

            var waitMsg = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                var btnOK = waitMsg.Until(d => d.FindElement(By.Name("OK")));
                btnOK.Click();
            }
            catch
            {
                Console.WriteLine("Không thấy thông báo thành công, kiểm tra lại logic.");
            }

            System.Threading.Thread.Sleep(2000); // Chờ reload
            dgv = FindID("dgvBanPhim"); // Refresh DOM
            var itemsSauKhiSua = dgv.FindElementsByXPath(".//*");

            bool timThayTenMoi = false;
            foreach (var item in itemsSauKhiSua)
            {
                if (item.Text.Contains(tenMoi))
                {
                    timThayTenMoi = true;
                    break;
                }
            }
            Assert.IsTrue(timThayTenMoi, $"Lỗi: Tên mới '{tenMoi}' chưa được cập nhật vào Grid.");
        }
        #endregion
        [TestMethod]
        public void TC05_ThemMoi_ThieuDuLieu_ChiTiet()
        {
            DieuHuongToiFormBanPhim();

            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                System.Threading.Thread.Sleep(500);
            }

            FindID("btnThem").Click();

            FindID("txtMaBanPhim").SendKeys("BP_TEST_ERR");
            FindID("txtTenBanPhim").Clear();

            FindID("btnLuu").Click();

            bool isPopup1 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup1, "Lỗi: Hệ thống không báo lỗi khi nhập Mã mà thiếu Tên.");

            FindID("txtMaBanPhim").Clear(); // Xóa mã đi
            FindID("txtTenBanPhim").SendKeys("Bàn phím thiếu mã"); 

            FindID("btnLuu").Click();

            bool isPopup2 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup2, "Lỗi: Hệ thống không báo lỗi khi nhập Tên mà thiếu Mã.");

            FindID("btnBoQua").Click();
        }

        [TestMethod]
        public void TC06_XoaBanPhim_ThanhCong()
        {
            DieuHuongToiFormBanPhim();
            var dgv = FindID("dgvBanPhim");

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);

            FindID("btnThem").Click();

            string maCanXoa = "BP" + DateTime.Now.ToString("mmssff");

            FindID("txtMaBanPhim").SendKeys(maCanXoa);
            FindID("txtTenBanPhim").SendKeys("Ban Phim Auto Delete");
            FindID("btnLuu").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try { wait.Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }
            System.Threading.Thread.Sleep(2000);

            FindID("btnBoQua").Click();
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvBanPhim");

            dgv.Click();
            System.Threading.Thread.Sleep(500);

            for (int k = 0; k < 15; k++)
            {
                dgv.SendKeys(OpenQA.Selenium.Keys.PageDown);
                System.Threading.Thread.Sleep(50);
            }
            dgv.SendKeys(OpenQA.Selenium.Keys.End);
            System.Threading.Thread.Sleep(500);

            for (int k = 0; k < 5; k++)
            {
                dgv.SendKeys(OpenQA.Selenium.Keys.Left);
            }
            System.Threading.Thread.Sleep(500);

            bool daTimThay = false;
            int maxTry = 50;

            OpenQA.Selenium.Interactions.Actions actions = new OpenQA.Selenium.Interactions.Actions(driver);

            for (int i = 0; i < maxTry; i++)
            {
                try
                {
                    var currentCell = driver.SwitchTo().ActiveElement();
                    actions.MoveToElement(currentCell).Click().Build().Perform();
                    System.Threading.Thread.Sleep(300);
                }
                catch
                {
                    dgv.SendKeys(OpenQA.Selenium.Keys.Enter);
                }

                string txtHienTai = FindID("txtMaBanPhim").Text.Trim();

                if (txtHienTai == maCanXoa)
                {
                    daTimThay = true;
                    break;
                }

                dgv.SendKeys(OpenQA.Selenium.Keys.Up);
                dgv.SendKeys(OpenQA.Selenium.Keys.Left);
                System.Threading.Thread.Sleep(100);
            }

            if (!daTimThay)
            {
                Assert.Fail($"Lỗi CRITICAL: Đã Click và Quét ngược {maxTry} dòng mà không thấy mã '{maCanXoa}'.");
            }

            if (!FindID("btnXoa").Enabled)
            {
                dgv.Click();
                System.Threading.Thread.Sleep(500);
            }

            FindID("btnXoa").Click();

            try
            {
                var popupConfirm = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                try { popupConfirm.FindElement(By.Name("Yes")).Click(); } catch { popupConfirm.FindElement(By.Name("Có")).Click(); }

                var popupSuccess = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                popupSuccess.FindElement(By.Name("OK")).Click();
            }
            catch (Exception ex)
            {
                Assert.Fail("Lỗi xử lý Popup: " + ex.Message);
            }

            System.Threading.Thread.Sleep(2000);
            dgv = FindID("dgvBanPhim");

            var allRows = dgv.FindElementsByXPath("//DataItem");

            bool vanCon = false;
            foreach (var r in allRows)
            {
                if (r.Text.Contains(maCanXoa))
                {
                    vanCon = true;
                    break;
                }
            }

            Assert.IsFalse(vanCon, $"Lỗi: Mã '{maCanXoa}' vẫn còn xuất hiện trong danh sách Grid sau khi xóa.");
        }

        [TestMethod]
        public void TC07_XoaBanPhim_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormBanPhim();
            var dgv = FindID("dgvBanPhim");

            string maBiRangBuoc = "BP01";

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvBanPhim");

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

                string maHienTai = FindID("txtMaBanPhim").Text.Trim();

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

            string maSauKhiXoa = FindID("txtMaBanPhim").Text.Trim();

            Assert.AreEqual(maBiRangBuoc, maSauKhiXoa, "FAIL: Dữ liệu bị thay đổi sau thao tác xóa lỗi.");
        }

        private bool CheckPopupLoiXuatHien()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            try
            {
                var msgBox = wait.Until(d => d.FindElement(By.ClassName("#32770")));

                var btnOK = msgBox.FindElement(By.Name("OK"));
                btnOK.Click();

                return true; 
            }
            catch (WebDriverTimeoutException)
            {
                return false; 
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khác khi xử lý popup: " + ex.Message);
                return false;
            }
        }
    }
}