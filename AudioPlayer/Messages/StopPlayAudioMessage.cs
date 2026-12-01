namespace AudioPlayer.Messages
{
    public class StopPlayAudioMessage : ValueChangedMessage<bool>
    {
        public StopPlayAudioMessage(bool value) : base(value)
        {
        }
    }
}
