using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment___Turn_Based_Combat
{
    /// <summary>
    /// An exception type that is thrown when a negative amount of damage is passed when TakeDamage() is called
    /// </summary>
    public class NegativeDamageTakenException : Exception
    {
        /// <summary>
        /// A default constructor to pass the error message to the parent Exception class
        /// </summary>
        /// <param name="errorMessage"></param>
        public NegativeDamageTakenException(string errorMessage) : base(errorMessage)
        { }
    }
}
