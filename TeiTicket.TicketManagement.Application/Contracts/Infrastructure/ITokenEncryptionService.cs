namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface ITokenEncryptionService
    {
    
            string Encrypt(string plainText);
            string Decrypt(string cipherText);
        
    }
}