using ReaderFormForEDS.Storage;

namespace ReaderFormForEDS.Writers
{
    interface IWriter
    {
        void Save(Entry entry, string department, string path);
        void Save(Dictionary<string, List<Entry>> data, string path);
        void Update(
            string path,
            string selectedDept,
            Dictionary<string, List<Entry>> data);
    }
}
