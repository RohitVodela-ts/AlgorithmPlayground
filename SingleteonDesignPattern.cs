using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class SingleteonDesignPattern
    {
        public sealed class Singleton1
        {
            private Singleton1() { }
            private static Singleton1 instance = null;
            public static Singleton1 Instance
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new Singleton1();
                    }
                    return instance;
                }
            }
        }

    //    public sealed class Singleton2
    //    {
    //        Singleton2() { }
    //        private static readonly object lock = new object ();
    //private static Singleton2 instance = null;
    //        public static Singleton2 Instance
    //        {
    //            get
    //            {
    //                lock (lock)
    //                    {
    //                        if (instance == null)
    //                        {
    //                            instance = new Singleton2();
    //                        }
    //                        return instance;
    //                    }
    //            }
    //        }
    //    }

        public class Circle()
        {
            public double radius;

            public double Calculate(Func<double,double> op)
            {
                return op(radius);
            }
        }

    }
}
