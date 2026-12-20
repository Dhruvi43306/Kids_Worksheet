namespace kids_app.Dto.Addition
{
    public class NumberLineOptionDto
    {
        public string Label { get; set; } = string.Empty;

        // Path stores the sequence of numbers.
        public List<int> Path { get; set; } = new List<int>();

        public int FinalNumber { get; set; }

        public bool IsCorrect { get; set; }
    }
}
