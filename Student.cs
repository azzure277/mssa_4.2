namespace mssa_4._2
{
    public class Student
    {
        public string StudentId { get; set; }
        public string StudentFirstName { get; set; }
        public string StudentLastName { get; set; }
        public double GPA { get; set; }
        public string DisplayInfo => $"{StudentId} - {StudentFirstName} {StudentLastName} (GPA: {GPA})";
    }
}