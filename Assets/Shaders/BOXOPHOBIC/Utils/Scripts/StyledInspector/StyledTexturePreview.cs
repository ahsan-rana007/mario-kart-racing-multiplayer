using UnityEngine;

namespace Boxophobic.StyledGUI
{
    public class StyledTexturePreviewS : PropertyAttribute
    {
        public string displayName = "";

        public StyledTexturePreviewS()
        {
            this.displayName = "";
        }

        public StyledTexturePreviewS(string displayName)
        {
            this.displayName = displayName;
        }
    }
}

