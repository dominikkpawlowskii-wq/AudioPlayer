using AudioPlayer.Model;

namespace AudioPlayer.Interfaces
{
    public interface IFileAudioService
    {
        public Task<List<AudioFile>> GetAudioFiles(FilePickerFileType filePickerFileType);
        public AudioFile GetDataFromFile(FileResult fileResult);
    }
}
