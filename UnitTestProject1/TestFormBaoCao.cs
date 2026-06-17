using System;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;

namespace QuanLyCuaHangGameDienTu.Test
{
    [TestClass]
    public class TestFormBaoCao
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;
        //Một số phương thức Helper
        #region Các phương thức Helper
        //Viết ngắn gọn hơn phương thức FindElementByAccessibilityId
        private WindowsElement findEbyID(string id)
        {
            return driver.FindElementByAccessibilityId(id);
        }
        private DefaultWait<WindowsDriver<WindowsElement>> Wait(int maxWaitSecond)
        {
            return new DefaultWait<WindowsDriver<WindowsElement>>(driver)
            {
                Timeout = TimeSpan.FromSeconds(maxWaitSecond),
                PollingInterval = TimeSpan.FromSeconds(1)
            };
        }
        //Phương thức chờ MessageBox hiển thị
        private WindowsElement WaitMessageBox()
        {
            var wait = Wait(5);
            wait.Until(d =>
            {
                var windows = d.FindElementsByClassName("#32770");
                return windows.Count > 0;
            });
            return driver.FindElementByClassName("#32770");
        }
        //Click nút Ok khi MessageBox được hiển thị
        private void MessageBox_ClickOK(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnOk = MessageBox.FindElementByName("OK");
            btnOk.Click();
        }
        private void DieuHuongToiFormBaoCao()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQLMayTinh để Click
            findEbyID("lblBaoCao").Click();
            //Chờ form hiển thị thông qua dgvDoanhThu
            wait.Until(d =>
            {
                return findEbyID("dgvDoanhThu").Displayed;
            });
        }
        private string chinhSuaNgay(DateTime ngay)
        {
            string ngayText = "";
            if (ngay.Day < 10)
            {
                ngayText += "0" + ngay.Day + "/";
            }
            else
            {
                ngayText += ngay.Day + "/";
            }
            if (ngay.Month < 10)
            {
                ngayText += "0" + ngay.Month + "/";
            }
            else
            {
                ngayText += ngay.Month + "/";
            }
            ngayText += ngay.Year;
            return ngayText;
        }
        #endregion
        [ClassInitialize]
        public static void SetUp(TestContext context)
        {
            AppiumOptions options = new AppiumOptions();
            options.AddAdditionalCapability("app", AppPath);
            options.AddAdditionalCapability("platformName", "Windows");
            try
            {
                driver = new WindowsDriver<WindowsElement>(endpoint, options);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            Assert.IsNotNull(driver, "Mở thất bại");
        }
        [TestMethod]
        public void FormBaoCao_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormBaoCao();
            var dgvDoanhThu = findEbyID("dgvDoanhThu");
            var dgvChiPhi = findEbyID("dgvChiPhi");
            var tblLayoutSoGio = findEbyID("tblLayoutSoGio");
            var tblLayoutPhongChoi = findEbyID("tblLayoutPhongChoi");
            var tblLayoutChiPhi = findEbyID("tblLayoutChiPhi");
            var tblLayoutDoanhThu = findEbyID("tblLayoutDoanhThu");
            var lblNgayBatDau = findEbyID("lblNgayBatDau");
            var lblNgayKetThuc = findEbyID("lblNgayKetThuc");
            var lblBaoCaoDoanhThu = findEbyID("lblBaoCaoDoanhThu");
            var lblBaoCaoChiPhi = findEbyID("lblBaoCaoChiPhi");
            var lblSoGio1 = findEbyID("lblSoGio1");
            var lblSoGio2 = findEbyID("lblSoGio2");
            var lblPhongChoi1 = findEbyID("lblPhongChoi1");
            var lblPhongChoi2 = findEbyID("lblPhongChoi2");
            var lblChiPhi1 = findEbyID("lblChiPhi1");
            var lblChiPhi2 = findEbyID("lblChiPhi2");
            var lblDoanhThu1 = findEbyID("lblDoanhThu1");
            var lblDoanhThu2 = findEbyID("lblDoanhThu2");
            var maskNgayBatDau = findEbyID("maskNgayBatDau");
            var maskNgayKetThuc = findEbyID("maskNgayKetThuc");
            var btnXacNhan = findEbyID("btnXacNhan");
            var btnXuatBaoCao = findEbyID("btnXuatBaoCao");

            Assert.IsTrue(dgvDoanhThu.Displayed);
            Assert.IsTrue(dgvChiPhi.Displayed);
            Assert.IsTrue(tblLayoutSoGio.Displayed);
            Assert.IsTrue(tblLayoutPhongChoi.Displayed);
            Assert.IsTrue(tblLayoutChiPhi.Displayed);
            Assert.IsTrue(tblLayoutDoanhThu.Displayed);
            Assert.IsTrue(lblNgayBatDau.Displayed);
            Assert.IsTrue(lblNgayKetThuc.Displayed);
            Assert.IsTrue(lblBaoCaoDoanhThu.Displayed);
            Assert.IsTrue(lblBaoCaoChiPhi.Displayed);
            Assert.IsTrue(lblSoGio1.Displayed);
            Assert.IsTrue(lblSoGio2.Displayed);
            Assert.IsTrue(lblPhongChoi1.Displayed);
            Assert.IsTrue(lblPhongChoi2.Displayed);
            Assert.IsTrue(lblChiPhi1.Displayed);
            Assert.IsTrue(lblChiPhi2.Displayed);
            Assert.IsTrue(lblDoanhThu1.Displayed);
            Assert.IsTrue(lblDoanhThu2.Displayed);
            Assert.IsTrue(maskNgayBatDau.Displayed);
            Assert.IsTrue(maskNgayKetThuc.Displayed);
            Assert.IsTrue(btnXacNhan.Displayed);
            Assert.IsTrue(btnXuatBaoCao.Displayed);

            Assert.IsTrue(dgvDoanhThu.Enabled);
            Assert.IsTrue(dgvChiPhi.Enabled);
            Assert.IsTrue(maskNgayBatDau.Enabled);
            Assert.IsTrue(maskNgayKetThuc.Enabled);
            Assert.IsTrue(btnXacNhan.Enabled);
            Assert.IsFalse(btnXuatBaoCao.Enabled);

            Assert.AreEqual("Từ", lblNgayBatDau.Text);
            Assert.AreEqual("Đến", lblNgayKetThuc.Text);
            Assert.AreEqual("Báo cáo doanh thu", lblBaoCaoDoanhThu.Text);
            Assert.AreEqual("Báo cáo chi phí", lblBaoCaoChiPhi.Text);
            Assert.AreEqual("0", lblSoGio1.Text);
            Assert.AreEqual("Tổng Giờ sử dụng", lblSoGio2.Text);
            //Assert.AreEqual("", findEbyID("lblPhongChoi1").Text);
            Assert.AreEqual("Phòng Chơi được sử dụng nhiều nhất", lblPhongChoi2.Text);
            Assert.AreEqual("0đ", lblChiPhi1.Text);
            Assert.AreEqual("Tổng Chi phí", lblChiPhi2.Text);
            Assert.AreEqual("0đ", lblDoanhThu1.Text);
            Assert.AreEqual("Tổng Doanh Thu", lblDoanhThu2.Text);
            Assert.AreEqual("Xác nhận", btnXacNhan.Text);
            Assert.AreEqual("Xuất báo cáo", btnXuatBaoCao.Text);

            string ngayBatDau = "01";
            if (DateTime.Now.Month.ToString().Length == 1)
            {
                ngayBatDau += "/0" + DateTime.Now.Month.ToString();
            }
            else
            {
                ngayBatDau += "/" +  DateTime.Now.Month.ToString();
            }
            ngayBatDau += "/" + DateTime.Now.Year.ToString();
            Assert.AreEqual(ngayBatDau, maskNgayBatDau.Text);
            string ngayKetThuc = chinhSuaNgay(DateTime.Now);
            Assert.AreEqual(ngayKetThuc, maskNgayKetThuc.Text);
        }
        [TestMethod]
        public void LocKetQua_BoTrongNgayBatDau_KhongHienKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("btnXacNhan").Click();
            MessageBox_ClickOK("Bạn chưa nhập đầy đủ ngày bắt đầu");
        }
        [TestMethod]
        public void LocKetQua_BoTrongNgayKetThuc_KhongHienKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("btnXacNhan").Click();
            MessageBox_ClickOK("Bạn chưa nhập đầy đủ ngày kết thúc");
        }
        [TestMethod]
        public void LocKetQua_NgayBatDauKhongHopLe_KhongHienKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("00012025");
            findEbyID("btnXacNhan").Click();
            MessageBox_ClickOK("Ngày bắt đầu không hợp lệ");

            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("abcd!@#$");
            Assert.AreEqual("__/__/____", findEbyID("maskNgayBatDau").Text);
        }
        [TestMethod]
        public void LocKetQua_NgayKetThucKhongHopLe_KhongHienKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("40012025");
            findEbyID("btnXacNhan").Click();
            MessageBox_ClickOK("Ngày kết thúc không hợp lệ");

            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("abcd!@#$");
            Assert.AreEqual("__/__/____", findEbyID("maskNgayKetThuc").Text);
        }
        [TestMethod]
        public void LocKetQua_NgayBatDauLonHonNgayKetThuc_KhongHienKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("10012025");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("09012025");
            findEbyID("btnXacNhan").Click();
            MessageBox_ClickOK("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc");
        }
        [TestMethod]
        public void LocKetQua_NgayBatDauVaNgayKetThucHopLe_HienThiKetQua()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("21052025");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("21052025");
            findEbyID("btnXacNhan").Click();
            Assert.IsTrue(findEbyID("btnXuatBaoCao").Enabled);
            Assert.AreEqual("220,000.0đ", findEbyID("lblDoanhThu1").Text);
            Assert.AreEqual("0", findEbyID("lblChiPhi1").Text);
            Assert.AreEqual("22", findEbyID("lblSoGio1").Text);
            Assert.AreEqual("Phòng 3", findEbyID("lblPhongChoi1").Text);

            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("01052025");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("31052025");
            findEbyID("btnXacNhan").Click();
            Assert.IsTrue(findEbyID("btnXuatBaoCao").Enabled);
            Assert.AreEqual("22,404,000.0đ", findEbyID("lblDoanhThu1").Text);
            Assert.AreEqual("700,000.0đ", findEbyID("lblChiPhi1").Text);
            Assert.AreEqual("2,227", findEbyID("lblSoGio1").Text);
            Assert.AreEqual("Phòng 3", findEbyID("lblPhongChoi1").Text);
        }
        [TestMethod]
        public void LXuatBaoCao_HienThiThanhCong()
        {
            DieuHuongToiFormBaoCao();
            findEbyID("maskNgayBatDau").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayBatDau").SendKeys(Keys.Delete);
            findEbyID("maskNgayBatDau").SendKeys("01052025");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Control + "a");
            findEbyID("maskNgayKetThuc").SendKeys(Keys.Delete);
            findEbyID("maskNgayKetThuc").SendKeys("31052025");
            findEbyID("btnXacNhan").Click();
            findEbyID("btnXuatBaoCao").Click();
        }

    }
}
