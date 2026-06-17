using QuanLyCuaHangGameDienTu;
using QuanLyCuaHangGameDienTu.View;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;




namespace UnitTestProject1
{
    public class connectwinappdrive
    {
        //private lớp con không truy cập được và từ bên ngoài, chỉ có thể truy cập trong lớp cha
        //protected lớp con truy cập được .
        private const string WinAppDriverURL = "http://127.0.0.1:4723";
        private static Uri endpoint = new Uri(WinAppDriverURL);
        private const string AppPath = "C:\\Users\\LOQ\\Desktop\\Nhóm11\\QuanLyCuaHangGameDienTu\\bin\\Debug\\QuanLyCuaHangGameDienTu.exe";
        protected static WindowsDriver<WindowsElement> driver;
        protected WindowsElement findEbyID(string id)
        {
            return driver.FindElementByAccessibilityId(id);
        }
        protected WindowsElement findEbyName(string name)
        {
            return driver.FindElementByName(name);
        }
        protected DefaultWait<WindowsDriver<WindowsElement>> Wait(int maxWaitSecond)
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
            var wait = Wait(10);
            wait.Until(d =>
            {
                var windows = d.FindElementsByClassName("#32770");
                return windows.Count > 0;
            });
            return driver.FindElementByClassName("#32770");
        }
        //Click nút Ok khi MessageBox được hiển thị
        protected void MessageBox_ClickOK(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnOk = MessageBox.FindElementByName("OK");
            btnOk.Click();
        }
        //Click nút Yes khi MessageBox được hiển thị
        protected void MessageBox_ClickYes(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnYes = MessageBox.FindElementByName("Yes");
            btnYes.Click();
        }
        //Click nút No khi MessageBox được hiển thị
        protected void MessageBox_ClickNo(string message)
        {
            var MessageBox = WaitMessageBox();
            var MessageText = MessageBox.FindElementByAccessibilityId("65535").Text;
            Assert.AreEqual(message, MessageText);
            var btnNo = MessageBox.FindElementByName("No");
            btnNo.Click();
        }
        protected void DieuHuongToiForm(string lblQuanly,string selectedradio ,string title,string datagridview)
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQuanli để Click
            findEbyID(lblQuanly).Click();
            //Chờ radio một form bất kì hiển thị và đổi tên hiển thị thành ứng với form
            wait.Until(d =>
            {
                var radio = findEbyID(selectedradio);
                return radio.Displayed && radio.Text.Equals(title);
            });
            //Click vào radio của một form
            findEbyID(selectedradio).Click();
            //Chờ form hiển thị thông qua datagridview
            wait.Until(d =>
            {
                return findEbyID(datagridview).Displayed;
            });
        }
        protected void DieuHuongToiForm1vaselectradio(string lblQuanly, string selectedradio, string title,string cbselected,string item)
        {
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Tìm lblQuanli để Click
            findEbyID(lblQuanly).Click();
            //Chờ radio một form bất kì hiển thị và đổi tên hiển thị thành ứng với form
            wait.Until(d =>
            {
                var radio = findEbyID(selectedradio);
                return radio.Displayed && radio.Text.Equals(title);
            });
            //Click vào radio của một form
            findEbyID(selectedradio).Click();
            //Chờ form hiển thị thông qua datagridview
            wait.Until(d =>
            {
                return findEbyID(cbselected).Displayed;
            });
            findEbyID(cbselected).Click();
            findEbyName(item).Click();
        }
        // Thực hiện các thao tác để bắt đầu chức năng Thêm
        protected void DieuHuongToiChucNangThem(string textboxMa)
        {
            //Click vào nút Thêm 
            findEbyID("btnThem").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ ô nhập  chuyển thành Enabled
            wait.Until(d =>
            {
                return findEbyID(textboxMa).Enabled;
            });
        }
        public static void  ConnectDriver()
        {
            //xử lí kết nối appium và cho khởi động ứng dụng
            var options = new AppiumOptions();
            options.AddAdditionalCapability("app", AppPath);
            options.AddAdditionalCapability("deviceName", "WindowsPC");
            //kết nối với winappdriver
            try
            {
                driver = new WindowsDriver<WindowsElement>(endpoint, options);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Assert.IsNotNull(driver, "Mở thất bại");
        }
        public string FindRowName(string maTinhTrang ,string titlesearch,string datagridview)
        {
            int rowIndex = 0;
            findEbyID(datagridview).Click();
            while (true)
            {
                string rowName = "Row " + rowIndex;
                string cellMaTinhTrang = titlesearch+ " " + rowName;
                var value = driver.FindElementByName(cellMaTinhTrang);
                if (value.GetAttribute("Value.Value").Equals(maTinhTrang))
                {
                    return cellMaTinhTrang;
                }
                rowIndex++;
                findEbyID(datagridview).SendKeys(Keys.ArrowDown);
            };
        }



    }
}