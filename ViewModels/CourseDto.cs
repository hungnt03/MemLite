namespace MemLite.ViewModels
{
    public class CourseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class CourseCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class CourseUpdateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
