namespace DepInj.Models
{
    public interface ITeacher 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public void GetInfo();
    }
}
