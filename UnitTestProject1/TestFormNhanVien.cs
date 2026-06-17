using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;


namespace UnitTestProject1
{
    [TestClass]
    public class TestFormNhanVien : connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {
            ConnectDriver();

        }
        [TestMethod]
        public void FormNhanVien_Giaodienbandau()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTimKiem = findEbyID("btnTimKiem");
            Assert.IsTrue(txtMaNV.Displayed);
            Assert.IsTrue(txtTenNV.Displayed && txtTenNV.Enabled);
            Assert.IsTrue(cbGioiTinh.Displayed && cbGioiTinh.Enabled);
            Assert.IsTrue(maskNamSinh.Displayed && maskNamSinh.Enabled);
            Assert.IsTrue(txtDiaChi.Displayed && txtDiaChi.Enabled);
            Assert.IsTrue(dgvNhanVien.Displayed && dgvNhanVien.Enabled);
            Assert.IsTrue(btnThem.Displayed && btnThem.Enabled);
            Assert.IsTrue(btnSua.Displayed && btnSua.Enabled);
            Assert.IsTrue(btnXoa.Displayed && btnXoa.Enabled);
            Assert.IsTrue(btnLuu.Displayed && !btnLuu.Enabled);
            Assert.IsTrue(btnBoQua.Displayed && !btnBoQua.Enabled);
            Assert.IsTrue(btnTimKiem.Displayed && btnTimKiem.Enabled);
        }
        [TestMethod]
        public void FormGiaoDienKhiClickThemHienThiDung()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            DieuHuongToiChucNangThem("txtMaNV");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTimKiem = findEbyID("btnTimKiem");
            Assert.IsFalse(txtMaNV.GetAttribute("IsReadOnly") == "True");
            Assert.AreEqual("__/__/____", maskNamSinh.GetAttribute("Value.Value"));
            Assert.AreEqual("", txtMaNV.Text);
            Assert.AreEqual("", txtTenNV.Text);
            Assert.AreEqual("", txtDiaChi.Text);
            Assert.AreEqual("", cbGioiTinh.Text);
            Assert.IsTrue(!btnSua.Enabled);
            Assert.IsTrue(!btnXoa.Enabled);
            Assert.IsTrue(btnLuu.Enabled);
            Assert.IsTrue(btnBoQua.Enabled);
            Assert.IsTrue(btnTimKiem.Enabled);
        }
        [TestMethod]
        public void FormGiaoDienKhiClickdethoatThemHienThiDung()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");

            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");
            var btnTimKiem = findEbyID("btnTimKiem");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            txtMaNV.SendKeys("NV100");
            txtTenNV.SendKeys("Nguyen Van Anh");
            cbGioiTinh.Click();
            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("01/01/1990");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            //click bỏ qua
            btnBoQua.Click();
            Assert.IsFalse(txtMaNV.GetAttribute("IsReadOnly") == "False");
            Assert.IsTrue(!btnLuu.Enabled);
            Assert.IsTrue(!btnBoQua.Enabled);
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsTrue(btnTimKiem.Enabled);
            Assert.AreEqual("", txtMaNV.Text);
            Assert.AreEqual("", txtTenNV.Text);
            Assert.AreEqual("__/__/____", maskNamSinh.GetAttribute("Value.Value"));
            Assert.AreEqual("", txtDiaChi.Text);
            Assert.AreEqual("", cbGioiTinh.Text);
        }
        [TestMethod]
        public void TestChucNangThemThanhCong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnLuu = findEbyID("btnLuu");
            //Nhập dữ liệu
            txtMaNV.SendKeys("NV100");
            txtTenNV.SendKeys("Nguyen Van Anh");
            cbGioiTinh.Click();
            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("01/01/1990");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");

            //Lưu dữ liệu
            btnLuu.Click();
            //Xác nhận thông báo
            MessageBox_ClickOK("Thêm thành công");
            //Kiểm tra dữ liệu đã được thêm vào dgv
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV99", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestChucNangThemThanhCongkhongdungdinhdang1()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnLuu = findEbyID("btnLuu");
            //Nhập dữ liệu
            txtMaNV.SendKeys("NV101");
            txtTenNV.SendKeys("111111");
            cbGioiTinh.Click();

            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("01/01/1990");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 2, TP.HCM");

            //Lưu dữ liệu
            btnLuu.Click();
            //Xác nhận thông báo
            MessageBox_ClickOK("thêm thất bại do tên nhân viên không thể là số");
            //Kiểm tra dữ liệu đã được thêm vào dgv
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV101", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNull(rows);
        }


        [TestMethod]
        public void TestChucNangThemluudetrong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");

            findEbyID("txtMaNV").SendKeys("");
            findEbyID("txtTenNV").SendKeys("");
            findEbyID("cbGioiTinh").SendKeys(Keys.Control + "a");
            findEbyID("cbGioiTinh").SendKeys(Keys.Delete);
            findEbyID("cbGioiTinh").SendKeys(Keys.Tab);
            findEbyID("maskNamSinh").SendKeys("");
            findEbyID("txtDiaChi").SendKeys("");
            var btnLuu = findEbyID("btnLuu");
            //Không nhập dữ liệu
            //Lưu dữ liệu
            btnLuu.Click();
            //Xác nhận thông báo
            MessageBox_ClickOK("Vui lòng điền đầy đủ thông tin");
        }
        [TestMethod]
        public void TestChucNangThemHienMaTrung()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            findEbyID("txtMaNV").SendKeys("NV01");
            findEbyID("txtTenNV").SendKeys("Mạnh Đức");
            findEbyID("cbGioiTinh").Click();
            findEbyName("Nam").Click();
            findEbyID("maskNamSinh").SendKeys("11/05/2005");
            findEbyID("txtDiaChi").SendKeys("khánh sơn,nam đàn ,nghệ an");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Mã nhân viên đã tồn tại");
        }
        [TestMethod]
        public void TestChucNangThemDetrongMaNhanVien()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnLuu = findEbyID("btnLuu");
            txtMaNV.SendKeys("");
            txtTenNV.SendKeys("Nguyen Van A");
            cbGioiTinh.Click();
            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("01/01/1990");
            txtDiaChi.SendKeys("xóm 12");
            btnLuu.Click();
            MessageBox_ClickOK("Bạn chưa nhập mã nhân viên");
        }
        [TestMethod]
        public void TestChucNangThemDetrongTenNhanVien()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            txtMaNV.SendKeys("NV40");
            txtTenNV.SendKeys("");
            cbGioiTinh.Click();
            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("01/01/1990");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Bạn chưa nhập tên nhân viên");
        }
        [TestMethod]
        public void TestChucNangThemDetrongcbGioiTinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            findEbyID("txtMaNV").SendKeys("NV40");
            findEbyID("txtTenNV").SendKeys("Nguyen Van A");
            findEbyID("cbGioiTinh").SendKeys(Keys.Control + "a");
            findEbyID("cbGioiTinh").SendKeys(Keys.Delete);
            findEbyID("cbGioiTinh").SendKeys(Keys.Tab);
            findEbyID("maskNamSinh").SendKeys("01/01/1990");
            findEbyID("txtDiaChi").SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Bạn chưa nhập giới tính");
        }
        [TestMethod]
        public void TestChucNangThemDetrongnamsinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            findEbyID("txtMaNV").SendKeys("NV40");
            findEbyID("txtTenNV").SendKeys("Nguyen Van A");
            findEbyID("cbGioiTinh").Click();
            findEbyName("Nam").Click();
            findEbyID("maskNamSinh").SendKeys("");
            findEbyID("txtDiaChi").SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo định dạng dd/MM/yyyy.");
        }
        [TestMethod]
        public void TestChucNangThemDetrongdiachi()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            findEbyID("txtMaNV").SendKeys("NV100");
            findEbyID("txtTenNV").SendKeys("Nguyen Van Anh");
            findEbyID("cbGioiTinh").Click();
            findEbyName("Nam").Click();
            findEbyID("maskNamSinh").SendKeys("01/01/1990");
            findEbyID("txtDiaChi").SendKeys("");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Bạn chưa nhập địa chỉ");
        }
        [TestMethod]
        public void TestChucNangThemDedungdinhdangngaythangnam()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            DieuHuongToiChucNangThem("txtMaNV");
            findEbyID("txtMaNV").SendKeys("NV40");
            findEbyID("txtTenNV").SendKeys("Nguyen Van A");
            findEbyID("cbGioiTinh").Click();
            findEbyName("Nam").Click();
            findEbyID("maskNamSinh").SendKeys("12/13/2099");
            findEbyID("txtDiaChi").SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            var btnLuu = findEbyID("btnLuu");
            btnLuu.Click();
            MessageBox_ClickOK("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo định dạng dd/MM/yyyy.");
        }
        [TestMethod]
        public void Testchucnangsuathanhcong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            //Nhập dữ liệu
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            txtTenNV.SendKeys("Nguyen Van A");
            cbGioiTinh.Click();
            findEbyName("Nữ").Click();
            maskNamSinh.SendKeys("10/03/1995");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            findEbyID("btnSua").Click();
            Assert.IsFalse(txtMaNV.GetAttribute("IsReadOnly") == "False");
            MessageBox_ClickOK("Sửa thành công");
        }

        [TestMethod]
        public void Testchucnangsuatennhanvienlaso()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            //Nhập dữ liệu
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            txtTenNV.SendKeys("1234");
            cbGioiTinh.Click();
            findEbyName("Nữ").Click();
            maskNamSinh.SendKeys("10/03/1995");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            findEbyID("btnSua").Click();
            Assert.IsFalse(txtMaNV.GetAttribute("IsReadOnly") == "False");
            MessageBox_ClickOK("Thông Báo Tên nhân viên không thể là số,Vui lòng nhập lại");
        }

        [TestMethod]
        public void TestchucnangsuathapbaidetrongTenNV()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            //Nhập dữ liệu
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            txtTenNV.Clear();
            cbGioiTinh.Click();
            findEbyName("Nữ").Click();
            maskNamSinh.SendKeys("10/03/1995");
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Bạn chưa nhập tên nhân viên");
        }
        [TestMethod]
        public void Testchucnangsuathatbaidetrongnamsinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            //Nhập dữ liệu
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            txtTenNV.SendKeys("Nguyen Van A");
            cbGioiTinh.Click();
            findEbyName("Nữ").Click();
            maskNamSinh.Click();
            maskNamSinh.SendKeys(Keys.Control + "a"); 
            maskNamSinh.SendKeys(Keys.Delete);
            txtDiaChi.SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Định dạng ngày sinh không hợp lệ. Vui lòng nhập theo định dạng dd/MM/yyyy.");
        }
        [TestMethod]
        public void Testchucnangsuathapbaidetrongdiachi()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            //Nhập dữ liệu
            findEbyName(FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien")).Click();
            txtTenNV.SendKeys("Nguyen Van A");
            cbGioiTinh.Click();
            findEbyName("Nam").Click();
            maskNamSinh.SendKeys("10/03/1995");
            txtDiaChi.Clear();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Bạn chưa nhập địa chỉ");
        }
        [TestMethod]
        public void Testchucnangxoathanhcong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyName(FindRowName("NV03", "Mã Nhân Viên", "dgvNhanVien")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Xóa thành công");
        }
        [TestMethod]
        public void TestchucnangxoaDulieudangduocsudung()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyName(FindRowName("NV00", "Mã Nhân Viên", "dgvNhanVien")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");
        }
        [TestMethod]
        public void TestchucnangKhongxacnhanxoaDulieu()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyName(FindRowName("NV00", "Mã Nhân Viên", "dgvNhanVien")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");
        }
        [TestMethod]
        public void Testchucnangchonbanghicanxoa()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Hãy nhập mã nhân viên");
        }
        [TestMethod]
        public void TestFormTimKiemMaNhanVien()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtMaNV").SendKeys("NV01");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV01", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemTenNhanVien()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtTenNV").SendKeys("Nguyen Van A");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("Nguyen Van A", "Tên Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdiachi()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtDiaChi").SendKeys("123 Đường ABC, Quận 1, TP.HCM");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("123 Đường ABC, Quận 1, TP.HCM", "Địa Chỉ", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemGioiTinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("cbGioiTinh").Click();
            System.Threading.Thread.Sleep(500);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.Enter);
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("Nữ", "Giới Tính", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdetronggioitinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtMaNV").SendKeys("NV02");
            findEbyID("txtTenNV").SendKeys("Phạm Thị D");
            findEbyID("maskNamSinh").SendKeys("22/07/1998");
            findEbyID("txtDiaChi").SendKeys("456 Trần Hưng Đạo");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV02", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdetrongMa()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("cbGioiTinh").Click();
            System.Threading.Thread.Sleep(500);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.Enter);
            findEbyID("txtTenNV").SendKeys("Phạm Thị D");
            findEbyID("maskNamSinh").SendKeys("22/07/1998");
            findEbyID("txtDiaChi").SendKeys("456 Trần Hưng Đạo");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("Phạm Thị D", "Tên Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdetrongten()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtMaNV").SendKeys("NV02");
            findEbyID("cbGioiTinh").Click();
            System.Threading.Thread.Sleep(500);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.Enter);

            findEbyID("txtTenNV").Clear();
            findEbyID("maskNamSinh").SendKeys("22/07/1998");
            findEbyID("txtDiaChi").SendKeys("456 Trần Hưng Đạo");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV02", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdetrongnamsinh()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtMaNV").SendKeys("NV02");
            findEbyID("cbGioiTinh").Click();
            System.Threading.Thread.Sleep(500);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.Enter);
            findEbyID("txtTenNV").Clear();
            findEbyID("txtDiaChi").SendKeys("456 Trần Hưng Đạo");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV02", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemdetrongdiachi()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("txtMaNV").SendKeys("NV02");
            findEbyID("cbGioiTinh").Click();
            System.Threading.Thread.Sleep(500);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.ArrowDown);
            findEbyID("cbGioiTinh").SendKeys(Keys.Enter);
            findEbyID("txtTenNV").SendKeys("Phạm Thị D");
            findEbyID("maskNamSinh").SendKeys("22/07/1998");
            findEbyID("btnOKTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var rows = FindRowName("NV02", "Mã Nhân Viên", "dgvNhanVien");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void TestFormTimKiemtrong()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("btnOKTimKiem").Click();
            MessageBox_ClickOK("Hãy nhập một điều kiện tìm kiếm!!!");
        }
        [TestMethod]
        public void TestFormTimKiemnamsinhkhongdungdinhdang()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("maskNamSinh").SendKeys("31/02/2020");
            findEbyID("btnOKTimKiem").Click();
            MessageBox_ClickOK("Ngày sinh không đúng định dạng dd/MM/yyyy!");
        }
        [TestMethod]
        public void TestFormGiaoDienBanDauTimKiem()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnOKTimKiem = findEbyID("btnOKTimKiem");
            var btnHuyTimKiem = findEbyID("btnHuyTimKiem");
            var btnDong = findEbyID("btnDong");
            Assert.IsTrue(txtMaNV.Displayed);
            Assert.IsTrue(txtTenNV.Displayed && txtTenNV.Enabled);
            Assert.IsTrue(cbGioiTinh.Displayed && cbGioiTinh.Enabled);
            Assert.IsTrue(maskNamSinh.Displayed && maskNamSinh.Enabled);
            Assert.IsTrue(txtDiaChi.Displayed && txtDiaChi.Enabled);
            Assert.IsTrue(dgvNhanVien.Displayed && dgvNhanVien.Enabled);
            Assert.IsTrue(btnOKTimKiem.Displayed && btnOKTimKiem.Enabled);
            Assert.IsTrue(btnHuyTimKiem.Displayed && btnHuyTimKiem.Enabled);
            Assert.IsTrue(btnDong.Displayed && btnDong.Enabled);
        }
        [TestMethod]
       
        public void TestThoat()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("btnDong").Click();
        } 

        [TestMethod]
        public void TestChucNangHuyTimKiem()
        {
            DieuHuongToiForm("lblQuanLyNhanVien", "rdbXXX1", "Nhân viên", "dgvNhanVien");
            findEbyID("btnTimKiem").Click();
            findEbyID("btnHuyTimKiem").Click();
            var dgvNhanVien = findEbyID("dgvNhanVien");
            var txtMaNV = findEbyID("txtMaNV");
            var txtTenNV = findEbyID("txtTenNV");
            var cbGioiTinh = findEbyID("cbGioiTinh");
            var maskNamSinh = findEbyID("maskNamSinh");
            var txtDiaChi = findEbyID("txtDiaChi");
            var btnOKTimKiem = findEbyID("btnOKTimKiem");
            var btnHuyTimKiem = findEbyID("btnHuyTimKiem");
            var btnDong = findEbyID("btnDong");
            Assert.IsTrue(txtMaNV.Displayed);
            Assert.IsTrue(txtTenNV.Displayed && txtTenNV.Enabled);
            Assert.IsTrue(cbGioiTinh.Displayed && cbGioiTinh.Enabled);
            Assert.IsTrue(maskNamSinh.Displayed && maskNamSinh.Enabled);
            Assert.IsTrue(txtDiaChi.Displayed && txtDiaChi.Enabled);
            Assert.IsTrue(dgvNhanVien.Displayed && dgvNhanVien.Enabled);
            Assert.IsTrue(btnOKTimKiem.Displayed && btnOKTimKiem.Enabled);
            Assert.IsTrue(btnHuyTimKiem.Displayed && btnHuyTimKiem.Enabled);
            Assert.IsTrue(btnDong.Displayed && btnDong.Enabled);
            Assert.AreEqual("", txtMaNV.Text);
            Assert.AreEqual("", txtTenNV.Text);
            Assert.AreEqual("", cbGioiTinh.Text);
            Assert.AreEqual("__/__/____", maskNamSinh.GetAttribute("Value.Value"));
            Assert.AreEqual("", txtDiaChi.Text);
            Assert.IsTrue(dgvNhanVien.FindElements(By.ClassName("DataItem")).Count <= 0);
        }
        



    }
}
