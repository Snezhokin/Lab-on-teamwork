using System;

public class Test
{
    public string Subject { get; set; }
    public bool Passed { get; set; }

    public Test()
    {
        Subject = "Unknown";
        Passed = false;
    }

    public Test(string subject, bool passed)
    {
        Subject = subject;
        Passed = passed;
    }

    public override string ToString()
    {
        return $"Предмет: {Subject}, Сдан: {Passed}";
    }
}
