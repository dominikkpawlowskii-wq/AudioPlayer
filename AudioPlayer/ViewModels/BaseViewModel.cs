namespace AudioPlayer.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        [ObservableProperty]
        public partial bool IsBusy {  get; set; }
        [ObservableProperty]
        public partial string Title {  get; set; }
        public bool IsNotBusy =>!IsBusy;
    }
}
