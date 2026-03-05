using System.ComponentModel.DataAnnotations;

namespace MockDigiLockerAPI.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DocType { get; set; }
        public string DocNumber { get; set; }
        public string Name { get; set; }
        public DateTime DOB { get; set; }
        [MinLength(10),MaxLength(10)]
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public byte[] PdfFile { get; set; }
        public string XmlData { get; set; }
    }
}
