internal class Program
{
    private static void Main(string[] args)
    {
        #region 1ci

        int firstNumber = 0; Console.WriteLine(firstNumber);
        int secondNumber = 1; Console.WriteLine(secondNumber);
        int thirdNumber = firstNumber + secondNumber;

        for (int i = thirdNumber; i < 10; i++)
        {
            thirdNumber = firstNumber + secondNumber;
            Console.WriteLine(thirdNumber);
            firstNumber = secondNumber;
            secondNumber = thirdNumber;
        }
        #endregion

        #region 2ci 
        //int x = 20;
        //int y = 4;
        //int max = 0;
        //for (int i = 0; i <= x; i++)
        //{
        //    if (i % y == 0 && i > max) max = i;
        //}
        //if (max == 0) Console.WriteLine("-1");
        //else Console.WriteLine(max);
        #endregion

        #region 3cü
        //int n = 15;
        //for (int i = 1; i <= n; i++)
        //{
        //    if (n % i == 0) Console.WriteLine(i);
        //}
        #endregion

        #region 4cü
        //int a = -839563;
        //int k = 0;
        //int max = 0;
        //if (a < 0) a = 0 - a;
        //while (a > 0)
        //{
        //    k = a % 10;
        //    if (k > max) max = k;
        //    a /= 10;

        //}
        //Console.WriteLine(max);

        #endregion

        #region 5ci
        //int month = 4;
        //if (month <= 0) Console.WriteLine("Enter correctly!");
        //else
        //{
        //    if (month == 12 || month <= 2) Console.WriteLine("Winter");
        //    else if (month <= 5) Console.WriteLine("Spring");
        //    else if (month <= 8) Console.WriteLine("Summer");
        //    else if (month <= 11) Console.WriteLine("Autumn");
        //    else Console.WriteLine("Enter correctly!");
        //}
        #endregion
    }
}