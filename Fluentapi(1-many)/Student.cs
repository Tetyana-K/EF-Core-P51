namespace Fluentapi_1_many_
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
        public string GroupCode { get; set; }
        
        public Group? Group { get; set; }

    }
}