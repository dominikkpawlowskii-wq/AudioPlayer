namespace AudioPlayer.ViewModels
{
    public partial class AudioViewModel : BaseViewModel
    {
        public IFileAudioService AudioService { get; set; }
        public ObservableCollection<AudioFile> AudioFiles { get; set; }
        [ObservableProperty]
        public partial AudioFile CurrentAudioFile {  get; set; }
        [ObservableProperty]
        public partial MediaSource MediaSource { get; set; } = null!;
        [ObservableProperty]
        public partial bool IsDisplay {  get; set; } = false;
        [ObservableProperty]
        public partial double ProgressBarPosition { get; set; } = 0.0d;
        [ObservableProperty]
        public partial MediaElementState CurrentState { get; set; } = MediaElementState.None;
        [ObservableProperty]
        public partial TimeSpan CurrentPosition { get; set; }
        [ObservableProperty]
        public partial bool IsItemMove { get; set; } = false;
        public AudioViewModel(IFileAudioService fileAudioService)
        {
            Title = "Audio";
            AudioFiles = [];
            AudioService = fileAudioService;
            CurrentAudioFile = new AudioFile();
        }
        [RelayCommand]
        public async Task LoadFileFromDevice()
        {
            var audiofiles = await AudioService.GetAudioFiles(new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    {DevicePlatform.Android, new string[]{"audio/mpeg"} }
                }));

            foreach (var audiofile in audiofiles)
            {
                if(!AudioFiles.Any(audioF => audioF.Name == audiofile.Name))
                    AudioFiles.Add(audiofile);
            }
        }

        [RelayCommand]
        public void OnClickedItemCollection(AudioFile audioFile)
        {
            WeakReferenceMessenger.Default.Send<StopPlayAudioMessage>(new StopPlayAudioMessage(true));
            CurrentAudioFile.TextColor = Color.FromRgb(0, 0, 0);
            CurrentAudioFile.IsPlay = false;
            CurrentAudioFile.IsAnimPlay = false;

            audioFile.IsPlay = true;
            audioFile.IsAnimPlay = true;
            audioFile.TextColor = Color.FromRgb(214, 91, 15);

            IsDisplay = audioFile.IsPlay;
            MediaSource = FileMediaSource.FromFile(audioFile.Path);
            CurrentAudioFile = audioFile;

            WeakReferenceMessenger.Default.Send<PlayAudioMessage>(new PlayAudioMessage(true));
            CurrentState = MediaElementState.Playing;
        }
        partial void OnCurrentPositionChanged(TimeSpan oldValue, TimeSpan newValue)
        {
            ProgressBarPosition = newValue.TotalMinutes / CurrentAudioFile.Duration.TotalMinutes;
        }
        [RelayCommand]
        public void PlayOrPause()
        {
            if(CurrentState == MediaElementState.Playing)
            {
                CurrentAudioFile.IsAnimPlay = !CurrentAudioFile.IsAnimPlay;
                WeakReferenceMessenger.Default.Send<PauseAudioPlayMessage>(new PauseAudioPlayMessage(true));
            }

            else if(CurrentState == MediaElementState.Paused)
            {
                CurrentAudioFile.IsAnimPlay = !CurrentAudioFile.IsAnimPlay;
                WeakReferenceMessenger.Default.Send<PlayAudioMessage>(new PlayAudioMessage(true));
            }
        }
        [RelayCommand]
        public void NextAudio(AudioFile audioFile)
        {
            int index = AudioFiles.IndexOf(audioFile);

            index++;

            if(index > AudioFiles.Count - 1)
                index = 0;

            OnClickedItemCollection(AudioFiles[index]);
        }
        [RelayCommand]
        public void PreventAudio(AudioFile audioFile)
        {
            int index = AudioFiles.IndexOf(audioFile);

            index--;

            if (index < 0)
                index = AudioFiles.Count - 1;

            OnClickedItemCollection(AudioFiles[index]);
        }

    }
}
