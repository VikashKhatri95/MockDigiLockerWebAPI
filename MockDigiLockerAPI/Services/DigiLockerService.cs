using System.Reflection.Metadata;
using Microsoft.EntityFrameworkCore;
using MockDigiLockerAPI.Data;
using MockDigiLockerAPI.DTOs;
using MockDigiLockerAPI.Interfaces;

namespace MockDigiLockerAPI.Services
{
    public class DigiLockerService:IDigiLockerService
    {
        public readonly AppDbContext _context;

        public DigiLockerService(AppDbContext appDbContext)
        {
            _context= appDbContext;
        }
        public async Task<DocumentResponseDto> GetDocumentAsync(string mobileno)
        {
            try { 
                var user=await _context.users.FirstOrDefaultAsync(x=>x.Mobile== mobileno);
                //Check User
                if (user == null)
                {
                    throw new Exception("User not Found");
                }
                //Check Consent
                if (!user.Consent)
                {
                    throw new Exception("User has not given Consent");
                }
                //Fetch Documents
                //var doc = await _context.documents.FirstOrDefaultAsync(x=>x.MobileNo== mobileno);
                var doc= await (from d in _context.documents
                                join u in _context.users
                                on d.UserId equals u.Id
                                where d.MobileNo == mobileno
                                && u.Consent == true
                                select d)
                 .FirstOrDefaultAsync();
                if (doc == null)
                {
                    throw new Exception("Document not found");
                }
                return new DocumentResponseDto
                {
                    Name = doc.Name,
                    DocType = doc.DocType,
                    DocNumber = doc.DocNumber,
                    DOB = doc.DOB,
                    Address = doc.Address,
                    PdfBase64 = doc.PdfFile != null ? Convert.ToBase64String(doc.PdfFile) : null,
                    XmlData = doc.XmlData
                };
            }
            catch(Exception ex)
            {
                throw new Exception( ex.Message);
            }
        }
    }
}
