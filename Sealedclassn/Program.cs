using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sealedclassn
{
    /*
     * Sealed class:
     * While defining a class if we have used sealed keyword
     * which is called as sealed class.
     * sealed class cannot be inherited.
     * we can create an object for sealed class
     * 
     * when we will go for sealed class?.
     * whenever a class required the static and non static members and cannot
     * be inherited 
     * then we will go for sealed class.
     * 
     * 
     */
  sealed  class myclass
    {
        internal void Method1()
        {
            Console.WriteLine("Method1 is calling");
        }
    }
    class newclass : myclass
    {
        myclass obj = new myclass();
        internal void Method2()
        {
            Console.WriteLine("Method 2 is calling");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            newclass obj=new newclass();
            obj.Method1();
            obj.Method2();
            
        }
    }
}
