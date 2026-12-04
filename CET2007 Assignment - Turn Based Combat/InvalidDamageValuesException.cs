using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment___Turn_Based_Combat
{
    /// <summary>
    /// An exception type that is thrown when negative attack or defence values are passed when NotifyDamageCalculation() is called
    /// </summary>
    public class InvalidDamageValuesException : Exception
    {
        /// <summary>
        /// A default constructor to pass the error message to the parent Exception class
        /// </summary>
        /// <param name="errorMessage"></param>
        public InvalidDamageValuesException(string errorMessage) : base(errorMessage)
        { }
    }
}
