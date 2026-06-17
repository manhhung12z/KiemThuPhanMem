using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Internal;


namespace UnitTestProject1
{
    [TestClass]

    public class TestFormTocDo : ConnectWindAppDriver
    {
        [ClassInitialize]
        public static void Khoitao(TestContext context)
        {
            ConnectDriver();
        }
        //gan bien
        protected const string labelMenuID = "lblQuanLyMayTinh";
        protected const string radioID = "rdbXXX3";
        protected const string cbText = "Tốc độ";
        protected const string dgvId = "dgvTocDo";
        protected const string txtMaId = "txtMaTocDo";
        protected const string txtMaIdKt = "Mã tốc độ";
        protected const string txtTenId = "txtTenTocDo";
        protected const string txtTenIdKt = "Tên tốc độ";
        protected const string lblMaId = "lblMaTocDo";
        protected const string lblTenId = "lblTenTocDo";


        //Kiem Tra khi mo Form
        [TestMethod]
        public void FormTocDo_GiaoDienBanDau_HienThiThanhCong()
        {
            // Điều hướng tới form Ổ cứng
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);

            // Lấy các control
            var dgv = findEbyID(dgvId);
            var lblMa = findEbyID(lblMaId);
            var lblTen = findEbyID(lblTenId);
            var txtMa = findEbyID(txtMaId);
            var txtTen = findEbyID(txtTenId);
            var btnThem = findEbyID("btnThem");
            var btnSua = findEbyID("btnSua");
            var btnXoa = findEbyID("btnXoa");
            var btnLuu = findEbyID("btnLuu");
            var btnBoQua = findEbyID("btnBoQua");

            // Kiểm tra hiển thị
            Assert.IsTrue(dgv.Displayed, "DataGridView phải hiển thị");
            Assert.IsTrue(lblMa.Displayed, "Label Mã phải hiển thị");
            Assert.IsTrue(lblTen.Displayed, "Label Tên phải hiển thị");
            Assert.IsTrue(txtMa.Displayed, "Textbox Mã phải hiển thị");
            Assert.IsTrue(txtTen.Displayed, "Textbox Tên phải hiển thị");
            Assert.IsTrue(btnThem.Displayed);
            Assert.IsTrue(btnSua.Displayed);
            Assert.IsTrue(btnXoa.Displayed);
            Assert.IsTrue(btnLuu.Displayed);
            Assert.IsTrue(btnBoQua.Displayed);
            // Kiểm tra enabled/disabled
            Assert.IsTrue(dgv.Enabled);
            Assert.IsTrue(txtTen.Enabled);
            Assert.IsTrue(btnThem.Enabled);
            Assert.IsTrue(btnSua.Enabled);
            Assert.IsTrue(btnXoa.Enabled);
            Assert.IsFalse(btnLuu.Enabled);
            Assert.IsFalse(btnBoQua.Enabled);
            // Kiểm tra Text 
            Assert.AreEqual(txtMaIdKt, lblMa.Text, "Text label Mã không đúng");
            Assert.AreEqual(txtTenIdKt, lblTen.Text, "Text label Tên không đúng");
            Assert.AreEqual("", txtMa.Text);
            Assert.AreEqual("", txtTen.Text);
            Assert.AreEqual("Thêm", btnThem.Text);
            Assert.AreEqual("Sửa", btnSua.Text);
            Assert.AreEqual("Xóa", btnXoa.Text);
            Assert.AreEqual("Lưu", btnLuu.Text);
            Assert.AreEqual("Bỏ qua", btnBoQua.Text);
        }
        //   --THÊM--
        [TestMethod]
        public void TestThemThanhCong()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("T01");
            findEbyID(txtTenId).SendKeys("Ten_T01");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
        }
        [TestMethod]
        public void TestThemThatBai_DeTrong()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("");
            findEbyID(txtTenId).SendKeys("");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập mã tốc độ");
        }
        [TestMethod]
        public void TestThemThatBai_DeTrong_Ma()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("");
            findEbyID(txtTenId).SendKeys("Ten_T02");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập mã tốc độ");
        }
        [TestMethod]
        public void TestThemThatBai_DeTrong_Ten()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("T03");
            findEbyID(txtTenId).SendKeys("");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Bạn chưa nhập tên tốc độ");
        }
        [TestMethod]
        public void TestThemTrungMa()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("T04");
            findEbyID(txtTenId).SendKeys("Ten_T04");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            var wait = Wait(5);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("T04");
            findEbyID(txtTenId).SendKeys("Ten_T04");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Mã tốc độ đã tồn tại!");
        }
        [TestMethod]
        public void TestThemBoQua()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            DieuHuongToiChucNangThem(txtMaId);
            findEbyID(txtMaId).SendKeys("T05");
            findEbyID(txtTenId).SendKeys("Ten_T05");
            findEbyID("btnBoQua").Click();


        }

        //    --SỬA--
        [TestMethod]
        public void TestSuaThanhCong()
        {
            // Chuẩn bị dữ liệu
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            findEbyID("btnThem").Click();
            findEbyID(txtMaId).SendKeys("SU01");
            findEbyID(txtTenId).SendKeys("Ten_SU01");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            // Chọn dòng
            ClickRowByValue(dgvId, "SU01");
            // Sửa
            findEbyID(txtTenId).Clear();
            findEbyID(txtTenId).SendKeys("Ten_DaSua");
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Sửa thành công");
        }
        [TestMethod]
        public void TestSua_ThieuTen()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            findEbyID("btnThem").Click();
            findEbyID(txtMaId).SendKeys("SU02");
            findEbyID(txtTenId).SendKeys("ABC");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");

            ClickRowByValue(dgvId, "SU02");

            findEbyID(txtTenId).Clear();
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Vui lòng nhập tên tốc độ");
        }
        [TestMethod]
        public void TestSua_KhongBamDong()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            findEbyID("btnSua").Click();
            MessageBox_ClickOK("Hãy chọn 1 hàng để sửa");
        }

        //      --XÓA--

        [TestMethod]
        public void TestXoaThanhCong_Yes()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);

            findEbyID("btnThem").Click();
            findEbyID(txtMaId).SendKeys("XO01");
            findEbyID(txtTenId).SendKeys("Ten_XO01");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            ClickRowByValue(dgvId, "XO01");
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tốc độ có mã XO01");
            MessageBox_ClickOK("Xóa thành công");
        }
        [TestMethod]
        public void TestXoaThanhCong_No()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);

            findEbyID("btnThem").Click();
            findEbyID(txtMaId).SendKeys("XO02");
            findEbyID(txtTenId).SendKeys("Ten_XO02");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");
            ClickRowByValue(dgvId, "XO02");
            findEbyID("btnXoa").Click();
            MessageBox_ClickNo("Bạn có chắc chắn muốn xóa tốc độ có mã XO02");
        }

        [TestMethod]
        public void TestXoa_KhongChon()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            findEbyID("btnXoa").Click();
            MessageBox_ClickOK("Vui lòng chọn mục cần xóa");
        }
        [TestMethod]
        public void TestXoa_CoDinh_KhongDuocXoa()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            ClickRowByValue(dgvId, "TD01");
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tốc độ có mã TD01");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");

            ClickRowByValue(dgvId, "TD02");
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tốc độ có mã TD02");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");

            ClickRowByValue(dgvId, "TD03");
            findEbyID("btnXoa").Click();
            MessageBox_ClickYes("Bạn có chắc chắn muốn xóa tốc độ có mã TD03");
            MessageBox_ClickOK("Dữ liệu đang được sử dụng, không thể xóa...");


        }
        // Kiểm tra click bảng
        [TestMethod]
        public void TestClickDGV_LoadDataLenTextbox()
        {
            DieuHuongToiFormChonThietBiMayTinh(labelMenuID, radioID, cbText, dgvId);
            findEbyID("btnThem").Click();
            findEbyID(txtMaId).SendKeys("DG01");
            findEbyID(txtTenId).SendKeys("Ten_DG01");
            findEbyID("btnLuu").Click();
            MessageBox_ClickOK("Thêm thành công");

            ClickRowByValue(dgvId, "DG01");

            Assert.AreEqual("DG01", findEbyID(txtMaId).Text);
            Assert.AreEqual("Ten_DG01", findEbyID(txtTenId).Text);
        }
    }
}
