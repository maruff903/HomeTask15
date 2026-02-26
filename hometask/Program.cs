using a;

Student s = new Student("Ali", "Dushanbe");
s.AddCourseGrade("Math", 90);
s.AddCourseGrade("Physics", 80);

Console.WriteLine(s);
s.PrintGrades();
Console.WriteLine("Average: " + s.GetAverageGrade());

Console.WriteLine();


Teacher t = new Teacher("Mr. Karim", "Khujand");

Console.WriteLine(t.AddCourse("Math"));
Console.WriteLine(t.AddCourse("Math"));
Console.WriteLine(t.RemoveCourse("Math"));
Console.WriteLine(t.RemoveCourse("Math"));

Console.WriteLine(t);