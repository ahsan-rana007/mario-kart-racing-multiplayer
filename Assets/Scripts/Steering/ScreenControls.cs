using System;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.InputSystem.Layouts;



using UnityEngine.InputSystem.OnScreen;


    public class ScreenControls : OnScreenControl
    {

        public void sendVal(float val)
        {
            SendValueToControl(val);
        }
        [InputControl(layout = "Button")]
    [SerializeField]
        private string m_ControlPath;

        protected override string controlPathInternal
        {
            get => m_ControlPath;
            set => m_ControlPath = value;
        }
    }

