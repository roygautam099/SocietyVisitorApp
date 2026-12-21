using System.ComponentModel.Design;

namespace societyvisitorapp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //requirements for the society visitor app

            string firstname, lastname;
            int age;
            string purpose;
            int visitors;
            int unit_no;
            DateTime in_time, out_time;
            bool status;

            void entry()
            {
                status = true;
                DateTime in_time = DateTime.Now;
                Console.WriteLine($"Entered at {in_time}");
            }

            void leaving()
            {
                status = false;
                DateTime out_time = DateTime.Now;
                Console.WriteLine($"Exited at {out_time}");
            }

            void inputname()
            {
                int attempt1 = 3;
            start:
                Console.WriteLine("Enter Your First Name: ");
                string? firstname = Console.ReadLine();

                if(firstname != null && firstname.All(char.IsDigit))
                {
                    
                        Console.WriteLine("First name cannot be a number. Please reattempt.");
                        goto start;
                }

                if (string.IsNullOrEmpty(firstname))
                {
                    attempt1--;
                    if (attempt1 == 0)
                    {
                        Console.WriteLine(" first name cannot be empty.please reattempt,");
                        goto start;
                    }
                    //else if (int.TryParse(firstname, out _))
                    //{
                    //   Console.WriteLine("Please enter a valid first name.");
                    //    goto start;
                    //}
                    else
                    {
                        Console.WriteLine($"You have {attempt1} attempts");
                        goto start;
                    } 
                   
                }
                 int attempt2 = 3;
                 start1:

                Console.WriteLine("Enter Your Last Name: ");
                string? lastname = Console.ReadLine();
                if(lastname != null && lastname.All(char.IsDigit))
                {
                  
                        Console.WriteLine("Last name cannot be a number. Please reattempt.");
                        goto start1;
                }

                if (string.IsNullOrEmpty(lastname))
                {
                    attempt2--;
                    if (attempt2 == 0)
                    {
                        Console.WriteLine("Last name cannot be empty. Please reattempt.");
                        goto start1;
                    }
                    else
                    {
                        Console.WriteLine($"You have {attempt2} attempts");
                        goto start1;
                    }
                }

                Console.WriteLine($"Visitor's full name is {firstname} {lastname}");
            }

            void cal_age()
            {
               start2:
                Console.Write("Enter your age: ");
                int current_age;
                int.TryParse(Console.ReadLine(), out current_age);
                if (current_age > 0 && current_age < 150)
                {
                    age = current_age;
                    Console.WriteLine($"Your age is: {age}");
                }
                else
                {
                    Console.WriteLine("Please enter a valid age ");
                    goto start2;

                }
            }

            void cal_visitor()
            {

                start3:
                Console.WriteLine("Enter the  number of visitor including yourself: ");
               int visitors;
               int.TryParse(Console.ReadLine(), out visitors);

                if (visitors > 0)
                {
                    Console.WriteLine($"total number of visitors are:{visitors}");
                }
                else
                {
                    Console.WriteLine("Please enter Positive number");
                    goto start3;
                }
            }
            void cal_purpose()
            {
                var attempt3 = 1;

            start4:
                Console.WriteLine("Enter Purpose of visit: ");
                string? purpose = Console.ReadLine();
                if (string.IsNullOrEmpty(purpose))
                {
                    attempt3--;
                    if (attempt3 == 0)
                    {
                        Console.WriteLine($"The purpose of visit can't be empty Please reattempt ");
                        goto start4;
                    }
                    else
                    {
                        Console.WriteLine($"you have {attempt3} attempt remain to write a valid purpose.");
                        goto start4;
                    }
                  
                }
               // purpose = name;
               Console.WriteLine($"the purpose of visit is: {purpose}");
            }

            void cal_unit_no()
            {
                start5:
                Console.WriteLine("Enter owner's Unit number");
                int.TryParse(Console.ReadLine(), out int unit_no);
                while (unit_no <= 0)
                {
                    Console.WriteLine("Invalid input");
                    goto start5;
                }
            }

            Console.WriteLine("Welcome to Binary Marvels Society!");
            entry();
            inputname();
            cal_age();
            cal_purpose();
            cal_unit_no();
            cal_visitor();
            leaving();

            Console.WriteLine("Thank you for visiting Binary Marvels Society. Have a great day!");





        }
    }
}
