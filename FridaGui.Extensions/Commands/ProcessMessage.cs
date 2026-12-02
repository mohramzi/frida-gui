using System;
using System.Collections.Generic;
using System.Text;

namespace FridaGui.Extensions.Commands
{
    public class ProcessMessage
    {
        public string Message { get; }
        public bool IsError { get; }

        public ProcessMessage(string message, bool isError = false)
        {
            Message = message;
            IsError = isError;
        }
    }
}
