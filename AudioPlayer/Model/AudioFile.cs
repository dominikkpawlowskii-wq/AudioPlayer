namespace AudioPlayer.Model
{
    public partial class AudioFile : ObservableObject
    {
        [ObservableProperty]
        public partial string Path { get; set; }
        [ObservableProperty]
        public partial string Name { get; set; }
        [ObservableProperty]
        public partial string Author { get; set; }
        [ObservableProperty]
        public partial TimeSpan Duration { get; set; }
        [ObservableProperty]
        public partial string DurationToString { get; set; }
        [ObservableProperty]
        public partial ImageSource Image { get; set; }
        [ObservableProperty]
        public partial bool IsPlay { get; set; }
        [ObservableProperty]
        public partial bool IsAnimPlay { get; set; }
        [ObservableProperty]
        public partial Color TextColor { get; set; }
    }
}
