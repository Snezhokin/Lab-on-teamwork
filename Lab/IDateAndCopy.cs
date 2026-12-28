using System;

public interface IDateAndCopy
{
    DateTime Date { get; set; }
    object DeepCopy();
}
