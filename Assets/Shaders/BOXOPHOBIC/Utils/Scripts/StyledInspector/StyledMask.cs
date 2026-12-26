using UnityEngine;

namespace Boxophobic.StyledGUI
{
    public class StyledMasks : PropertyAttribute
    {
        public string display = "";
        public string file = "";
        public string options = "";

        public int top = 0;
        public int down = 0;

        public StyledMasks(string file, string options, int top, int down)
        {
            this.file = file;
            this.options = options;

            this.top = top;
            this.down = down;
        }

        public StyledMasks(string display, string file, string options, int top, int down)
        {
            this.display = display;
            this.file = file;
            this.options = options;

            this.top = top;
            this.down = down;
        }
    }
}

