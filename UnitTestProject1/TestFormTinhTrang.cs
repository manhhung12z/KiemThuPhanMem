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
    public class TestFormTinhTrang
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
        // Thực hiện các thao tác để mở form tình trạng (điểm bắt đầu là form Main)
        private void DieuHuongToiFormTinhTrang()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQLMayTinh để Click
            findEbyID("lblQuanLyMayTinh").Click();
            //Chờ radio TinhTrang hiển thị và đổi tên hiển thị thành Tình trạng
            wait.Until(d =>
            {
                var radio = findEbyID("rdbXXX2");
                return radio.Displayed && radio.Text.Equals("Tình trạng");
            });
            //Click vào rdbTinhTrang 
            findEbyID("rdbXXX2").Click();
            //Chờ form hiển thị thông qua dgvTinhTrang
            wait.Until(d =>
            {
                return findEbyID("dgvTinhTrang").Displayed;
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
                return findEbyID("txtMaTinhTrang").Enabled;
            });
        }
        //Tìm thuộc tính Name của hàng trong DataGridView chứa bản ghi có mã maTinhTrang
        public string FindRowNameByID(string maTinhTrang)
        {
            int rowIndex = 0;
            findEbyID("dgvTinhTrang").Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMaTinhTrang = "Mã tình trạng " + rowName;
                var value = driver.FindElementByName(cellMaTinhTrang);
                if (value.GetAttribute("Value.Value").Equals(maTinhTrang))
                {
                    return rowName;
                }
                rowIndex++;
                findEbyID("dgvTinhTrang").SendKeys(Keys.ArrowDown);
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
            }catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            Assert.IsNotNull(driver,"Mở thất bại");
        }
        //Quy tắc đặt tên hàm test: TênHàmĐangTest_ĐiềuKiện_KếtQuảMongĐợi
        //Ví dụ: Login_WithValidCredentials_ReturnsSuccess
        #region Kiểm thử giao diện
        [TestMethod]
        public void FormTinhTrang_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            //Kiểm tra các phần tử hiển thị đã đúng chứa
            var dgvTinhTrang = findEbyID("dgvTinhTrang");
            var lblMaTinhTrang = findEbyID("lblMaTinhTrang");
            var lblTenTinhTrang = findEbyID("lblTenTinhTrang");
            var txtMaTinhTrang = findEbyID("txtMaTinhTrang");
            var txtTenTinhTrang = findEbyID("txtTenTinhTrang");
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            //Kiểm tra các phần tử đã hiển thị chưa
            Assert.IsTrue(dgvTinhTrang.Displayed);
            Assert.IsTrue(lblMaTinhTrang.Displayed);
            Assert.IsTrue(lblTenTinhTrang.Displayed);
            Assert.IsTrue(txtMaTinhTrang.Displayed);
            Assert.IsTrue(txtTenTinhTrang.Displayed);
            Assert.IsTrue(btnThem.Displayed);
            Assert.IsTrue(btnSua.Displayed);
            Assert.IsTrue(btnXoa.Displayed);
            Assert.IsTrue(btnLuu.Displayed);
            Assert.IsTrue(btnBoQua.Displayed);
            //Kiểm tra thuộc tính Enabled của các phần tử
            Assert.IsTrue(dgvTinhTrang.Enabled);
            Assert.IsFalse(txtMaTinhTrang.Enabled); //mã tình trạng phải Disabled
            Assert.IsTrue(txtTenTinhTrang.Enabled);
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled); //nút Lưu phải Disabled
            Assert.IsFalse(btnBoQua.Enabled); //nút Bỏ qua phải Disabled
            //Kiểm tra thuộc tính Text của các phần tử
            Assert.AreEqual("Mã tình trạng", lblMaTinhTrang.Text);
            Assert.AreEqual("Tên tình trạng", lblTenTinhTrang.Text);
            Assert.AreEqual("", txtMaTinhTrang.Text);
            Assert.AreEqual("", txtTenTinhTrang.Text);
            Assert.AreEqual("Thêm", btnThem.Text);
            Assert.AreEqual("Sửa", btnSua.Text);
            Assert.AreEqual("Xóa", btnXoa.Text);
            Assert.AreEqual("Lưu", btnLuu.Text);
            Assert.AreEqual("Bỏ qua", btnBoQua.Text);
        }
        [TestMethod]
        public void FormTinhTrang_GiaoDienChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            findEbyID("txtTenTinhTrang").SendKeys("Test");
            DieuHuongToiChucNangThem();
            //Kiểm tra trạng thái nút
            Assert.IsFalse(findEbyID("btnSua").Enabled); //nút Sửa chuyển thành Disabled
            Assert.IsFalse(findEbyID("btnXoa").Enabled); //nút Xóa chuyển thành Disabled
            Assert.IsTrue(findEbyID("btnLuu").Enabled); //nút Lưu chuyển thành Enabled
            Assert.IsTrue(findEbyID("btnBoQua").Enabled); //nút Bỏ qua chuyển thành Enabled

            //Kiểm tra trạng thái ô nhập liệu, đảm báo xóa trắng ô nhập liệu
            Assert.IsTrue(findEbyID("txtMaTinhTrang").Enabled);
            Assert.AreEqual("", findEbyID("txtMaTinhTrang").Text); //ô nhập mã cần trống
            Assert.AreEqual("", findEbyID("txtTenTinhTrang").Text);//ô nhập tên cần trống
        }
        [TestMethod]
        public void FormTinhTrang_ThoatChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            DieuHuongToiChucNangThem();

            var txtMaTinhTrang = findEbyID("txtMaTinhTrang");
            var txtTenTinhTrang = findEbyID("txtTenTinhTrang");
            txtMaTinhTrang.SendKeys("TT01");
            txtTenTinhTrang.SendKeys("Test");

            findEbyID("btnBoQua").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ nút Sửa chuyển thành Disabled
            wait.Until(d =>
            {
                return findEbyID("btnSua").Enabled;
            });
            //Kiểm tra trạng thái các nút và ô nhập liệu
            Assert.IsFalse(txtMaTinhTrang.Enabled);
            Assert.AreEqual("", txtMaTinhTrang.Text);
            Assert.AreEqual("", txtTenTinhTrang.Text);
            Assert.IsTrue(findEbyID("btnSua").Enabled); //nút Sửa trở lại Enabled
            Assert.IsTrue(findEbyID("btnXoa").Enabled); //nút Xóa trở lại Enabled
            Assert.IsFalse(findEbyID("btnLuu").Enabled); //nút Lưu trở lại Disabled
            Assert.IsFalse(findEbyID("btnBoQua").Enabled); //nút Bỏ qua trở lại Disabled
        }
        #endregion

        #region Kiểm thử chức năng Thêm
        [TestMethod]
        public void ThemTinhTrang_TinhTrangDaCo_ThemThatBai()
        {
            DieuHuongToiFormTinhTrang();
            DieuHuongToiChucNangThem();

            //Nhập dữ liệu kiểm thử
            findEbyID("txtMaTinhTrang").SendKeys("TT01");
            findEbyID("txtTenTinhTrang").SendKeys("Test");
            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Mã tình trạng đã tồn tại");
        }
        [TestMethod]
        public void ThemTinhTrang_TinhTrangChuaCo_ThemThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            DieuHuongToiChucNangThem();

            //Nhập dữ liệu kiểm thử
            findEbyID("txtMaTinhTrang").SendKeys("TT990");
            findEbyID("txtTenTinhTrang").SendKeys("Test");
            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Thêm thành công");
        }
        [TestMethod]
        public void ThemTinhTrang_BoTrongMaTinhTrang_YeuCauNhapMa()
        {
            DieuHuongToiFormTinhTrang();
            DieuHuongToiChucNangThem();

            //Nhập dữ liệu kiểm thử
            findEbyID("txtMaTinhTrang").SendKeys("");
            findEbyID("txtTenTinhTrang").SendKeys("Test");
            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập mã tình trạng");
        }
        [TestMethod]
        public void ThemTinhTrang_BoTrongTenTinhTrang_YeuCauNhapTen()
        {
            DieuHuongToiFormTinhTrang();
            DieuHuongToiChucNangThem();

            //Nhập dữ liệu kiểm thử
            findEbyID("txtMaTinhTrang").SendKeys("TT991");
            findEbyID("txtTenTinhTrang").SendKeys("");
            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Bạn chưa nhập tên tình trạng");
        }
        #endregion

        #region Kiểm thử chức năng Sửa
        [TestMethod]
        public void SuaTinhTrang_TinhTrangCoDinh_KhongDuocSua()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT01 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT01")).Click();

            findEbyID("txtTenTinhTrang").SendKeys("Test");
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Dữ liệu cố định, không thể sửa");

            //Chọn bản ghi có mã TT02 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT02")).Click();

            findEbyID("txtTenTinhTrang").SendKeys("Test");
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Dữ liệu cố định, không thể sửa");
        }
        [TestMethod]
        public void SuaTinhTrang_ChuaChonBanGhi_YeuCauChon()
        {
            DieuHuongToiFormTinhTrang();
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Hãy chọn 1 hàng để sửa");
        }
        [TestMethod]
        public void SuaTinhTrang_BoTrongTenTinhTrang_SuaThatBai()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT03 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT03")).Click();

            findEbyID("txtTenTinhTrang").Clear(); //xóa trắng ô nhập liệu
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Bạn chưa nhập tên tình trạng");

        }
        [TestMethod]
        public void SuaTinhTrang_TenTinhTrangHopLe_SuaThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT03 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT03")).Click();

            findEbyID("txtTenTinhTrang").SendKeys("bảo trì"); //xóa trắng ô nhập liệu
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Sửa thành công");

            //Sửa lại dữ liệu sau khi test
            driver.FindElementByName(FindRowNameByID("TT03")).Click();
            findEbyID("txtTenTinhTrang").SendKeys("Đang bảo trì"); //xóa trắng ô nhập liệu
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        #endregion

        #region Kiểm thử chức năng Xóa
        [TestMethod]
        public void XoaTinhTrang_TinhTrangCoDinh_KhongDuocXoa()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT01 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT01")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Dữ liệu cố định, không thể xóa");

            //Chọn bản ghi có mã TT02 trên DataGridView
            //Sử dụng inspect.exe để tìm tên của hàng
            driver.FindElementByName(FindRowNameByID("TT02")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Dữ liệu cố định, không thể xóa");
        }
        [TestMethod]
        public void XoaTinhTrang_ChuaChonBanGhi_YeuCauChon()
        {
            DieuHuongToiFormTinhTrang();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để xóa");
        }
        [TestMethod]
        public void XoaTinhTrang_TinhTrangDangDuocSuDung_XoaThatBai()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT03 trên DataGridView
            driver.FindElementByName(FindRowNameByID("TT03")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tình trạng có mã TT03");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");

        }
        [TestMethod]
        public void XoaTinhTrang_TinhTrangKhongDuocSuDungVaXacNhanXoa_XoaThanhCong()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT99 trên DataGridView
            driver.FindElementByName(FindRowNameByID("TT99")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tình trạng có mã TT99");
            MessageBox_ClickOK("Xóa thành công");
        }
        [TestMethod]
        public void XoaTinhTrang_TinhTrangKhongDuocSuDungVaKhongXacNhanXoa_KhongBiXoa()
        {
            DieuHuongToiFormTinhTrang();
            //Chọn bản ghi có mã TT999 trên DataGridView
            driver.FindElementByName(FindRowNameByID("TT999")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa tình trạng có mã TT999");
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
