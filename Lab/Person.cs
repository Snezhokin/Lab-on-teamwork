using System;

public class Person
{
    private string name;
    private string surname;
    private DateTime birthDate;

    public Person(string name, string surname, DateTime birthDate)
    {
        this.name = name;
        this.surname = surname;
        this.birthDate = birthDate;
    }

    public Person() : this("Неизвестно", "Неизвестно", new DateTime(2000, 1, 1))
    {
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Surname
    {
        get { return surname; }
        set { surname = value; }
    }

    public DateTime BirthDate
    {
        get { return birthDate; }
        set { birthDate = value; }
    }

    public int BirthYear
    {
        get { return birthDate.Year; }
        set { birthDate = new DateTime(value, birthDate.Month, Math.Min(birthDate.Day, DateTime.DaysInMonth(value, birthDate.Month)), birthDate.Hour, birthDate.Minute, birthDate.Second, birthDate.Millisecond); }
    }

    public override string ToString()
    {
        return $"Имя: {name}, фамилия: {surname}, дата рождения: {birthDate:dd.MM.yyyy}";
    }

    public virtual string ToShortString()
    {
        return $"{name} {surname}";
    }
}
