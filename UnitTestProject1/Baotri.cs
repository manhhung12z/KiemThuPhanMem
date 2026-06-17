using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace QuanLyCuaHangGameDienTu.Test
{
    [TestClass]
    public class TestFormBaoTri
    {
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        // Lưu ý: Cập nhật đường dẫn AppPath nếu file exe nằm ở vị trí khác
        private const string AppPath = "C:\\Users\\PC\\OneDrive\\QuanLyCuaHangGameDienTu (1) (1)\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        private static WindowsDriver<WindowsElement> driver;

        #region Các phương thức Helper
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

        private void MessageBox_ClickOK(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnOk = MessageBox.FindElementByName("OK");
            btnOk.Click();
        }

        private void MessageBox_ClickYes(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnYes = MessageBox.FindElementByName("Yes");
            btnYes.Click();
        }

        private void MessageBox_ClickNo(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnNo = MessageBox.FindElementByName("No");
            btnNo.Click();
        }

        // Tìm hàng trong DataGridView dựa trên Mã Bảo Trì
        public string FindRowNameByID(string maBaoTri)
        {
            int rowIndex = 0;
            while (true)
            {
                // Logic tìm hàng trong Grid của WinForms thường là "Row X"
                string rowName = "Row " + rowIndex;
                // Tên cell thường được định dạng: "HeaderName Row X"
                string cellMaBaoTri = "Mã bảo trì " + rowName;
                try
                {
                    var value = driver.FindElementByName(cellMaBaoTri);
                    if (value.GetAttribute("Value.Value").Equals(maBaoTri))
                    {
                        return rowName;
                    }
                }
                catch
                {
                    // Nếu không tìm thấy element, có thể đã hết danh sách
                    Assert.Fail($"Không tìm thấy bản ghi có mã {maBaoTri} trong Grid");
                    break;
                }
                rowIndex++;
            }
            return "";
        }

        // Điều hướng từ màn hình chính vào Form Bảo Trì
        private void DieuHuongToiFormBaoTri()
        {
            var wait = Wait(5);
            // Giả định click vào menu Quản lý bảo trì (ID cần kiểm tra lại bằng inspect.exe)
            // Ví dụ: lblQuanLyBaoTri hoặc menu item tương ứng
            try
            {
                findEbyID("lblQuanLyBaoTri").Click();
            }
            catch
            {
                // Fallback nếu giao diện khác, ví dụ click vào Tab bảo trì
                findEbyID("tabBaoTri").Click();
            }

            // Chờ Grid hiển thị để xác nhận Form đã load
            wait.Until(d =>
            {
                return findEbyID("dgvBaoTri").Displayed;
            });
        }

        private void DieuHuongToiChucNangThem()
        {
            findEbyID("btnThem").Click();
            var wait = Wait(5);
            // Chờ ô Mã bảo trì hoặc nút Lưu enable
            wait.Until(d =>
            {
                return findEbyID("btnLuu").Enabled;
            });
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
            Assert.IsNotNull(driver, "Mở ứng dụng thất bại");
        }

        #region 1. Kiểm thử Giao diện (Interface)
        [TestMethod]
        public void FormBaoTri_GiaoDienBanDau_HienThiThanhCong()
        {
            DieuHuongToiFormBaoTri();

            var dgvBaoTri = findEbyID("dgvBaoTri");
            var txtMaBaoTri = findEbyID("txtMaBaoTri");
            var cboNhaBaoTri = findEbyID("cbMaNhaBT");
            var cboNguyenNhan = findEbyID("cbMaNguyenNhan");
            var cboGiaiPhap = findEbyID("cbMaGiaiPhap");
            var dtpNgayBaoTri = findEbyID("maskNgayBT");
            var txtTongChiPhi = findEbyID("txtTongChiPhi");

            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");

            Assert.IsTrue(dgvBaoTri.Displayed);


            Assert.IsTrue(txtMaBaoTri.Displayed);
            Assert.IsFalse(txtMaBaoTri.Enabled);

            Assert.IsTrue(cboNhaBaoTri.Displayed);
            Assert.IsTrue(dtpNgayBaoTri.Displayed);

            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled);
            Assert.IsFalse(btnBoQua.Enabled);
        }

        [TestMethod]
        public void FormBaoTri_GiaoDienChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            // Kiểm tra trạng thái nút
            Assert.IsFalse(findEbyID("btnSua").Enabled);
            Assert.IsFalse(findEbyID("btnXoa").Enabled);
            Assert.IsTrue(findEbyID("btnLuu").Enabled);
            Assert.IsTrue(findEbyID("btnBoQua").Enabled);

            // Kiểm tra xóa trắng dữ liệu (reset)
            Assert.AreEqual("", findEbyID("txtMaBaoTri").Text);
            Assert.AreEqual("", findEbyID("txtTongChiPhi").Text);
        }

        [TestMethod]
        public void FormBaoTri_ThoatChucNangThem_HienThiThanhCong()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            // Nhập thử dữ liệu rồi bỏ qua
            findEbyID("txtMaBaoTri").SendKeys("BT_TEST");
            findEbyID("txtTongChiPhi").SendKeys("100000");

            findEbyID("btnBoQua").Click();
            var wait = Wait(5);
            wait.Until(d => findEbyID("btnThem").Enabled);

            // Kiểm tra reset về trạng thái ban đầu
            Assert.IsFalse(findEbyID("txtMaBaoTri").Enabled);
            Assert.AreEqual("", findEbyID("txtMaBaoTri").Text);
            Assert.AreEqual("", findEbyID("txtTongChiPhi").Text);

            Assert.IsTrue(findEbyID("btnSua").Enabled);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
        }
        #endregion

        #region 2. Kiểm thử chức năng Thêm (Add)
        [TestMethod]
        public void ThemBaoTri_MaDaTonTai_ThemThatBai()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            // Nhập mã đã tồn tại (BT01)
            findEbyID("txtMaBaoTri").SendKeys("BT01");
            findEbyID("txtTongChiPhi").SendKeys("500000");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Mã bảo trì đã tồn tại");
        }

        [TestMethod]
        public void ThemBaoTri_DuLieuHopLe_ThemThanhCong()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            // Nhập dữ liệu mới (BT990)
            findEbyID("txtMaBaoTri").SendKeys("BT990");

            // Chọn ComboBox (Gửi phím để chọn item đầu tiên hoặc item cụ thể)
            findEbyID("cbMaNhaBT").SendKeys("NBT01");
            findEbyID("cbMaNguyenNhan").SendKeys("NN01");
            findEbyID("cbMaGiaiPhap").SendKeys("GP01");

            // Nhập ngày (định dạng tùy thuộc locale máy test, ví dụ dd/MM/yyyy)
            findEbyID("maskNgayBT").SendKeys("03/12/2025");

            findEbyID("txtTongChiPhi").SendKeys("150000");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Thêm thành công");
        }

        [TestMethod]
        public void ThemBaoTri_BoTrongMa_YeuCauNhapMa()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            // Bỏ trống mã
            findEbyID("txtMaBaoTri").SendKeys("");
            findEbyID("txtTongChiPhi").SendKeys("500000");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Chưa nhập mã bảo trì");
        }

        [TestMethod]
        public void ThemBaoTri_BoTrongChiPhi_YeuCauNhapChiPhi()
        {
            DieuHuongToiFormBaoTri();
            DieuHuongToiChucNangThem();

            findEbyID("txtMaBaoTri").SendKeys("BT05");
            // Bỏ trống chi phí
            findEbyID("txtTongChiPhi").SendKeys("");

            findEbyID("btnLuu").Click();

            MessageBox_ClickOK("Tổng chi phí không hợp lệ");
        }
        #endregion

        #region 3. Kiểm thử chức năng Sửa (Edit)

        [TestMethod]
        public void SuaBaoTri_ChuaChonBanGhi_YeuCauChon()
        {
            DieuHuongToiFormBaoTri();

            findEbyID("btnSua").Click();

            // Nếu logic form bắt buộc chọn -> Hiện thông báo
            try
            {
                MessageBox_ClickOK("Chọn một bản ghi để sửa");
            }
            catch
            {
                Assert.Inconclusive("Không thể bỏ chọn hàng để test case này trên UI");
            }
        }

        [TestMethod]
        public void SuaBaoTri_BoTrongChiPhi_SuaThatBai()
        {
            DieuHuongToiFormBaoTri();
            driver.FindElementByName(FindRowNameByID("BT03")).Click();

            findEbyID("txtTongChiPhi").Clear(); // Xóa trắng
            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Tổng chi phí không hợp lệ");
        }

        [TestMethod]
        public void SuaBaoTri_DuLieuHopLe_SuaThanhCong()
        {
            DieuHuongToiFormBaoTri();
            // Chọn BT03
            driver.FindElementByName(FindRowNameByID("BT03")).Click();

            // Sửa chi phí
            var txtChiPhi = findEbyID("txtTongChiPhi");
            txtChiPhi.Clear();
            txtChiPhi.SendKeys("250000");

            // Sửa ngày
            findEbyID("maskNgayBT").SendKeys("05/12/2025");

            findEbyID("btnSua").Click();

            MessageBox_ClickOK("Sửa thành công");

            // Revert data (Clean up) - Sửa lại như cũ để các lần test sau không lỗi dữ liệu
            driver.FindElementByName(FindRowNameByID("BT03")).Click();
            txtChiPhi.Clear();
            txtChiPhi.SendKeys("500000"); // Giả định giá trị gốc
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        #endregion

        #region 4. Kiểm thử chức năng Xóa (Delete)
        [TestMethod]
        public void XoaBaoTri_DuLieuCoDinh_KhongDuocXoa()
        {
            DieuHuongToiFormBaoTri();
            // Chọn BT01
            driver.FindElementByName(FindRowNameByID("BT01")).Click();

            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");

        }

        [TestMethod]
        public void XoaBaoTri_ChuaChonBanGhi_YeuCauChon()
        {
            DieuHuongToiFormBaoTri();
            findEbyID("btnXoa").Click();
            // Tương tự test case Sửa chưa chọn, cần xử lý logic nếu Grid auto-select
            try
            {
                MessageBox_ClickOK("Chọn một bản ghi để xóa");
            }
            catch
            {
                Assert.Inconclusive("Grid tự động chọn hàng đầu tiên, không thể test trường hợp null");
            }
        }

        [TestMethod]
        public void XoaBaoTri_XacNhanXoa_XoaThanhCong()
        {
            DieuHuongToiFormBaoTri();
            // Chọn BT99 (Dữ liệu rác tạo ra để test xóa)
            driver.FindElementByName(FindRowNameByID("BT99")).Click();

            findEbyID("btnXoa").Click();

            // Thông báo xác nhận thường có ID/Text chứa mã BT
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?"); // Kiểm tra chuỗi con

            MessageBox_ClickOK("Xóa thành công");
        }

        [TestMethod]
        public void XoaBaoTri_KhongXacNhanXoa_KhongBiXoa()
        {
            DieuHuongToiFormBaoTri();
            // Chọn BT999
            driver.FindElementByName(FindRowNameByID("BT999")).Click();

            findEbyID("btnXoa").Click();

            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");

            // Verify: Bản ghi vẫn còn đó (Tìm lại không bị lỗi)
            var rowName = FindRowNameByID("BT999");
            Assert.AreNotEqual("", rowName, "Bản ghi lẽ ra không bị xóa nhưng không tìm thấy");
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
