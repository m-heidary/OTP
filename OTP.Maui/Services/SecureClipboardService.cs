namespace OTP.Maui.Services;

public sealed class SecureClipboardService
{
    private readonly TimeSpan _clearDelay;
    private CancellationTokenSource? _clearCts;

    public SecureClipboardService(TimeSpan? clearDelay = null)
    {
        _clearDelay = clearDelay ?? TimeSpan.FromSeconds(30);
    }

    public async Task CopyOtpAsync(string otpCode)
    {
        await CopyTextAsync(otpCode, _clearDelay);
    }

    public async Task CopyTextAsync(string text, TimeSpan? clearDelay = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        _clearCts?.Cancel();
        _clearCts = new CancellationTokenSource();

        await Clipboard.Default.SetTextAsync(text);

        TimeSpan delay = clearDelay ?? _clearDelay;
        _ = ClearAfterDelayAsync(text, delay, _clearCts.Token);
    }

    private async Task ClearAfterDelayAsync(string copiedText, TimeSpan delay, CancellationToken token)
    {
        try
        {
            await Task.Delay(delay, token);
            if (token.IsCancellationRequested || !Clipboard.Default.HasText)
                return;

            string current = await Clipboard.Default.GetTextAsync() ?? string.Empty;
            if (string.Equals(current, copiedText, StringComparison.Ordinal))
                await Clipboard.Default.SetTextAsync(string.Empty);
        }
        catch (OperationCanceledException)
        {
        }
        catch
        {
            // Clipboard access may fail on some platforms when app is backgrounded.
        }
    }
}
