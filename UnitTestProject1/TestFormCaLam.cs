using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;


namespace UnitTestProject1
{
    [TestClass]
    public class TestFormCaLam: connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {

            ConnectDriver();

        }
        [TestMethod]
        public void FormcaLam_Giaodienbandau()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            var txtMaCa = findEbyID("txtMaCa");
            Assert.IsFalse(txtMaCa.GetAttribute("IsReadOnly") == "False" && !findEbyID("txtMaCa").Displayed);
            Assert.IsTrue(findEbyID("txtTenCa").Enabled && findEbyID("txtTenCa").Displayed);
            Assert.IsTrue(findEbyID("dtpThoiGian").Enabled && findEbyID("dtpThoiGian").Displayed);
            Assert.AreEqual("", findEbyID("txtMaCa").Text);
            Assert.AreEqual("", findEbyID("txtTenCa").Text);
            var dtp = findEbyID("dtpThoiGian");
            var value = dtp.GetAttribute("Name");
            var expected = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            Assert.AreEqual(expected, value);
            Assert.IsTrue(findEbyID("btnThem").Enabled);
            Assert.IsTrue(findEbyID("btnSua").Enabled);
            Assert.IsTrue(findEbyID("btnXoa").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
        }
        [TestMethod]
        public void testChucnangthem()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            findEbyName(FindRowName("CA01", "Mã Ca Làm", "dgvCaLam")).Click();
            DieuHuongToiChucNangThem("txtTenCa");
            Assert.AreEqual("", findEbyID("txtMaCa").Text);
            Assert.AreEqual("", findEbyID("txtTenCa").Text);
            var value = dtp.GetAttribute("Name");
            Assert.IsFalse(findEbyID("txtMaCa").GetAttribute("IsReadOnly") == "true" && !findEbyID("txtMaCa").Displayed);
            Assert.AreEqual("01/01/1753 00:00", value);
            Assert.IsTrue(findEbyID("btnThem").Enabled);
            Assert.IsTrue(!findEbyID("btnSua").Enabled);
            Assert.IsTrue(!findEbyID("btnXoa").Enabled);
            Assert.IsTrue(findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(findEbyID("btnLuu").Enabled);
        }
        [TestMethod]
        public void testchucnangthoatthem()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("CA01");
            findEbyID("txtTenCa").SendKeys("Ca Sáng");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("7" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10"); 
            findEbyID("btnBoQua").Click();
            Assert.AreEqual("", findEbyID("txtMaCa").Text);
            Assert.AreEqual("", findEbyID("txtTenCa").Text);
            Assert.IsFalse(findEbyID("txtMaCa").GetAttribute("IsReadOnly") == "False" && !findEbyID("txtMaCa").Displayed);
            var value = dtp.GetAttribute("Name");
            Assert.AreEqual("01/01/1753 00:00", value);
            Assert.IsTrue(findEbyID("btnThem").Enabled);
            Assert.IsTrue(findEbyID("btnSua").Enabled);
            Assert.IsTrue(findEbyID("btnXoa").Enabled);
            Assert.IsTrue(!findEbyID("btnBoQua").Enabled);
            Assert.IsTrue(!findEbyID("btnLuu").Enabled);

        }

        [TestMethod]
        public void testChucnangthemthanhcong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("CA03");
            findEbyID("txtTenCa").SendKeys("Ca Chiều");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("17" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            var dgvNhanVien = findEbyID("dgvCaLam");
            var rows = FindRowName("CA03", "Mã Ca Làm", "dgvCaLam");
            Assert.IsNotNull(rows);
        }
        [TestMethod]
        public void testChucnangthemthatbaimacadatrung()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("CA01");
            findEbyID("txtTenCa").SendKeys("Ca Chiều");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("17" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mã ca đã tồn tại");
        }
        [TestMethod]
        public void testChucnangthemthatbaidetrongma()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("");
            findEbyID("txtTenCa").SendKeys("Ca Chiều");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("17" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập mã ca");
        }
        [TestMethod]
        public void testChucnangthemthatbaidetrongtenca()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("CA05");
            findEbyID("txtTenCa").SendKeys("");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("17" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Tên ca không được để trống");
        }
        [TestMethod]
        public void testChucnangthemTenCaLamNhapso()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            DieuHuongToiChucNangThem("txtTenCa");
            findEbyID("txtMaCa").SendKeys("CA05");
            findEbyID("txtTenCa").SendKeys("123344343");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("05" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("12" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2025" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("17" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("10");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Hiển thị Thông Báo vui lòng nhập đúng định dạng tên và không phải là số .");
        }
        [TestMethod]
        public void testChucnangsuathanhcong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA02", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("txtTenCa").SendKeys("Ca chiều");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("10" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("11" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2024" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("15" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("30");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void testChucnangsuakhongdungvsten()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA02", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("txtTenCa").SendKeys("1234");
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("10" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("11" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2024" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("15" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("30");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void testChucnangsuathapbaidetrongtenca()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA02", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("txtTenCa").Clear();
            var dtp = findEbyID("dtpThoiGian");
            // Di chuyển con trỏ về ô ngày
            dtp.SendKeys(Keys.Home);
            // Nhập Ngày (DD)
            dtp.SendKeys("10" + Keys.Right);
            // Nhập Tháng (MM)
            dtp.SendKeys("11" + Keys.Right);
            // Nhập Năm (YYYY)
            dtp.SendKeys("2024" + Keys.Right);
            // Nhập Giờ (HH)
            dtp.SendKeys("15" + Keys.Right);
            // Nhập Phút (MM)
            dtp.SendKeys("30");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("tên ca không được để trống");
        }

            [TestMethod]
        public void testChucnangsuathapbai()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("bạn chưa nhập mã ca");
        }
        [TestMethod]
        public void testChucnangXoathanhcong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA05", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("xoá thành công");
        }
        [TestMethod]
        public void testChucnangXoathatbai_hiendangsudung()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA02", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");
        }
        [TestMethod]
        public void testChucnangchuaxacnhanxoa()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Thông tin ca làm");
            findEbyName(FindRowName("CA02", "Mã Ca Làm", "dgvCaLam")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");
        }

    }
}
