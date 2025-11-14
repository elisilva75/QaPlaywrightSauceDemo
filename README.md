# 🚀 POC - Automação de Testes Web com C# + Playwright (Sauce Demo)

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Playwright](https://img.shields.io/badge/Playwright-1.40-45ba4b)](https://playwright.dev/dotnet/)
[![NUnit](https://img.shields.io/badge/NUnit-3.14-22B14C)](https://nunit.org/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## 📋 Sobre o Projeto

Esta Prova de Conceito (POC) foi desenvolvida para demonstrar boas práticas em **automação de testes de interface web** utilizando:

- **C#** como linguagem de programação
- **Playwright** como framework de automação
- **NUnit** como framework de testes
- **Page Object Model (POM)** como padrão de design

**Aplicação Under Test:** [Sauce Demo](https://www.saucedemo.com/)

---

## 🎯 Objetivos

- ✅ Demonstrar implementação de testes automatizados E2E
- ✅ Aplicar padrões de design (Page Object Model)
- ✅ Criar base reutilizável e escalável
- ✅ Documentar boas práticas de automação
- ✅ Facilitar integração com CI/CD

---

## 🏗️ Arquitetura do Projeto
QaPlaywrightSauceDemo/ ├── QaPlaywrightSauceDemo.sln └── QaPlaywrightSauceDemo.Tests/ ├── Config/ │ └── TestConfiguration.cs # Configurações centralizadas ├── Pages/ │ ├── LoginPage.cs # Page Object - Login │ ├── InventoryPage.cs # Page Object - Produtos │ ├── CartPage.cs # Page Object - Carrinho │ └── CheckoutPage.cs # Page Object - Checkout ├── Support/ │ └── BaseTest.cs # Classe base dos testes ├── Tests/ │ ├── LoginTests.cs # Testes de Login │ ├── CartTests.cs # Testes de Carrinho │ └── CheckoutTests.cs # Testes E2E de Checkout ├── screenshots/ # Screenshots de falhas ├── videos/ # Vídeos de execução ├── appsettings.json # Configurações da aplicação └── QaPlaywrightSauceDemo.Tests.csproj

---

## 🧪 Cenários de Teste Cobertos

### 🔐 Login (4 testes)
- ✅ Login com credenciais válidas
- ✅ Login com senha inválida
- ✅ Login com campos vazios
- ✅ Login com usuário bloqueado

### 🛒 Carrinho (5 testes)
- ✅ Adicionar produto ao carrinho
- ✅ Adicionar múltiplos produtos
- ✅ Remover produto do carrinho
- ✅ Validar badge do carrinho
- ✅ Continuar comprando

### 🎯 Checkout E2E (4 testes)
- ✅ Fluxo completo de compra
- ✅ Validação de dados obrigatórios
- ✅ Cálculo de valores (subtotal, tax, total)
- ✅ Múltiplos produtos no checkout

**Total: 13 testes automatizados**

---

## 🚀 Como Executar

### Pré-requisitos

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/) ou Visual Studio 2022
- [PowerShell Core](https://github.com/PowerShell/PowerShell) (para instalar browsers)
- Git (opcional)

### Instalação

```bash
# 1. Clonar o repositório
git clone 
cd QaPlaywrightSauceDemo

# 2. Restaurar dependências
cd QaPlaywrightSauceDemo.Tests
dotnet restore

# 3. Build do projeto
dotnet build

# 4. Instalar browsers do Playwright
pwsh bin/Debug/net8.0/playwright.ps1 install

# Ou usando a ferramenta global:
dotnet tool install --global Microsoft.Playwright.CLI
playwright install

Executar Testes

# Executar todos os testes
dotnet test

# Executar por categoria
dotnet test --filter "TestCategory=Smoke"
dotnet test --filter "TestCategory=E2E"
dotnet test --filter "TestCategory=Login"
dotnet test --filter "TestCategory=Cart"
dotnet test --filter "TestCategory=Checkout"
dotnet test --filter "TestCategory=Negative"

# Executar com verbose
dotnet test --logger "console;verbosity=detailed"

# Executar teste específico
dotnet test --filter "FullyQualifiedName~FluxoCompleto_DeCompra"

Configuração

Edite o arquivo appsettings.json para ajustar configurações:

{
  "TestSettings": {
    "BaseUrl": "https://www.saucedemo.com/",
    "Browser": "webkit",              // chromium, firefox, webkit
    "Headless": false,                // true para CI/CD
    "SlowMo": 500,                    // ms de delay entre ações
    "Timeout": 30000,                 // timeout padrão (ms)
    "VideoEnabled": false,            // gravar vídeos
    "ScreenshotOnFailure": true       // screenshot em falhas
  },
  "Credentials": {
    "StandardUser": "standard_user",
    "Password": "secret_sauce"
  }
}

Browsers Suportados
Webkit (Safari) - Recomendado para Mac ARM
Chromium (Chrome/Edge)
Firefox
📊 Relatórios e Evidências
Screenshots
Gerados automaticamente em caso de falha
Salvos em: screenshots/
Formato: {TestName}_{DateTime}.png
Vídeos (opcional)
Habilitado via VideoEnabled: true no appsettings.json
Salvos em: videos/
Logs
Console logs com timestamps
Informações de início/fim de testes
Browser utilizado
Caminho dos screenshots salvos
🛠️ Tecnologias Utilizadas
Tecnologia	Versão	Uso
.NET	8.0	Framework base
C#	12.0	Linguagem
Playwright	1.40+	Automação web
NUnit	3.14+	Framework de testes
Microsoft.Extensions.Configuration	8.0	Gerenciamento de configurações
📚 Padrões e Boas Práticas Implementadas
✅ Page Object Model (POM)
Separação entre lógica de teste e interação com a UI
Reutilização de código
Manutenção facilitada
Cada página tem sua própria classe
✅ BaseTest Pattern
Configuração centralizada de Setup/Teardown
Gerenciamento automático de browser lifecycle
Screenshots automáticos em falhas
Logs estruturados
✅ Configuration Management
Configurações externalizadas (appsettings.json)
Fácil mudança de ambientes
Credenciais separadas
Suporte a múltiplos browsers
✅ Nomenclatura Clara
Testes: Metodo_Cenario_ResultadoEsperado
Page Objects: Nome da página + "Page"
Métodos: Verbos de ação + "Async"
Assertions: Mensagens descritivas
✅ Organização
Separação por responsabilidade (Pages, Tests, Support, Config)
Categorização de testes (Smoke, E2E, Negative)
Descrições em todos os testes
🎓 Conceitos de QA Aplicados
Testes Funcionais: Validação de funcionalidades do sistema
Testes E2E: Fluxo completo do usuário
Testes de Regressão: Garantir que funcionalidades não quebraram
Testes Negativos: Validar comportamentos de erro
Smoke Tests: Testes críticos para build verification
📈 Métricas da POC
✅ Total de Testes: 13
✅ Page Objects: 4
✅ Cobertura: Login, Cart, Checkout (E2E)
✅ Tempo de Execução: ~1min 20s
✅ Taxa de Sucesso: 100%
🔄 Próximos Passos
Curto Prazo
 Integração com Azure DevOps Pipeline
 Relatórios HTML (ExtentReports/Allure)
 Testes de API com Playwright
 Testes de acessibilidade
Médio Prazo
 Implementação BDD com SpecFlow
 Testes de performance
 Integração com TestRail/Xray
 Paralelização de testes
 Docker support
Longo Prazo
 Visual regression testing
 Testes cross-browser em CI/CD
 Dashboard de métricas
 Integração com monitoramento
🤝 Contribuindo
Contribuições são bem-vindas! Por favor:

Fork o projeto
Crie uma branch para sua feature (git checkout -b feature/NovaFeature)
Commit suas mudanças (git commit -m 'Add: Nova feature')
Push para a branch (git push origin feature/NovaFeature)
Abra um Pull Request
📝 Comandos Úteis
bash
Copy code
# Limpar build
dotnet clean

# Rebuild completo
dotnet clean && dotnet build

# Executar testes em paralelo
dotnet test -- NUnit.NumberOfTestWorkers=4

# Gerar código de teste (Codegen)
playwright codegen https://www.saucedemo.com/

# Atualizar Playwright
dotnet add package Microsoft.Playwright.NUnit --version 1.48.0
pwsh bin/Debug/net8.0/playwright.ps1 install
🐛 Troubleshooting
Erro: "Executable doesn't exist"
bash
Copy code
pwsh bin/Debug/net8.0/playwright.ps1 install
Erro: "Browser closed unexpectedly" (Mac ARM)
Usar Webkit ao invés de Chromium
Editar appsettings.json: "Browser": "webkit"
Erro: "appsettings.json not found"
Verificar se o arquivo está configurado para ser copiado no .csproj
Executar dotnet clean e dotnet build
Testes não aparecem no Test Explorer
bash
Copy code
dotnet clean
dotnet build
# Recarregar VS Code (Cmd+Shift+P > Reload Window)
📞 Suporte
Para dúvidas ou sugestões:


LinkedIn: http://linkedin.com/in/liags
GitHub: http://github.com/elisilva75

📜 Licença
Este projeto está sob a licença MIT. Veja o arquivo LICENSE para mais detalhes.

🌟 Agradecimentos
Playwright Team pelo excelente framework
Sauce Labs pela aplicação de testes
Comunidade .NET e QA
⭐ Se este projeto te ajudou, considere dar uma estrela no GitHub!

📸 Screenshots
Testes Executando
Testes em execução

Resultado dos Testes
Resultado dos testes

Made with ❤️ and ☕ by QA Team


---

## **🎯 ESTRUTURA FINAL DO PROJETO:**

QaPlaywrightSauceDemo/ ├── .gitignore ✅ ├── README.md ✅ ├── QaPlaywrightSauceDemo.sln └── QaPlaywrightSauceDemo.Tests/ ├── Config/ │ └── TestConfiguration.cs ✅ ├── Pages/ │ ├── LoginPage.cs ✅ │ ├── InventoryPage.cs ✅ │ ├── CartPage.cs ✅ │ └── CheckoutPage.cs ✅ ├── Support/ │ └── BaseTest.cs ✅ ├── Tests/ │ ├── LoginTests.cs ✅ │ ├── CartTests.cs ✅ │ └── CheckoutTests.cs ✅ ├── screenshots/ ├── videos/ ├── appsettings.json ✅ └── QaPlaywrightSauceDemo.Tests.csproj ✅


---

## **✅ CHECKLIST FINAL:**

- ✅ 13 testes funcionando (4 Login + 5 Cart + 4 Checkout)
- ✅ Page Object Model implementado
- ✅ BaseTest com Setup/Teardown
- ✅ Configuração externalizada (appsettings.json)
- ✅ Screenshots em falhas
- ✅ Logs estruturados
- ✅ README.md completo
- ✅ .gitignore configurado
- ✅ Webkit funcionando no Mac ARM

---

## **🚀 PRÓXIMO PASSO (OPCIONAL):**

**Quer que eu crie o Pipeline YAML do Azure DevOps?**

Com ele você terá:
- ✅ Execução automática dos testes em cada commit
- ✅ Relatórios de testes publicados
- ✅ Screenshots de falhas como artefatos
- ✅ Integração com Pull Requests

**Me avise se quer o Pipeline ou se está tudo OK! 🎉**
