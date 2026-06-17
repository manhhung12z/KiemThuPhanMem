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
    public class TestFormThueMay
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;
        string gioVao;
        string ngayThue;
        //Một số phương thức Helper
        #region Các phương thức Helper
        //Viết ngắn gọn hơn phương thức FindElementByAccessibilityId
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
        private void MessageBox_ClickOK()
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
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
        private void MessageBox_ClickYes()
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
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
        // Thực hiện các thao tác để mở form thuê máy (điểm bắt đầu là form Main)
        private void DieuHuongToiFormThueMay()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQuanLyThueMay để Click
            findEbyID("lblQuanLyThueMay").Click();
            //Chờ form hiển thị thông qua dgvTinhTrang
            wait.Until(d =>
            {
                return findEbyID("dgvThueMay").Displayed;
            });
        }
        private void DieuHuongToiFormMayTinh()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQLMayTinh để Click
            findEbyID("lblQuanLyMayTinh").Click();
            //Chờ form hiển thị thông qua dgvMayTinh
            wait.Until(d =>
            {
                return findEbyID("dgvMayTinh").Displayed;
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
                return findEbyID("txtMaPhien").Enabled;
            });
        }
        //Tìm thuộc tính Name của hàng trong DataGridView chứa bản ghi có mã maPhien
        public string FindRowNameByID(string maPhien)
        {
            int rowIndex = 0;
            findEbyID("dgvThueMay").Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMaPhien = "Mã phiên " + rowName;
                var value = driver.FindElementByName(cellMaPhien);
                if (value.GetAttribute("Value.Value").Equals(maPhien))
                {
                    return rowName;
                }
                rowIndex++;
                findEbyID("dgvThueMay").SendKeys(Keys.ArrowDown); //xuống dòng
            };
        }
        public string FindRowNameMayTinhByID(string maMay)
        {
            int rowIndex = 0;
            findEbyID("dgvMayTinh").Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMaMay = "Mã máy " + rowName;
                var value = driver.FindElementByName(cellMaMay);
                if (value.GetAttribute("Value.Value").Equals(maMay))
                {
                    return rowName;
                }
                rowIndex++;
                findEbyID("dgvMayTinh").SendKeys(Keys.ArrowDown);
            };
        }
        public void setTime()
        {
            
            if (DateTime.Now.Hour.ToString().Length == 1)
            {
                gioVao = "0" + DateTime.Now.Hour + ":";
            }
            else
            {
                gioVao = DateTime.Now.Hour.ToString() + ":";
            }
            if (DateTime.Now.Minute.ToString().Length == 1)
            {
                gioVao += "0" + DateTime.Now.Minute;
            }
            else
            {
                gioVao += DateTime.Now.Minute;
            }
            string day = DateTime.Now.Day.ToString();
            string month = DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString();

            if (day.Length == 1)
            {
                ngayThue = "0" + day;
            }
            else
            {
                ngayThue = day;
            }
            if (month.Length == 1)
            {
                ngayThue += "/0" + month + "/";
            }
            else
            {
                ngayThue += "/" + month + "/";
            }
            ngayThue += year;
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
        public void FormThueMay_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormThueMay();
            var dgvThueMay = findEbyID("dgvThueMay");
            var lblMaPhien = findEbyID("lblMaPhien");
            var lblMaMay = findEbyID("lblMaMay");
            var lblMaKhach = findEbyID("lblMaKhach");
            var lblGioVao = findEbyID("lblGioVao");
            var lblGioRa = findEbyID("lblGioRa");
            var lblNVThucHien = findEbyID("lblNVThucHien");
            var lblThanhTien = findEbyID("lblThanhTien");
            var lblGhiChu = findEbyID("lblGhiChu");
            var txtMaPhien = findEbyID("txtMaPhien");
            var txtGioVao = findEbyID("txtGioVao");
            var txtGioRa = findEbyID("txtGioRa");
            var maskNgayThue = findEbyID("maskNgayThue");
            var txtNVThucHien = findEbyID("txtNVThucHien");
            var txtThanhTien = findEbyID("txtThanhTien");
            var txtGhiChu = findEbyID("txtGhiChu");
            var cbMaMay = findEbyID("cbMaMay");
            var cbMaKhach = findEbyID("cbMaKhach");
            var ckbNgayHomNay = findEbyID("ckbNgayHomNay");
            var ckbDangThue = findEbyID("ckbDangThue");
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTraMay = findEbyID("btnTraMay");
            var btnIn = findEbyID("btnIn");
            var btnLoad = findEbyID("btnLoad");

            //Kiểm tra thuộc tính Displayed
            Assert.IsTrue(dgvThueMay.Displayed);
            Assert.IsTrue(lblMaPhien.Displayed);
            Assert.IsTrue(lblMaMay.Displayed);
            Assert.IsTrue(lblMaKhach.Displayed);
            Assert.IsTrue(lblGioVao.Displayed);
            Assert.IsTrue(lblGioRa.Displayed);
            Assert.IsTrue(lblNVThucHien.Displayed);
            Assert.IsTrue(lblThanhTien.Displayed);
            Assert.IsTrue(lblGhiChu.Displayed);
            Assert.IsTrue(txtMaPhien.Displayed);
            Assert.IsTrue(txtGioVao.Displayed);
            Assert.IsTrue(txtGioRa.Displayed);
            Assert.IsTrue(maskNgayThue.Displayed);
            Assert.IsTrue(txtNVThucHien.Displayed);
            Assert.IsTrue(txtThanhTien.Displayed);
            Assert.IsTrue(txtGhiChu.Displayed);
            Assert.IsTrue(cbMaMay.Displayed);
            Assert.IsTrue(cbMaKhach.Displayed);
            Assert.IsTrue(ckbNgayHomNay.Displayed);
            Assert.IsTrue(ckbDangThue.Displayed);
            Assert.IsTrue(btnThem.Displayed);
            Assert.IsTrue(btnSua.Displayed);
            Assert.IsTrue(btnXoa.Displayed);
            Assert.IsTrue(btnLuu.Displayed);
            Assert.IsTrue(btnBoQua.Displayed);
            Assert.IsTrue(btnIn.Displayed);
            Assert.IsTrue(btnLoad.Displayed);

            //Kiểm tra thuộc tính Enabled
            Assert.IsFalse(txtMaPhien.Enabled);
            Assert.IsFalse(cbMaMay.Enabled); //ComboBox máy phải Disabled
            Assert.IsFalse(cbMaKhach.Enabled); //ComboBox khách phải Disabled
            txtGioVao.SendKeys("1");
            Assert.AreNotEqual("1", txtGioVao.Text); //mô phỏng ReadOnly true
            txtGioRa.SendKeys("1");
            Assert.AreNotEqual("1", txtGioRa.Text);
            maskNgayThue.SendKeys("1");
            Assert.AreNotEqual("1", maskNgayThue.Text);
            txtNVThucHien.SendKeys("1");
            Assert.AreNotEqual("1", txtNVThucHien.Text);
            txtThanhTien.SendKeys("1");
            Assert.AreNotEqual("1", txtThanhTien.Text);
            Assert.IsTrue(txtGhiChu.Enabled);
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled); //nút Lưu phải Disabled
            Assert.IsFalse(btnBoQua.Enabled); //nút Bỏ qua phải Disabled
            Assert.IsTrue(btnTraMay.Enabled);
            Assert.IsTrue(btnIn.Enabled);
            Assert.IsFalse(btnLoad.Enabled); //nút Load phải Disabled

            //Kiểm tra thuộc tính Text
            Assert.AreEqual("Mã phiên", lblMaPhien.Text);
            Assert.AreEqual("Mã máy", lblMaMay.Text);
            Assert.AreEqual("Mã khách hàng", lblMaKhach.Text);
            Assert.AreEqual("Giờ vào", lblGioVao.Text);
            Assert.AreEqual("Giờ ra", lblGioRa.Text);
            Assert.AreEqual("Nhân viên thực hiện", lblNVThucHien.Text);
            Assert.AreEqual("Thành tiền", lblThanhTien.Text);
            Assert.AreEqual("Ghi chú", lblGhiChu.Text);
            Assert.AreEqual("Ngày hôm nay", ckbNgayHomNay.Text);
            Assert.AreEqual("Đang thuê", ckbDangThue.Text);
            Assert.AreEqual("Thêm", btnThem.Text);
            Assert.AreEqual("Sửa", btnSua.Text);
            Assert.AreEqual("Xóa", btnXoa.Text);
            Assert.AreEqual("Lưu", btnLuu.Text);
            Assert.AreEqual("Bỏ qua", btnBoQua.Text);
            Assert.AreEqual("Trả máy", btnTraMay.Text);
            Assert.AreEqual("In phiếu", btnIn.Text);
            Assert.AreEqual("load", btnLoad.Text);
            Assert.AreEqual("", txtMaPhien.Text);
            Assert.AreEqual("", txtGhiChu.Text);
            Assert.AreEqual("", txtThanhTien.Text);
            //Kiểm tra trạng thái Selected của CheckeBox
            Assert.IsFalse(ckbNgayHomNay.Selected);
            Assert.IsFalse(ckbDangThue.Selected);

            // Kiểm tra txt giờ vào, ngày thuê và nhân viên thực hiện
            setTime();
            Assert.AreEqual(gioVao,txtGioVao.Text);
            Assert.AreEqual(ngayThue, maskNgayThue.Text);
            Assert.AreEqual("NV00", txtNVThucHien.Text);
        }
        [TestMethod]
        public void FormThueMay_GiaoDienChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormThueMay();
            findEbyName(FindRowNameByID("T02")).Click();
            DieuHuongToiChucNangThem();

            Assert.IsTrue(findEbyID("txtMaPhien").Enabled);
            Assert.AreEqual("", findEbyID("txtMaPhien").Text);
            Assert.AreEqual("", findEbyID("txtGioRa").Text);
            Assert.AreEqual("", findEbyID("txtGhiChu").Text);
            setTime();
            Assert.AreEqual(gioVao, findEbyID("txtGioVao").Text);
            Assert.AreEqual(ngayThue, findEbyID("maskNgayThue").Text);
            Assert.AreEqual("NV00", findEbyID("txtNVThucHien").Text);
            Assert.IsTrue(findEbyID("cbMaMay").Enabled);
            Assert.IsTrue(findEbyID("cbMaKhach").Enabled);
            Assert.IsFalse(findEbyID("btnSua").Enabled);
            Assert.IsFalse(findEbyID("btnXoa").Enabled);
            Assert.IsTrue(findEbyID("btnLuu").Enabled); 
            Assert.IsTrue(findEbyID("btnBoQua").Enabled); 
            Assert.IsFalse(findEbyID("btnTraMay").Enabled);
            Assert.IsFalse(findEbyID("btnIn").Enabled);
            Assert.IsTrue(findEbyID("btnLoad").Enabled);

            findEbyID("cbMaMay").Click();
            Assert.AreEqual(0, driver.FindElementsByName("Máy số 2").Count);
            Assert.AreEqual(0, driver.FindElementsByName("Máy tính đang hoạt động").Count);

            Assert.AreEqual("", findEbyID("txtThanhTien").Text);
        }
        [TestMethod]
        public void FormThueMay_ChonBanGhiKhiOChucNangThem_KhongThayDoiGiaTri()
        {
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyName(FindRowNameByID("T02")).Click();
            Assert.AreEqual("T02", findEbyID("txtMaPhien").Text);
            Assert.AreEqual("Máy số 1", findEbyID("cbMaMay").Text);
            Assert.AreEqual("Trần Thị Ban", findEbyID("cbMaKhach").Text);
            Assert.AreEqual("", findEbyID("txtGioRa").Text);
            setTime();
            Assert.AreEqual(gioVao, findEbyID("txtGioVao").Text);
            Assert.AreEqual(ngayThue, findEbyID("maskNgayThue").Text);
            Assert.AreEqual("NV00", findEbyID("txtNVThucHien").Text);
            Assert.AreEqual("", findEbyID("txtThanhTien").Text);
            Assert.AreEqual("Thuê gì đó", findEbyID("txtGhiChu").Text);
        }
        [TestMethod]
        public void FormThueMay_ThoatChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyName(FindRowNameByID("T01")).Click();
            findEbyID("btnBoQua").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ nút Sửa chuyển thành Disabled
            wait.Until(d =>
            {
                return findEbyID("btnSua").Enabled;
            });

            Assert.IsFalse(findEbyID("txtMaPhien").Enabled);
            Assert.AreEqual("", findEbyID("txtMaPhien").Text);
            Assert.AreEqual("", findEbyID("txtGioRa").Text);
            Assert.AreEqual("", findEbyID("txtGhiChu").Text);
            setTime();
            Assert.AreEqual(gioVao, findEbyID("txtGioVao").Text);
            Assert.AreEqual(ngayThue, findEbyID("maskNgayThue").Text);
            Assert.AreEqual("NV00", findEbyID("txtNVThucHien").Text);
            Assert.IsFalse(findEbyID("cbMaMay").Enabled);
            Assert.IsFalse(findEbyID("cbMaKhach").Enabled);
            Assert.IsTrue(findEbyID("btnSua").Enabled);
            Assert.IsTrue(findEbyID("btnXoa").Enabled);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(findEbyID("btnTraMay").Enabled);
            Assert.IsTrue(findEbyID("btnIn").Enabled);
            Assert.IsFalse(findEbyID("btnLoad").Enabled);
        }

        #region Kiểm thử chức năng Sửa
        [TestMethod]
        public void ThemPhienThue_PhienThueDaCo_ThemThatBai()
        {
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T01");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 16").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Phạm Phúc Phương").Click();
            findEbyID("txtGhiChu").SendKeys("Test");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mã phiên đã tồn tại");
        }
        [TestMethod]
        public void ThemPhienThue_PhienThueChuaCoVaDuLieuHopLe_ThemThanhCong()
        {
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9000");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 3").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Quỳnh Phương").Click();
            findEbyID("txtGhiChu").SendKeys("Test");
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes("Xác nhận cho thuê máy tính có mã MT03-Máy số 3");
            MessageBox_ClickOK("Cho khách hàng Quỳnh Phương thuê thành công");

            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT03")).Click();
            Assert.AreEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);

            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("cbMaMay").Click();
            Assert.AreEqual(0, driver.FindElementsByName("Máy số 3").Count);
        }
        [TestMethod]
        public void ThemPhienThue_ChuaNhapMaPhien_ThemThatBai()
        {
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 16").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Phạm Phúc Phương").Click();
            findEbyID("txtGhiChu").SendKeys("Test");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập mã phiên");
        }
        #endregion

        #region Kiểm thử chức năng Thêm
        [TestMethod]
        public void SuaPhienThue_DuLieuHopLe_SuaThanhCong()
        {
            DieuHuongToiFormThueMay();
            findEbyName(FindRowNameByID("T01")).Click();
            findEbyID("txtGhiChu").SendKeys("Test gì đó");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
            findEbyName(FindRowNameByID("T01")).Click();
            findEbyID("txtGhiChu").Clear();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void SuaPhienThue_ChuaChonBanGhiMuonSua_YeuCauChon()
        {
            DieuHuongToiFormThueMay();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để sửa");
        }
        #endregion

        #region Kiểm thử chức năng Xóa
        [TestMethod]
        public void XoaPhienThue_ChuaChonBanGhiMuonXoa_YeuCauChon()
        {
            DieuHuongToiFormThueMay();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để xóa");
        }
        [TestMethod]
        public void XoaPhienThue_PhienThueChuaKetThuc_XoaThatBai()
        {
            DieuHuongToiFormThueMay();
            findEbyID("ckbDangThue").Click();
            findEbyName(FindRowNameByID("T9999")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Phiên thuê chưa kết thúc, không thể xóa");
        }
        [TestMethod]
        public void XoaPhienThue_PhienThueDaKetThucVaXacNhanXoa_XoaThanhCong()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9100");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 20").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Quỳnh Phương").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes();
            MessageBox_ClickOK();
            findEbyID("btnBoQua").Click();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9100")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes();
            MessageBox_ClickOK();

            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9100")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa phiên thuê có mã: T9100");
            MessageBox_ClickOK("Xóa thành công");
        }
        [TestMethod]
        public void XoaPhienThue_PhienThueDaKetThucVaKhongXacNhanXoa_XoaThanhCong()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9101");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 21").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Quỳnh Phương").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes();
            MessageBox_ClickOK();
            findEbyID("btnBoQua").Click();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9101")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes();
            MessageBox_ClickOK();

            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9101")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa phiên thuê có mã: T9101");
        }
        #endregion

        #region Kiểm thử chức năng Trả máy
        [TestMethod]
        public void KetThucPhienThue_ChuaChonPhienThueMuonKetThuc_YeuCauChon()
        {
            DieuHuongToiFormThueMay();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickOK("Hãy chọn 1 phiên thuê để kết thúc thuê máy");
        }
        [TestMethod]
        public void KetThucPhienThue_PhienThueDaKetThuc_ThongBaoDaKetThuc()
        {
            DieuHuongToiFormThueMay();
            findEbyName(FindRowNameByID("T01")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickOK("Phiên thuê này đã kết thúc");
        }
        [TestMethod]
        public void KetThucPhienThue_ThoiGianThueNhoHon1Tieng_LamTronThanh1Tieng()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9200");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 8").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Trần Thị Ban").Click();
            findEbyID("txtGioVao").SendKeys("10:00");
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes("Xác nhận cho thuê máy tính có mã MT08-Máy số 8");
            MessageBox_ClickOK("Cho khách hàng Trần Thị Ban thuê thành công");
            findEbyID("btnBoQua").Click();
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT08")).Click();
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled);
            Assert.AreEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);
            //Trả máy
            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9200")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes("Xác nhận kết thúc phiên thuê T9200");
            MessageBox_ClickOK("Đã kết thúc phiên thuê của khách hàng Trần Thị Ban với thời gian thuê là 0h:1p, tổng tiền thuê là: 12000đ");
            //Kiểm tra thông tin cập nhật đúng chưa
            findEbyName(FindRowNameByID("T9200")).Click();
            Assert.AreEqual("10:01", findEbyID("txtGioRa").Text);
            Assert.AreEqual("12000", findEbyID("txtThanhTien").Text);
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT08")).Click();
            Assert.AreEqual("Đang trống", findEbyID("cbTinhTrang").Text);
        }
        [TestMethod]
        public void KetThucPhienThue_ThoiGianThueLonHon1TiengVaNhoHon30Phut_LamTronXuong()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9201");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 9").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Trần Thị Ban").Click();
            findEbyID("txtGioVao").SendKeys("10:00");
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes("Xác nhận cho thuê máy tính có mã MT09-Máy số 9");
            MessageBox_ClickOK("Cho khách hàng Trần Thị Ban thuê thành công");
            findEbyID("btnBoQua").Click();
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT09")).Click();
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled);
            Assert.AreEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);
            //Trả máy
            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9201")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes("Xác nhận kết thúc phiên thuê T9201");
            MessageBox_ClickOK("Đã kết thúc phiên thuê của khách hàng Trần Thị Ban với thời gian thuê là 1h:29p, tổng tiền thuê là: 12000đ");
            //Kiểm tra thông tin cập nhật đúng chưa
            findEbyName(FindRowNameByID("T9201")).Click();
            Assert.AreEqual("11:29", findEbyID("txtGioRa").Text);
            Assert.AreEqual("12000", findEbyID("txtThanhTien").Text);
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT09")).Click();
            Assert.AreEqual("Đang trống", findEbyID("cbTinhTrang").Text);
        }
        [TestMethod]
        public void KetThucPhienThue_ThoiGianThueLonHon1TiengVaBang30Phut_LamTronXuong()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9202");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 10").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Trần Văn Đạt").Click();
            findEbyID("txtGioVao").SendKeys("10:00");
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes("Xác nhận cho thuê máy tính có mã MT10-Máy số 10");
            MessageBox_ClickOK("Cho khách hàng Trần Văn Đạt thuê thành công");
            findEbyID("btnBoQua").Click();
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT10")).Click();
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled);
            Assert.AreEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);
            //Trả máy
            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9202")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes("Xác nhận kết thúc phiên thuê T9202");
            MessageBox_ClickOK("Đã kết thúc phiên thuê của khách hàng Trần Văn Đạt với thời gian thuê là 1h:30p, tổng tiền thuê là: 10000đ");
            //Kiểm tra thông tin cập nhật đúng chưa
            findEbyName(FindRowNameByID("T9202")).Click();
            Assert.AreEqual("11:30", findEbyID("txtGioRa").Text);
            Assert.AreEqual("10000", findEbyID("txtThanhTien").Text);
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT10")).Click();
            Assert.AreEqual("Đang trống", findEbyID("cbTinhTrang").Text);
        }
        [TestMethod]
        public void KetThucPhienThue_ThoiGianThueLonHon1TiengVaLonHon30Phut_LamTronLen()
        {
            // Tạo dữ liệu
            DieuHuongToiFormThueMay();
            DieuHuongToiChucNangThem();
            findEbyID("txtMaPhien").SendKeys("T9203");
            findEbyID("cbMaMay").Click();
            findEbyName("Máy số 11").Click();
            findEbyID("cbMaKhach").Click();
            findEbyName("Lê Anh Tú").Click();
            findEbyID("txtGioVao").SendKeys("10:00");
            findEbyID("btnLuu").Click();
            MessageBox_ClickYes("Xác nhận cho thuê máy tính có mã MT11-Máy số 11");
            MessageBox_ClickOK("Cho khách hàng Lê Anh Tú thuê thành công");
            findEbyID("btnBoQua").Click();
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT11")).Click();
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled);
            Assert.AreEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);
            //Trả máy
            DieuHuongToiFormThueMay();
            findEbyID("ckbNgayHomNay").Click();
            findEbyName(FindRowNameByID("T9203")).Click();
            findEbyID("btnTraMay").Click();
            MessageBox_ClickYes("Xác nhận kết thúc phiên thuê T9203");
            MessageBox_ClickOK("Đã kết thúc phiên thuê của khách hàng Lê Anh Tú với thời gian thuê là 1h:31p, tổng tiền thuê là: 16000đ");
            //Kiểm tra thông tin cập nhật đúng chưa
            findEbyName(FindRowNameByID("T9203")).Click();
            Assert.AreEqual("11:31", findEbyID("txtGioRa").Text);
            Assert.AreEqual("16000", findEbyID("txtThanhTien").Text);
            //Kiểm tra tình trạng máy
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameMayTinhByID("MT11")).Click();
            Assert.AreEqual("Đang trống", findEbyID("cbTinhTrang").Text);
        }
        #endregion

        #region Kiểm thử chức năng In phiếu thuê
        [TestMethod]
        public void InPhieuThue_ChuaChonPhienThueMuonIn_YeuCauChon()
        {
            DieuHuongToiFormThueMay();
            findEbyID("btnIn").Click();
            MessageBox_ClickOK("Hãy chọn 1 phiên thuê");
        }
        [TestMethod]
        public void InPhieuThue_PhienThueChuaKetThuc_KhongInDuoc()
        {
            DieuHuongToiFormThueMay();
            findEbyID("ckbDangThue").Click();
            findEbyName(FindRowNameByID("T9999")).Click();
            findEbyID("btnIn").Click();
            MessageBox_ClickOK("Phiên thuê chưa kết thúc, không thể in");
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
