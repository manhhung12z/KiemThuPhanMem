using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestProject1
{
    [TestClass]
    public class TestChucNangPhanQuyen : connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {
            ConnectDriver();
        }

        [TestMethod]
        public void dangnhapthanhcongvoiroleadmin()
        {
            findEbyID("txtTaiKhoan").SendKeys("admin");
            findEbyID("txtMatKhau").SendKeys("admin123");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Đăng nhập thành công!");
            SwitchToMainWindow();
            var wait = Wait(10);
            wait.Until(
                d =>
                {
                    var TitleBar = findEbyID("frmMain");
                    return TitleBar.Displayed;
                }
                );
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyMayTinh").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyPhongChoi").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyNhanVien").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyBaoTri").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyThueMay").GetAttribute("LegacyIAccessible.State");
                // Số chẵn hoặc check bit 1 bằng 0
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });
        }

        [TestMethod]
        public void dangnhapthanhcongvoiroleNhanVien()
        {
            findEbyID("txtTaiKhoan").SendKeys("levanc");
            findEbyID("txtMatKhau").SendKeys("1244");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Đăng nhập thành công!");
            driver.SwitchTo().Window(driver.WindowHandles.Last());
            var wait = Wait(10);
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyMayTinh").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) != 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyPhongChoi").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) != 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyNhanVien").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) != 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyBaoTri").GetAttribute("LegacyIAccessible.State");
                return uint.TryParse(state, out uint v) && (v & 1) != 0;
            });
            wait.Until(d =>
            {
                string state = findEbyID("lblQuanLyThueMay").GetAttribute("LegacyIAccessible.State");
                // Số chẵn hoặc check bit 1 bằng 0
                return uint.TryParse(state, out uint v) && (v & 1) == 0;
            });

        }
        private void SwitchToMainWindow()
        {
            Thread.Sleep(2000); // Chờ App load
            var allHandles = driver.WindowHandles;
            bool found = false;

            foreach (var handle in allHandles)
            {
                try
                {
                    driver.SwitchTo().Window(handle);
                    // Mẹo: Kiểm tra Title cửa sổ thay vì tìm element con để tránh lỗi
                    if (driver.Title.Contains("Quản lý cửa hàng Game điện tử") || driver.PageSource.Contains("lblHeThong"))
                    {
                        found = true;
                        break;
                    }
                }
                catch { }
            }

            if (!found) throw new Exception("Không tìm thấy cửa sổ Main!");
        }

        

    }
}
