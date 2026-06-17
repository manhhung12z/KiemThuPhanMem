using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormChiTietCaLam : connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {
            ConnectDriver();

        }
        [TestMethod]
        public void TestGiaoDienhienthiBanDau()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            Assert.IsFalse(findEbyID("cbMaCaLam").Enabled);
            Assert.IsTrue(findEbyID("cbMaCaLam").Displayed);
            Assert.IsFalse(findEbyID("cbMaNV").Enabled);
            Assert.IsTrue(findEbyID("cbMaNV").Displayed);
            Assert.IsTrue(findEbyID("btnThem").Enabled && findEbyID("btnThem").Displayed);
            Assert.IsTrue(findEbyID("btnXoa").Enabled && findEbyID("btnXoa").Displayed);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
        }
        [TestMethod]
        public void TestChucNangThem()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyName(FindRowName("NV00", "Mã Ca Làm", "dgvChiTietCaLam")).Click();
            findEbyID("btnThem").Click();
            Assert.IsTrue(findEbyID("cbMaCaLam").Enabled);
            Assert.IsTrue(findEbyID("cbMaNV").Enabled);
            Assert.IsTrue(findEbyID("btnLuu").Enabled);
            Assert.IsTrue(findEbyID("btnBoQua").Enabled);
            Assert.IsFalse(findEbyID("btnXoa").Enabled);
            Assert.AreEqual("", findEbyID("cbMaCaLam").Text);
            Assert.AreEqual("", findEbyID("cbMaNV").Text);
        }

        [TestMethod]
        public void TestChucNangThoatThem()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyName(FindRowName("NV00", "Mã Ca Làm", "dgvChiTietCaLam")).Click();
            findEbyID("btnThem").Click();
            findEbyID("cbMaCaLam").Click();
            findEbyName("CA01").Click();
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnBoQua").Click();
            Assert.IsFalse(findEbyID("cbMaCaLam").Enabled);
            Assert.IsFalse(findEbyID("cbMaNV").Enabled);
            Assert.IsTrue(findEbyID("btnThem").Enabled && findEbyID("btnThem").Displayed);
            Assert.IsTrue(findEbyID("btnXoa").Enabled && findEbyID("btnXoa").Displayed);
            Assert.IsFalse(findEbyID("btnLuu").Enabled);
            Assert.IsFalse(findEbyID("btnBoQua").Enabled);
            Assert.AreEqual("", findEbyID("cbMaCaLam").Text);
            Assert.AreEqual("", findEbyID("cbMaNV").Text);
        }
        [TestMethod]
        public void TestChucNangThemthanhcong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnThem").Click();

            findEbyID("cbMaCaLam").Click();
            findEbyName("CA02").Click();
            findEbyID("cbMaNV").Click();
            findEbyName("NV02").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
        }
        [TestMethod]
        public void TestChucNangThemmadatrungvatendatrung()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnThem").Click();
            findEbyID("cbMaCaLam").Click();
            findEbyName("CA01").Click();
            findEbyID("cbMaNV").Click();
            findEbyName("NV01").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mã ca làm và mã nhân viên đã tồn tại");
        }
        [TestMethod]
        public void TestChucNangThemdetrongmanhanvien()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnThem").Click();
            findEbyID("cbMaCaLam").Click();
            findEbyName("CA01").Click();
            findEbyID("cbMaNV").Click();
            findEbyID("cbMaNV").SendKeys(Keys.Control + "a");
            findEbyID("cbMaNV").SendKeys(Keys.Delete);
            findEbyID("cbMaCaLam").SendKeys(Keys.Tab);
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Vui lòng chọn đầy đủ thông tin.");
        }
        [TestMethod]
        public void TestChucNangThemdetrongmacalam()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnThem").Click();
            findEbyID("cbMaCaLam").Click();
            findEbyID("cbMaCaLam").SendKeys(Keys.Control + "a");
            findEbyID("cbMaCaLam").SendKeys(Keys.Delete);
            findEbyID("cbMaCaLam").SendKeys(Keys.Tab);
            findEbyID("cbMaNV").Click();
            findEbyName("NV00").Click();
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Vui lòng chọn đầy đủ thông tin.");
        }
        [TestMethod]
        public void TestChucNangThemdetrong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnThem").Click();
            findEbyID("cbMaCaLam").Click();
            findEbyID("cbMaCaLam").SendKeys(Keys.Control + "a");
            findEbyID("cbMaCaLam").SendKeys(Keys.Delete);
            findEbyID("cbMaCaLam").SendKeys(Keys.Tab);
            findEbyID("cbMaNV").Click();
            findEbyID("cbMaNV").SendKeys(Keys.Tab);
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Vui lòng chọn đầy đủ thông tin.");
        }
        [TestMethod]
        public void TestChucNangXoathanhcong()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyName(FindRowName("NV02", "Mã Ca Làm", "dgvChiTietCaLam")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa bản ghi này?");
            MessageBox_ClickOK("Xoá thành công");
        }
        [TestMethod]
        public void TestChucNangxacnhankoXoa()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyName(FindRowName("NV02", "Mã Ca Làm", "dgvChiTietCaLam")).Click();
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");
        }
        [TestMethod]
        public void TestChucNangkhongclickdulieucanxoa()
        {
            DieuHuongToiForm1vaselectradio("lblQuanLyNhanVien", "rdbXXX2", "Ca làm", "cbChonTT", "Chi tiết ca làm");
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa bản ghi này?");
        }
    }
}
