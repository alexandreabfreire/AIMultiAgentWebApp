using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;
using AIMultiAgentWebApp.Services;
using Moq;

namespace TestProject1
{
    [TestClass]
    public class OrchestratorServiceTests
    {
        private Mock<IEmbeddingService> _embeddingMock;
        private Mock<IContextualizerAgent> _contextualizerMock;
        private Mock<IMCPService> _mcpMock;
        private Mock<IResponseGeneratorAgent> _responseGeneratorMock;

        private OrchestratorService _orchestrator;

        [TestInitialize]
        public void Setup()
        {
            _embeddingMock = new Mock<IEmbeddingService>();
            _contextualizerMock = new Mock<IContextualizerAgent>();
            _mcpMock = new Mock<IMCPService>();
            _responseGeneratorMock = new Mock<IResponseGeneratorAgent>();

            _orchestrator = new OrchestratorService(
                _contextualizerMock.Object,
                _responseGeneratorMock.Object,
                _embeddingMock.Object,                
                _mcpMock.Object
                
            );

            _embeddingMock.Setup(e => e.FindBestMatchAsync(It.IsAny<string>())).ReturnsAsync((new HotelService { Name = "Spa" }, 0.99));
            _contextualizerMock
    .Setup(c => c.ExecuteAsync(It.IsAny<string>()))
    .ReturnsAsync("Serviço não encontrado.");
        }

        [TestMethod]
        public async Task ExecuteAsync_ShouldReturnFormattedResponse_WhenServiceExists()
        {
            // Arrange
            var userInput = "spa";

            // EmbeddingService retorna o melhor serviço
            var bestService = new HotelService
            {
                Name = "Spa & Wellness Center",
                Description = "Serviço de relaxamento com massagens"
            };
            _embeddingMock
                .Setup(e => e.FindBestMatchAsync(userInput))
                .ReturnsAsync((bestService, 0.95));

            // ContextualizerAgent gera a explicação
            _contextualizerMock
                .Setup(c => c.ExecuteAsync(bestService.Name))
                .ReturnsAsync("O Spa oferece massagens relaxantes e tratamentos faciais.");

            // MCP verifica existência
            _mcpMock
                .Setup(m => m.CheckServiceAsync(bestService.Name))
                .ReturnsAsync((true, bestService.Name, "08:00 - 20:00"));

            // ResponseGeneratorAgent gera a resposta final
            _responseGeneratorMock
                .Setup(r => r.ExecuteAsync(It.IsAny<string>()))
                .ReturnsAsync("O hotel possui o serviço Spa & Wellness Center disponível das 08:00 às 20:00.");

            // Act
            var result = await _orchestrator.ExecuteAsync(userInput);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("Spa & Wellness Center"));

            _embeddingMock.Verify(e => e.FindBestMatchAsync(userInput), Times.Once);
            _contextualizerMock.Verify(c => c.ExecuteAsync(bestService.Name), Times.Once);
            _mcpMock.Verify(m => m.CheckServiceAsync(bestService.Name), Times.Once);
            _responseGeneratorMock.Verify(r => r.ExecuteAsync(It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public async Task ExecuteAsync_ShouldHandleServiceNotFound()
        {
            // Arrange
            var userInput = "heliporto";

            // 1️⃣ Mock do embedding: retorna um HotelService com Name preenchido, mesmo score 0
            _embeddingMock
                .Setup(e => e.FindBestMatchAsync(It.IsAny<string>()))
                .ReturnsAsync((new HotelService { Name = "heliporto" }, 0.0));

            // 2️⃣ Contextualizer retorna mensagem "serviço não encontrado"
            _contextualizerMock
                .Setup(c => c.ExecuteAsync(It.IsAny<string>()))
                .ReturnsAsync("Serviço não encontrado.");

            // 3️⃣ MCP retorna falso
            _mcpMock
                .Setup(m => m.CheckServiceAsync(It.IsAny<string>()))
                .ReturnsAsync((false, string.Empty, string.Empty));

            // 4️⃣ ResponseGeneratorAgent retorna mensagem amigável
            _responseGeneratorMock
                .Setup(r => r.ExecuteAsync(It.IsAny<string>()))
                .ReturnsAsync("O serviço solicitado não está disponível no hotel.");

            // Act
            var result = await _orchestrator.ExecuteAsync(userInput);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("não está disponível") || result.Contains("Serviço não encontrado"));

            // Verificações
            _embeddingMock.Verify(e => e.FindBestMatchAsync(userInput), Times.Once);
            _contextualizerMock.Verify(c => c.ExecuteAsync(It.IsAny<string>()), Times.Once);
            _mcpMock.Verify(m => m.CheckServiceAsync(It.IsAny<string>()), Times.Once);
            _responseGeneratorMock.Verify(r => r.ExecuteAsync(It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public async Task ExecuteAsync_ShouldThrowException_WhenInputIsEmpty()
        {
            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => _orchestrator.ExecuteAsync(string.Empty)
            );

            // Verifica a mensagem
            Assert.AreEqual("User input cannot be empty. (Parameter 'userInput')", ex.Message);
        }
    }
}