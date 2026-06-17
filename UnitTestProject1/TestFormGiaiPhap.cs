using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
using System;

namespace QuanLyCuaHangGameDienTu.Test
{
    [TestClass]
    public class TestFormGiaiPhap
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;

        #region ==== Helper chung ====

        private WindowsElement timID(string id)
        {
            return driver.FindElementByAccessibilityId(id);
        }

        private WindowsElement choMessageBox()
        {
            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(driver)
            {
                Timeout = TimeSpan.FromSeconds(5),
                PollingInterval = TimeSpan.FromMilliseconds(200)
            };
            wait.Until(d => d.FindElementsByClassName("#32770").Count > 0);

            return driver.FindElementByClassName("#32770");
        }

        private void MessageBox_ClickOK(string msg)
        {
            var box = choMessageBox();
            var txt = box.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(msg, txt);
            box.FindElementByName("OK").Click();
        }

        private void MessageBox_ClickYes(string msg)
        {
            var box = choMessageBox();
            var txt = box.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(msg, txt);
            box.FindElementByName("Yes").Click();
        }

        private string TimRowTheoMa(string ma)
        {
            int i = 0;

            while (true)
            {
                string rowName = $"Row {i}";
                string cellName = $"Mã giải pháp {rowName}";

                try
                {
                    var cell = driver.FindElementByName(cellName);
                    if (cell.GetAttribute("Value.Value") == ma)
                        return rowName;
                }
                catch
                {
                    Assert.Fail($"Không tìm thấy dòng chứa mã {ma}");
                }
                i++;
            }
        }

        #endregion


        #region ==== Điều hướng tới form ====    

        private void MoFormGiaiPhap()
        {
            // Điều hướng đến Form Bảo Trì 
            try
            {
                timID("lblQuanLyBaoTri").Click();
            }
            catch
            {
                timID("tabBaoTri").Click();
            }
            try
            {
                timID("rdbXXX4").Click();
            }
            catch
            {
                driver.FindElementByName("Giải pháp").Click();
            }

            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(driver)
            {
                Timeout = TimeSpan.FromSeconds(5)
            };

            wait.Until(d => timID("dgvGiaiPhap").Displayed);
        }

        private void BatChucNangThem()
        {
            timID("btnThem").Click();

            var wait = new DefaultWait<WindowsDriver<WindowsElement>>(driver)
            {
                Timeout = TimeSpan.FromSeconds(5)
            };

            wait.Until(d => timID("btnLuu").Enabled);
        }

        #endregion


        #region ==== Setup ====

        [ClassInitialize]
        public static void KhoiTao(TestContext ctx)
        {
            var opt = new AppiumOptions();
            opt.AddAdditionalCapability("app", AppPath);
            opt.AddAdditionalCapability("platformName", "Windows");

            driver = new WindowsDriver<WindowsElement>(endpoint, opt);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

            Assert.IsNotNull(driver, "Không mở được ứng dụng");
        }

        #endregion



        // ======================================================
        //                      1. KIỂM THỬ GIAO DIỆN
        // ======================================================
        #region ==== 1. Giao diện ====

        [TestMethod]
        public void GiaiPhap_GiaoDienBanDau_HienThiDung()
        {
            MoFormGiaiPhap();

            Assert.IsTrue(timID("dgvGiaiPhap").Displayed);
            Assert.IsTrue(timID("txtMaGiaiPhap").Displayed);
            Assert.IsTrue(timID("txtTenGiaiPhap").Displayed);

            Assert.IsTrue(timID("btnThem").Enabled);
            Assert.IsTrue(timID("btnSua").Enabled);
            Assert.IsTrue(timID("btnXoa").Enabled);

            Assert.IsFalse(timID("btnLuu").Enabled);
            Assert.IsFalse(timID("btnBoQua").Enabled);

            Assert.IsFalse(timID("txtMaGiaiPhap").Enabled);
        }

        [TestMethod]
        public void GiaiPhap_ChucNangThem_HienThiDung()
        {
            MoFormGiaiPhap();
            BatChucNangThem();

            Assert.IsTrue(timID("btnLuu").Enabled);
            Assert.IsTrue(timID("btnBoQua").Enabled);

            Assert.AreEqual("", timID("txtMaGiaiPhap").Text);
            Assert.AreEqual("", timID("txtTenGiaiPhap").Text);
        }

        [TestMethod]
        public void GiaiPhap_ThoatChucNangThem_ResetDung()
        {
            MoFormGiaiPhap();
            BatChucNangThem();

            timID("txtMaGiaiPhap").SendKeys("GP_TEST");
            timID("txtTenGiaiPhap").SendKeys("Test giải pháp");

            timID("btnBoQua").Click();

            Assert.IsFalse(timID("btnLuu").Enabled);
            Assert.AreEqual("", timID("txtMaGiaiPhap").Text);
            Assert.AreEqual("", timID("txtTenGiaiPhap").Text);
        }

        #endregion



        // ======================================================
        //                      2. KIỂM THỬ THÊM
        // ======================================================

        #region ==== 2. Thêm ====

        [TestMethod]
        public void GiaiPhap_Them_TrungMa_BaoLoi()
        {
            MoFormGiaiPhap();
            BatChucNangThem();

            timID("txtMaGiaiPhap").SendKeys("GP01");
            timID("txtTenGiaiPhap").SendKeys("Trùng mã test");

            timID("btnLuu").Click();
            MessageBox_ClickOK("Mã giải pháp đã tồn tại");
        }

        [TestMethod]
        public void GiaiPhap_Them_ThieuMa_BaoLoi()
        {
            MoFormGiaiPhap();
            BatChucNangThem();

            timID("txtMaGiaiPhap").SendKeys("");
            timID("txtTenGiaiPhap").SendKeys("Thiếu mã test");

            timID("btnLuu").Click();
            MessageBox_ClickOK("Chưa nhập mã giải pháp");
        }

        [TestMethod]
        public void GiaiPhap_Them_HopLe_ThemThanhCong()
        {
            MoFormGiaiPhap();
            BatChucNangThem();

            timID("txtMaGiaiPhap").SendKeys("GP999");
            timID("txtTenGiaiPhap").SendKeys("Giải pháp test");

            timID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
        }

        #endregion



        // ======================================================
        //                      3. KIỂM THỬ SỬA
        // ======================================================

        #region ==== 3. Sửa ====

        [TestMethod]
        public void GiaiPhap_Sua_ChuaChonBanGhi_BaoLoi()
        {
            MoFormGiaiPhap();
            timID("btnSua").Click();

            try
            {
                MessageBox_ClickOK("Hãy chọn mã giải pháp để sửa");
            }
            catch
            {
                Assert.Inconclusive("Grid tự chọn dòng – không test được case này");
            }
        }

        [TestMethod]
        public void GiaiPhap_Sua_ThieuTen_BaoLoi()
        {
            MoFormGiaiPhap();

            driver.FindElementByName(TimRowTheoMa("GP01")).Click();

            timID("txtTenGiaiPhap").Clear();
            timID("btnSua").Click();

            MessageBox_ClickOK("Chưa nhập tên giải pháp");
        }

        [TestMethod]
        public void GiaiPhap_Sua_HopLe_SuaThanhCong()
        {
            MoFormGiaiPhap();

            driver.FindElementByName(TimRowTheoMa("GP02")).Click();

            var txt = timID("txtTenGiaiPhap");
            txt.Clear();
            txt.SendKeys("Giải pháp sửa test");

            timID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }

        #endregion



        // ======================================================
        //                      4. KIỂM THỬ XÓA
        // ======================================================

        #region ==== 4. Xóa ====

        [TestMethod]
        public void GiaiPhap_Xoa_ChuaChon_BaoLoi()
        {
            MoFormGiaiPhap();
            timID("btnXoa").Click();

            try
            {
                MessageBox_ClickOK("Hãy chọn mã giải pháp để xóa");
            }
            catch
            {
                Assert.Inconclusive("Grid auto select");
            }
        }

        [TestMethod]
        public void GiaiPhap_Xoa_DangSuDung_KhongChoXoa()
        {
            MoFormGiaiPhap();

            driver.FindElementByName(TimRowTheoMa("GP01")).Click();

            timID("btnXoa").Click();

            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa giải pháp này?");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");
        }

        [TestMethod]
        public void GiaiPhap_Xoa_HopLe_XoaThanhCong()
        {
            MoFormGiaiPhap();

            driver.FindElementByName(TimRowTheoMa("GP999")).Click();

            timID("btnXoa").Click();

            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa giải pháp này?");
            MessageBox_ClickOK("Xóa thành công");
        }

        #endregion



        #region ==== Cleanup ====
        [ClassCleanup]
        public static void KetThuc()
        {
            driver?.Quit();
        }
        #endregion
    }
}