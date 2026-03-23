using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Services;
using Moq;

namespace TestProject1
{
        [TestClass]
        public class OrchestratorServiceTests
        {
            private Mock<IAnalyzerAgent> _analyzerMock;
            private Mock<INormalizerAgent> _normalizerMock;
            private Mock<IMCPService> _mcpMock;
            private Mock<IResponseAgent> _responseAgentMock;

            private OrchestratorService _orchestrator;

            [TestInitialize]
            public void Setup()
            {
                _analyzerMock = new Mock<IAnalyzerAgent>();
                _normalizerMock = new Mock<INormalizerAgent>();
                _mcpMock = new Mock<IMCPService>();
                _responseAgentMock = new Mock<IResponseAgent>();

                _orchestrator = new OrchestratorService(
                    _analyzerMock.Object,
                    _normalizerMock.Object,
                    _mcpMock.Object,
                    _responseAgentMock.Object
                );
            }

            [TestMethod]
            public async Task ExecuteAsync_ShouldReturnFormattedResponse_WhenServiceExists()
            {
                // Arrange
                var userInput = "spa";

                _analyzerMock
                    .Setup(a => a.AnalyzeAsync("AnalyzerAgent", userInput, It.IsAny<CancellationToken>()))
                    .ReturnsAsync("Spa,Serviço de relaxamento com massagens");

                _mcpMock
                    .Setup(m => m.CheckServiceAsync(userInput))
                    .ReturnsAsync((true, "Spa & Wellness Center", "08:00 - 20:00"));

                _normalizerMock
                    .Setup(n => n.NormalizeAsync("NormalizerAgent", It.IsAny<string>()))
                    .ReturnsAsync("Spa & Wellness Center,08:00 - 20:00,Serviço de relaxamento com massagens");

                _responseAgentMock
                    .Setup(r => r.GenerateAsync("ResponseAgent", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync("O hotel possui o serviço Spa & Wellness Center disponível das 08:00 às 20:00.");

                // Act
                var result = await _orchestrator.ExecuteAsync(userInput);

                // Assert
                Assert.IsNotNull(result);
                Assert.IsTrue(result.Contains("Spa & Wellness Center"));

                _analyzerMock.Verify(a => a.AnalyzeAsync("AnalyzerAgent", userInput, It.IsAny<CancellationToken>()), Times.Once);
                _mcpMock.Verify(m => m.CheckServiceAsync(userInput), Times.Once);
                _normalizerMock.Verify(n => n.NormalizeAsync("NormalizerAgent", It.IsAny<string>()), Times.Once);
                _responseAgentMock.Verify(r => r.GenerateAsync("ResponseAgent", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
            }

            [TestMethod]
            public async Task ExecuteAsync_ShouldHandleServiceNotFound()
            {
                // Arrange
                var userInput = "heliporto";

                _analyzerMock
                    .Setup(a => a.AnalyzeAsync("AnalyzerAgent", userInput, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(string.Empty);

                _mcpMock
                    .Setup(m => m.CheckServiceAsync(userInput))
                    .ReturnsAsync((false, string.Empty, string.Empty));

                _normalizerMock
                    .Setup(n => n.NormalizeAsync("NormalizerAgent", It.IsAny<string>()))
                    .ReturnsAsync("heliporto,não existe,Serviço não encontrado.");

                _responseAgentMock
                    .Setup(r => r.GenerateAsync("ResponseAgent", It.IsAny<string>(), It.IsAny<CancellationToken>()))
                    .ReturnsAsync("O serviço solicitado não está disponível no hotel.");

                // Act
                var result = await _orchestrator.ExecuteAsync(userInput);

                // Assert
                Assert.IsNotNull(result);
                Assert.IsTrue(result.Contains("não está disponível"));

                _analyzerMock.Verify(a => a.AnalyzeAsync("AnalyzerAgent", userInput, It.IsAny<CancellationToken>()), Times.Once);
                _mcpMock.Verify(m => m.CheckServiceAsync(userInput), Times.Once);
                _normalizerMock.Verify(n => n.NormalizeAsync("NormalizerAgent", It.IsAny<string>()), Times.Once);
                _responseAgentMock.Verify(r => r.GenerateAsync("ResponseAgent", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
            }

            [TestMethod]
            [ExpectedException(typeof(ArgumentException))]
            public async Task ExecuteAsync_ShouldThrowException_WhenInputIsEmpty()
            {
                // Act
                await _orchestrator.ExecuteAsync(string.Empty);
            }
        }
    }