using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace UnitTestProject1
{
    [TestClass]
    public class TestTaiKhoanNV : connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {

            ConnectDriver();

        }
        [TestMethod]
        public void TestGiaoDienhienthiBanDau()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            Assert.IsTrue(findEbyID("dgvTaiKhoanNV").Displayed);
            Assert.IsFalse(findEbyID("txtTenDN").GetAttribute("IsReadOnly") == "False" && !findEbyID("txtTenDN").Displayed);
            Assert.IsTrue(findEbyID("txtMatKhau").Enabled && findEbyID("txtMatKhau").Displayed);
            Assert.IsTrue(findEbyID("cbMaNV").Enabled && findEbyID("cbMaNV").Displayed);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(findEbyID("btnThem").Enabled && findEbyID("btnThem").Displayed);
            Assert.IsTrue(findEbyID("btnXoa").Enabled && findEbyID("btnXoa").Displayed);
            Assert.IsTrue(findEbyID("btnSua").Enabled && findEbyID("btnSua").Displayed);
            Assert.AreEqual("", findEbyID("txtTenDN").Text);
            Assert.AreEqual("", findEbyID("txtMatKhau").Text);
            Assert.AreEqual("NV00", findEbyID("cbMaNV").Text);
        }
        [TestMethod]
        public void TestChucNangThem()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("admin", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            DieuHuongToiChucNangThem("txtTenDN");
            Assert.IsTrue(findEbyID("dgvTaiKhoanNV").Displayed);
            Assert.IsTrue(findEbyID("btnLuu").Enabled);
            Assert.IsTrue(findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(!findEbyID("btnXoa").Enabled && findEbyID("btnXoa").Displayed);
            Assert.IsTrue(!findEbyID("btnSua").Enabled && findEbyID("btnSua").Displayed);
            var txtTenDN = findEbyID("txtTenDN");
            Assert.IsFalse(txtTenDN.GetAttribute("IsReadOnly") == "True");
            Assert.AreEqual("", findEbyID("txtTenDN").Text);
            Assert.AreEqual("", findEbyID("txtMatKhau").Text);
            Assert.AreEqual("", findEbyID("cbMaNV").Text);
        }
        [TestMethod]
        public void TestChucNangThemThoat()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("admin");
            findEbyID("txtMatKhau").SendKeys("123");
            findEbyID("cbMaNV").Click();
            findEbyName("NV00").Click();
            findEbyID("btnBoQua").Click();
            Assert.IsTrue(findEbyID("dgvTaiKhoanNV").Displayed);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(findEbyID("btnThem").Enabled && findEbyID("btnThem").Displayed);
            Assert.IsTrue(findEbyID("btnXoa").Enabled && findEbyID("btnXoa").Displayed);
            Assert.IsTrue(findEbyID("btnSua").Enabled && findEbyID("btnSua").Displayed);
            Assert.AreEqual("", findEbyID("txtTenDN").Text);
            Assert.AreEqual("", findEbyID("txtMatKhau").Text);
            Assert.AreEqual("", findEbyID("cbMaNV").Text);
        }
        [TestMethod]
        public void TestChucNangThemvaluuThanhCong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("user1");
            findEbyID("txtMatKhau").SendKeys("pass1");
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            Assert.AreEqual("user1", findEbyName(FindRowName("user1", "Tên Đăng Nhập", "dgvTaiKhoanNV")).Text);
        }
        [TestMethod]
        public void TestChucNangThemvaluuThatBaiTrungTenDangNhap()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("admin");
            findEbyID("txtMatKhau").SendKeys("pass1");
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Tên tài khoản đã tồn tại");
        }
        [TestMethod]
        public void TestChucNangThemdetrongtendangnhap()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("");
            findEbyID("txtMatKhau").SendKeys("pass1");
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Tên tài khoản không được để trống");
        }
        [TestMethod]
        public void TestChucNangThemdetrongmatkhau()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("user1");
            findEbyID("txtMatKhau").SendKeys("");
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mật khẩu không được để trống");
        }
        [TestMethod]
        public void TestChucNangThemdetrongmanhanvien()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            DieuHuongToiChucNangThem("txtTenDN");
            findEbyID("txtTenDN").SendKeys("user1");
            findEbyID("txtMatKhau").SendKeys("pass1");
            findEbyID("cbMaNV").Click();
            findEbyID("cbMaNV").SendKeys(Keys.Control + "a");
            findEbyID("cbMaNV").SendKeys(Keys.Delete);
            findEbyID("cbMaNV").SendKeys(Keys.Tab);
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa chọn mã nhân viên");
        }
        [TestMethod]
        public void TestChucNangXoaThanhCong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("user1", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Xoá thành công");
        }
        [TestMethod]
        public void TestChucNangXoakhongxacnhanxoa()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("user1", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");
        }
        [TestMethod]
        public void TestChucNangXoaThatBaiKhongChonDong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Bạn chưa chọn tên tài khoản");
        }
        [TestMethod]
        public void TestChucNangXoaThanhCongkhonghople()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("admin", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("thông báo dữ liệu đang được sử dụng không thể xoá");
        }
        [TestMethod]
        public void TestChucNangSuaThanhCong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("admin", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            findEbyID("txtMatKhau").SendKeys("admin123");
            findEbyID("cbMaNV").Click();
            findEbyName("NV00").Click();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void TestChucNangSuaThapbaidetrongtxtMatKhau()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            string rowName = FindRowName("admin", "Tên Đăng Nhập", "dgvTaiKhoanNV");
            findEbyName(rowName).Click();
            findEbyID("txtMatKhau").Clear();
            findEbyID("cbMaNV").Click();
            findEbyName("NV00").Click();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Bạn chưa nhập mật khẩu");
            }
        [TestMethod]
        public void TestChucNangSuaThapbaidetrongtatca()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX3", "Tài khoản nhân viên", "dgvTaiKhoanNV");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Bạn chưa nhập tên tài khoản");
        }
    } 
}
