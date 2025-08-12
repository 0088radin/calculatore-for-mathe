using System;
using calculatore_for_mathe;
Console.WriteLine("enter first number for multiply add true");
int a = int.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add true");
int b = int.Parse(Console.ReadLine());
calculator mult = new calculator();
var x = mult.multiply(a, b);
Console.WriteLine(x);

Console.WriteLine("enter first number for multiply add float");
float c = float.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add float");
float d = float.Parse(Console.ReadLine());
var i = mult.multiply(c, d);
Console.WriteLine(i);

Console.WriteLine("enter first number for multiply add true");
int k = int.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add true");
int h = int.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add true");
int p = int.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add true");
int l = int.Parse(Console.ReadLine());
var o = mult.multiply(k, h, p, l);
Console.WriteLine(o);

Console.WriteLine("enter first number for multiply add float");
float e = float.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add float");
float g = float.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add float");
float r = float.Parse(Console.ReadLine());
Console.WriteLine("enter second number for multiply add float");
float t = float.Parse(Console.ReadLine());
var m = mult.multiply(e, g, r, t);
Console.WriteLine(m);
Console.ReadLine();




class program
{
    public void run()
    {
        var calc = new calculator();
        Console.WriteLine("______ simple calculator ______");
        Console.Write(" first num");
        double numOne = Convert.ToDouble(Console.ReadLine());
        Console.Write(" second num");
        double numTwo = Convert.ToDouble(Console.ReadLine());
        double minusResult = calc.minus(numOne, numTwo);
        Console.WriteLine("___ minus result ___");
        double divisionResult = calc.division(numOne, numTwo);
        Console.WriteLine("___ division result ___");
        Console.WriteLine(" finish ");

    }

}


