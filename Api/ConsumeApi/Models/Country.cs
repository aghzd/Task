namespace ConsumeApi.Models
{
    public class Country:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}