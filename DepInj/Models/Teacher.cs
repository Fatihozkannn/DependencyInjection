namespace DepInj.Models
{
    public class Teacher : ITeacher
    {
        
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Teacher() { }

        public string GetInfo()
        {
            return $"Teacher: {FirstName} {LastName}";
        }
    }
}
