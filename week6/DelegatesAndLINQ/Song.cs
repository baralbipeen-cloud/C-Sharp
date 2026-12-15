namespace DelegatesAndLINQ
{
    public class Song
    {
        public string Title { get; set; } = "";
        public int DurationSeconds { get; set; }

        public Song(string title, int durationSeconds)
        {
            Title = title;
            DurationSeconds = durationSeconds;
        }

        public string Describe() => $"{Title} ({DurationSeconds / 60}m {DurationSeconds % 60}s)";
    }
}
