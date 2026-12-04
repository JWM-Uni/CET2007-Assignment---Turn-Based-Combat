using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment___Turn_Based_Combat
{
    /// <summary>
    /// An exception type that is thrown when the GameManager has either Player or Enemy unassigned when RunGame() is called
    /// </summary>
    public class InvalidGameStateException : Exception
    {
        /// <summary>
        /// A default constructor to pass the error message to the parent Exception class
        /// </summary>
        /// <param name="errorMessage"></param>
        public InvalidGameStateException(string errorMessage) : base(errorMessage)
        { }
    }
}
