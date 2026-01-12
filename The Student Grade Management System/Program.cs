using System;
using static System.Net.Mime.MediaTypeNames;
namespace StudentGradeManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            GradeManager manager = new GradeManager();
            manager.Run();
        }
    }

    class Student
    {
        // properties and fields
        public int Id { get; set; }
        public string Name { get; set; }
        public List<double> Grades { get; set; } = new List<double>();

        // Constructor
        public Student(int id, string name)
        {
            this.Name = name;
            this.Id = id;

        }
        public void AddGrade()
        {

            bool response = true;
            while (response)
            {
                Console.Write("Enter grade between 1-100: ");
                double grade = Convert.ToDouble(Console.ReadLine());

                if (grade < 1 || grade > 100)
                {

                    Console.WriteLine("Invalid grade. Must be between 1 and 100");
                }
                else
                {
                    Grades.Add(grade);
                    Console.WriteLine($"{grade} has been added");
                    response = false;
                }
            }
        }
        public void DisplayGrade()
        {
            if (Grades.Count < 1)
            {
                Console.WriteLine($"No grades recorded {Name}.");
            }
            else
            {
                Console.WriteLine($"=====Grades for {Name}======");

                for (int i = 0; i < Grades.Count; i++)
                {
                    Console.WriteLine($"{i + 1}." + Grades[i]);
                }
            }


        }
        public void CalculateAverage()
        {
            if (Grades.Count < 1)
            {
                Console.WriteLine($"There are no grades to calculate the average for {Name}.");
            }
            else
            {
                double total = 0;
                double average;

                for (int i = 0; i < Grades.Count; i++)
                {
                    total = total + Grades[i];


                }
                average = total / Grades.Count;
                Console.WriteLine($"Average for {Name} is: {average:F2} ");
            }
        }
        public void ShowHighestGrade()
        {
            if (Grades.Count == 0)
            {
                Console.WriteLine($"There are no grades for {Name}");
            }
            else
            {
                double highest = Grades[0];

                for (int i = 0; i < Grades.Count; i++)
                {
                    if (highest < Grades[i])
                    {
                        highest = Grades[i];
                    }
                }
                Console.WriteLine($"The highest grade for {Name} is {highest:F2}");
            }

        }
        public void ShowLowestGrade()
        {
            if (Grades.Count == 0)
            {
                Console.WriteLine($"There are no grades for {Name}");
            }
            else
            {
                double lowest = Grades[0];

                for (int i = 0; i < Grades.Count; i++)
                {
                    if (lowest > Grades[i])
                    {
                        lowest = Grades[i];
                    }
                }
                Console.WriteLine($"The lowest grade for {Name} is {lowest:F2}");
            }

        }
        public void RemoveGrade()
        {
            if (Grades.Count == 0)
            {
                Console.WriteLine("There is no grade to remove");
            }
            else
            {

                for (int i = 0; i < Grades.Count; i++)
                {
                    Console.WriteLine($"{i + 1}.  {Grades[i]}");
                }

                Console.WriteLine("Enter number of grade that you want to delete");
                int number = Convert.ToInt32(Console.ReadLine());

                if (number > 0 && number <= Grades.Count)
                {
                    int grade = number - 1;

                    Grades.RemoveAt(grade);
                    Console.WriteLine($"Grade at position {number} has been removed");

                    for (int i = 0; i < Grades.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {Grades[i]}");
                    }

                }
                else
                {
                    Console.WriteLine("Error, grade number must be between the list provided");
                }
            }
        }
    }
    class GradeManager
    {
        private List<Student> students = new List<Student>(); // field

        void AddStudent()
        {
            try
            {
                Console.Write("Enter student ID: ");
                string answer = Console.ReadLine();
                int id = Convert.ToInt32(answer);

                // Checking if id exists
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].Id == id)
                    {
                        Console.WriteLine("A student with this id already exists");
                        return;
                    }
                }

                // Asking for the name
                Console.Write("Enter student name: ");
                string name = Console.ReadLine();

                if (name == "")
                {
                    Console.WriteLine("Please fill in your name to continue");
                    return;
                }

                // Creating and adding a new student
                Student newStudent = new Student(id, name);
                students.Add(newStudent);

                Console.WriteLine("Student Added successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occurred.");
            }
        }
        void DisplayAllStudents()
        {
            if(students.Count == 0)
            {
                Console.WriteLine("No students found");
                return;
            }
            else
            {
                Console.WriteLine("List of all students");
                foreach (Student person in students)
                {
                    Console.WriteLine("ID" + " " + person.Id + "," + " " + "Name: " + person.Name);
                }
            }
        }
        Student FindStudentById()
        {
            Console.WriteLine("Enter student ID");
            int input = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < students.Count; i++)
            {
                if (students[i].Id == input)
                {
                    return students[i]; // returns student object
                }
               
            }
            return null; // student not found
            
        }
        public void Run()
        {
            bool loop = true;

            while (loop)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=======Main menu=======");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Display All Students");
                Console.WriteLine("3. Find Student By Id");
                Console.WriteLine("4. Exit");
                Console.WriteLine("========================");
                Console.ForegroundColor= ConsoleColor.White;

                Console.WriteLine("Enter your choice by number");
                int input = Convert.ToInt32(Console.ReadLine());

                switch (input)
                {
                    case 1:
                            AddStudent();
                        break;
                        case 2:
                        DisplayAllStudents();
                        break;
                        case 3:
                        Student found = FindStudentById();
                        if (found == null)
                        {
                            Console.WriteLine("Not Found");
                        }
                        else
                        {
                            StudentMenu(found);
                        }
                            break;
                        case 4:
                        loop = false;
                        Console.WriteLine("Thanks for visiting");
                        Console.WriteLine();
                        break;
                    default:
                        Console.WriteLine("Invalid option, please try again");
                        break;
                }


            }
        }
        void StudentMenu(Student found)
        {
                      
               
                bool repeat = true;

                while (repeat)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("=======Student menu=======");
                    Console.WriteLine("1. Add Grade");
                    Console.WriteLine("2. Remove Grade");
                    Console.WriteLine("3. Display Grade");
                    Console.WriteLine("4. Calculate Average");
                    Console.WriteLine("5. Find Highest Grade");
                    Console.WriteLine("6. Find Lowest Grade");
                    Console.WriteLine("7. Exit");
                    Console.WriteLine("========================");
                    Console.ForegroundColor = ConsoleColor.White;

                    Console.WriteLine("Enter your choice by number");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                {
                    case 1:
                        found.AddGrade();
                        break;
                        case 2:
                        found.RemoveGrade();
                        break;
                        case 3:
                        found.DisplayGrade();
                        break;
                        case 4:
                        found.CalculateAverage();
                        break;
                        case 5:
                        found.ShowHighestGrade();
                        break;
                        case 6:
                        found.ShowLowestGrade();
                        break;
                        case 7:
                        repeat = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;

                         
                        
                }
                    
                        
                            
                                
                }
            }
        }



    }


