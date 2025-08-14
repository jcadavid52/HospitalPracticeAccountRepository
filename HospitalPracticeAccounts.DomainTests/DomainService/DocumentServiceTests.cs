using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.Services;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.DomainTests.DomainService
{
    public class DocumentServiceTests
    {
        private readonly DocumentService _documentService;

        public DocumentServiceTests()
        {
            _documentService = new DocumentService();
        }

        [Fact]
        public void ValidateDocumentByTypeAndAge_ShouldThrowException_WhenAgeIsUnder18AndDocumentTypeIsCedula()
        {
            // Arrange
            var documentType = DocumentType.Cedula.Value;
            var age = 17;
            // Act & Assert
            Assert.Throws<AgeByDocumentTypeException>(() => _documentService.ValidateDocumentByTypeAndAge(documentType, age));
        }

        [Fact]
        public void ValidateDocumentByTypeAndAge_ShouldThrowException_WhenAgeIsOver18AndDocumentTypeIsTarjetaIdentidad()
        {
            // Arrange
            var documentType = DocumentType.TarjetaIdentidad.Value;
            var age = 19;
            // Act & Assert
            Assert.Throws<AgeByDocumentTypeException>(() => _documentService.ValidateDocumentByTypeAndAge(documentType, age));
        }

        [Fact]
        public void ValidateDocumentByTypeAndAge_ShouldNotThrowException_WhenValidConditions()
        {
            // Arrange
            var documentType = DocumentType.Pasaporte.Value;
            var age = 20;
            // Act & Assert
            _documentService.ValidateDocumentByTypeAndAge(documentType, age);
        }
    }
}
