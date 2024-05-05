using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoEditor
{
    internal class SelectedRow
    {
        public int startingIndex;
        public int lastIndex;

        public SelectedRow()
        {
                
        }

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
