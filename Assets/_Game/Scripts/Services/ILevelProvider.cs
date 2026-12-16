using TidyMeow.Data;

namespace TidyMeow.Services
{
    /// <summary>Turns authoring data into a playable level (procedural, hand-made, remote...).</summary>
    public interface ILevelProvider
    {
        LevelData Build(LevelConfig config);
    }
}
