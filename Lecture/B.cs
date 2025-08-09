using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecture
{
    internal class B : A
    {
        #region Fields

        int z;

        #endregion

        #region Setters & Getters Methods

        public void SetZ(int _z) => z = _z;
        public int GetZ() => z;

        #endregion

        #region Constructors

        public B()
        {
            z = 0;
            Console.WriteLine("(B) ParameterLess Ctor!");
        }

        public B(int _value) : base(_value)
        {
            z = _value;
        }

        public B(int _x,int _y,int _z) : base(_x,_y)
        {
            z = _z;
        }

        #endregion

        #region Another Methods

        public void PrintB()
        {
            PrintA();
            Console.WriteLine($" - z = {z}");
        }

        //public new int Add()//Hide Implementation Of Parent Add() Method
        //{
        //    return base.Add() + z;
        //}

        public override int Add()//Override the Parent Method To Add Extra Implementation
        {
            Console.WriteLine("Add B Called");
            return base.Add() + z;
        }

        #endregion

    }
}
