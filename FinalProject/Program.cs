namespace FinalProject
{
    class Program
    {
        static void Main(string[] args)
        {
            StudyProgram cs = new StudyProgram("Computer Science", 4);
            StudyProgram business = new StudyProgram("Business Administration", 3);

            StudentManager manager = new StudentManager();

            manager.AddStudent(new Student(1, "Luka", 20, cs));
            manager.AddStudent(new Student(2, "Anna", 19, business));

            manager.PrintAllStudents();

            Console.WriteLine("\nFind student with ID = 1:");
            Console.WriteLine(manager.GetStudentById(1));

            Console.WriteLine("\nRemoving student with ID = 2...");
            manager.RemoveStudent(2);

            Console.WriteLine("\nAfter removal:");
            manager.PrintAllStudents();

            Console.ReadLine();
        }
    }
}
