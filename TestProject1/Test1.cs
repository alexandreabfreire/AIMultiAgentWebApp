using AIMultiAgentWebApp.Interfaces;
using AIMultiAgentWebApp.Models;
using AIMultiAgentWebApp.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestProject1
{
    [TestClass]
    public class OrchestratorServiceTests
    {
        private Mock<IRagRetrieverAgent> _retrieverMock;
        private Mock<IResponseGeneratorAgent> _responseMock;
        private Mock<IMemoryService> _memoryMock;

        private OrchestratorService _orchestrator;

        [TestInitialize]
        public void Setup()
        {
            _retrieverMock = new Mock<IRagRetrieverAgent>();
            _responseMock = new Mock<IResponseGeneratorAgent>();
            _memoryMock = new Mock<IMemoryService>();

            _memoryMock
                .Setup(m => m.GetHistory())
                .Returns(new List<(string Role, string Content)>());

            _orchestrator = new OrchestratorService(
                _retrieverMock.Object,
                _responseMock.Object,
                _memoryMock.Object
            );
        }

        // =====================================================
        // TESTE 1 - fluxo feliz (RAG com documentos)
        // =====================================================
        [TestMethod]
        public async Task ExecuteAsync_ShouldReturnResponse_WhenDocsExist()
        {
            // Arrange
            var userInput = "spa";

            var docs = new List<HotelServiceDocument>
            {
                new HotelServiceDocument
                {
                    Id = "spa",
                    ServiceName = "Spa",
                    Content = "Spa aberto das 10h às 20h"
                }
            };

            _retrieverMock
                .Setup(r => r.RetrieveAsync(userInput, 5))
                .ReturnsAsync(docs);

            _responseMock
                .Setup(r => r.ExecuteAsync(
                    userInput,
                    docs,
                    It.IsAny<IReadOnlyList<(string Role, string Content)>>()
                ))
                .ReturnsAsync("O Spa está aberto das 10h às 20h.");

            // Act
            var result = await _orchestrator.ExecuteAsync(userInput);

            // Assert
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Contains("Spa"));

            _retrieverMock.Verify(r => r.RetrieveAsync(userInput, 5), Times.Once);

            _responseMock.Verify(r => r.ExecuteAsync(
                userInput,
                docs,
                It.IsAny<IReadOnlyList<(string Role, string Content)>>()
            ), Times.Once);
        }

        // =====================================================
        // TESTE 2 - sem documentos (fallback)
        // =====================================================
        [TestMethod]
        public async Task ExecuteAsync_ShouldReturnNotFound_WhenNoDocs()
        {
            // Arrange
            var userInput = "heliporto";

            _retrieverMock
                .Setup(r => r.RetrieveAsync(userInput, 5))
                .ReturnsAsync(new List<HotelServiceDocument>());

            // Act
            var result = await _orchestrator.ExecuteAsync(userInput);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(
                "Não encontrei informações sobre os serviços do hotel.",
                result
            );

            _responseMock.Verify(
                r => r.ExecuteAsync(
                    It.IsAny<string>(),
                    It.IsAny<List<HotelServiceDocument>>(),
                    It.IsAny<IReadOnlyList<(string, string)>>()),
                Times.Never
            );
        }

        // =====================================================
        // TESTE 3 - input inválido
        // =====================================================
        [TestMethod]
        public async Task ExecuteAsync_ShouldThrowException_WhenInputIsEmpty()
        {
            await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
                _orchestrator.ExecuteAsync(string.Empty)
            );
        }
    }
}