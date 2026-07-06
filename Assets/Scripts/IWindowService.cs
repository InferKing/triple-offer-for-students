/// <summary>
/// Общий контракт сервиса, который открывает и закрывает окна по строковому id.
/// </summary>
public interface IWindowService
{
    void Open(string windowId);
    void Close(string windowId);
    bool IsOpen(string windowId);
}
