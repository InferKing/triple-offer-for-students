/// <summary>
/// Unity-facing provider, который создаёт или возвращает presenter окна.
/// </summary>
public interface IWindowPresenterProvider
{
    IWindowPresenter GetPresenter();
}
