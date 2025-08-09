using System.Numerics;
using System.Transactions;

namespace Lab
{
    internal class Program
    {
        #region Q03 - Factorial Function

        static void Factorial(int num)
        {
            int fact = 1;
            int affectedNum = num;
            while (affectedNum != 0)
            {
                fact *= affectedNum;
                affectedNum--;
            }
            Console.WriteLine($"Factorial Of {num} = {fact}");
        }

        #endregion

        #region Q04 - Power Of 2 Nums

        static int Power(int num01, int num02)
        {
            int power = 1;
            for (int i = 1; i <= num02; i++)
            {
                power *= num01;
            }
            return power;
        }

        #endregion

        #region Q05 - Prime Or Not 

        static bool CheckPrime(int num)
        {
            bool isPrime = true;
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    isPrime = false;
                }
            }
            return isPrime;
        }

        #endregion

        #region Q06 - N of Prime Numbers Before Number

        static int N_ofPrimesBeforeNum(int num)
        {
            int primeCount = 0;
            for (int i = 2; i < num; i++)
            {
                if (CheckPrime(i))
                    primeCount++;
            }
            return primeCount;
        }

        #endregion

        static void Main(string[] args)
        {
            //ConsoleKeyInfo keyInfo;
            #region Q01.1 - Menu_V01_Chars

            //char c;
            //do
            //{
            //    Console.Clear();
            //    Console.WriteLine("New\nDisplay\nExit");
            //    Console.Write("Enter The Character : ");
            //    c = char.Parse(Console.ReadLine());

            //    switch (c)
            //    {
            //        case 'n':
            //        case 'N':
            //            Console.WriteLine("New Item Selected!");
            //            break;
            //        case 'd':
            //        case 'D':
            //            Console.WriteLine("Display Item Selected!");
            //            break;
            //        case 'e':
            //        case 'E':
            //            Console.WriteLine("Exit Selected!");
            //            break;
            //    }
            //    Console.ReadLine();
            //}
            //while (char.ToLower(c) != 'e');

            #endregion

            #region Q01.2 Menu_V02_Keys

            char c;
            ConsoleKeyInfo keyInfo;

            do
            {
                Console.Clear();
                Console.WriteLine("New\nDisplay\nExit");
                Console.Write("Press a key: ");

                keyInfo = Console.ReadKey(true);
                c = keyInfo.KeyChar;

                //Keys
                if (keyInfo.Key == ConsoleKey.UpArrow)
                {
                    Console.WriteLine("You pressed: Up Arrow");
                }
                else if (keyInfo.Key == ConsoleKey.DownArrow)
                {
                    Console.WriteLine("You pressed: Down Arrow");
                }
                else if (keyInfo.Key == ConsoleKey.LeftArrow)
                {
                    Console.WriteLine("You pressed: Left Arrow");
                }
                else if (keyInfo.Key == ConsoleKey.RightArrow)
                {
                    Console.WriteLine("You pressed: Right Arrow");
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine("You pressed: Enter");
                }
                else if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    Console.WriteLine("You pressed: Backspace");
                }
                else
                {
                    // Chars
                    switch (char.ToLower(c))
                    {
                        case 'n':
                            Console.WriteLine("New Item Selected!");
                            break;
                        case 'd':
                            Console.WriteLine("Display Item Selected!");
                            break;
                        case 'e':
                            Console.WriteLine("Exit Selected!");
                            break;
                        default:
                            Console.WriteLine("You pressed: " + c);
                            break;
                    }
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);

            } while (char.ToLower(c) != 'e');

            #endregion

            #region Q02 - 1d Array

            ////Read
            //Console.Write("Enter The Size Of Array:");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];
            //Console.WriteLine("Fill The Array:");
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write($"index {i}: ");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            ////Print
            //Console.Write("Array Values: ");
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write($"{arr[i]} ");
            //}
            //Console.WriteLine("\n=======================");
            ////Sum
            //int sum = 0;
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine($"Summation = {sum}");
            //Console.WriteLine("=======================");

            ////Min Value
            //int min = arr[0];
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    if (min > arr[i])
            //        min = arr[i];
            //}
            //Console.WriteLine($"Min Value = {min}");
            //Console.WriteLine("=======================");

            ////Max Value
            //int max = arr[0];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (max < arr[i])
            //        max = arr[i];
            //}
            //Console.WriteLine($"max Value = {max}");

            ////Search
            //Console.Write("Enter Value To Search On: ");
            //int value = int.Parse(Console.ReadLine());

            //for(int i = 0; i < arr.Length; i++)
            //{
            //    if(value == arr[i])
            //    {
            //        Console.WriteLine($"Value ({value}) Founded at index {i}");
            //    }
            //}

            ////Sort [Home]

            #endregion

            #region Q03 - Factorial Function

            //Console.Write("Enter Num To Get Factorial: ");
            //int num = int.Parse(Console.ReadLine());
            //Factorial(num);

            #endregion

            #region Q04 - Power Of 2 Nums

            //Console.WriteLine("=============== Enter 2 Numbers To Get Number1 Power Number2 ====================");
            //Console.Write("Number 1: ");
            //int num01 = int.Parse(Console.ReadLine());
            //Console.Write("Number 2: ");
            //int num02 = int.Parse(Console.ReadLine());

            //Console.WriteLine(Power(num01,num02));

            #endregion

            #region Q05 - Prime Or Not 

            //Console.Write("Enter Number To Check Prime Or Not: ");
            //int num = int.Parse(Console.ReadLine());
            //bool isPrime = CheckPrime(num);
            //if(isPrime)
            //    Console.WriteLine($"{num} Is Prime Number");
            //else
            //    Console.WriteLine($"{num} Is Not Prime Number");


            #endregion

            #region Q06 - N of Prime Numbers Before Number

            //Console.Write("Enter Number To get N Of Primes Before It: ");
            //int num = int.Parse(Console.ReadLine());

            //int NOfPrimes = N_ofPrimesBeforeNum(num);
            //Console.WriteLine($"Number of primes before {num} = {NOfPrimes}");

            #endregion

            #region Q07 - Long Distance Between 2 Similar Numbers 

            ////Read
            //Console.Write("Enter The Size Of Array: ");
            //int size = int.Parse(Console.ReadLine());
            //int[] arr = new int[size];

            //Console.WriteLine();

            //Console.WriteLine("Fill The Array:");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.Write($"index {i}:");
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //int MaxCells = -1;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    for (int j = arr.Length - 1; j > i; j--)
            //    {

            //        if (arr[i] == arr[j])
            //        {
            //            int cells = j - i;
            //            if (cells > MaxCells)
            //                MaxCells = cells;
            //            break;

            //        }
            //    }
            //};
            //if(MaxCells == -1)
            //    Console.WriteLine("Not Found Similar Numbers!");
            //else
            //    Console.WriteLine($"Max Distance Between 2 similar numbers ={MaxCells-1} ");

            #endregion

        }
    }
}
