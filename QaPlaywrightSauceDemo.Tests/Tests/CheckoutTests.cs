using NUnit.Framework;
using QaPlaywrightSauceDemo.Config;
using QaPlaywrightSauceDemo.Pages;
using QaPlaywrightSauceDemo.Support;

namespace QaPlaywrightSauceDemo.Tests
{
    [TestFixture]
    [Category("Checkout")]
    [Category("E2E")]
    public class CheckoutTests : BaseTest
    {
        private LoginPage? _loginPage;
        private InventoryPage? _inventoryPage;
        private CartPage? _cartPage;
        private CheckoutPage? _checkoutPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(_page!);
            _inventoryPage = new InventoryPage(_page!);
            _cartPage = new CartPage(_page!);
            _checkoutPage = new CheckoutPage(_page!);

            // Realizar login antes de cada teste
            await _loginPage.LoginAsync(
                TestConfiguration.StandardUser, 
                TestConfiguration.Password
            );
        }

        [Test]
        [Category("Smoke")]
        [Description("Fluxo completo de compra - E2E")]
        public async Task FluxoCompleto_DeCompra_DeveFinalizarComSucesso()
        {
            // Arrange
            string productName = "Sauce Labs Backpack";
            string firstName = "João";
            string lastName = "Silva";
            string postalCode = "12345-678";

            // Act - Adicionar produto
            await _inventoryPage!.AddProductToCartByNameAsync(productName);
            
            var cartCount = await _inventoryPage.GetCartItemsCountAsync();
            Assert.That(cartCount, Is.EqualTo("1"), "Produto deveria ser adicionado ao carrinho");

            // Act - Ir para o carrinho
            await _inventoryPage.GoToCartAsync();
            
            var itemsInCart = await _cartPage!.GetItemsCountAsync();
            Assert.That(itemsInCart, Is.EqualTo(1), "Carrinho deveria ter 1 item");

            // Act - Iniciar checkout
            await _cartPage.GoToCheckoutAsync();

            // Act - Preencher informações
            await _checkoutPage!.FillAndContinueAsync(firstName, lastName, postalCode);

            // Assert - Verificar página de overview
            var summaryItems = await _checkoutPage.GetSummaryItemsCountAsync();
            Assert.That(summaryItems, Is.GreaterThanOrEqualTo(1),
                "Página de overview deveria mostrar pelo menos 1 item");

            // Act - Finalizar compra
            await _checkoutPage.FinishCheckoutAsync();

            // Assert - Verificar conclusão
            Assert.Multiple(async () =>
            {
                Assert.That(await _checkoutPage.IsOrderCompleteAsync(), Is.True,
                    "Pedido deveria ser finalizado com sucesso");
                
                var completeHeader = await _checkoutPage.GetCompleteHeaderAsync();
                Assert.That(completeHeader, Does.Contain("Thank you").IgnoreCase,
                    "Mensagem de agradecimento deveria ser exibida");
            });
        }

        [Test]
        [Category("Negative")]
        [Description("Validar checkout sem preencher dados obrigatórios")]
        public async Task Checkout_SemPreencherDados_DeveExibirErro()
        {
            // Arrange
            await _inventoryPage!.AddProductToCartByNameAsync("Sauce Labs Backpack");
            await _inventoryPage.GoToCartAsync();
            await _cartPage!.GoToCheckoutAsync();

            // Act - Tentar continuar sem preencher
            await _checkoutPage!.ClickContinueAsync();

            // Assert
            Assert.Multiple(async () =>
            {
                Assert.That(await _checkoutPage.IsErrorMessageVisibleAsync(), Is.True,
                    "Mensagem de erro deveria estar visível");
                
                var errorMessage = await _checkoutPage.GetErrorMessageAsync();
                Assert.That(errorMessage, Does.Contain("First Name is required"),
                    "Erro deveria indicar que First Name é obrigatório");
            });
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar cálculo de valores no checkout")]
        public async Task Checkout_DeveCalcularValoresCorretamente()
        {
            // Arrange
            await _inventoryPage!.AddProductToCartByNameAsync("Sauce Labs Backpack");
            await _inventoryPage.GoToCartAsync();
            await _cartPage!.GoToCheckoutAsync();

            // Act
            await _checkoutPage!.FillAndContinueAsync("Test", "User", "12345");

            // Assert
            Assert.Multiple(async () =>
            {
                var subtotal = await _checkoutPage.GetSubtotalAsync();
                Assert.That(subtotal, Does.Contain("Item total:"),
                    "Subtotal deveria estar presente");
                
                var tax = await _checkoutPage.GetTaxAsync();
                Assert.That(tax, Does.Contain("Tax:"),
                    "Taxa deveria estar presente");
                
                var total = await _checkoutPage.GetTotalAsync();
                Assert.That(total, Does.Contain("Total:"),
                    "Total deveria estar presente");
            });
        }

        [Test]
        [Category("Smoke")]
        [Description("Validar múltiplos produtos no checkout")]
        public async Task Checkout_ComMultiplosProdutos_DeveListarTodos()
        {
            // Arrange
            var products = new[] { "Sauce Labs Backpack", "Sauce Labs Bike Light" };
            
            foreach (var product in products)
            {
                await _inventoryPage!.AddProductToCartByNameAsync(product);
            }

            // Act
            await _inventoryPage!.GoToCartAsync();
            
            var itemsInCart = await _cartPage!.GetItemsCountAsync();
            Assert.That(itemsInCart, Is.EqualTo(products.Length),
                $"Carrinho deveria ter {products.Length} itens");

            await _cartPage.GoToCheckoutAsync();
            await _checkoutPage!.FillAndContinueAsync("Test", "User", "12345");

            // Assert
            var summaryItems = await _checkoutPage.GetSummaryItemsCountAsync();
            Assert.That(summaryItems, Is.EqualTo(products.Length),
                $"Overview deveria mostrar {products.Length} itens");
        }
    }
}