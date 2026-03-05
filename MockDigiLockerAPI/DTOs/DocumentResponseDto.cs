namespace MockDigiLockerAPI.DTOs
{
    public class DocumentResponseDto
    {
        public string Name { get; set; }
        public string DocType { get; set; }
        public string DocNumber { get; set; }
        public DateTime DOB { get; set; }
        public string Address { get; set; }
        public string PdfBase64 { get; set; }
        public string XmlData { get; set; }
    }
}
