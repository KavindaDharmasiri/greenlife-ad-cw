using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Backend
{
    public class DataProcessor
    {
        // This is your backend process
        public string GetMessage(string input)
        {
            return $"Backend received: {input} at {DateTime.Now}";
        }
    }
}