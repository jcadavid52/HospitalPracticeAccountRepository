using HospitalPracticeAccounts.Domain.Common;
using HospitalPracticeAccounts.Domain.Exceptions;
using HospitalPracticeAccounts.Domain.ValueObjects.Account;

namespace HospitalPracticeAccounts.Domain.Services
{
    [DomainService]
    public class DocumentService
    {
        public void ValidateDocumentByTypeAndAge(string documentType, int age)
        {
            var restrictedDocuments = new[] { DocumentType.Cedula.Value, DocumentType.Pasaporte.Value };

            if (age < 18 && restrictedDocuments.Contains(documentType))
                throw new AgeByDocumentTypeException($"El tipo de documento '{documentType}' no puede tener personas menores de edad");
            
            if (age >= 18 && documentType == DocumentType.TarjetaIdentidad.Value)
                throw new AgeByDocumentTypeException($"El tipo de documento '{documentType}' no puede tener personas mayores de edad");
        }
    }
}
