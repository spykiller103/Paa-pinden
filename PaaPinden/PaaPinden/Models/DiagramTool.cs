namespace PaaPinden.Models
{
    public class DiagramTool
    {
        public const int Rows = 16;
        public const int Columns = 20;
        public string[,] cells = new string[Rows, Columns];
        public string selectedColor = "#ad4b3b";
        public string projectName = "Mit nye strikkeprojekt";
        public string selectedYarn = "Bomuld";
        public string selectedNeedleSize = "4 mm";
        public bool isPainting;
        public bool isSaving;
        public string? saveError;

        public List<Project> Projects { get; set; } = new();
    }
}
