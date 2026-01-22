namespace Vivyd.ECS.Scenes;

/// <summary>
/// Represents a scene manager.
/// </summary>
public interface ISceneManager
{
    /// <summary>
    /// Loads and initializes a new scene, after cleaning up the currently active scene.
    /// </summary>
    void Load(Scene scene);

    /// <summary>
    /// Updates the scene with the specified time.
    /// </summary>
    void Update(Time time);

    /// <summary>
    /// Draws the scene with the specified time.
    /// </summary>
    void Draw(Time time);
}
