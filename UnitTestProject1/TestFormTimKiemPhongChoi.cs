using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Windows;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.UI;

namespace UnitTestProject1
{
    [TestClass]
    public class TestFormTimKiemPhongChoi : ConnectWindAppDriver
    {
        [ClassInitialize]
        public static void Khoitao(TestContext context)
        {
            ConnectDriver();
        }
        //gan bien
        protected const string dgvId = "dgvPhongChoi";
        public string FindRowNameByID(string Row, string dgvId, string ma)
        {
            int rowIndex = 0;
            findEbyID(dgvId).Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMa = Row + rowName;
                var value = driver.FindElementByName(cellMa);
                if (value.GetAttribute("Value.Value").Equals(ma))
                {
                    return rowName;
                }
                rowIndex++;
                findEbyID(dgvId).SendKeys(Keys.ArrowDown); //xuống dòng
            };
        }
        //Kiem Tra khi mo Form
        [TestMethod]
        public void FormTKPC_GiaoDienBanDau_HienThiThanhCong()
        {
            // Điều hướng tới form Ổ cứng
            DieuHuongToiFormTimKiemPhongChoi();

            // Lấy các control
            var dgv = findEbyID(dgvId);
            var lblMaPhong = findEbyID("lblMaPhong");
            var lblTenPhong = findEbyID("lblTenPhong");
            var lblSoMay = findEbyID("lblSoMay");
            var lblLoaiPhong = findEbyID("lblLoaiPhong");
            var lblDonGiaThueGio = findEbyID("lblDonGiaThueGio");
            var txtMaPhong = findEbyID("txtMaPhong");
            var txtTenPhong = findEbyID("txtTenPhong");
            var txtSoMay = findEbyID("txtSoMay");
            var txtLoaiPhong = findEbyID("txtLoaiPhong");
            var txtDonGiaThueGio = findEbyID("txtDonGiaThueGio");  
            var btnTimKiem = findEbyID("btnTimKiem");
            var btnHuyTimKiem = findEbyID("btnHuyTimKiem");
            var btnDong = findEbyID("btnDong");
            // Kiểm tra hiển thị controls
            Assert.IsTrue(dgv.Displayed, "DataGridView phải hiển thị");

            Assert.IsTrue(lblMaPhong.Displayed, "Label Mã phòng phải hiển thị");
            Assert.IsTrue(lblTenPhong.Displayed, "Label Tên phòng phải hiển thị");
            Assert.IsTrue(lblSoMay.Displayed, "Label Số máy phải hiển thị");
            Assert.IsTrue(lblLoaiPhong.Displayed, "Label Loại phòng phải hiển thị");
            Assert.IsTrue(lblDonGiaThueGio.Displayed, "Label Đơn giá thuê giờ phải hiển thị");

            Assert.IsTrue(txtMaPhong.Displayed, "Textbox Mã phòng phải hiển thị");
            Assert.IsTrue(txtTenPhong.Displayed, "Textbox Tên phòng phải hiển thị");
            Assert.IsTrue(txtSoMay.Displayed, "Textbox Số máy phải hiển thị");
            Assert.IsTrue(txtLoaiPhong.Displayed, "Textbox Loại phòng phải hiển thị");
            Assert.IsTrue(txtDonGiaThueGio.Displayed, "Textbox Đơn giá phải hiển thị");

            Assert.IsTrue(btnTimKiem.Displayed, "Nút Tìm kiếm phải hiển thị");
            Assert.IsTrue(btnHuyTimKiem.Displayed, "Nút Hủy tìm kiếm phải hiển thị");
            Assert.IsTrue(btnDong.Displayed, "Nút Đóng phải hiển thị");

            // Kiểm tra Enabled / Disabled
            Assert.IsTrue(dgv.Enabled);
            Assert.IsTrue(txtMaPhong.Enabled);
            Assert.IsTrue(txtTenPhong.Enabled);
            Assert.IsTrue(txtSoMay.Enabled);
            Assert.IsTrue(txtLoaiPhong.Enabled);
            Assert.IsTrue(txtDonGiaThueGio.Enabled);

            Assert.IsTrue(btnTimKiem.Enabled);
            Assert.IsTrue(btnHuyTimKiem.Enabled);
            Assert.IsTrue(btnDong.Enabled);

            // Kiểm tra Text
            Assert.AreEqual("Mã phòng", lblMaPhong.Text);
            Assert.AreEqual("Tên phòng", lblTenPhong.Text);
            Assert.AreEqual("Số máy", lblSoMay.Text);
            Assert.AreEqual("Loại phòng", lblLoaiPhong.Text);
            Assert.AreEqual("Đơn giá thuê giờ", lblDonGiaThueGio.Text);

            Assert.AreEqual("", txtMaPhong.Text);
            Assert.AreEqual("", txtTenPhong.Text);
            Assert.AreEqual("", txtSoMay.Text);
            Assert.AreEqual("", txtLoaiPhong.Text);
            Assert.AreEqual("", txtDonGiaThueGio.Text);

            Assert.AreEqual("Tìm kiếm", btnTimKiem.Text);
            Assert.AreEqual("Hủy tìm kiếm", btnHuyTimKiem.Text);
            Assert.AreEqual("Đóng", btnDong.Text);
            var wait = Wait(2);
            findEbyID("btnDong").Click();

        }
        //Test 
        [TestMethod]
        public void TestThoat()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("btnDong").Click();
        }
        [TestMethod]
        public void TestTimKiemThanhCong_Full()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("txtMaPhong").SendKeys("P01");
            findEbyID("txtTenPhong").SendKeys("Phòng 1");
            findEbyID("txtLoaiPhong").SendKeys("Phòng thường");
            findEbyID("txtSoMay").SendKeys("8");
            findEbyID("txtDonGiaThueGio").SendKeys("8000");
            findEbyID("btnTimKiem").Click();
            var wait = Wait(2);
            findEbyID("btnDong").Click();

        }
        [TestMethod]
        public void TestTimKiemThanhCong_KhongFull()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("txtLoaiPhong").SendKeys("Phòng");
            findEbyID("btnTimKiem").Click();
            var wait = Wait(2);
            findEbyID("btnDong").Click();
        }
        [TestMethod]
        public void TestTimKiemThatBai_SaiDuLieu()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("txtLoaiPhong").SendKeys("Phòng Test");
            findEbyID("btnTimKiem").Click();
            MessageBox_ClickOK("Không tìm thấy dữ liệu nào phù hợp với điều kiện tìm kiếm");
            var wait = Wait(2);
            findEbyID("btnDong").Click();
        }
        [TestMethod]
        public void TestHuyTimKiem()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("txtMaPhong").SendKeys("P01");
            findEbyID("txtTenPhong").SendKeys("Phòng 1");
            findEbyID("txtLoaiPhong").SendKeys("Phòng thường");
            findEbyID("txtSoMay").SendKeys("8");
            findEbyID("txtDonGiaThueGio").SendKeys("8000");
            findEbyID("btnTimKiem").Click();
            var wait = Wait(2);
            findEbyID("btnHuyTimKiem").Click();
            wait = Wait(1);
            findEbyID("btnDong").Click();
        }

        [TestMethod]
        public void TestTimKiemThatBai_Trong()
        {
            DieuHuongToiFormTimKiemPhongChoi();
            findEbyID("txtMaPhong").SendKeys("");
            findEbyID("txtTenPhong").SendKeys("");
            findEbyID("txtLoaiPhong").SendKeys("");
            findEbyID("txtSoMay").SendKeys("");
            findEbyID("txtDonGiaThueGio").SendKeys("");
            findEbyID("btnTimKiem").Click();
            MessageBox_ClickOK("Chưa nhập dữ liệu tìm kiếm");
            var wait = Wait(1);
            findEbyID("btnDong").Click();
        }
    }
}
