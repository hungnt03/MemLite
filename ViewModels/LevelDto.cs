namespace MemLite.ViewModels
{
    public class LevelDto
    {
        public int LevelId { get; set; }
        public int CourseId { get; set; }
        public string LevelName { get; set; }
        public int SortOrder { get; set; }
    }

    public class LevelCreateDto
    {
        public int CourseId { get; set; }
        public string LevelName { get; set; }
        public int SortOrder { get; set; } = 0;
    }

    public class LevelUpdateDto
    {
        public string LevelName { get; set; }
        public int SortOrder { get; set; }
    }
}
