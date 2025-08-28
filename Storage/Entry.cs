namespace ReaderFormForEDS.Storage
{
    public class Entry
    {
        public string Name { get; set; }
        public string SecondName { get; set; }
        public string Patronymic { get; set; }
        public string Position { get; set; }
        public string Identification { get; set; }
        public string PhoneNumber { get; set; }
        public string SeriesNumber { get; set; }
        public string WhoIssued { get; set; }
        public string WhenIssued { get; set; }
        public bool IsEDShave { get; set; }
    }
}