using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormLoa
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

        private void DieuHuongToiFormLoa()
        {
            driver.FindElementByAccessibilityId("lblQuanLyMayTinh").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));

            var radThietBiMayTinh = wait.Until(d => d.FindElement(By.Name("Thiết bị máy tính")));
            radThietBiMayTinh.Click();


            var cbThietBi = driver.FindElementByAccessibilityId("cbChonThietBi");
            cbThietBi.Click();

            System.Threading.Thread.Sleep(500);

            var itemBanPhim = driver.FindElementByName("Loa");
            itemBanPhim.Click();

            System.Threading.Thread.Sleep(2000);
        }

        #region Test Cases - GIAO DIỆN & LOAD DATA

        [TestMethod]
        public void TC01_HienThi_HienThiDayDu()
        {
            DieuHuongToiFormLoa();

            Assert.IsTrue(FindID("dgvLoa").Displayed, "Lưới Loa chưa hiện");

            Assert.IsTrue(FindID("txtMaLoa").Displayed, "Thiếu ô Mã Loa");
            Assert.IsTrue(FindID("txtTenLoa").Displayed, "Thiếu ô Tên Loa");

            Assert.IsTrue(FindID("btnThem").Displayed);
            Assert.IsTrue(FindID("btnLuu").Displayed);
            Assert.IsTrue(FindID("btnXoa").Displayed);
        }

        [TestMethod]
        public void TC02_DuLieu_GridCoDuLieu()
        {
            DieuHuongToiFormLoa();

            var dgv = FindID("dgvLoa");
            //Select all data
            var allItems = dgv.FindElementsByXPath(".//*");

            //Check if there is data or not
            Assert.IsTrue(allItems.Count > 1, "Grid trống, không hiển thị dữ liệu Loa nào (Hoặc chưa set AccessibleRole).");
        }

        #endregion

        #region Test Cases - THÊM MỚI

        [TestMethod]
        public void TC03_ThemLoa_ThanhCong()
        {
            DieuHuongToiFormLoa();
            FindID("btnThem").Click();

            //Enter new data
            string maMoi = "L" + DateTime.Now.ToString("mmss");
            string tenMoi = "Loa Test";

            FindID("txtMaLoa").SendKeys(maMoi);
            FindID("txtTenLoa").SendKeys(tenMoi);

            FindID("btnLuu").Click();

            //Handle MsgBox
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try
            {
                var msgBox = wait.Until(d => d.FindElement(By.ClassName("#32770")));
                // Đóng MsgBox
                msgBox.FindElement(By.Name("OK")).Click();
            }
            catch
            {
                Console.WriteLine("Không bắt được MessageBox thành công.");
            }

            //Check dgv
            System.Threading.Thread.Sleep(2000);
            var dgv = FindID("dgvLoa");

            //Scan for data
            bool timThay = false;
            foreach (var item in dgv.FindElementsByXPath(".//*"))
            {
                if (item.Text.Contains(maMoi))
                {
                    timThay = true;
                    break;
                }
            }
            Assert.IsTrue(timThay, $"Lỗi: Đã thêm nhưng không tìm thấy mã '{maMoi}' trong Grid.");
        }

        [TestMethod]
        public void TC04_ThemLoa_Rong_BaoLoi()
        {
            DieuHuongToiFormLoa();

            FindID("btnThem").Click();
            //Enter nothing
            FindID("btnLuu").Click();

            //Look for error message
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
            try
            {
                var msgBox = wait.Until(d => d.FindElement(By.ClassName("#32770")));

                // Quét text trong MsgBox
                bool coLoi = false;
                foreach (var text in msgBox.FindElements(By.XPath("//Text")))
                {
                    if (text.Text.Contains("Chưa nhập đủ dữ liệu"))
                    {
                        coLoi = true;
                        break;
                    }
                }

                Assert.IsTrue(coLoi, "Nội dung thông báo lỗi không đúng.");
                msgBox.FindElement(By.Name("OK")).Click();
            }
            catch
            {
                Assert.Fail("Lỗi: Không hiện thông báo lỗi khi để trống dữ liệu.");
            }
        }

        #endregion

        #region Test Cases - SỬA & XÓA (Robust Version)

        [TestMethod]
        public void TC05_SuaLoa_ThanhCong()
        {
            DieuHuongToiFormLoa();
            var dgv = FindID("dgvLoa");
            var allItems = dgv.FindElementsByXPath(".//*");


            //Choose the first row
            if (allItems.Count > 1)
            {
                allItems[1].Click();
            }
            System.Threading.Thread.Sleep(1000);

            //Check data in textbox
            if (FindID("txtMaLoa").Text == "")
            {
                Assert.Fail("Lỗi: Click vào Grid nhưng dữ liệu không lên TextBox.");
            }

            //Fix
            string tenSua = "Loa Edit " + DateTime.Now.Ticks;
            var txtTen = FindID("txtTenLoa");
            txtTen.Clear();
            txtTen.SendKeys(tenSua);

            FindID("btnSua").Click();

            //Close MsgBox
            try { new WebDriverWait(driver, TimeSpan.FromSeconds(3)).Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }

            //Verify fixed data
            System.Threading.Thread.Sleep(2000);
            dgv = FindID("dgvLoa");
            bool updated = false;
            foreach (var item in dgv.FindElementsByXPath(".//*"))
            {
                if (item.Text.Contains(tenSua)) { updated = true; break; }
            }
            Assert.IsTrue(updated, "Tên Loa chưa được cập nhật trong Grid.");
        }

        [TestMethod]
        public void TC06_XoaLoa_ThanhCong()
        {
            DieuHuongToiFormLoa();
            var dgv = FindID("dgvLoa");

            //Create data to delete
            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);

            FindID("btnThem").Click();

            //Create random id
            string maCanXoa = "L" + DateTime.Now.ToString("mmssff");

            FindID("txtMaLoa").SendKeys(maCanXoa);
            FindID("txtTenLoa").SendKeys("Loa Auto Delete");
            FindID("btnLuu").Click();

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            try { wait.Until(d => d.FindElement(By.Name("OK"))).Click(); } catch { }
            System.Threading.Thread.Sleep(2000);

            FindID("btnBoQua").Click();
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvLoa");

            //Look for added data
            dgv.Click();
            System.Threading.Thread.Sleep(500);
            //Move to the bottom
            for (int k = 0; k < 15; k++)
            {
                dgv.SendKeys(OpenQA.Selenium.Keys.PageDown);
                System.Threading.Thread.Sleep(50);
            }
            dgv.SendKeys(OpenQA.Selenium.Keys.End);
            System.Threading.Thread.Sleep(500);

            //Move cursor to id row
            for (int k = 0; k < 5; k++)
            {
                dgv.SendKeys(OpenQA.Selenium.Keys.Left);
            }
            System.Threading.Thread.Sleep(500);

            //Scan and click on value
            bool daTimThay = false;
            int maxTry = 50;

            OpenQA.Selenium.Interactions.Actions actions = new OpenQA.Selenium.Interactions.Actions(driver);

            for (int i = 0; i < maxTry; i++)
            {
                //Click on chosen value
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

                //Check data in textbox
                string txtHienTai = FindID("txtMaLoa").Text.Trim();

                if (txtHienTai == maCanXoa)
                {
                    daTimThay = true;
                    break;
                }

                //Move to the next value
                dgv.SendKeys(OpenQA.Selenium.Keys.Up);
                dgv.SendKeys(OpenQA.Selenium.Keys.Left);
                System.Threading.Thread.Sleep(100);
            }

            if (!daTimThay)
            {
                Assert.Fail($"Lỗi CRITICAL: Đã Click và Quét ngược {maxTry} dòng mà không thấy mã '{maCanXoa}'.");
            }

            //Delete chosen data
            Console.WriteLine("Đang nhấn nút Xóa...");

            if (!FindID("btnXoa").Enabled)
            {
                dgv.Click();
                System.Threading.Thread.Sleep(500);
            }

            FindID("btnXoa").Click();

            //Handle popup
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

            // Verify data
            System.Threading.Thread.Sleep(2000); 
            dgv = FindID("dgvLoa");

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

            //Check if deleted data still in dgv
            Assert.IsFalse(vanCon, $"Lỗi: Mã '{maCanXoa}' vẫn còn xuất hiện trong danh sách Grid sau khi xóa.");
        }

        [TestMethod]
        public void TC07_XoaLoa_RangBuocKhoaNgoai_BaoLoi()
        {
            DieuHuongToiFormLoa();
            var dgv = FindID("dgvLoa");

            string maBiRangBuoc = "L01";

            try { FindID("btnBoQua").Click(); } catch { }
            System.Threading.Thread.Sleep(1000);
            dgv = FindID("dgvLoa");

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

                string maHienTai = FindID("txtMaLoa").Text.Trim();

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

            string maSauKhiXoa = FindID("txtMaLoa").Text.Trim();

            Assert.AreEqual(maBiRangBuoc, maSauKhiXoa, "FAIL: Dữ liệu bị thay đổi sau thao tác xóa lỗi.");
        }
        #endregion
    } 
}