using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.ExceptionHandlers
{
    public class CriticalException(string message) : Exception(message);
}
