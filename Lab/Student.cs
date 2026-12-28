using System;

public class Student
{
    private Person person;
    private Education education;
    private int groupNumber;
    private Exam[] exams;

    public Student(Person person, Education education, int groupNumber)
    {
        this.person = person;
        this.education = education;
        this.groupNumber = groupNumber;
        exams = new Exam[0];
    }

    public Student() : this(new Person(), Education.Specialist, 0)
    {
    }

    public Person Person
    {
        get { return person; }
        set { person = value; }
    }

    public Education Education
    {
        get { return education; }
        set { education = value; }
    }

    public int GroupNumber
    {
        get { return groupNumber; }
        set { groupNumber = value; }
    }

    public Exam[] Exams
    {
        get { return exams; }
        set { exams = value ?? new Exam[0]; }
    }

    public double AverageGrade
    {
        get
        {
            int sum = 0;
            int count = 0;

            foreach (Exam exam in exams)
            {
                if (exam != null)
                {
                    sum += exam.Grade;
                    count++;
                }
            }

            return count == 0 ? 0 : (double)sum / count;
        }
    }

    public bool this[Education education]
    {
        get { return this.education == education; }
    }

    public void AddExams(params Exam[] newExams)
    {
        if (newExams == null || newExams.Length == 0)
        {
            return;
        }

        int oldLength = exams.Length;
        Array.Resize(ref exams, oldLength + newExams.Length);
        Array.Copy(newExams, 0, exams, oldLength, newExams.Length);
    }

    public override string ToString()
    {
        string result = $"Студент: {person}\n" +
                        $"Форма обучения: {education}\n" +
                        $"Номер группы: {groupNumber}\n" +
                        "Экзамены:";

        if (exams.Length == 0)
        {
            return result + " нет";
        }

        foreach (Exam exam in exams)
        {
            if (exam != null)
            {
                result += $"\n  {exam}";
            }
        }

        return result;
    }

    public virtual string ToShortString()
    {
        return $"Студент: {person}\n" +
               $"Форма обучения: {education}\n" +
               $"Номер группы: {groupNumber}\n" +
               $"Средний балл: {AverageGrade:F2}";
    }
}
