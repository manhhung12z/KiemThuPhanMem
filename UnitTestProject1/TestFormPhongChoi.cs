using System;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace QuanLyCuaHangGameDienTu.Test
{
    [TestClass]
    public class TestFormPhongChoi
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
        //Click nút Yes khi MessageBox được hiển thị
        private void MessageBox_ClickYes(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnYes = MessageBox.FindElementByName("Yes");
            btnYes.Click();
        }
        //Click nút No khi MessageBox được hiển thị
        private void MessageBox_ClickNo(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnNo = MessageBox.FindElementByName("No");
            btnNo.Click();
        }
        // Thực hiện các thao tác để mở form phòng chơi (điểm bắt đầu là form Main)
        private void DieuHuongToiFormPhongChoi()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQuanLyPhongChoi để Click
            findEbyID("lblQuanLyPhongChoi").Click();
            //Chờ form hiển thị thông qua dgvPhongChoi
            wait.Until(d =>
            {
                return findEbyID("dgvPhongChoi").Displayed;
            });
        }
        // Thực hiện các thao tác để bắt đầu chức năng Thêm
        private void DieuHuongToiChucNangThem()
        {
            //Click vào nút Thêm 
            findEbyID("btnThem").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ ô nhập mã tình trạng chuyển thành Enabled
            wait.Until(d =>
            {
                return findEbyID("txtMaPhong").Enabled;
            });
        }
        //Tìm thuộc tính Name của hàng trong DataGridView chứa bản ghi có mã maPhong
        public string FindRowNameByID(string maPhong)
        {
            int rowIndex = 0;
            findEbyID("dgvPhongChoi").Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMaPhong = "Mã phòng " + rowName;
                var value = driver.FindElementByName(cellMaPhong);
                if (value.GetAttribute("Value.Value").Equals(maPhong))
                {
                    return rowName;
                }
                rowIndex++;
                findEbyID("dgvPhongChoi").SendKeys(Keys.ArrowDown); //xuống dòng
            };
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
        #region Kiểm thử giao diện
        [TestMethod]
        public void FormTinhTrang_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            //Kiểm tra các phần tử hiển thị đã đúng chứa
            var dgvPhongChoi = findEbyID("dgvPhongChoi");
            var lblMaPhong = findEbyID("lblMaPhong");
            var lblTenPhong = findEbyID("lblTenPhong");
            var lblLoaiPhong = findEbyID("lblLoaiPhong");
            var lblSoMay = findEbyID("lblSoMay");
            var lblDonGiaThueGio = findEbyID("lblDonGiaThueGio");
            var txtMaPhong = findEbyID("txtMaPhong");
            var txtTenPhong = findEbyID("txtTenPhong");
            var txtLoaiPhong = findEbyID("txtLoaiPhong");
            var txtSoMay = findEbyID("txtSoMay");
            var txtDonGiaThueGio = findEbyID("txtDonGiaThueGio");
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTimKiem = findEbyID("btnTimKiem");
            //Kiểm tra các phần tử đã hiển thị chưa
            Assert.IsTrue(dgvPhongChoi.Displayed);
            Assert.IsTrue(lblMaPhong.Displayed);
            Assert.IsTrue(lblTenPhong.Displayed);
            Assert.IsTrue(lblLoaiPhong.Displayed);
            Assert.IsTrue(lblSoMay.Displayed);
            Assert.IsTrue(lblDonGiaThueGio.Displayed);
            Assert.IsTrue(txtMaPhong.Displayed);
            Assert.IsTrue(txtSoMay.Displayed);
            Assert.IsTrue(txtTenPhong.Displayed);
            Assert.IsTrue(txtLoaiPhong.Displayed);
            Assert.IsTrue(txtDonGiaThueGio.Displayed);
            Assert.IsTrue(btnThem.Displayed);
            Assert.IsTrue(btnSua.Displayed);
            Assert.IsTrue(btnXoa.Displayed);
            Assert.IsTrue(btnLuu.Displayed);
            Assert.IsTrue(btnBoQua.Displayed);
            Assert.IsTrue(btnTimKiem.Displayed);
            //Kiểm tra thuộc tính Enabled của các phần tử
            Assert.IsTrue(dgvPhongChoi.Enabled);
            Assert.IsFalse(txtMaPhong.Enabled); //mã phòng phải Disabled
            Assert.IsFalse(txtSoMay.Enabled); //số máy phải Disabled
            Assert.IsTrue(txtTenPhong.Enabled);
            Assert.IsTrue(txtLoaiPhong.Enabled);
            Assert.IsTrue(txtDonGiaThueGio.Enabled);
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled); //nút Lưu phải Disabled
            Assert.IsFalse(btnBoQua.Enabled); //nút Bỏ qua phải Disabled
            Assert.IsTrue(btnTimKiem.Enabled);
            //Kiểm tra thuộc tính Text của các phần tử
            Assert.AreEqual("Mã phòng",lblMaPhong.Text);
            Assert.AreEqual("Tên phòng", lblTenPhong.Text);
            Assert.AreEqual("Loại phòng", lblLoaiPhong.Text);
            Assert.AreEqual("Số máy", lblSoMay.Text);
            Assert.AreEqual("Đơn giá thuê giờ", lblDonGiaThueGio.Text);
            Assert.AreEqual("", txtMaPhong.Text);
            Assert.AreEqual("", txtTenPhong.Text);
            Assert.AreEqual("", txtLoaiPhong.Text);
            Assert.AreEqual("", txtSoMay.Text);
            Assert.AreEqual("", txtDonGiaThueGio.Text);
            Assert.AreEqual("Thêm", btnThem.Text);
            Assert.AreEqual("Sửa", btnSua.Text);
            Assert.AreEqual("Xóa", btnXoa.Text);
            Assert.AreEqual("Lưu", btnLuu.Text);
            Assert.AreEqual("Bỏ qua", btnBoQua.Text);
            Assert.AreEqual("Tìm kiếm", btnTimKiem.Text);
        }
        [TestMethod]
        public void FormTinhTrang_GiaoDienChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();
            DieuHuongToiChucNangThem();
            //Kiểm tra trạng thái nút
            Assert.IsFalse(findEbyID("btnSua").Enabled); //nút Sửa chuyển thành Disabled
            Assert.IsFalse(findEbyID("btnXoa").Enabled); //nút Xóa chuyển thành Disabled
            Assert.IsTrue(findEbyID("btnLuu").Enabled); //nút Lưu chuyển thành Enabled
            Assert.IsTrue(findEbyID("btnBoQua").Enabled); //nút Bỏ qua chuyển thành Enabled

            //Kiểm tra trạng thái ô nhập liệu, đảm báo xóa trắng ô nhập liệu
            //Riêng ô nhập số máy để mặc định là 0 và cũng ko được sửa
            Assert.IsTrue(findEbyID("txtMaPhong").Enabled);
            Assert.IsFalse(findEbyID("txtSoMay").Enabled);
            Assert.AreEqual("", findEbyID("txtMaPhong").Text); 
            Assert.AreEqual("", findEbyID("txtTenPhong").Text);
            Assert.AreEqual("", findEbyID("txtLoaiPhong").Text); 
            Assert.AreEqual("0", findEbyID("txtSoMay").Text);
            Assert.AreEqual("", findEbyID("txtDonGiaThueGio").Text);
        }
        [TestMethod]
        public void FormTinhTrang_ThoatChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("btnBoQua").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ nút Sửa chuyển thành Enabled
            wait.Until(d =>
            {
                return findEbyID("btnSua").Enabled;
            });
            //Kiểm tra trạng thái các nút và ô nhập liệu
            Assert.IsFalse(findEbyID("txtMaPhong").Enabled);
            Assert.AreEqual("", findEbyID("txtMaPhong").Text);
            Assert.AreEqual("", findEbyID("txtTenPhong").Text);
            Assert.AreEqual("", findEbyID("txtLoaiPhong").Text);
            Assert.AreEqual("0", findEbyID("txtSoMay").Text);
            Assert.AreEqual("", findEbyID("txtDonGiaThueGio").Text);
            Assert.IsTrue(findEbyID("btnSua").Enabled); //nút Sửa trở lại Enabled
            Assert.IsTrue(findEbyID("btnXoa").Enabled); //nút Xóa trở lại Enabled
            Assert.IsFalse(findEbyID("btnLuu").Enabled); //nút Lưu trở lại Disabled
            Assert.IsFalse(findEbyID("btnBoQua").Enabled); //nút Bỏ qua trở lại Disabled
        }
        #endregion

        #region Kiểm thử chức năng Thêm
        [TestMethod]
        public void ThemPhongChoi_PhongChoiDaCo_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P01");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Mã phòng đã tồn tại");

        }
        [TestMethod]
        public void ThemPhongChoi_PhongChoiChuaCo_ThemThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P990");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("1");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Thêm thành công");
        }
        [TestMethod]
        public void ThemPhongChoi_BoTrongMaPhong_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập mã phòng");
        }
        [TestMethod]
        public void ThemPhongChoi_BoTrongTenPhong_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P991");
            findEbyID("txtTenPhong").SendKeys("");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập tên phòng");
        }
        [TestMethod]
        public void ThemPhongChoi_BoTrongLoaiPhong_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P992");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("");
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập loại phòng");
        }
        [TestMethod]
        public void ThemPhongChoi_BoTrongDonGia_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P993");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập đơn giá thuê giờ");
        }
        [TestMethod]
        public void ThemPhongChoi_DonGiaKhongHopLe_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P994");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("abc");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ không hợp lệ, vui lòng nhập lại");
        }
        [TestMethod]
        public void ThemPhongChoi_DonGiaNhoHon0_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P995");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("-1");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ phải lớn hơn 0");
        }
        [TestMethod]
        public void ThemPhongChoi_DonGiaBang0_ThemThatBai()
        {
            DieuHuongToiFormPhongChoi();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaPhong").SendKeys("P996");
            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("0");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ phải lớn hơn 0");
        }
        #endregion

        #region Kiểm thử chức năng Sửa
        [TestMethod]
        public void SuaPhongChoi_DuLieuHopLe_SuaThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("1");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Sửa thành công");

            //Sửa lại dữ liệu
            driver.FindElementByName(FindRowNameByID("P01")).Click();
            findEbyID("txtTenPhong").SendKeys("Phòng 1");
            findEbyID("txtLoaiPhong").SendKeys("Phòng thường");
            findEbyID("txtDonGiaThueGio").SendKeys("8000");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void SuaPhongChoi_ChuaChonBanGhiMuonSua_YeuCauChon()
        {
            DieuHuongToiFormPhongChoi();

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Hãy chọn 1 hàng để sửa");
        }
        [TestMethod]
        public void SuaPhongChoi_BoTrongTenPhong_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").Clear();
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Bạn chưa nhập tên phòng");
        }
        [TestMethod]
        public void SuaPhongChoi_BoTrongLoaiPhong_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").Clear();
            findEbyID("txtDonGiaThueGio").SendKeys("10");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Bạn chưa nhập loại phòng");
        }
        [TestMethod]
        public void SuaPhongChoi_BoTrongDonGia_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").Clear();

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Bạn chưa nhập đơn giá thuê giờ");
        }
        [TestMethod]
        public void SuaPhongChoi_DonGiaKhongHopLe_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("abc");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ không hợp lệ, vui lòng nhập lại");
        }
        [TestMethod]
        public void SuaPhongChoi_DonGiaNhoHon0_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("-1");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ phải lớn hơn 0");
        }
        [TestMethod]
        public void SuaPhongChoi_DonGiaBang0_SuaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();

            findEbyID("txtTenPhong").SendKeys("Test");
            findEbyID("txtLoaiPhong").SendKeys("Test");
            findEbyID("txtDonGiaThueGio").SendKeys("0");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Đơn giá thuê giờ phải lớn hơn 0");
        }
        #endregion

        #region Kiểm thử chức năng Xóa
        [TestMethod]
        public void XoaPhongChoi_ChuaChonBanGhi_YeuCauChon()
        {
            DieuHuongToiFormPhongChoi();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để xóa");
        }
        [TestMethod]
        public void XoaPhongChoi_PhongChoiDangDuocSuDung_XoaThatBai()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P01")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa phòng có mã P01");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");
        }
        [TestMethod]
        public void XoaPhongChoi_PhongChoiKhongDuocSuDungVaXacNhanXoa_XoaThanhCong()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P99")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa phòng có mã P99");
            MessageBox_ClickOK("Xóa thành công");
        }
        [TestMethod]
        public void XoaPhongChoi_PhongChoiKhongDuocSuDungVaKhongXacNhanXoa_KhongBiXoa()
        {
            DieuHuongToiFormPhongChoi();
            driver.FindElementByName(FindRowNameByID("P999")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa phòng có mã P999");
        }
        #endregion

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
