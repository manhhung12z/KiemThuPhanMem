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
    public class TestFormMayTinh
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
        // Thực hiện các thao tác để mở form máy tính (điểm bắt đầu là form Main)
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
        private void DieuHuongToiFormPhongChoi()
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQLMayTinh để Click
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
                return findEbyID("txtMaMay").Enabled;
            });
        }
        //Tìm thuộc tính Name của hàng trong DataGridView chứa bản ghi có mã maMay
        public string FindRowNameByID(string maMay)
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
        public string FindRowNamePhongByID(string maPhong)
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
        public void FormMayTinh_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormMayTinh();
            //Kiểm tra các phần tử đã hiển thị đúng chưa
            var dgvMayTinh = findEbyID("dgvMayTinh");
            //Label
            var lblMaMay = findEbyID("lblMaMay");
            var lblTenMay = findEbyID("lblTenMay");
            var lblPhong = findEbyID("lblPhong");
            var lblOCung = findEbyID("lblOCung");
            var lblDungLuong = findEbyID("lblDungLuong");
            var lblChip = findEbyID("lblChip");
            var lblRam = findEbyID("lblRam");
            var lblTocDo = findEbyID("lblTocDo");
            var lblManHinh = findEbyID("lblManHinh");
            var lblCoMH = findEbyID("lblCoMH");
            var lblChuot = findEbyID("lblChuot");
            var lblBanPhim = findEbyID("lblBanPhim");
            var lblODia = findEbyID("lblODia");
            var lblLoa = findEbyID("lblLoa");
            var lblTinhTrang = findEbyID("lblTinhTrang");
            var lblGhiChu = findEbyID("lblGhiChu");
            //Textbox
            var txtMaMay = findEbyID("txtMaMay");
            var txtTenMay = findEbyID("txtTenMay");
            var txtCoMH = findEbyID("txtCoMH");
            var txtGhiChu = findEbyID("txtGhiChu");
            //ComboBox
            var cbPhong = findEbyID("cbPhong");
            var cbOCung = findEbyID("cbOCung");
            var cbDungLuong = findEbyID("cbDungLuong");
            var cbChip = findEbyID("cbChip");
            var cbRam = findEbyID("cbRam");
            var cbTocDo = findEbyID("cbTocDo");
            var cbManHinh = findEbyID("cbManHinh");
            var cbChuot = findEbyID("cbChuot");
            var cbBanPhim = findEbyID("cbBanPhim");
            var cbODia = findEbyID("cbODia");
            var cbLoa = findEbyID("cbLoa");
            var cbTinhTrang = findEbyID("cbTinhTrang");
            //Button
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTimKiem = findEbyID("btnTimKiem");
            Assert.IsTrue(dgvMayTinh.Displayed);

            //Label
            Assert.IsTrue(lblMaMay.Displayed);
            Assert.IsTrue(lblTenMay.Displayed);
            Assert.IsTrue(lblPhong.Displayed);
            Assert.IsTrue(lblOCung.Displayed);
            Assert.IsTrue(lblDungLuong.Displayed);
            Assert.IsTrue(lblChip.Displayed);
            Assert.IsTrue(lblRam.Displayed);
            Assert.IsTrue(lblTocDo.Displayed);
            Assert.IsTrue(lblManHinh.Displayed);
            Assert.IsTrue(lblCoMH.Displayed);
            Assert.IsTrue(lblChuot.Displayed);
            Assert.IsTrue(lblBanPhim.Displayed);
            Assert.IsTrue(lblODia.Displayed);
            Assert.IsTrue(lblLoa.Displayed);
            Assert.IsTrue(lblTinhTrang.Displayed);
            Assert.IsTrue(lblGhiChu.Displayed);
            //Text box
            Assert.IsTrue(txtMaMay.Displayed);
            Assert.IsTrue(txtTenMay.Displayed);
            Assert.IsTrue(txtCoMH.Displayed);
            Assert.IsTrue(txtGhiChu.Displayed);
            //ComboBox
            Assert.IsTrue(cbPhong.Displayed);
            Assert.IsTrue(cbOCung.Displayed);
            Assert.IsTrue(cbDungLuong.Displayed);
            Assert.IsTrue(cbChip.Displayed);
            Assert.IsTrue(cbRam.Displayed);
            Assert.IsTrue(cbTocDo.Displayed);
            Assert.IsTrue(cbManHinh.Displayed);
            Assert.IsTrue(cbChuot.Displayed);
            Assert.IsTrue(cbBanPhim.Displayed);
            Assert.IsTrue(cbODia.Displayed);
            Assert.IsTrue(cbLoa.Displayed);
            Assert.IsTrue(cbTinhTrang.Displayed);
            //Button
            Assert.IsTrue(btnThem.Displayed);
            Assert.IsTrue(btnSua.Displayed);
            Assert.IsTrue(btnXoa.Displayed);
            Assert.IsTrue(btnLuu.Displayed);
            Assert.IsTrue(btnBoQua.Displayed);
            Assert.IsTrue(btnTimKiem.Displayed);
            //Kiểm tra thuộc tính Enabled của các phần tử
            Assert.IsTrue(dgvMayTinh.Enabled);
            Assert.IsFalse(txtMaMay.Enabled); //mã máy Disabled
            Assert.IsTrue(txtTenMay.Enabled);
            Assert.IsFalse(txtCoMH.Enabled); //mã cỡ màn hình Disabled
            Assert.IsTrue(txtGhiChu.Enabled);
            Assert.IsTrue(cbPhong.Enabled);
            Assert.IsTrue(cbOCung.Enabled);
            Assert.IsTrue(cbDungLuong.Enabled);
            Assert.IsTrue(cbChip.Enabled);
            Assert.IsTrue(cbRam.Enabled);
            Assert.IsTrue(cbTocDo.Enabled);
            Assert.IsTrue(cbManHinh.Enabled);
            Assert.IsTrue(cbChuot.Enabled);
            Assert.IsTrue(cbBanPhim.Enabled);
            Assert.IsTrue(cbODia.Enabled);
            Assert.IsTrue(cbLoa.Enabled);
            Assert.IsFalse(cbTinhTrang.Enabled);//combobox tình trạng Disabled
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled); //nút Lưu phải Disabled
            Assert.IsFalse(btnBoQua.Enabled); //nút Bỏ qua phải Disabled
            Assert.IsTrue(btnTimKiem.Enabled);
            //Kiểm tra thuộc tính Text của các phần tử
            Assert.AreEqual("", txtMaMay.Text);
            Assert.AreEqual("", txtTenMay.Text);
            Assert.AreEqual("", txtGhiChu.Text);
            Assert.AreEqual("Mã máy", lblMaMay.Text);
            Assert.AreEqual("Tên máy", lblTenMay.Text);
            Assert.AreEqual("Phòng", lblPhong.Text);
            Assert.AreEqual("Ổ cứng", lblOCung.Text);
            Assert.AreEqual("Dung lượng", lblDungLuong.Text);
            Assert.AreEqual("Chip", lblChip.Text);
            Assert.AreEqual("Ram", lblRam.Text);
            Assert.AreEqual("Tốc độ", lblTocDo.Text);
            Assert.AreEqual("Màn hình", lblManHinh.Text);
            Assert.AreEqual("Cỡ màn hình", lblCoMH.Text);
            Assert.AreEqual("Chuột", lblChuot.Text);
            Assert.AreEqual("Bàn phím", lblBanPhim.Text);
            Assert.AreEqual("Ổ đĩa", lblODia.Text);
            Assert.AreEqual("Loa", lblLoa.Text);
            Assert.AreEqual("Tình trạng", lblTinhTrang.Text);
            Assert.AreEqual("Ghi chú", lblGhiChu.Text);
            Assert.AreEqual("Thêm", btnThem.Text);
            Assert.AreEqual("Sửa", btnSua.Text);
            Assert.AreEqual("Xóa", btnXoa.Text);
            Assert.AreEqual("Lưu", btnLuu.Text);
            Assert.AreEqual("Bỏ qua", btnBoQua.Text);
            Assert.AreEqual("Tìm kiếm", btnTimKiem.Text);
        }
        [TestMethod]
        public void FormMayTinh_GiaoDienChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT02")).Click();
            DieuHuongToiChucNangThem();
            //Kiểm tra trạng thái nút
            Assert.IsFalse(findEbyID("btnSua").Enabled); //nút Sửa chuyển thành Disabled
            Assert.IsFalse(findEbyID("btnXoa").Enabled); //nút Xóa chuyển thành Disabled
            Assert.IsTrue(findEbyID("btnLuu").Enabled); //nút Lưu chuyển thành Enabled
            Assert.IsTrue(findEbyID("btnBoQua").Enabled); //nút Bỏ qua chuyển thành Enabled
            //Kiểm tra trạng thái ô nhập liệu, đảm báo xóa trắng ô nhập liệu
            Assert.IsTrue(findEbyID("txtMaMay").Enabled);
            Assert.AreEqual("", findEbyID("txtMaMay").Text); 
            Assert.AreEqual("", findEbyID("txtTenMay").Text);
            Assert.AreEqual("", findEbyID("txtGhiChu").Text);
            //Kiểm tra ComboBox tình trạng
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled); //ko cho sửa tình trạng
            Assert.AreEqual("Đang trống", findEbyID("cbTinhTrang").Text); //giá trị của tình trạng là Đang trống
        }
        [TestMethod]
        public void FormMayTinh_ThoatChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormMayTinh();
            DieuHuongToiChucNangThem();

            findEbyName(FindRowNameByID("MT02"));

            findEbyID("btnBoQua").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ nút Sửa chuyển thành Disabled
            wait.Until(d =>
            {
                return findEbyID("btnSua").Enabled;
            });
            //Kiểm tra trạng thái các nút và ô nhập liệu
            Assert.IsFalse(findEbyID("txtMaMay").Enabled);
            Assert.AreEqual("", findEbyID("txtMaMay").Text);
            Assert.AreEqual("", findEbyID("txtTenMay").Text);
            Assert.AreEqual("", findEbyID("txtGhiChu").Text);
            Assert.IsTrue(findEbyID("btnSua").Enabled); //nút Sửa trở lại Enabled
            Assert.IsTrue(findEbyID("btnXoa").Enabled); //nút Xóa trở lại Enabled
            Assert.IsFalse(findEbyID("btnLuu").Enabled); //nút Lưu trở lại Disabled
            Assert.IsFalse(findEbyID("btnBoQua").Enabled); //nút Bỏ qua trở lại Disabled
        }
        #endregion

        #region Kiểm thử trạng thái ComboBox tình trạng
        [TestMethod]
        public void FormMayTinh_ChonMayTinhCoTinhTrangDangHoatDong_ComboBoxTinhTrangDisabled()
        {
            DieuHuongToiFormMayTinh();
            driver.FindElementByName(FindRowNameByID("MT01")).Click();
            findEbyName(FindRowNameByID("MT9999")).Click();
            findEbyID("cbTinhTrang").Click();
            Assert.IsFalse(findEbyID("cbTinhTrang").Enabled);
            Assert.AreEqual("Đang hoạt động",findEbyID("cbTinhTrang").Text);
        }
        [TestMethod]
        public void FormMayTinh_ChonMayTinhCoTinhTrangKhacDangHoatDong_ComboBoxTinhTrangEnabled()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT01")).Click();
            Assert.IsTrue(findEbyID("cbTinhTrang").Enabled);
            Assert.AreNotEqual("Đang hoạt động", findEbyID("cbTinhTrang").Text);
        }
        [TestMethod]
        public void FormMayTinh_ThayDoiManHinh_CoManHinhThayDoiTheo()
        {
            DieuHuongToiFormMayTinh();

            findEbyName(FindRowNameByID("MT04")).Click();
            Assert.AreEqual("Màn hình 24 inch", findEbyID("txtCoMH").Text);

            findEbyID("cbManHinh").Click();
            findEbyName("Màn cong led").Click();
            Assert.AreEqual("Màn hình 21 inch", findEbyID("txtCoMH").Text);

            findEbyID("cbManHinh").Click();
            findEbyName("Màn hình AOC 24G2").Click();
            Assert.AreEqual("Màn hình 24 inch", findEbyID("txtCoMH").Text);
        }
        [TestMethod]
        public void FormMayTinh_ChuyenTinhTrangThanhDangHoatDong_KhongDuocChuyen()
        {
            DieuHuongToiFormMayTinh();

            findEbyName(FindRowNameByID("MT01")).Click();
            var wait = Wait(5);
            // Chờ ComboBox tình trạng chuyển thành Enabled
            wait.Until(d =>
            {
                return findEbyID("cbTinhTrang").Enabled;
            });
            findEbyID("cbTinhTrang").Click();
            findEbyName("Đang hoạt động").Click();
            MessageBox_ClickOK("Bạn không thể chuyển tình trạng thành Đang hoạt động");
        }
        #endregion

        #region Kiểm thử chức năng Thêm
        [TestMethod]
        public void ThemMayTinh_MayTinhDaCo_ThemThatBai()
        {
            DieuHuongToiFormMayTinh();
            DieuHuongToiChucNangThem();
            #region Nhập dữ liệu
            findEbyID("txtMaMay").SendKeys("MT01");
            findEbyID("txtTenMay").SendKeys("Test");

            findEbyID("cbPhong").Click();
            findEbyName("Phòng 1").Click();

            findEbyID("cbOCung").Click();
            findEbyName("Ổ cứng HDD").Click();

            findEbyID("cbDungLuong").Click();
            findEbyName("Dung lượng 512GB").Click();

            findEbyID("cbChip").Click();
            findEbyName("Intel Core i7").Click();

            findEbyID("cbRam").Click();
            findEbyName("RAM 8GB").Click();

            findEbyID("cbTocDo").Click();
            findEbyName("Tốc độ 3.5 GHz").Click();

            findEbyID("cbManHinh").Click();
            findEbyName("Màn hình AOC 24G2").Click();

            findEbyID("cbChuot").Click();
            findEbyName("Chuột Logitech G102").Click();

            findEbyID("cbBanPhim").Click();
            findEbyName("Bàn phím Fuhlen L500S").Click();

            findEbyID("cbODia").Click();
            findEbyName("Ổ đĩa DVD").Click();

            findEbyID("cbLoa").Click();
            findEbyName("Loa Microlab M108").Click();

            findEbyID("txtGhiChu").SendKeys("Test");
            #endregion

            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mã máy tính đã tồn tại");
        }
        [TestMethod]
        public void ThemMayTinh_MayTinhChuaCo_ThemThanhCong()
        {
            DieuHuongToiFormMayTinh();
            DieuHuongToiChucNangThem();
            #region Nhập dữ liệu
            findEbyID("txtMaMay").SendKeys("MT990");
            findEbyID("txtTenMay").SendKeys("Test");

            findEbyID("cbPhong").Click();
            findEbyName("Phòng 3").Click();

            findEbyID("cbOCung").Click();
            findEbyName("Ổ cứng HDD").Click();

            findEbyID("cbDungLuong").Click();
            findEbyName("Dung lượng 512GB").Click();

            findEbyID("cbChip").Click();
            findEbyName("Intel Core i7").Click();

            findEbyID("cbRam").Click();
            findEbyName("RAM 8GB").Click();

            findEbyID("cbTocDo").Click();
            findEbyName("Tốc độ 3.5 GHz").Click();

            findEbyID("cbManHinh").Click();
            findEbyName("Màn hình AOC 24G2").Click();

            findEbyID("cbChuot").Click();
            findEbyName("Chuột Logitech G102").Click();

            findEbyID("cbBanPhim").Click();
            findEbyName("Bàn phím Fuhlen L500S").Click();

            findEbyID("cbODia").Click();
            findEbyName("Ổ đĩa DVD").Click();

            findEbyID("cbLoa").Click();
            findEbyName("Loa Microlab M108").Click();

            findEbyID("txtGhiChu").SendKeys("Test");
            #endregion
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");

            DieuHuongToiFormPhongChoi();
            findEbyName(FindRowNamePhongByID("P03")).Click();
            Assert.AreEqual("9", findEbyID("txtSoMay").Text);
        }
        [TestMethod]
        public void ThemMayTinh_ChuaNhapMaMay_ThemThatBai()
        {
            DieuHuongToiFormMayTinh();
            DieuHuongToiChucNangThem();
            #region Nhập dữ liệu
            findEbyID("txtMaMay").SendKeys("");
            findEbyID("txtTenMay").SendKeys("Test");

            findEbyID("cbPhong").Click();
            findEbyName("Phòng 3").Click();

            findEbyID("cbOCung").Click();
            findEbyName("Ổ cứng SSD").Click();

            findEbyID("cbDungLuong").Click();
            findEbyName("Dung lượng 2TB").Click();

            findEbyID("cbChip").Click();
            findEbyName("Intel Core i7").Click();

            findEbyID("cbRam").Click();
            findEbyName("RAM 16GB").Click();

            findEbyID("cbTocDo").Click();
            findEbyName("Tốc độ 3.0 GHz").Click();

            findEbyID("cbManHinh").Click();
            findEbyName("Màn cong led").Click();

            findEbyID("cbChuot").Click();
            findEbyName("Chuột Razer DeathAdder").Click();

            findEbyID("cbBanPhim").Click();
            findEbyName("Bàn phím Razer Blackwidow 2").Click();

            findEbyID("cbODia").Click();
            findEbyName("Ổ đĩa Blu-ray").Click();

            findEbyID("cbLoa").Click();
            findEbyName("Loa Logitech Z313").Click();

            findEbyID("txtGhiChu").SendKeys("Test");
            #endregion
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập mã máy tính");
        }
        [TestMethod]
        public void ThemMayTinh_ChuaNhapTenMay_ThemThatBai()
        {
            DieuHuongToiFormMayTinh();
            DieuHuongToiChucNangThem();
            #region Nhập dữ liệu
            findEbyID("txtMaMay").SendKeys("MT991");
            findEbyID("txtTenMay").SendKeys("");

            findEbyID("cbPhong").Click();
            findEbyName("Phòng 3").Click();

            findEbyID("cbOCung").Click();
            findEbyName("Ổ cứng SSD").Click();

            findEbyID("cbDungLuong").Click();
            findEbyName("Dung lượng 2TB").Click();

            findEbyID("cbChip").Click();
            findEbyName("Intel Core i7").Click();

            findEbyID("cbRam").Click();
            findEbyName("RAM 16GB").Click();

            findEbyID("cbTocDo").Click();
            findEbyName("Tốc độ 3.0 GHz").Click();

            findEbyID("cbManHinh").Click();
            findEbyName("Màn cong led").Click();

            findEbyID("cbChuot").Click();
            findEbyName("Chuột Razer DeathAdder").Click();

            findEbyID("cbBanPhim").Click();
            findEbyName("Bàn phím Razer Blackwidow 2").Click();

            findEbyID("cbODia").Click();
            findEbyName("Ổ đĩa Blu-ray").Click();

            findEbyID("cbLoa").Click();
            findEbyName("Loa Logitech Z313").Click();

            findEbyID("txtGhiChu").SendKeys("Test");
            #endregion
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập tên máy tính");
        }
        #endregion

        #region Kiểm thử chức năng Sửa
        [TestMethod]
        public void SuaMayTinh_DuLieuHopLeVaKhongSuaPhong_SuaThanhCong()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT01")).Click();
            #region Nhập dữ liệu
            findEbyID("txtTenMay").SendKeys("Test");

            findEbyID("cbPhong").Click();
            findEbyName("Phòng 3").Click();

            findEbyID("cbOCung").Click();
            findEbyName("Ổ cứng HDD").Click();

            findEbyID("cbDungLuong").Click();
            findEbyName("Dung lượng 256GB").Click();

            findEbyID("cbChip").Click();
            findEbyName("Intel Core i5").Click();

            findEbyID("cbRam").Click();
            findEbyName("RAM 8GB").Click();

            findEbyID("cbTocDo").Click();
            findEbyName("Tốc độ 3.0 GHz").Click();

            findEbyID("cbManHinh").Click();
            findEbyName("Màn cong led").Click();

            findEbyID("cbChuot").Click();
            findEbyName("Chuột Razer DeathAdder").Click();

            findEbyID("cbBanPhim").Click();
            findEbyName("Bàn phím Fuhlen L500S").Click();

            findEbyID("cbODia").Click();
            findEbyName("Ổ đĩa Blu-ray").Click();

            findEbyID("cbLoa").Click();
            findEbyName("Loa Logitech Z313").Click();

            findEbyID("txtGhiChu").SendKeys("Test");
            #endregion
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
            findEbyName(FindRowNameByID("MT01")).Click();
            findEbyID("txtTenMay").SendKeys("Máy số 1");
            findEbyID("txtGhiChu").Clear();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void SuaMayTinh_DuLieuHopLeVaCoSuaPhong_SuaThanhCong()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT02")).Click();
            //Đổi phòng 
            findEbyID("cbPhong").Click();
            findEbyName("Phòng 2").Click();

            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");

            //Kiểm tra số máy ở Form Phòng chơi
            DieuHuongToiFormPhongChoi();
            findEbyName(FindRowNamePhongByID("P01")).Click();
            Assert.AreEqual("7", findEbyID("txtSoMay").Text);
            DieuHuongToiFormPhongChoi();
            findEbyName(FindRowNamePhongByID("P02")).Click();
            Assert.AreEqual("9", findEbyID("txtSoMay").Text);

            //Sửa lại phòng
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT02")).Click();
            findEbyID("cbPhong").Click();
            findEbyName("Phòng 1").Click();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void SuaMayTinh_ChuaChonBanGhiMuonSua_YeuCauChon()
        {
            DieuHuongToiFormMayTinh();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để sửa");
        }
        [TestMethod]
        public void SuaMayTinh_BoTrongTenMay_SuaThatBai()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT01")).Click();
            findEbyID("txtTenMay").Clear();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Bạn chưa nhập tên máy tính");
        }
        #endregion

        #region Kiểm thử chức năng Xóa
        [TestMethod]
        public void XoaMayTinh_ChuaChonBanGhiMuonXoa_YeuCauChon()
        {
            DieuHuongToiFormMayTinh();
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để xóa");
        }
        [TestMethod]
        public void XoaMayTinh_MayTinhDangDuocSuDung_XoaThatBai()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT01")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa máy tính có mã MT01");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");
        }
        [TestMethod]
        public void XoaMayTinh_MayTinhKhongDuocSuDungVaXacNhanXoa_XoaThanhCong()
        {

            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT1000")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa máy tính có mã MT1000");
            MessageBox_ClickOK("Xóa thành công");

            DieuHuongToiFormPhongChoi();
            findEbyName(FindRowNamePhongByID("P_TEST_1")).Click();
            Assert.AreEqual("0", findEbyID("txtSoMay").Text);
        }
        [TestMethod]
        public void XoaMayTinh_MayTinhKhongDuocSuDungVaKhongXacNhanXoa_KhongBiXoa()
        {
            DieuHuongToiFormMayTinh();
            findEbyName(FindRowNameByID("MT999")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa máy tính có mã MT999");

            DieuHuongToiFormPhongChoi();
            findEbyName(FindRowNamePhongByID("P_TEST_2")).Click();
            Assert.AreEqual("0", findEbyID("txtSoMay").Text);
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
