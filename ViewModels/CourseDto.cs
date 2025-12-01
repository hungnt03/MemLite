namespace MemLite.ViewModels
{
    // Dùng khi trả về API
    public class CourseDto
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int UserId { get; set; }
    }

    // Dùng khi tạo mới
    public class CourseCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int UserId { get; set; }
    }

    // Dùng khi update
    public class CourseUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
