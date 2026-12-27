using System.Reflection;
using vatsys;

namespace SELCAL32Extension;

/// <summary>
/// Transmits a SELCAL code in the same way as the send button of the vatSys SELCAL window.
/// </summary>
public static class SelcalTransmitter
{
    const string NetworkInstanceFieldName = "Instance";
    const string SendSelcalMethodName = "SendSELCAL";

    /// <summary>
    /// Transmits the tones of the code, and then sends the code as a text message on the frequencies that are set to
    /// transmit. The task completes when the tones and the text message are sent.
    /// </summary>
    /// <param name="code">The SELCAL code, with or without the hyphen (for example, "AB-1T" or "AB1T").</param>
    public static async Task TransmitAsync(string code, CancellationToken cancellationToken)
    {
        var tones = code.Replace("-", string.Empty).Trim().ToUpperInvariant();
        if (!Selcal32.IsValidCode(tones))
            throw new ArgumentException($"Invalid SELCAL code {code}", nameof(code));

        var transmitted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        InvokeOnGui(() => StartTransmission(tones, transmitted), transmitted);

        using (cancellationToken.Register(() => transmitted.TrySetCanceled(cancellationToken)))
        {
            await transmitted.Task.ConfigureAwait(false);
        }
    }

    // Runs on the GUI thread, the same as the SELCAL window
    static void StartTransmission(string tones, TaskCompletionSource<bool> transmitted)
    {
        if (!Network.ValidATC)
            throw new InvalidOperationException("Not a valid ATC");

        if (!Audio.VSCSFrequencies.Any(f => f.Transmit))
            throw new InvalidOperationException("No frequencies set to transmit");

        // Throws an exception if vatSys is already transmitting
        Audio.TransmitSELCAL(tones);

        // TransmitSELCAL does nothing if the voice client is not connected
        if (!Audio.SelcalTransmitting)
            throw new InvalidOperationException("Voice is not connected");

        // The voice client completes the transmission about 2 seconds later, on a different thread
        void OnTransmittingChanged(object sender, EventArgs e)
        {
            if (Audio.Transmitting)
                return;

            Audio.TransmittingChanged -= OnTransmittingChanged;
            InvokeOnGui(() =>
            {
                SendTextMessage($"{tones.Substring(0, 2)}-{tones.Substring(2)}");
                transmitted.TrySetResult(true);
            }, transmitted);
        }

        Audio.TransmittingChanged += OnTransmittingChanged;
    }

    // vatSys sends the "SELCAL AB-CD" text message with Network.Instance.SendSELCAL, which is internal
    static void SendTextMessage(string code)
    {
        var network = typeof(Network).GetField(NetworkInstanceFieldName, BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);
        var sendSelcal = typeof(Network).GetMethod(SendSelcalMethodName, BindingFlags.NonPublic | BindingFlags.Instance);
        if (network is null || sendSelcal is null)
            throw new InvalidOperationException($"Cannot find {nameof(Network)}.{SendSelcalMethodName}");

        sendSelcal.Invoke(network, [code]);
    }

    // Runs the action on the GUI thread. If the action throws an exception, the task fails with the exception.
    static void InvokeOnGui(Action action, TaskCompletionSource<bool> transmitted)
    {
        MMI.InvokeOnGUI(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                transmitted.TrySetException(ex is TargetInvocationException { InnerException: { } inner } ? inner : ex);
            }
        });
    }
}
