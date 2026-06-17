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
    public class TestFormMain
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;
        private WindowsElement findEbyID(string id)
        {
            return driver.FindElementByAccessibilityId(id);
        }
        private WindowsElement findEbyName(string name)
        {
            return driver.FindElementByName(name);
        }
        private DefaultWait<WindowsDriver<WindowsElement>> Wait(int maxWaitSecond)
        {
            return new DefaultWait<WindowsDriver<WindowsElement>>(driver)
            {
                Timeout = TimeSpan.FromSeconds(maxWaitSecond),
                PollingInterval = TimeSpan.FromSeconds(1)
            };
        }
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
        #region Kiểm thử giao diện ban đầu
        [TestMethod]
        public void FormMain_GiaoDienBanDauVaDangNhapBangAdmin_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            var leftBackColorPanel = findEbyID("leftBackColorPanel");
            var BodyPanel = findEbyID("BodyPanel");
            var lblTrangChu = findEbyID("lblTrangChu");
            var lblQuanLyMayTinh = findEbyID("lblQuanLyMayTinh");
            var lblQuanLyThueMay = findEbyID("lblQuanLyThueMay");
            var lblQuanLyPhongChoi = findEbyID("lblQuanLyPhongChoi");
            var lblQuanLyNhanVien = findEbyID("lblQuanLyNhanVien");
            var lblQuanLyBaoTri = findEbyID("lblQuanLyBaoTri");
            var lblBaoCao = findEbyID("lblBaoCao");
            var lblHeThong = findEbyID("lblHeThong");
            var pictureBox1 = findEbyID("pictureBox1");
            var pictureBox2 = findEbyID("pictureBox2");
            var pictureBox3 = findEbyID("pictureBox3");
            var pictureBox4 = findEbyID("pictureBox4");
            var pictureBox5 = findEbyID("pictureBox5");
            var pictureBox6 = findEbyID("pictureBox6");
            var pictureBox7 = findEbyID("pictureBox7");
            var pictureBox8 = findEbyID("pictureBox8");
            Assert.IsTrue(leftBackColorPanel.Displayed);
            Assert.IsTrue(BodyPanel.Displayed);
            Assert.IsTrue(lblTrangChu.Displayed);
            Assert.IsTrue(lblQuanLyMayTinh.Displayed);
            Assert.IsTrue(lblQuanLyThueMay.Displayed);
            Assert.IsTrue(lblQuanLyPhongChoi.Displayed);
            Assert.IsTrue(lblQuanLyNhanVien.Displayed);
            Assert.IsTrue(lblQuanLyBaoTri.Displayed);
            Assert.IsTrue(lblBaoCao.Displayed);
            Assert.IsTrue(lblHeThong.Displayed);
            Assert.IsTrue(pictureBox1.Displayed);
            Assert.IsTrue(pictureBox2.Displayed);
            Assert.IsTrue(pictureBox3.Displayed);
            Assert.IsTrue(pictureBox4.Displayed);
            Assert.IsTrue(pictureBox5.Displayed);
            Assert.IsTrue(pictureBox6.Displayed);
            Assert.IsTrue(pictureBox7.Displayed);
            Assert.IsTrue(pictureBox8.Displayed);
            Assert.AreEqual("HỆ THỐNG QUẢN LÝ QUÁN NET", lblHeThong.Text);
            Assert.AreEqual("Trang chủ", lblTrangChu.Text);
            Assert.AreEqual("Quản lý máy tính", lblQuanLyMayTinh.Text);
            Assert.AreEqual("Quản lý thuê máy", lblQuanLyThueMay.Text);
            Assert.AreEqual("Quản lý phòng chơi", lblQuanLyPhongChoi.Text);
            Assert.AreEqual("Quản lý nhân viên", lblQuanLyNhanVien.Text);
            Assert.AreEqual("Quản lý bảo trì", lblQuanLyBaoTri.Text);
            Assert.AreEqual("Báo cáo", lblBaoCao.Text);
            Assert.IsTrue(lblTrangChu.Enabled);
            Assert.IsTrue(lblQuanLyMayTinh.Enabled);
            Assert.IsTrue(lblQuanLyThueMay.Enabled);
            Assert.IsTrue(lblQuanLyPhongChoi.Enabled);
            Assert.IsTrue(lblQuanLyNhanVien.Enabled);
            Assert.IsTrue(lblQuanLyBaoTri.Enabled);
            Assert.IsTrue(lblBaoCao.Enabled);
            //thành phần bị ẩn:
            //var lblQuanLyXXX = findEbyID("lblQuanLyXXX");
            //var rdbXXX1 = findEbyID("rdbXXX1");
            //var rdbXXX2 = findEbyID("rdbXXX2");
            //var rdbXXX3 = findEbyID("rdbXXX3");
            //var rdbXXX4 = findEbyID("rdbXXX4");
        }
        //[TestMethod]
        //public void FormMain_GiaoDienBanDauVaDangNhapBangNhanVien_HienThiThanhCong()
        //{
        //    //Kiểm tra tương tự
        //    var leftBackColorPanel = findEbyID("leftBackColorPanel");
        //    var BodyPanel = findEbyID("BodyPanel");
        //    var lblTrangChu = findEbyID("lblTrangChu");
        //    var lblQuanLyMayTinh = findEbyID("lblQuanLyMayTinh");
        //    var lblQuanLyThueMay = findEbyID("lblQuanLyThueMay");
        //    var lblQuanLyPhongChoi = findEbyID("lblQuanLyPhongChoi");
        //    var lblQuanLyNhanVien = findEbyID("lblQuanLyNhanVien");
        //    var lblQuanLyBaoTri = findEbyID("lblQuanLyBaoTri");
        //    var lblBaoCao = findEbyID("lblBaoCao");
        //    var lblHeThong = findEbyID("lblHeThong");
        //    var pictureBox1 = findEbyID("pictureBox1");
        //    var pictureBox2 = findEbyID("pictureBox2");
        //    var pictureBox3 = findEbyID("pictureBox3");
        //    var pictureBox4 = findEbyID("pictureBox4");
        //    var pictureBox5 = findEbyID("pictureBox5");
        //    var pictureBox6 = findEbyID("pictureBox6");
        //    var pictureBox7 = findEbyID("pictureBox7");
        //    var pictureBox8 = findEbyID("pictureBox8");
        //    Assert.IsTrue(leftBackColorPanel.Displayed);
        //    Assert.IsTrue(BodyPanel.Displayed);
        //    Assert.IsTrue(lblTrangChu.Displayed);
        //    Assert.IsTrue(lblQuanLyMayTinh.Displayed);
        //    Assert.IsTrue(lblQuanLyThueMay.Displayed);
        //    Assert.IsTrue(lblQuanLyPhongChoi.Displayed);
        //    Assert.IsTrue(lblQuanLyNhanVien.Displayed);
        //    Assert.IsTrue(lblQuanLyBaoTri.Displayed);
        //    Assert.IsTrue(lblBaoCao.Displayed);
        //    Assert.IsTrue(lblHeThong.Displayed);
        //    Assert.IsTrue(pictureBox1.Displayed);
        //    Assert.IsTrue(pictureBox2.Displayed);
        //    Assert.IsTrue(pictureBox3.Displayed);
        //    Assert.IsTrue(pictureBox4.Displayed);
        //    Assert.IsTrue(pictureBox5.Displayed);
        //    Assert.IsTrue(pictureBox6.Displayed);
        //    Assert.IsTrue(pictureBox7.Displayed);
        //    Assert.IsTrue(pictureBox8.Displayed);
        //    Assert.AreEqual("HỆ THỐNG QUẢN LÝ QUÁN NET", lblHeThong.Text);
        //    Assert.AreEqual("Trang chủ", lblTrangChu.Text);
        //    Assert.AreEqual("Quản lý máy tính", lblQuanLyMayTinh.Text);
        //    Assert.AreEqual("Quản lý thuê máy", lblQuanLyThueMay.Text);
        //    Assert.AreEqual("Quản lý phòng chơi", lblQuanLyPhongChoi.Text);
        //    Assert.AreEqual("Quản lý nhân viên", lblQuanLyNhanVien.Text);
        //    Assert.AreEqual("Quản lý bảo trì", lblQuanLyBaoTri.Text);
        //    Assert.AreEqual("Báo cáo", lblBaoCao.Text);
        //    Assert.IsTrue(lblTrangChu.Enabled);
        //    Assert.IsTrue(lblQuanLyThueMay.Enabled);
        //    // điểm khác
        //    Assert.AreEqual("False", lblQuanLyMayTinh.GetAttribute("IsKeyboardFocusable"));
        //    Assert.AreEqual("False", lblQuanLyPhongChoi.GetAttribute("IsKeyboardFocusable"));
        //    Assert.AreEqual("False", lblQuanLyBaoTri.GetAttribute("IsKeyboardFocusable"));
        //    Assert.AreEqual("False", lblQuanLyNhanVien.GetAttribute("IsKeyboardFocusable"));
        //    Assert.AreEqual("False", lblBaoCao.GetAttribute("IsKeyboardFocusable"));
        //}
        #endregion

        #region Kiểm thử điều hướng giữa các trang
        [TestMethod]
        public void FormMain_DieuHuongToiMucQuanLyMayTinh_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyMayTinh").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmMayTinh").Displayed);
            Assert.AreEqual("QUẢN LÝ MÁY TÍNH", findEbyID("lblQuanLyXXX").Text);
            Assert.AreEqual("Máy tính", findEbyID("rdbXXX1").Text);
            Assert.IsTrue(findEbyID("rdbXXX1").Selected);
            Assert.AreEqual("Tình trạng", findEbyID("rdbXXX2").Text);
            Assert.AreEqual("Thiết bị máy tính", findEbyID("rdbXXX3").Text);
        }
        [TestMethod]
        public void FormMain_DieuHuongToiMucQuanLyThueMay_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyThueMay").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmThueMay").Displayed);
            Assert.AreEqual("QUẢN LÝ THUÊ MÁY", findEbyID("lblQuanLyXXX").Text);
            Assert.AreEqual("Thuê máy", findEbyID("rdbXXX1").Text);
            Assert.IsTrue(findEbyID("rdbXXX1").Selected);
            Assert.AreEqual("Máy trống", findEbyID("rdbXXX2").Text);
            Assert.AreEqual("Khách hàng", findEbyID("rdbXXX3").Text);
        }
        [TestMethod]
        public void FormMain_DieuHuongToiMucQuanLyPhongChoi_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyPhongChoi").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmPhongChoi").Displayed);
            Assert.AreEqual("QUẢN LÝ PHÒNG CHƠI", findEbyID("lblQuanLyXXX").Text);
        }
        [TestMethod]
        public void FormMain_DieuHuongToiMucQuanLyNhanVien_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyNhanVien").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmNhanVien").Displayed);
            Assert.AreEqual("QUẢN LÝ NHÂN VIÊN", findEbyID("lblQuanLyXXX").Text);
            Assert.AreEqual("Nhân viên", findEbyID("rdbXXX1").Text);
            Assert.IsTrue(findEbyID("rdbXXX1").Selected);
            Assert.AreEqual("Ca làm", findEbyID("rdbXXX2").Text);
            Assert.AreEqual("Tài khoản nhân viên", findEbyID("rdbXXX3").Text);
        }
        [TestMethod]
        public void FormMain_DieuHuongToiMucQuanLyBaoTri_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyBaoTri").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmBaoTri").Displayed);
            Assert.AreEqual("QUẢN LÝ BẢO TRÌ", findEbyID("lblQuanLyXXX").Text);
            Assert.AreEqual("Bảo trì", findEbyID("rdbXXX1").Text);
            Assert.IsTrue(findEbyID("rdbXXX1").Selected);
            Assert.AreEqual("Hãy chọn thông tin", findEbyID("lblChonThongTin").Text);
            Assert.IsTrue(findEbyID("cbChonTT").Enabled);
            Assert.AreEqual("Thông tin bảo trì", findEbyID("cbChonTT").Text);
            Assert.IsTrue(findEbyID("frmTTBaoTri").Displayed);
            Assert.AreEqual("Nhà bảo trì", findEbyID("rdbXXX2").Text);
            Assert.AreEqual("Nguyên nhân", findEbyID("rdbXXX3").Text);
            Assert.AreEqual("Giải pháp", findEbyID("rdbXXX4").Text);

        }
        [TestMethod]
        public void FormMain_DieuHuongToiMucBaoCao_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblBaoCao").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            Assert.IsTrue(findEbyID("frmBaoCao").Displayed);
            Assert.AreEqual("BÁO CÁO DOANH THU VÀ CHI PHÍ", findEbyID("lblQuanLyXXX").Text);
        }
        [TestMethod]
        public void QuanLyMayTinh_DieuHuongToiCacFormCon_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyMayTinh").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            //kiểm tra form tình trạng
            findEbyID("rdbXXX2").Click();
            Assert.IsTrue(findEbyID("frmTinhTrang").Displayed);
            //kiểm tra form máy tính 
            findEbyID("rdbXXX1").Click();
            Assert.IsTrue(findEbyID("frmMayTinh").Displayed);
            //Kiểm tra form thiết bị máy tính
            findEbyID("rdbXXX3").Click();
            Assert.IsTrue(findEbyID("frmThietBiMayTinh").Displayed);
            Assert.AreEqual("Hãy chọn thiết bị máy tính", findEbyID("lblChonThietBi").Text);
            Assert.IsTrue(findEbyID("cbChonThietBi").Enabled);
            //Kiểm tra form ram
            findEbyID("cbChonThietBi").Click();
            findEbyName("Ram").Click();
            Assert.IsTrue(findEbyID("frmRam").Displayed);
            //Kiểm tra form chip
            findEbyID("cbChonThietBi").Click();
            findEbyName("Chip").Click();
            Assert.IsTrue(findEbyID("frmChip").Displayed);
            //Kiểm tra form dung lượng
            findEbyID("cbChonThietBi").Click();
            findEbyName("Dung lượng").Click();
            Assert.IsTrue(findEbyID("frmDungLuong").Displayed);
            //Kiểm tra form ổ cứng
            findEbyID("cbChonThietBi").Click();
            findEbyName("Ổ cứng").Click();
            Assert.IsTrue(findEbyID("frmOCung").Displayed);
            //Kiểm tra form tốc độ
            findEbyID("cbChonThietBi").Click();
            findEbyName("Tốc độ").Click();
            Assert.IsTrue(findEbyID("frmTocDo").Displayed);
            //Kiểm tra form màn hình
            findEbyID("cbChonThietBi").Click();
            findEbyName("Màn hình").Click();
            Assert.IsTrue(findEbyID("frmManHinh").Displayed);
            //Kiểm tra form cỡ màn hình
            findEbyID("cbChonThietBi").Click();
            findEbyName("Cỡ màn hình").Click();
            Assert.IsTrue(findEbyID("frmCoMH").Displayed);
            //Kiểm tra form chuột
            findEbyID("cbChonThietBi").Click();
            findEbyName("Chuột").Click();
            Assert.IsTrue(findEbyID("frmChuot").Displayed);
            //Kiểm tra form bàn phím
            findEbyID("cbChonThietBi").Click();
            findEbyName("Bàn phím").Click();
            Assert.IsTrue(findEbyID("frmBanPhim").Displayed);
            //Kiểm tra form ổ đĩa
            findEbyID("cbChonThietBi").Click();
            findEbyName("Ổ đĩa").Click();
            Assert.IsTrue(findEbyID("frmODia").Displayed);
            //Kiểm tra form loa
            findEbyID("cbChonThietBi").Click();
            findEbyName("Loa").Click();
            Assert.IsTrue(findEbyID("frmLoa").Displayed);
        }
        [TestMethod]
        public void QuanLyThueMay_DieuHuongToiCacFormCon_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyThueMay").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            //kiểm tra form máy trống
            findEbyID("rdbXXX2").Click();
            Assert.IsTrue(findEbyID("frmMayTrong").Displayed);
            //kiểm tra form thuê máy
            findEbyID("rdbXXX1").Click();
            Assert.IsTrue(findEbyID("frmThueMay").Displayed);
            //kiểm tra form khách hàng
            findEbyID("rdbXXX3").Click();
            Assert.IsTrue(findEbyID("frmKhachHang").Displayed);
        }
        [TestMethod]
        public void QuanLyNhanVien_DieuHuongToiCacFormCon_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyNhanVien").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            //kiểm tra form ca làm
            findEbyID("rdbXXX2").Click();
            Assert.IsTrue(findEbyID("frmCaLam").Displayed);
            Assert.AreEqual("Hãy chọn thông tin", findEbyID("lblChonThongTin").Text);
            Assert.IsTrue(findEbyID("cbChonTT").Enabled);
            //kiểm tra form thông tin ca làm
            findEbyID("cbChonTT").Click();
            findEbyName("Thông tin ca làm").Click();
            Assert.IsTrue(findEbyID("frmTTCaLam").Displayed);
            //kiểm tra form chi tiết ca làm
            findEbyID("cbChonTT").Click();
            findEbyName("Chi tiết ca làm").Click();
            Assert.IsTrue(findEbyID("frmChiTietCaLam").Displayed);
            //kiểm tra form nhân viên
            findEbyID("rdbXXX1").Click();
            Assert.IsTrue(findEbyID("frmNhanVien").Displayed);
            //kiểm tra form tài khoản nhân viên
            findEbyID("rdbXXX3").Click();
            Assert.IsTrue(findEbyID("frmTaiKhoanNV").Displayed);
        }
        [TestMethod]
        public void QuanLyBaoTri_DieuHuongToiCacFormCon_HienThiThanhCong()
        {
            findEbyID("lblTrangChu").Click();
            findEbyID("lblQuanLyBaoTri").Click();
            var wait = Wait(5);
            wait.Until(d =>
            {
                return findEbyID("lblQuanLyXXX").Displayed;
            });
            //kiểm tra form nhà bảo trì
            findEbyID("rdbXXX2").Click();
            Assert.IsTrue(findEbyID("frmNhaBaoTri").Displayed);
            //Kiểm tra form bảo trì
            findEbyID("rdbXXX1").Click();
            Assert.IsTrue(findEbyID("frmBaoTri").Displayed);
            Assert.AreEqual("Hãy chọn thông tin", findEbyID("lblChonThongTin").Text);
            Assert.IsTrue(findEbyID("cbChonTT").Enabled);
            //kiểm tra form thông tin bảo trì
            findEbyID("cbChonTT").Click();
            findEbyName("Thông tin bảo trì").Click();
            Assert.IsTrue(findEbyID("frmTTBaoTri").Displayed);
            //kiểm tra form chi tiết bảo trì
            findEbyID("cbChonTT").Click();
            findEbyName("Chi tiết bảo trì").Click();
            Assert.IsTrue(findEbyID("frmChiTietBaoTri").Displayed);
            //kiểm tra form nguyên nhân
            findEbyID("rdbXXX3").Click();
            Assert.IsTrue(findEbyID("frmNguyenNhan").Displayed);
            //kiểm tra form giải pháp
            findEbyID("rdbXXX4").Click();
            Assert.IsTrue(findEbyID("frmGiaiPhap").Displayed);
        }
        #endregion

        [TestMethod]
        public void FormMain_ThoatUngDung_ThoatThanhCong()
        {
            findEbyID("pictureBox8").Click();
        }
        [TestMethod]
        public void TestMethod1()
        {
        }
        [ClassCleanup]
        public static void ClassCleanup()
        {
            if (driver != null)
            {
                driver.Quit();
            }
        }
    }
}
