using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormRam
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

        private void DieuHuongToiFormRam()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();


            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);

            var itemRam = driver.FindElementByName("Ram");
            itemRam.Click();

            System.Threading.Thread.Sleep(2000);
        }

        #region Test Cases - GIAO DIỆN & LOAD DATA

        [TestMethod]
        public void TC01_GiaoDien_HienThiDayDu()
        {
            DieuHuongToiFormRam();
            //Check elements
            Assert.IsTrue(FindID("dgvRam").Displayed, "Lưới chưa hiện");

            Assert.IsTrue(FindID("txtMaRam").Displayed, "Thiếu ô Mã Ram");
            Assert.IsTrue(FindID("txtTenRam").Displayed, "Thiếu ô Tên Ram");

            Assert.IsTrue(FindID("btnThem").Displayed);
            Assert.IsTrue(FindID("btnSua").Displayed);
            Assert.IsTrue(FindID("btnXoa").Displayed);
        }

        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormRam();

            var dgv = FindID("dgvRam");
            var allItems = dgv.FindElementsByXPath(".//*");

            Assert.IsTrue(allItems.Count > 1, "Grid trống, không hiển thị dữ liệu Ram nào.");
        }

        #endregion

        #region Test Cases - THÊM MỚI

        [TestMethod]
        public void TC03_ThemRam_ThanhCong()
        {
            DieuHuongToiFormRam();

            FindID("btnThem").Click();

            string maMoi = "R" + DateTime.Now.ToString("mmss");
            string tenMoi = "Ram Auto Test";

            FindID("txtMaRam").SendKeys(maMoi);
            FindID("txtTenRam").SendKeys(tenMoi);

            FindID("btnLuu").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            try
            {
                wait.Until(d => d.FindElement(By.Name("OK"))).Click();
            }
            catch { }

            System.Threading.Thread.Sleep(2000); 
            var dgv = FindID("dgvRam");

            bool timThay = false;
            foreach (var item in dgv.FindElementsByXPath(".//*"))
            {
                if (item.Text.Contains(maMoi))
                {
                    timThay = true;
                    break;
                }
            }
            Assert.IsTrue(timThay, $"Không tìm thấy Ram mới '{maMoi}' trong Grid.");
        }

        [TestMethod]
        public void TC04_ThemRam_ThieuDuLieu()
        {
            DieuHuongToiFormRam();

            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                System.Threading.Thread.Sleep(500);
            }


            FindID("btnThem").Click();

            FindID("txtMaRam").Clear();
            FindID("txtTenRam").Clear();

            FindID("btnLuu").Click();

            bool isPopup1 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup1, "Lỗi: Hệ thống không báo lỗi khi để trống cả Mã và Tên.");

            FindID("txtMaRam").SendKeys("RAM_ERR_TEST");
            FindID("txtTenRam").Clear();

            FindID("btnLuu").Click();

            bool isPopup2 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup2, "Lỗi: Hệ thống không báo lỗi khi nhập Mã Ram mà thiếu Tên Ram.");

            var txtMa = FindID("txtMaRam");
            txtMa.Click();
            txtMa.Clear();

            FindID("txtTenRam").SendKeys("Ram Test Thiếu Mã");

            FindID("btnLuu").Click();

            bool isPopup3 = CheckPopupLoiXuatHien();
            Assert.IsTrue(isPopup3, "Lỗi: Hệ thống không báo lỗi khi nhập Tên Ram mà thiếu Mã Ram.");

            FindID("btnBoQua").Click();
        }

        #endregion

        #region Test Cases - SỬA & XÓA

        [TestMethod]
        public void TC05_SuaRam_ThanhCong()
        {
            DieuHuongToiFormRam();
            var dgv = FindID("dgvRam");
            var allItems = dgv.FindElementsByXPath(".//*");

            if (allItems.Count <= 1)
            {
                FindID("btnThem").Click();
                FindID("txtMaRam").SendKeys("R_AUTO_EDIT");
                FindID("txtTenRam").SendKeys("Ram Temp");
                FindID("btnLuu").Click();
                try { new WebDriverWait(driver, TimeSpan.FromSeconds(2)).Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }
                System.Threading.Thread.Sleep(2000);
                dgv = FindID("dgvRam");
                allItems = dgv.FindElementsByXPath(".//*");
            }

            bool clicked = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("R_")) { item.Click(); clicked = true; break; }
            }
            if (!clicked && allItems.Count > 1) allItems[1].Click();

            System.Threading.Thread.Sleep(1000);

            string tenSua = "Ram Edit " + DateTime.Now.Ticks;
            var txtTen = FindID("txtTenRam");
            txtTen.Clear();
            txtTen.SendKeys(tenSua);

            FindID("btnSua").Click();

            try { new WebDriverWait(driver, TimeSpan.FromSeconds(3)).Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }

            System.Threading.Thread.Sleep(2000);
            dgv = FindID("dgvRam");
            bool updated = false;
            foreach (var item in dgv.FindElementsByXPath(".//*"))
            {
                if (item.Text.Contains(tenSua)) { updated = true; break; }
            }
            Assert.IsTrue(updated, "Tên Ram chưa được cập nhật trong Grid.");
        }

        [TestMethod]
        public void TC06_XoaRam_ThanhCong()
        {
            DieuHuongToiFormRam();
            var dgv = FindID("dgvRam");

            Console.WriteLine("Đang tạo dữ liệu rác...");
            FindID("btnThem").Click();
            string maRac = "R_DEL_" + DateTime.Now.ToString("mmss"); // VD: R_DEL_1234
            FindID("txtMaRam").SendKeys(maRac);
            FindID("txtTenRam").SendKeys("Ram To Delete");
            FindID("btnLuu").Click();

            try { new WebDriverWait(driver, TimeSpan.FromSeconds(3)).Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }

            System.Threading.Thread.Sleep(2000); 
            dgv = FindID("dgvRam");

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);

            dgv.Click();
            dgv.SendKeys(OpenQA.Selenium.Keys.Home);
            System.Threading.Thread.Sleep(500);

            bool timThay = false;
            int maxRows = 50; 

            for (int i = 0; i < maxRows; i++)
            {
                for (int retry = 0; retry < 5; retry++)
                {
                    string maHienTai = FindID("txtMaRam").Text.Trim();
                    if (maHienTai == maRac)
                    {
                        timThay = true;
                        break;
                    }
                    System.Threading.Thread.Sleep(100);
                }

                if (timThay) break;

                dgv.SendKeys(OpenQA.Selenium.Keys.Down);
            }

            if (!timThay) Assert.Fail($"Lỗi: Không tìm thấy mã '{maRac}' để xóa sau khi duyệt {maxRows} dòng.");

            if (!FindID("btnXoa").Enabled) Assert.Fail("Lỗi: Nút Xóa đang bị tắt (Disable).");

            FindID("btnXoa").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                var popupConfirm = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                popupConfirm.FindElement(By.Name("Yes")).Click(); 


                var popupSuccess = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                popupSuccess.FindElement(By.Name("OK")).Click();
            }
            catch (Exception ex)
            {
                Assert.Fail("Lỗi khi xử lý Popup: " + ex.Message);
            }

            System.Threading.Thread.Sleep(2000);
            dgv = FindID("dgvRam");
            var allItems = dgv.FindElementsByXPath(".//*");

            bool conTonTai = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains(maRac))
                {
                    conTonTai = true;
                    break;
                }
            }
            Assert.IsFalse(conTonTai, $"Lỗi: Mã Ram '{maRac}' vẫn còn trong Grid sau khi xóa.");
        }
        [TestMethod]
        public void TC07_XoaRam_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormRam();
            var dgv = FindID("dgvRam");
            string maRangBuoc = "R01"; 

            Console.WriteLine("--- BẮT ĐẦU TC07 (DIRECT CLICK) ---");

            var allItems = dgv.FindElementsByXPath(".//*");

            if (allItems.Count < 2)
            {
                Assert.Fail("Lỗi: Grid không hiển thị dòng dữ liệu nào (hoặc WinAppDriver chưa nhìn thấy). Hãy kiểm tra lại AccessibleRole.");
            }

            Console.WriteLine("Đang click vào dòng đầu tiên...");
            allItems[1].Click();

            System.Threading.Thread.Sleep(1500);

            string maHienTai = "";
            for (int i = 0; i < 5; i++)
            {
                maHienTai = FindID("txtMaRam").Text.Trim();
                if (!string.IsNullOrEmpty(maHienTai)) break;
                System.Threading.Thread.Sleep(200);
            }

            Console.WriteLine($"Mã hiện tại trên Textbox: '{maHienTai}'");

            if (maHienTai != maRangBuoc)
            {
                Console.WriteLine($"CẢNH BÁO: Dòng đầu tiên là '{maHienTai}' chứ không phải '{maRangBuoc}'. Kết quả test có thể không chính xác.");
            }

            Console.WriteLine("Đang nhấn nút Xóa...");
            FindID("btnXoa").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));

            try
            {
                var popupConfirm = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                popupConfirm.FindElement(By.Name("Yes")).Click(); 
                Console.WriteLine("Đã bấm Yes.");
            }
            catch
            {
                Assert.Fail("Lỗi: Không hiện hộp thoại xác nhận Yes/No.");
            }

            try
            {
                var popupError = wait.Until(d => d.FindElement(By.ClassName("#32770")));

                string noiDungLoi = "";
                foreach (var t in popupError.FindElements(By.XPath("//Text"))) noiDungLoi += t.Text + " ";

                Console.WriteLine("Nội dung thông báo nhận được: " + noiDungLoi);

                popupError.FindElement(By.Name("OK")).Click();

                bool laLoiHopLe = noiDungLoi.Contains("REFERENCE") ||
                          noiDungLoi.Contains("conflicted") ||
                          noiDungLoi.Contains("DELETE") ||
                          noiDungLoi.Contains("lỗi") ||
                          noiDungLoi.Contains("Error") ||
                          noiDungLoi.Contains("không thể xóa") ||
                          noiDungLoi.Contains("đang được sử dụng");

                Assert.IsTrue(laLoiHopLe, $"Lỗi: Thông báo hiện ra không đúng ý nghĩa chặn xóa. Nội dung thực tế: {noiDungLoi}");
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Fail("Lỗi: App không hiện thông báo Lỗi SQL sau khi bấm Yes. Có thể đã xóa nhầm thành công dữ liệu R01!");
            }

            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvRam");
            var itemsSauKhiXoa = dgv.FindElementsByXPath(".//*");

            bool vanCon = false;
            foreach (var item in itemsSauKhiXoa)
            {
                if (item.Text.Contains(maRangBuoc)) { vanCon = true; break; }
            }
            Assert.IsTrue(vanCon, $"NGUY HIỂM: Mã '{maRangBuoc}' đã biến mất khỏi Grid. Dữ liệu bị xóa sai quy tắc!");
        }
        #endregion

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