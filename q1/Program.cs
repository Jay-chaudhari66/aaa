namespace q1
{
    interface IInfo<T>
    {
        void showinfo();
        T getdata();
    }

    class Student : IInfo<string>
    {
        public string name { get; set; }
        public int age { get; set; }

        public void showinfo()
        {
            Console.WriteLine("student name: " + name);
            Console.WriteLine("student age: " + age);
        }

        public string getdata()
        {
            return name;
        }
    }

    class Teacher : IInfo<string>
    {
        public string name { get; set; }
        public string subject { get; set; }

        public void showinfo()
        {
            Console.WriteLine("teacher name: " + name);
            Console.WriteLine("subject: " + subject);
        }

        public string getdata()
        {
            return name;
        }
    }

    class Employee : IInfo<string>
    {
        public string name { get; set; }
        public string department { get; set; }

        public void showinfo()
        {
            Console.WriteLine("employee name: " + name);
            Console.WriteLine("department: " + department);
        }

        public string getdata()
        {
            return name;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<IInfo<string>> list = new List<IInfo<string>>();

            Console.WriteLine("enter student details");
            Console.Write("enter name: ");
            string studentName = Console.ReadLine();

            Console.Write("enter age: ");
            int studentAge = Convert.ToInt32(Console.ReadLine());

            list.Add(new Student
            {
                name = studentName,
                age = studentAge
            });

            Console.WriteLine();
            Console.WriteLine("enter teacher details");
            Console.Write("enter name: ");
            string teacherName = Console.ReadLine();

            Console.Write("enter subject: ");
            string subject = Console.ReadLine();

            list.Add(new Teacher
            {
                name = teacherName,
                subject = subject
            });

            Console.WriteLine();
            Console.WriteLine("enter employee details");
            Console.Write("enter name: ");
            string employeeName = Console.ReadLine();

            Console.Write("enter department: ");
            string department = Console.ReadLine();

            list.Add(new Employee
            {
                name = employeeName,
                department = department
            });

            Console.WriteLine();
            Console.WriteLine("information");

            foreach (IInfo<string> item in list)
            {
                item.showinfo();
                Console.WriteLine("data: " + item.getdata());
                Console.WriteLine();
            }
        }
    }
}