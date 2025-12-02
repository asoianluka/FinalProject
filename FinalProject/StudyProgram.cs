namespace FinalProject
{
    public class StudyProgram
    {
        public string Title { get; set; }
        public int DurationYears { get; set; }

        public StudyProgram(string title, int durationYears)
        {
            Title = title;
            DurationYears = durationYears;
        }

        public override string ToString()
        {
            return $"{Title} ({DurationYears} years)";
        }
    }
}