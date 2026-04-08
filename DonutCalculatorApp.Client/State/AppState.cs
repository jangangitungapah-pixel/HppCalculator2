namespace DonutCalculatorApp.Client.State;

public sealed class AppState
{
    private bool _isLoading;
    private bool _isDarkMode;
    private string? _userInfo;

    public event Action? StateChanged;

    public bool IsLoading
    {
        get => _isLoading;
        private set => _isLoading = value;
    }

    public string? UserInfo
    {
        get => _userInfo;
        private set => _userInfo = value;
    }

    public bool IsDarkMode
    {
        get => _isDarkMode;
        private set => _isDarkMode = value;
    }

    public void SetLoading(bool isLoading)
    {
        IsLoading = isLoading;
        NotifyStateChanged();
    }

    public void SetUserInfo(string? userInfo)
    {
        UserInfo = userInfo;
        NotifyStateChanged();
    }

    public void SetDarkMode(bool isDarkMode)
    {
        IsDarkMode = isDarkMode;
        NotifyStateChanged();
    }

    public void ToggleDarkMode()
    {
        IsDarkMode = !IsDarkMode;
        NotifyStateChanged();
    }

    public void ClearUserInfo()
    {
        UserInfo = null;
        NotifyStateChanged();
    }

    public void NotifyStateChanged()
    {
        StateChanged?.Invoke();
    }
}
