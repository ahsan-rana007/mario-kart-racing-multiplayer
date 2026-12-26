using UnityEngine;

namespace Boxophobic.StyledGUI
{
    public class StyledSpaces : PropertyAttribute
    {
        public int space;

        public StyledSpaces(int space)
        {
            this.space = space;
        }
    }
}

