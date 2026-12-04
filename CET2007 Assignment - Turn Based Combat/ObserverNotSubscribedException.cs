using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Assignment___Turn_Based_Combat
{
    /// <summary>
    /// An exception type that is thrown when the GameManager has not subscribed to an AttackObserver when NotifyDamageCalculation() is called
    /// </summary>
    public class ObserverNotSubscribedException : Exception
    {
        /// <summary>
        /// A default constructor to pass the error message to the parent Exception class
        /// </summary>
        /// <param name="errorMessage"></param>
        public ObserverNotSubscribedException(string errorMessage) : base(errorMessage)
        { }
    }
}
