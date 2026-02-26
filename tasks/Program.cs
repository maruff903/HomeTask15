
//Task1

List<T> MergeWithoutDuplicates<T>(List<T> list1, List<T> list2)
{
    var result = new List<T>(list1);

    foreach (var item in list2)
    {
        if (!result.Contains(item))
        {
            result.Add(item);
        }
    }

    return result;
}

var list1 = new List<int> { 1, 2, 3 };
var list2 = new List<int> { 3, 4, 5 };

var result = MergeWithoutDuplicates(list1, list2);

Console.WriteLine(string.Join(", ", result));


//Task2

List<string> strings = new List<string>();








