namespace AudioPlayer.Messages
{
    public class PauseAudioPlayMessage : ValueChangedMessage<bool>
    {
        public PauseAudioPlayMessage(bool value) : base(value)
        {
        }
    }
}
