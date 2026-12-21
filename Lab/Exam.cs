namespace Lab;

public class Exam
{
    public string Subject { get; set; } = "";
    public int Grade { get; set; }
    public DateTime ExamDate { get; set; }

    public Exam()
    {
        Subject = "Unknown";
        Grade = 0;
        ExamDate = DateTime.Today;
    }

    public Exam(string subject, int grade, DateTime examDate)
    {
        Subject = subject;
        Grade = grade;
        ExamDate = examDate;
    }

    public override string ToString()
    {
       return $"{Subject}, {Grade}, {ExamDate:dd.MM.yyyy}";
    }
}