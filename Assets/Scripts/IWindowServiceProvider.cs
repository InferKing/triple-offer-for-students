/// <summary>
/// Unity-facing provider, который собирает и отдаёт готовый IWindowService.
/// </summary>
public interface IWindowServiceProvider
{
    IWindowService GetService();
    string FirstWindowId { get; }
    void OpenFirstWindow();
}
