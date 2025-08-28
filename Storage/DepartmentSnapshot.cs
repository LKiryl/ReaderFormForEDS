namespace ReaderFormForEDS.Storage
{
    public class DepartmentSnapshot
    {
        public string Name { get; set; }
        public List<string> EntryNames { get; set; } = new();
    }
}
