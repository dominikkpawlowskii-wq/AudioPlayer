using AudioPlayer.Messages;

namespace AudioPlayer.Views
{
    public partial class AudioPage : UraniumContentPage,
                                     IRecipient<PlayAudioMessage>,
                                     IRecipient<StopPlayAudioMessage>,
                                     IRecipient<PauseAudioPlayMessage>
    {
        public AudioPage(AudioViewModel audioViewModel)
        {
            InitializeComponent();
            BindingContext = audioViewModel;
            WeakReferenceMessenger.Default.RegisterAll(this);
        }

        public void Receive(PlayAudioMessage message)
        {
            if (message.Value)
                mediaElement.Play();
        }

        public void Receive(StopPlayAudioMessage message)
        {
            if(message.Value)
                mediaElement.Stop();
        }

        public void Receive(PauseAudioPlayMessage message)
        {
            if(message.Value)
                mediaElement.Pause();
        }
    }
}
