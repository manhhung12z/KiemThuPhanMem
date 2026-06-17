using QuanLyCuaHangGameDienTu;
using QuanLyCuaHangGameDienTu.View;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium.Support.UI;
using System.Linq;
using OpenQA.Selenium;

namespace UnitTestProject1
{
    public class ConnectWindAppDriver
    {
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
        // Thực hiện các thao tác để bắt đầu chức năng Thêm
        protected void DieuHuongToiChucNangThem(string textboxMa)
        {
            //Click vào nút Thêm 
            findEbyID("btnThem").Click();
            //Đặt thời gian chờ 
            var wait = Wait(5);
            //Chờ ô nhập mã tình trạng chuyển thành Enabled
            wait.Until(d =>
            {
                return findEbyID(textboxMa).Enabled;
            });
        }
        public void ClickRowByValue(string gridId, string value)
        {
            // Lấy control DataGridView theo ID truyền vào
            WindowsElement grid = findEbyID(gridId);

            // Lấy tất cả phần tử con có text
            var candidates = grid.FindElementsByXPath(".//*")
                                 .Where(e => !string.IsNullOrEmpty(e.Text))
                                 .ToList();

            foreach (var el in candidates)
            {
                if (el.Text.Trim().Equals(value, StringComparison.OrdinalIgnoreCase))
                {
                    el.Click();
                    Wait(1);
                    return;
                }
            }

            throw new Exception($"Không tìm thấy giá trị '{value}' trong DataGridView '{gridId}'");
        }



        public void DieuHuongToiFormChonThietBiMayTinh(
    string labelMenuId,       
    string radioId,           
    string cbText,        
    string dgvId) 
        {
            var wait = Wait(5);
            findEbyID(labelMenuId).Click();
            // Chờ radio hiển thị đúng text
            wait.Until(d =>
            {
                var radio = findEbyID(radioId);
                return radio.Displayed && radio.Text.Equals("Thiết bị máy tính");
            });
            // Click radio
            findEbyID(radioId).Click();
            wait.Until(d =>
            {
                var cb = findEbyID("cbChonThietBi");
                return cb.Displayed;
            });
            findEbyID("cbChonThietBi").Click();
            wait = Wait(5); 
            findEbyName(cbText).Click();


            wait.Until(d => findEbyID(dgvId).Displayed);
        }
        public void DieuHuongToiFormQuanLyThueMay(
    string labelMenuId,
    string radioId,
    string dgvId)
        {
            var wait = Wait(5);
            findEbyID(labelMenuId).Click();
            // Chờ radio hiển thị đúng text
            wait.Until(d =>
            {
                var radio = findEbyID(radioId);
                return radio.Displayed && radio.Text.Equals("Khách hàng");
            });
            // Click radio
            findEbyID(radioId).Click();
            wait = Wait(5);
            wait.Until(d => findEbyID(dgvId).Displayed);
        }
        public void DieuHuongToiFormTimKiemPhongChoi()
        {
            var wait = Wait(5);
            findEbyID("lblQuanLyPhongChoi").Click();
            // Chờ radio hiển thị đúng text
            wait.Until(d =>
            {
                var btn = findEbyID("btnTimKiem");
                return btn.Displayed;
            });
            // Click radio
            findEbyID("btnTimKiem").Click();
            wait = Wait(5);
            wait.Until(d => findEbyID("dgvPhongChoi").Displayed);
        }
        public static void ConnectDriver()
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




    }
}
