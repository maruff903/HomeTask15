
namespace a;

public class Teacher : Person
{
    private int numCourses = 0;
    private string[] courses = new string[10];

    public Teacher(string name, string address) : base(name, address) { }

    public bool AddCourse(string course)
    {
        for (int i = 0; i < numCourses; i++)
        {
            if (courses[i] == course)
                return false; 
        }

        courses[numCourses++] = course;
        return true;
    }

    public bool RemoveCourse(string course)
    {
        for (int i = 0; i < numCourses; i++)
        {
            if (courses[i] == course)
            {
                for (int j = i; j < numCourses - 1; j++)
                {
                    courses[j] = courses[j + 1];
                }
                numCourses--;
                return true;
            }
        }
        return false; 
    }

    public override string ToString()
    {
        return $"Teacher: {base.ToString()}";
    }
}