using System.Collections;
using System.Collections.Generic;

public class StudentEnumerator : IEnumerator
{
    private readonly ArrayList tests;
    private readonly ArrayList exams;
    private readonly List<string> commonSubjects = new List<string>();
    private int index = -1;

    public StudentEnumerator(ArrayList tests, ArrayList exams)
    {
        this.tests = tests;
        this.exams = exams;

        foreach (Test t in tests)
            foreach (Exam e in exams)
                if (t.Subject == e.Subject && !commonSubjects.Contains(t.Subject))
                    commonSubjects.Add(t.Subject);
    }

    public object Current => commonSubjects[index];

    public bool MoveNext()
    {
        index++;
        return index < commonSubjects.Count;
    }

    public void Reset() => index = -1;
}
