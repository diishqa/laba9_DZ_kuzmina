using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba9_DZ_kuzmina
{
    public class SmartLight
    {
        public bool IsOn { get; set; }
        public int Brightness { get; set; }
        
        public event Action? OnStateChanged;

        public void Toggle()
        {
            if (IsOn == false)
            {
                IsOn = true;
                Console.WriteLine("Свет включен");
            }
            else
            {
                IsOn = false;
                Console.WriteLine("Свет выключен");
            }
            OnStateChanged?.Invoke();
        }
        
    }
}
