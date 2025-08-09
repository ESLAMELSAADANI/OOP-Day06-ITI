using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture
{
    internal abstract class A //You don't need to create object from this class | just take reference from it to refer to object of child.
    {
        #region Fields

        int x;
        int y;

        #endregion

        #region Setters & Getters Methods

        //Function Buddet Expression
        public void SetX(int _x) => x = _x;
        public int GetX() => x;
        public void SetY(int _y) => y = _y;
        public int GetY() => y;

        #endregion

        #region Constructors

        public A()
        {
            x = y = 0;
            Console.WriteLine("(A) ParameterLess Ctor!");
        }
        
        public A(int _value)
        {
            x = y = _value;
        }

        public A(int _x,int _y)
        {
            x = _x ;
            y = _y ;
        }

        #endregion

        #region Another Methods

        public void PrintA()
        {
            Console.Write($"x = {x} - y = {y}");
        }

        public virtual int Add()
        {
            Console.WriteLine("Add A Called");
            return x + y;
        }

        #endregion

    }
}
