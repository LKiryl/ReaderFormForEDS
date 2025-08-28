using ReaderFormForEDS.Storage;

namespace ReaderFormForEDS.Readers
{
    interface IReaderFile
    {
        Dictionary<string, List<Entry>> Read(string path);
        void CheckingNewEntries(Dictionary<string, List<Entry>> data);
        List<DepartmentSnapshot> GetCurrentSnapshot(Dictionary<string, List<Entry>> data);
    }
}
