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
    public class TestFormCoMH
    {
       
        protected WindowsDriver<WindowsElement> driver;
        private const string WindowsApplicationDriverUrl = "http://127.0.0.1:4723";
        private const string AppId = @"C:\Users\Tri Duc\Downloads\Nhóm11 (2)\Nhóm11\QuanLyCuaHangGameDienTu\bin\Debug\QuanLyCuaHangGameDienTu.exe";

        [TestInitialize]
        public void Setup()
        {
            var appCapabilities = new OpenQA.Selenium.Appium.AppiumOptions();
            appCapabilities.AddAdditionalCapability("app", AppId);
            appCapabilities.AddAdditionalCapability("deviceName", "WindowsPC");
            driver = new WindowsDriver<WindowsElement>(new Uri(WindowsApplicationDriverUrl), appCapabilities);

            Thread.Sleep(2000);
            DieuHuongToiFormCoMH();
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

        public void DieuHuongToiFormCoMH()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();


            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);

            var itemCoMH = driver.FindElementByName("Cỡ màn hình");
            itemCoMH.Click();

            System.Threading.Thread.Sleep(2000);
        }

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

        [TestMethod]
        //Check for UI
        public void TC01_GiaoDien_HienThiDayDu()
        {
            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                Thread.Sleep(1000);
            }

            //Check default elements
            Assert.IsTrue(FindID("btnThem").Enabled, "Lỗi UI: Nút Thêm phải Sáng ở trạng thái thường.");
            Assert.IsTrue(FindID("btnSua").Enabled, "Lỗi UI: Nút Sửa phải Sáng ở trạng thái thường.");
            Assert.IsTrue(FindID("btnXoa").Enabled, "Lỗi UI: Nút Xóa phải Sáng ở trạng thái thường.");

            Assert.IsFalse(FindID("btnLuu").Enabled, "Lỗi UI: Nút Lưu phải Mờ (Disabled) khi chưa thao tác.");
            Assert.IsFalse(FindID("btnBoQua").Enabled, "Lỗi UI: Nút Bỏ Qua phải Mờ (Disabled) khi chưa thao tác.");

            Assert.IsFalse(FindID("txtMaCoMH").Enabled, "Lỗi UI: Ô Mã phải bị khóa (Readonly/Disabled) để tránh sửa bậy.");

            Assert.IsTrue(FindID("dgvCoManHinh").Enabled, "Lỗi UI: Grid phải cho phép click chuột.");
        }

        //Check dgv data
        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormCoMH();

            var dgv = FindID("dgvCoManHinh");

            var allItems = dgv.FindElementsByXPath(".//*");

            Assert.IsTrue(allItems.Count > 1, "Lỗi: Grid trống trơn, không hiển thị dữ liệu nào.");

            bool timThayMa = false;
            foreach (var item in allItems)
            {
                if (item.Text.Contains("CMH"))
                {
                    timThayMa = true;
                    break;
                }
            }
            Assert.IsTrue(timThayMa, "Lỗi: Không tìm thấy mã cỡ màn hình (CMH...) nào trong Grid.");
        }

        //Add
        [TestMethod]

        //Add new data
        public void TC03_ThemCoMH_ThanhCong()
        {
            string maMoi = "CMH" + DateTime.Now.ToString("mmss");
            string tenMoi = "Cỡ Test " + DateTime.Now.ToString("mm:ss");

            FindID("btnThem").Click();

            var txtMa = FindID("txtMaCoMH");
            txtMa.Click();
            txtMa.SendKeys(maMoi);

            FindID("txtTenCoMH").SendKeys(tenMoi);

            FindID("btnLuu").Click();

            HandlePopup("OK");

            //Verify data
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            var dgv = FindID("dgvCoManHinh");
            dgv.Click();

            //Go to the end of dgv
            dgv.SendKeys(Keys.Control + Keys.End);
            Thread.Sleep(500);

            ClickActiveRow();

            string txtMaHienTai = FindID("txtMaCoMH").Text;
            string txtTenHienTai = FindID("txtTenCoMH").Text;

            Assert.AreEqual(maMoi, txtMaHienTai, "Lỗi: Mã cỡ màn hình không khớp sau khi thêm.");
            Assert.AreEqual(tenMoi, txtTenHienTai, "Lỗi: Tên cỡ màn hình không khớp sau khi thêm.");
        }


        [TestMethod]
        //Fix data
        public void TC05_SuaCoMH_ThanhCong()
        {
            var dgv = FindID("dgvCoManHinh");
            Thread.Sleep(1000);

            //Choose the first value
            dgv.Click();
            dgv.SendKeys(Keys.Home);
            Thread.Sleep(500);

            ClickActiveRow();

            string maCu = FindID("txtMaCoMH").Text;
            string tenMoi = "Fixed Test";

            //Fix data
            var txtTen = FindID("txtTenCoMH");
            txtTen.Click();
            txtTen.Clear();
            txtTen.SendKeys(tenMoi);

            FindID("btnSua").Click();

            HandlePopup("OK");

            //Verify fixed data
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            dgv = FindID("dgvCoManHinh");
            dgv.Click();
            dgv.SendKeys(Keys.Home);

            ClickActiveRow();

            string maSauKhiSua = FindID("txtMaCoMH").Text;
            string tenSauKhiSua = FindID("txtTenCoMH").Text;

            Assert.AreEqual(maCu, maSauKhiSua, "Lỗi: Mã bị thay đổi (không được phép đổi mã).");
            Assert.AreEqual(tenMoi, tenSauKhiSua, "Lỗi: Tên không cập nhật sau khi sửa.");
        }

        [TestMethod]
        //Delete data
        public void TC06_XoaCoMH_ThanhCong()
        {
            //Create new data to delete
            FindID("btnThem").Click();
            string maXoa = "CMH" + DateTime.Now.ToString("ss");
            FindID("txtMaCoMH").SendKeys(maXoa);
            FindID("txtTenCoMH").SendKeys("Dữ liệu để xóa");
            FindID("btnLuu").Click();
            HandlePopup("OK");

            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            //Look for new data
            var dgv = FindID("dgvCoManHinh");
            dgv.Click();
            dgv.SendKeys(Keys.Control + Keys.End);
            Thread.Sleep(500);

            ClickActiveRow();

            //Check if the right data to delete
            if (FindID("txtMaCoMH").Text != maXoa)
            {
                Assert.Fail("Setup Fail: Không chọn đúng dòng vừa tạo để xóa.");
            }

            FindID("btnXoa").Click();

            HandlePopup("Yes");

            HandlePopup("OK");

            //Verify deleted
            FindID("btnBoQua").Click();
            Thread.Sleep(1500);

            dgv = FindID("dgvCoManHinh");
            dgv.Click();
            dgv.SendKeys(Keys.Control + Keys.End);
            ClickActiveRow();

            string maCuoiCung = FindID("txtMaCoMH").Text;
            Assert.AreNotEqual(maXoa, maCuoiCung, $"Lỗi: Mã '{maXoa}' vẫn tồn tại ở cuối bảng sau khi xóa.");
        }

        [TestMethod]
        //Delete unsuccesful
        public void TC07_XoaCoMH_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormCoMH();
            var dgv = FindID("dgvCoManHinh");

            string maBiRangBuoc = "CMH01";

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvCoManHinh");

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

                string maHienTai = FindID("txtMaCoMH").Text.Trim();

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

            string maSauKhiXoa = FindID("txtMaCoMH").Text.Trim();

            Assert.AreEqual(maBiRangBuoc, maSauKhiXoa, "FAIL: Dữ liệu bị thay đổi sau thao tác xóa lỗi.");
        }

        //Handle empty text entered
        [TestMethod]
        public void TC04_ThemCoMH_ThieuDuLieu()
        {
            var btnBoQua = FindID("btnBoQua");
            if (btnBoQua.Enabled)
            {
                btnBoQua.Click();
                Thread.Sleep(1000);
            }
            FindID("btnThem").Click();

            //Enter nothing
            FindID("txtMaCoMH").Clear();
            FindID("txtTenCoMH").Clear();

            FindID("btnLuu").Click();

            //Check for popup
            bool isPopup1 = CheckPopupLoi();
            Assert.IsTrue(isPopup1, "Lỗi: Không hiện cảnh báo khi để trống cả 2 ô.");

            //Not enter name
            FindID("txtMaCoMH").SendKeys("CMH_TEST_ERR"); 
            FindID("txtTenCoMH").Clear(); 

            FindID("btnLuu").Click();

            bool isPopup2 = CheckPopupLoi();
            Assert.IsTrue(isPopup2, "Lỗi: Không hiện cảnh báo khi nhập thiếu Tên cỡ màn hình.");

            //Not enter id
            FindID("txtMaCoMH").Clear();
            FindID("txtTenCoMH").SendKeys("Cỡ màn hình Test Lỗi");

            FindID("btnLuu").Click();

            bool isPopup3 = CheckPopupLoi();
            Assert.IsTrue(isPopup3, "Lỗi: Không hiện cảnh báo khi nhập thiếu Mã cỡ màn hình.");

            FindID("btnBoQua").Click();
        }
        private bool CheckPopupLoi()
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
                return true; // Có xuất hiện popup
            }
            catch
            {
                driver.SwitchTo().Window(driver.WindowHandles.First());
                return false; // Không thấy popup đâu
            }
        }
    }
}