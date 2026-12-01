namespace AudioPlayer.Services
{
    public class FileAudioService : IFileAudioService
    {
        public List<AudioFile> LoadAudioFile { get; set; }

        public FileAudioService()
        {
            LoadAudioFile = [];
        }

        public async Task<List<AudioFile>> GetAudioFiles(FilePickerFileType customFileType)
        {
            if (LoadAudioFile.Count != 0)
                    LoadAudioFile.Clear();

            PickOptions pickOptions = new()
            {
                FileTypes = customFileType,
            };

            var results = await FilePicker.PickMultipleAsync(pickOptions);

            foreach (var file in results!)
                LoadAudioFile.Add(GetDataFromFile(file));

            return LoadAudioFile;
        }

        public AudioFile GetDataFromFile(FileResult fileResult)
        {
            AudioFile audioFile = new();
            var tFile = TagLib.File.Create(fileResult.FullPath);

            audioFile.Path = fileResult.FullPath;
            audioFile.Name = tFile.Tag.Title ?? fileResult.FileName;
            audioFile.Author = tFile.Tag.FirstPerformer ?? "<Unknown>";
            audioFile.IsPlay = false;
            audioFile.IsAnimPlay = false;
            audioFile.TextColor = Color.FromRgb(0, 0, 0);
            audioFile.Duration = tFile.Properties.Duration;
            audioFile.DurationToString = audioFile.Duration.ToString(@"mm\:ss");
            audioFile.Image = (tFile.Tag.Pictures.Length > 0)
                 ? ImageSource.FromStream(() => new MemoryStream(tFile?.Tag?.Pictures[0].Data.Data!))
                 : ImageSource.FromFile("default_audio_icon.svg");

            return audioFile;
        }
    }
}
