using System;
using System.Collections.Generic;
using System.Text;

namespace FridaGui.Components
{
    public class BufferedTreeView : TreeView
    {
        public BufferedTreeView()
        {
            this.DoubleBuffered = true;
        }
    }
}
