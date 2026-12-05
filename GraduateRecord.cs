namespace GraduatesDatabase
{
    public class GraduateRecord
    {
        public string FullName { get; set; }
        public string GraduationYear { get; set; }
        public string Destination { get; set; }
        public string Institution { get; set; }
        public string Comment { get; set; }

        public GraduateRecord()
        {
            FullName = string.Empty;
            GraduationYear = string.Empty;
            Destination = string.Empty;
            Institution = string.Empty;
            Comment = string.Empty;
        }
    }
}