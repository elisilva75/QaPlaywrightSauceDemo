using NUnit.Framework;
using QaPlaywrightSauceDemo.Config;
using QaPlaywrightSauceDemo.Pages;
using QaPlaywrightSauceDemo.Support;

namespace QaPlaywrightSauceDemo.Tests
{
    [TestFixture]
    [Category("Login")]
    public class LoginTests : BaseTest
    {
        private LoginPage? _loginPage;
        private InventoryPage? _inventoryPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(_page!);
            _inventoryPage = new InventoryPage(_page!);
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar login com credenciais válidas")]
        public async Task Login_ComCredenciaisValidas_DeveSerBemSucedido()
        {
            // Act
            await _loginPage!.LoginAsync(
                TestConfiguration.StandardUser, 
                TestConfiguration.Password
            );

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _inventoryPage!.IsPageLoadedAsync(), Is.True,
                    "Página de produtos deveria estar visível após login");
                
                Assert.That(await _inventoryPage.GetTitleAsync(), Is.EqualTo("Products"),
                    "Título da página deveria ser 'Products'");
                
                Assert.That(_page!.Url, Does.Contain("inventory.html"),
                    "URL deveria conter 'inventory.html'");
            });
        }

        [Test]
        [Category("Negative")]
        [Description("Validar login com senha inválida")]
        public async Task Login_ComSenhaInvalida_DeveExibirErro()
        {
            // Act
            await _loginPage!.LoginAsync(
                TestConfiguration.StandardUser, 
                "senha_incorreta"
            );

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _loginPage.IsErrorMessageVisibleAsync(), Is.True,
                    "Mensagem de erro deveria estar visível");
                
                var errorMessage = await _loginPage.GetErrorMessageAsync();
                Assert.That(errorMessage, Does.Contain("Epic sadface"),
                    "Mensagem de erro deveria conter 'Epic sadface'");
            });
        }

        [Test]
        [Category("Negative")]
        [Description("Validar login com campos vazios")]
        public async Task Login_ComCamposVazios_DeveExibirErro()
        {
            // Act
            await _loginPage!.LoginAsync("", "");

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _loginPage.IsErrorMessageVisibleAsync(), Is.True,
                    "Mensagem de erro deveria estar visível");
                
                var errorMessage = await _loginPage.GetErrorMessageAsync();
                Assert.That(errorMessage, Does.Contain("Username is required"),
                    "Mensagem deveria indicar que username é obrigatório");
            });
        }

        [Test]
        [Category("Negative")]
        [Description("Validar login com usuário bloqueado")]
        public async Task Login_ComUsuarioBloqueado_DeveExibirErro()
        {
            // Act
            await _loginPage!.LoginAsync(
                TestConfiguration.LockedOutUser, 
                TestConfiguration.Password
            );

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _loginPage.IsErrorMessageVisibleAsync(), Is.True,
                    "Mensagem de erro deveria estar visível");
                
                var errorMessage = await _loginPage.GetErrorMessageAsync();
                Assert.That(errorMessage, Does.Contain("locked out").IgnoreCase,
                    "Mensagem deveria indicar que usuário está bloqueado");
            });
        }
    }
}