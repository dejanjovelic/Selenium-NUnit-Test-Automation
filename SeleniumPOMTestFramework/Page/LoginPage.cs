using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Text;

namespace SeleniumPOMTestFramework.Page
{
    public class LoginPage : BasePage
    {
        private readonly By _usernameInput = By.Id("user-name");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginBtn = By.Id("login-button");
        private readonly By _errorMessage = By.ClassName("error-message-container");

        public LoginPage(IWebDriver driver): base(driver) { }

        public void ClickLoginBtn() 
        {
            Click(_loginBtn);
        }

        public void EnterCredentials(string username, string password) 
        {
            Type(_usernameInput, username);
            Type(_passwordInput, password);
        }

        public string GetErrorMessage() 
        {
            return WaitAndFind(_errorMessage).Text;
        }

        public bool IsErrorDisplayed() 
        {
            return WaitAndFind(_errorMessage).Displayed;
        }

    }
}
