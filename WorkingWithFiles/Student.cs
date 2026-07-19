namespace WorkingWithFiles;

class Student 
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }

    public override string ToString() =>
        @$"
            Name : {Name}
            Age  : {Age}
            GPA  : {GPA}
        ";
}