namespace AugAI.Models
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string RollNo { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class TeacherDedail
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string Salary { get; set; } = string.Empty;

        public string Counry { get; set; } = string.Empty;
    }
}
