namespace ReaderFormForEDS.Storage
{
    class DepartmentController
    {
        public List<Entry> GetEntries(
            string selectedDept, Dictionary<string, List<Entry>> data) =>
            data[selectedDept]
                .OrderBy(x => x.SecondName)
                .ToList();

        
    }
}
