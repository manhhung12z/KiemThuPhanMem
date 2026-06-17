using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormDungLuong
    {
        protected WindowsDriver<WindowsElement> driver;
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";
        private const string AppId = @"C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";

        [TestInitialize]
        public void Setup()
        {
            var appCapabilities = new OpenQA.Selenium.Appium.AppiumOptions();
            appCapabilities.AddAdditionalCapability("app", AppId);
            appCapabilities.AddAdditionalCapability("deviceName", "WindowsPC");
            driver = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), appCapabilities);

            Thread.Sleep(2000);
            DieuHuongToiFormDungLuong();
        }

        [TestCleanup]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver = null;
            }
        }

        public WindowsElement FindID(string id)
        {
            return driver.FindElementByAccessibilityId(id);
        }

        public void DieuHuongToiFormDungLuong()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();

            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);
            var itemDungLuong = driver.FindElementByName("Dung lượng");
            itemDungLuong.Click();

            System.Threading.Thread.Sleep(2000);
        }

        //Handle popup
        public void HandlePopup(string buttonName = "OK")
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                if (driver.WindowHandles.Count > 1) driver.SwitchTo().Window(driver.WindowHandles.Last());
                wait.Until(d => d.FindElement(By.Name(buttonName))).Click();
                driver.SwitchTo().Window(driver.WindowHandles.First());
            }
            catch
            {
                Console.WriteLine("Warning: Không tìm thấy Popup hoặc không click được.");
            }
        }

        public void ClickActiveRow()
        {
            var row = driver.SwitchTo().ActiveElement();
            var actions = new Actions(driver);
            try { actions.MoveToElement(row).Click().Perform(); }
            catch { row.Click(); }
            Thread.Sleep(800);
        }

        //Check default UI
        [TestMethod]
        public void TC01_GiaoDien_HienThiDayDu()
        {
            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                Thread.Sleep(1000);
            }
            Assert.IsTrue(FindID("btnThem").Enabled, "Lỗi UI: Nút Thêm phải Sáng.");
            Assert.IsTrue(FindID("btnSua").Enabled, "Lỗi UI: Nút Sửa phải Sáng.");
            Assert.IsTrue(FindID("btnXoa").Enabled, "Lỗi UI: Nút Xóa phải Sáng.");
            Assert.IsFalse(FindID("btnLuu").Enabled, "Lỗi UI: Nút Lưu phải Mờ.");
            Assert.IsFalse(FindID("btnBoQua").Enabled, "Lỗi UI: Nút Bỏ Qua phải Mờ.");

            Assert.IsFalse(FindID("txtMaDungLuong").Enabled, "Lỗi UI: Ô Mã Dung Lượng phải bị khóa.");

            Assert.IsTrue(FindID("dgvDungLuong").Enabled, "Lỗi UI: Grid phải cho phép thao tác.");
        }
        //Check dgv data
        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormDungLuong();

            var dgv = FindID("dgvDungLuong");

            var allItems = dgv.FindElementsByXPath(".//*");

            Assert.IsTrue(allItems.Count > 1, "Lỗi: Grid trống, không hiển thị dữ liệu nào.");

            bool timThayMa = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("DL"))
                {
                    timThayMa = true;
                    break;
                }
            }
            Assert.IsTrue(timThayMa, "Lỗi: Không tìm thấy mã cỡ màn hình (CMH...) nào trong Grid.");
        }
        //Add new data
        [TestMethod]
        public void TC03_ThemDungLuong_ThanhCong()
        {
            string maMoi = "DL" + DateTime.Now.ToString("mmss");
            string tenMoi = "Test" + DateTime.Now.ToString("mm:ss");

            FindID("btnThem").Click();

            var txtMa = FindID("txtMaDungLuong");
            txtMa.Click();
            txtMa.SendKeys(maMoi);

            FindID("txtTenDungLuong").SendKeys(tenMoi);

            FindID("btnLuu").Click();

            //Handle popup
            HandlePopup("OK");

            //Verify data
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            //Move to the end of dgv
            var dgv = FindID("dgvDungLuong");
            dgv.Click();
            dgv.SendKeys(Keys.Control + Keys.End);
            Thread.Sleep(500);

            ClickActiveRow();

            //Verify new data
            string txtMaHienTai = FindID("txtMaDungLuong").Text;
            string txtTenHienTai = FindID("txtTenDungLuong").Text;

            //Check new id
            Assert.AreEqual(maMoi, txtMaHienTai, "Lỗi: Mã dung lượng không khớp.");
            //Check new name
            Assert.AreEqual(tenMoi, txtTenHienTai, "Lỗi: Tên dung lượng không khớp.");
        }

        //Fix data
        [TestMethod]
        public void TC04_SuaDungLuong_ThanhCong()
        {
            var dgv = FindID("dgvDungLuong");
            Thread.Sleep(1000);

            dgv.Click();
            dgv.SendKeys(Keys.Home);
            Thread.Sleep(500);

            //Select first row
            ClickActiveRow();

            string maCu = FindID("txtMaDungLuong").Text;
            string tenMoi = "Fixed test";

            //Fix data
            var txtTen = FindID("txtTenDungLuong");
            txtTen.Click();
            txtTen.Clear();
            txtTen.SendKeys(tenMoi);

            FindID("btnSua").Click();

            //Handle popup
            HandlePopup("OK");

            //Verify fixed data 
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            dgv = FindID("dgvDungLuong");
            dgv.Click();
            dgv.SendKeys(Keys.Home);

            ClickActiveRow();

            string maSauKhiSua = FindID("txtMaDungLuong").Text;
            string tenSauKhiSua = FindID("txtTenDungLuong").Text;

            //Check new id
            Assert.AreEqual(maCu, maSauKhiSua, "Lỗi: Mã bị thay đổi.");
            //Check new name
            Assert.AreEqual(tenMoi, tenSauKhiSua, "Lỗi: Tên chưa cập nhật.");
        }

        //Delete data
        [TestMethod]
        public void TC05_XoaDungLuong_ThanhCong()
        {
            //Create data to delete
            FindID("btnThem").Click();
            string maXoa = "DLDel" + DateTime.Now.ToString("ss");
            FindID("txtMaDungLuong").SendKeys(maXoa);
            FindID("txtTenDungLuong").SendKeys("Data to delete");
            FindID("btnLuu").Click();
            HandlePopup("OK");

            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            //Look for added data
            var dgv = FindID("dgvDungLuong");
            dgv.Click();
            dgv.SendKeys(Keys.Control + Keys.End);
            Thread.Sleep(500);

            ClickActiveRow();

            if (FindID("txtMaDungLuong").Text != maXoa)
            {
                Assert.Fail("Setup Fail: Không chọn đúng dòng cần xóa.");
            }

            FindID("btnXoa").Click();
            HandlePopup("Yes"); 
            HandlePopup("OK");  

            //Verify deleted
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            dgv = FindID("dgvDungLuong");
            dgv.Click();
            dgv.SendKeys(Keys.Control + Keys.End);
            ClickActiveRow();

            string maCuoiCung = FindID("txtMaDungLuong").Text;
            Assert.AreNotEqual(maXoa, maCuoiCung, $"Lỗi: Mã '{maXoa}' vẫn tồn tại sau khi xóa.");
        }

        [TestMethod]
        public void TC06_XoaDungLuong_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormDungLuong();
            var dgv = FindID("dgvDungLuong");

            string maBiRangBuoc = "DL01";

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvDungLuong");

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

                string maHienTai = FindID("txtMaDungLuong").Text.Trim();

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

            string maSauKhiXoa = FindID("txtMaDungLuong").Text.Trim();

            Assert.AreEqual(maBiRangBuoc, maSauKhiXoa, "FAIL: Dữ liệu bị thay đổi sau thao tác xóa lỗi.");
        }

        //Handle empty when adding
        [TestMethod]
        public void TC07_ThemDungLuong_ThieuDuLieu()
        {
            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled) btnBoQua.Click();
            Thread.Sleep(1000);

            // Bắt đầu chế độ Thêm
            FindID("btnThem").Click();

            //Enter nothing
            FindID("txtMaDungLuong").Clear();
            FindID("txtTenDungLuong").Clear();

            FindID("btnLuu").Click();

            //Check error popup or not
            bool coLoiCase1 = CheckPopupLoiXuatHien();
            Assert.IsTrue(coLoiCase1, "Lỗi: Không hiện cảnh báo khi để trống cả 2 ô.");

            //Not enter name
            FindID("txtMaDungLuong").SendKeys("DL_TEST_ERR");
            FindID("txtTenDungLuong").Clear();

            FindID("btnLuu").Click();

            bool coLoiCase2 = CheckPopupLoiXuatHien();
            Assert.IsTrue(coLoiCase2, "Lỗi: Không hiện cảnh báo khi nhập thiếu Tên.");

            //Not enter id
            FindID("txtMaDungLuong").Clear();
            FindID("txtTenDungLuong").SendKeys("Dung Lượng Error Test");

            FindID("btnLuu").Click();

            bool coLoiCase3 = CheckPopupLoiXuatHien();
            Assert.IsTrue(coLoiCase3, "Lỗi: Không hiện cảnh báo khi nhập thiếu Mã.");

            FindID("btnBoQua").Click();
        }

        //Handle error popup
        public bool CheckPopupLoiXuatHien()
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3)); // Chờ tối đa 3s thôi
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
                return false; 
            }
        }
    }
}