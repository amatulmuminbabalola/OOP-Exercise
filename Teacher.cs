public class Teacher : Person
{
    public string Subject;

    public void Teach()
    {
        Console.Write($"Teacher is teaching {Subject}.");
    }
      
}