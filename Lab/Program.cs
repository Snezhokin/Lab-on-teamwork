using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Student student = new Student();
        Console.WriteLine("Студент (кратко):");
        Console.WriteLine(student.ToShortString());

        Console.WriteLine("Форма обучения:");
        Console.WriteLine("Specialist: " + student[Education.Specialist]);
        Console.WriteLine("Bachelor: " + student[Education.Bachelor]);
        Console.WriteLine("SecondEducation: " + student[Education.SecondEducation]);

        student.Person = new Person("Андрей", "Ушаков", new DateTime(2005, 5, 15));
        student.Education = Education.Bachelor;
        student.GroupNumber = 101;
        student.Exams = new Exam[0];

        Console.WriteLine("\nПосле изменения свойств:");
        Console.WriteLine(student.ToString());

        student.AddExams(
            new Exam("Математика", 8, new DateTime(2026, 12, 15)),
            new Exam("Программирование", 10, new DateTime(2026, 12, 18)),
            new Exam("Физика", 9, new DateTime(2026, 12, 20))
        );
        Console.WriteLine("\nПосле добавления экзаменов:");
        Console.WriteLine(student.ToString());

        int nrow, ncolumn;
        while (true)
        {
            Console.Write("\nВведите nrow и ncolumn: ");
            string input = Console.ReadLine();
            if (input == null) return;

            string[] parts = input.Split(new char[] { ' ', ',', ';', '-' },
                StringSplitOptions.RemoveEmptyEntries);
            long total;
            if (parts.Length == 2 &&
                int.TryParse(parts[0], out nrow) &&
                int.TryParse(parts[1], out ncolumn) &&
                nrow > 0 && ncolumn > 0 &&
                (total = (long)nrow * ncolumn) <= 1000000)
            {
                break;
            }
            Console.WriteLine("Введите два положительных целых числа");
        }

        int count = nrow * ncolumn;
        Exam[] oneDim = new Exam[count];
        Exam[,] twoDim = new Exam[nrow, ncolumn];
        Exam[][] jagged = new Exam[nrow][];
        int simpleLength = count / nrow;
        int remainder = count % nrow;

        for (int r = 0; r < nrow; r++)
        {
            jagged[r] = new Exam[simpleLength + (r < remainder ? 1 : 0)];
        }

        for (int i = 0; i < count; i++) oneDim[i] = new Exam();
        for (int r = 0; r < nrow; r++)
        {
            for (int c = 0; c < ncolumn; c++) twoDim[r, c] = new Exam();
            for (int c = 0; c < jagged[r].Length; c++) jagged[r][c] = new Exam();
        }

        int start = Environment.TickCount;
        for (int i = 0; i < count; i++) oneDim[i].Grade = 5;
        int oneTime = unchecked(Environment.TickCount - start);

        start = Environment.TickCount;
        for (int r = 0; r < nrow; r++)
            for (int c = 0; c < ncolumn; c++) twoDim[r, c].Grade = 5;
        int twoTime = unchecked(Environment.TickCount - start);

        start = Environment.TickCount;
        for (int r = 0; r < nrow; r++)
            for (int c = 0; c < jagged[r].Length; c++) jagged[r][c].Grade = 5;
        int jaggedTime = unchecked(Environment.TickCount - start);

        Console.WriteLine($"\nnrow = {nrow}, ncolumn = {ncolumn}");
        Console.WriteLine($"Exam[]: {oneTime} мс");
        Console.WriteLine($"Exam[,]: {twoTime} мс");
        Console.WriteLine($"Exam[][]: {jaggedTime} мс");
    }
}
