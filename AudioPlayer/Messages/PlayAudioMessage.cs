namespace AudioPlayer.Messages
{
    public class PlayAudioMessage : ValueChangedMessage<bool>
    {
        public PlayAudioMessage(bool value) : base(value)
        {

        }
    }
}
