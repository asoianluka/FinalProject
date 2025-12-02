namespace FinalProject
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public StudyProgram Program { get; set; }

        public Student(int id, string name, int age, StudyProgram program)
        {
            Id = id;
            Name = name;
            Age = age;
            Program = program;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Age: {Age}, Program: {Program.Title}";
        }
    }
}