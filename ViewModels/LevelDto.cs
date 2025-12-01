namespace MemLite.ViewModels
{
    public class LevelDto
    {
        public int LevelId { get; set; }
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class LevelCreateDto
    {
        public int CourseId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class LevelUpdateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
