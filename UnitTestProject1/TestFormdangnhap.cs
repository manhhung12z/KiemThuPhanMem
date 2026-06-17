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
    public class TestFormdangnhap: connectwinappdrive
    {
        [ClassInitialize]
        public static void Khoitaoform(TestContext context)
        {
            ConnectDriver();
        }
        [TestMethod]
        public void TestGiaoDienhienthiBanDau()
        {
            Assert.IsTrue(findEbyID("txtTaiKhoan").Displayed);
            Assert.IsTrue(findEbyID("txtMatKhau").Displayed);
            Assert.IsTrue(findEbyID("txtTaiKhoan").Enabled);
            Assert.IsTrue(findEbyID("txtMatKhau").Enabled);
            Assert.IsTrue(findEbyID("btnDangNhap").Displayed);
            Assert.IsTrue(findEbyID("btnQuenMatKhau").Displayed);

        }

        [TestMethod]
        public void TestDangNhapThanhCong()
        {
            findEbyID("txtTaiKhoan").SendKeys("admin");
            findEbyID("txtMatKhau").SendKeys("admin123");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Đăng nhập thành công!");
         }
        [TestMethod]
        public void TestDangNhapThatBai_detrong()
        {
            findEbyID("txtTaiKhoan").SendKeys("");
            findEbyID("txtMatKhau").SendKeys("");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Sai tài khoản hoặc mật khẩu!");
        }
        [TestMethod]
        public void TestDangNhapThatBai_detrong_txtTaiKhoan()
        {
            findEbyID("txtTaiKhoan").SendKeys("");
            findEbyID("txtMatKhau").SendKeys("admin123");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Sai tài khoản hoặc mật khẩu!");
        }
        [TestMethod]
        public void TestDangNhapThatBai_detrong_txtmatkhau()
        {
            findEbyID("txtTaiKhoan").SendKeys("admin");
            findEbyID("txtMatKhau").SendKeys("");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Sai tài khoản hoặc mật khẩu!");
        }
        [TestMethod]
        public void TestDangNhapThatBai_()
        {
            findEbyID("txtTaiKhoan").SendKeys("user");
            findEbyID("txtMatKhau").SendKeys("wrongpassword");
            findEbyID("btnDangNhap").Click();
            MessageBox_ClickOK("Sai tài khoản hoặc mật khẩu!");
        }
        [TestMethod]
        public void testQuenMatKhau()
        {

            var el = findEbyID("btnQuenMatKhau");

            var actions = new OpenQA.Selenium.Interactions.Actions(driver);

            // Move đến giữa của element và click
            actions.MoveToElement(el, el.Size.Width / 2, el.Size.Height / 2)
                   .Click()
                   .Perform();
            var wait = Wait(10);
            wait.Until(d =>
            {
                
                return findEbyID("frmQuenMatKhau").Displayed;
            });
            findEbyID("txtTaiKhoan1").SendKeys("user");
            findEbyName("Lấy Lại Mật Khẩu").Click();
            wait.Until(d =>
            {
                return findEbyID("lbKetQua").Displayed;
            });
            var ketqua = findEbyID("lbKetQua").Text;
            Assert.AreEqual("Kết Quả:Tài Khoản của bạn không tồn tại", ketqua);
        }
        [TestMethod]
        public void testQuenMatKhau_detrong()
        {

            var el = findEbyID("btnQuenMatKhau");

            var actions = new OpenQA.Selenium.Interactions.Actions(driver);

            // Move đến giữa của element và click
            actions.MoveToElement(el, el.Size.Width / 2, el.Size.Height / 2)
                   .Click()
                   .Perform();
            var wait = Wait(10);
            wait.Until(d =>
            {

                return findEbyID("frmQuenMatKhau").Displayed;
            });
            findEbyID("txtTaiKhoan1").SendKeys("");
            findEbyName("Lấy Lại Mật Khẩu").Click();
            wait.Until(d =>
            {
                return findEbyID("lbKetQua").Displayed;
            });
            var ketqua = findEbyID("lbKetQua").Text;
            Assert.AreEqual("Kết Quả:Tài Khoản của bạn không tồn tại", ketqua);
        }
        [TestMethod]
        public void testQuenMatKhau_Thanh_cong()
        {

            var el = findEbyID("btnQuenMatKhau");

            var actions = new OpenQA.Selenium.Interactions.Actions(driver);

            // Move đến giữa của element và click
            actions.MoveToElement(el, el.Size.Width / 2, el.Size.Height / 2)
                   .Click()
                   .Perform();
            var wait = Wait(10);
            wait.Until(d =>
            {

                return findEbyID("frmQuenMatKhau").Displayed;
            });
            findEbyID("txtTaiKhoan1").SendKeys("admin");
            findEbyName("Lấy Lại Mật Khẩu").Click();
            wait.Until(d =>
            {
                return findEbyID("lbKetQua").Displayed;
            });
            var ketqua = findEbyID("lbKetQua").Text;
            Assert.AreNotEqual("Kết Quả:Tài Khoản của bạn không tồn tại", ketqua);
        }


    }
}
