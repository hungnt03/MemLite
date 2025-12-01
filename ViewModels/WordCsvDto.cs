namespace MemLite.ViewModels
{
    public class WordDto
    {
        public int WordId { get; set; }
        public int LevelId { get; set; }
        public string Text { get; set; }
        public string Meaning { get; set; }
        public string Example { get; set; }
        public string AudioUrl { get; set; }
        public string ImageUrl { get; set; }
    }

    public class WordCreateDto
    {
        public int LevelId { get; set; }
        public string Text { get; set; }
        public string Meaning { get; set; }
        public string Example { get; set; }
        public string AudioUrl { get; set; }
        public string ImageUrl { get; set; }
    }

    public class WordUpdateDto
    {
        public string Text { get; set; }
        public string Meaning { get; set; }
        public string Example { get; set; }
        public string AudioUrl { get; set; }
        public string ImageUrl { get; set; }
    }
}
