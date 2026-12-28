using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumPOMTestFramework.Page;

namespace SeleniumPOMTestFramework.Tests
{
    public class LoginTests : BaseTests
    {
        [Test]
        public void ValidUser_CanLogIn()
        {
            var loginPage = new LoginPage( _driver);
            loginPage.EnterCredentials("standard_user", "secret_sauce");
            loginPage.ClickLoginBtn();
            Assert.That(
               _driver.Url,
               Does.Contain("/inventory.html")
            );
        }

        [Test]
        public void InvalidPassword_CannotLogIn()
        {
            var loginPage = new LoginPage( _driver);
            loginPage.EnterCredentials("error_user", "wrong_password");
            loginPage.ClickLoginBtn();

            string actualError = loginPage.GetErrorMessage();

            Assert.That(
            actualError,
            Does.Contain("Epic sadface: Username and password do not match any user in this service")
            );
        }

        [Test]
        public void LockedOutUser_CannotLogIn()
        {
            var loginPage = new LoginPage( _driver);
            loginPage.EnterCredentials("locked_out_user", "secret_sauce");
            loginPage.ClickLoginBtn();
            
            string actualError = loginPage.GetErrorMessage();
            
            Assert.That(
                actualError,
                Is.EqualTo("Epic sadface: Sorry, this user has been locked out.")
                );
        }

        [Test]
        public void EmptyUsername_CannotLogIn() 
        {
            var loginPage = new LoginPage(_driver);
            loginPage.EnterCredentials("", "secret_sauce");
            loginPage.ClickLoginBtn();

            string actualError = loginPage.GetErrorMessage();

            Assert.That(
                actualError,
                Does.Contain("Username is required")
                );
        }

        [Test]
        public void EmptyPassword_CannotLogIn()
        {
            var loginPage = new LoginPage(_driver);
            loginPage.EnterCredentials("standard_user", "");
            loginPage.ClickLoginBtn();

            string actualError = loginPage.GetErrorMessage();

            Assert.That(
                actualError,
                Is.EqualTo("Epic sadface: Password is required")
                );
        }


        


    }
}
