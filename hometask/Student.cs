namespace a;
public class Student : Person
{
    private int numCources = 0;
    private string[] cources = new string[10];
    private int[] grades = new int[10];

    public Student(string name, string address) : base(name, address) { }


    public void AddCources(string cource, int grade)
    {
        courses[numCourses] = cource;
        grades[numCourses] = grade;
        numCourses++;

    }
    public void PrintGrades()
    {

        for (int i = 0; i < numCourses; i++)
        {
            Console.WriteLine($"{courses[i]}: {grades[i]}");

        }

    }
    public double AvarageGrade()
    {

        int sum = 0;
        for (int i = 0; i < numCourses; i++)
        {
            sum += grades[i];
        }

        return numCourses == 0 ? 0 : (double)sum / numCourses;
    }

}