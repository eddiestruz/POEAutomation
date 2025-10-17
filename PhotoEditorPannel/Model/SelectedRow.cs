
namespace PhotoEditor
{
    internal class SelectedRow
    {
        public int startingIndex;
        public int lastIndex;

        public SelectedRow(int startingIndex, int lastIndex)
        {
            this.startingIndex = startingIndex;
            this.lastIndex = lastIndex;
        }

        public int GetDFiff()
        {
            return lastIndex - startingIndex;
        }
    }
}
