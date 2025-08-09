namespace Lecture
{
    internal class Program
    {
        static void Print(A a1)//Generalization [You can pass any object to this parameter that of type inherit from [A] ]
        {
            Console.WriteLine(a1.Add());
        }
        static void PrintArea(Shape s)//Generalization
        {
            Console.WriteLine(s.CalcArea());
        }

        static int mul(params int[]arr)
        {
            int sum = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }
        static void Main()
        {
            int[] arr = new int[8] { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine(mul(5,10,20,30,40,50));//155
            Console.WriteLine(mul(arr));//36
        }

        static void Main1(string[] args)
        {
            //A a1 = new A(10, 20);
            //Console.WriteLine(a1.Add());//30

            //B b1 = new B(10, 20, 30);
            //Console.WriteLine(b1.Add());//60

            #region Before Virtual & Override
            //A a2 = b1;//Reference Of Parent Refer To Object Of Child. [Valid and reference can only see data of parent class inside the child class]
            //a2.PrintA();// x = 10 - y = 20

            //Console.WriteLine();

            //Console.WriteLine(a2.Add());//30
            ////Execute Add() of parent A
            ////if you need to execute Add() of child class you must make Override, by make parent method [Virtual/Abstract/override] and override it in Child
            ////To Execute The Last override of this method 
            #endregion

            #region After Virtual & Override
            //A a2 = b1;//Reference Of Parent Refer To Object Of Child. [Valid and reference can only see data of parent class inside the child class]
            //a2.PrintA();// x = 10 - y = 20

            //Console.WriteLine();

            //Console.WriteLine(a2.Add());//60
            ////Execute Add() of Child B
            ////Add x+y+z 
            #endregion

            //A a3 = b1;
            //Console.WriteLine(a3.Add());

            //a3 = new C();
            //Console.WriteLine(a3.Add());

            //B b1 = new B(10, 20,30);
            //C c1 = new C();

            //Print(b1);
            //Print(c1);


            #region Before use Virtual & override [Static Binding].

            //Rectangle r1 = new Rectangle(5, 6);
            //r1.Print();//Dim1 = 5 - Dim2 = 6
            //Console.WriteLine($"\n{r1.CalcArea()}");//30

            //Triangle t1 = new Triangle(10, 15);
            //t1.Print();//Dim1 = 10 - Dim2 = 15
            //Console.WriteLine($"\n{t1.CalcArea()}");//75 

            #endregion

            #region After use Virtual & override [Dynamic Binding].

            //Rectangle r1 = new Rectangle(5, 6);
            //PrintArea(r1);

            //Triangle t1 = new Triangle(10, 15);
            //PrintArea(t1);

            #endregion


            #region Summation Of Shapes Areas

            //Shape[] Shapes = new Shape[3]
            //    {
            //    new Rectangle(1,2),
            //    new Triangle(5,6),
            //    new Rectangle(7,8)
            //    };

            //float sum = 0;
            //for (int i = 0; i < Shapes.Length; i++)
            //{
            //    sum += Shapes[i].CalcArea();
            //}
            //Console.WriteLine($"Areas Summation = {sum}");

            #endregion

            //Square s1 = new Square(10);
            //s1.SetDim2(20);
            //s1.Print();
            //Console.WriteLine();
            //Console.WriteLine(s1.CalcArea());

            //Shape shape = s1;
            //shape.SetDim1(80);
            //shape.Print();
            //Console.WriteLine();
            //Console.WriteLine(s1.CalcArea());

            //Circle c = new Circle(10);
            //PrintArea(c);//314 

            Square s1 = new Square(10);
            Rectangle r1 = new Rectangle(10,20);
            Triangle t1 = new Triangle(11,15);

            Console.WriteLine(s1.ToString());
            Console.WriteLine(r1.ToString());
            Console.WriteLine(t1.ToString());
        }
    }
}
