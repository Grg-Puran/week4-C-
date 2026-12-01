namespace ClassObjectMethods
{
    public class Student
    {
        // TODO 1: three instance fields for student details
        public string Name= "";
        public int Age= 0;
        public string Course = "";

        public static int? StudentCount; // Static field to keep track of the number of students
        
        // TODO 2: one static field shared by all students
        public static string SchoolName = "ICP university"; // Static field for school name
    }
}
