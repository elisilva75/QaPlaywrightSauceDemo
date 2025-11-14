using NUnit.Framework;
using QaPlaywrightSauceDemo.Config;
using QaPlaywrightSauceDemo.Pages;
using QaPlaywrightSauceDemo.Support;

namespace QaPlaywrightSauceDemo.Tests
{
    [TestFixture]
    [Category("Cart")]
    public class CartTests : BaseTest
    {
        private LoginPage? _loginPage;
        private InventoryPage? _inventoryPage;
        private CartPage? _cartPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(_page!);
            _inventoryPage = new InventoryPage(_page!);
            _cartPage = new CartPage(_page!);

            // Realizar login antes de cada teste
            await _loginPage.LoginAsync(
                TestConfiguration.StandardUser, 
                TestConfiguration.Password
            );
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar adição de um produto ao carrinho")]
        public async Task AdicionarProduto_AoCarrinho_DeveMostrarBadgeCorreto()
        {
            // Arrange
            string productName = "Sauce Labs Backpack";

            // Act
            await _inventoryPage!.AddProductToCartByNameAsync(productName);

            // Assert
            var cartCount = await _inventoryPage.GetCartItemsCountAsync();
            Assert.That(cartCount, Is.EqualTo("1"),
                "Badge do carrinho deveria exibir '1'");
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar adição de múltiplos produtos ao carrinho")]
        public async Task AdicionarMultiplosProdutos_AoCarrinho_DeveAtualizarBadge()
        {
            // Arrange
            var products = new[]
            {
                "Sauce Labs Backpack",
                "Sauce Labs Bike Light",
                "Sauce Labs Bolt T-Shirt"
            };

            // Act
            foreach (var product in products)
            {
                await _inventoryPage!.AddProductToCartByNameAsync(product);
            }

            // Assert
            var cartCount = await _inventoryPage!.GetCartItemsCountAsync();
            Assert.That(cartCount, Is.EqualTo(products.Length.ToString()),
                $"Badge do carrinho deveria exibir '{products.Length}'");
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar produtos no carrinho após adicionar")]
        public async Task VerificarProdutos_NoCarrinho_DeveMostrarItensCorretos()
        {
            // Arrange
            string productName = "Sauce Labs Backpack";

            // Act
            await _inventoryPage!.AddProductToCartByNameAsync(productName);
            await _inventoryPage.GoToCartAsync();

            // Assert
            Assert.Multiple(async () =>
            {
                var itemsCount = await _cartPage!.GetItemsCountAsync();
                Assert.That(itemsCount, Is.EqualTo(1),
                    "Carrinho deveria conter 1 item");
                
                var itemName = await _cartPage.GetItemNameByIndexAsync(0);
                Assert.That(itemName, Is.EqualTo(productName),
                    $"Nome do produto no carrinho deveria ser '{productName}'");
                
                Assert.That(await _cartPage.IsCheckoutButtonVisibleAsync(), Is.True,
                    "Botão 'Checkout' deveria estar visível");
            });
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar remoção de produto do carrinho")]
        public async Task RemoverProduto_DoCarrinho_DeveAtualizarContador()
        {
            // Arrange
            await _inventoryPage!.AddProductToCartByNameAsync("Sauce Labs Backpack");
            await _inventoryPage.GoToCartAsync();

            // Act
            await _cartPage!.RemoveItemByIndexAsync(0);

            // Assert
            var itemsCount = await _cartPage.GetItemsCountAsync();
            Assert.That(itemsCount, Is.EqualTo(0),
                "Carrinho deveria estar vazio após remover o produto");
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar botão Continue Shopping")]
        public async Task ClicarContinueShopping_DeveVoltarParaInventory()
        {
            // Arrange
            await _inventoryPage!.GoToCartAsync();

            // Act
            await _cartPage!.ContinueShoppingAsync();

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _inventoryPage.IsPageLoadedAsync(), Is.True,
                    "Deveria voltar para a página de produtos");
                
                Assert.That(_page!.Url, Does.Contain("inventory.html"),
                    "URL deveria conter 'inventory.html'");
            });
        }
    }
}