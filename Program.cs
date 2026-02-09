using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace Contains3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solution 1
            Console.WriteLine(Containsnum(7201432));
            Console.WriteLine(Containsnum(87501));
            Console.WriteLine(Containsnum(3));
            Console.WriteLine(Containsnum(1));
            Console.WriteLine(Containsnum(13));
            Console.WriteLine(Containsnum(456));
            Console.WriteLine(Containsnum(0));
            Console.WriteLine(Containsnum(-13));

            //soltuion2
            Divisibleby2Or3(15, 30);
            Divisibleby2Or3(2, 90);
            Divisibleby2Or3(7, 12);





            char[] s = ['h', 'e', 'l', 'l', 'o'];
            //ReverseString(s);
            ReverseString(s);
            Console.WriteLine(s);




            //Console.Write($"\"{s[i]}\",");

            ////}

            static bool Containsnum(int num)
            {
                while (num > 0)
                {
                    if (num % 10 == 3)
                    {
                        return true;
                    }
                    num = (num / 10);

                }
                return false;
            }

            static void Divisibleby2Or3(int num, int num2)
            {
                if (num % 2 == 0 || num % 3 == 0 && (num2 % 2 == 0 || num2 % 3 == 0))
                {
                    int product = num * num2;
                    Console.WriteLine(product);
                }
                else
                {
                    int sum = num + num2;
                    Console.WriteLine(sum);
                }
            }


            static void ReverseString(char[] letters)
            {
                int index1 = 0;
                int index2 = letters.Length - 1;
                while (index1 < index2)
                {
                        char x = letters[index1];
                        letters[index1] = letters[index2];
                        letters[index2] = x;
                        index1 = index1 + 1;
                        index2 = index2 - 1;
                }

               
            }
        }
    }
}

  





