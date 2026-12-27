using System.IO;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SELCAL32Extension.Contracts;
using vatsys;
using VatSysExtensions.Core;
using VatSysExtensions.Hosting;
using VatSysExtensions.Messaging;

namespace SELCAL32Extension;

/// <summary>
/// The vatSys extension. The vatSys Extension Host starts and stops it while vatSys runs.
/// </summary>
public class Extension : IExtension
{
#if DEBUG
    public const string Name = "SELCAL32 - Debug";
#else
    public const string Name = "SELCAL32";
#endif

    /// <summary>
    /// The name that other plugins use to send messages to this extension.
    /// Should be the same as the ID in extension.json.
    /// </summary>
    public const string MailboxName = "dev.eoinmotherway.selcal32";

    /// <summary>
    /// The type of the request that other plugins send to transmit a SELCAL code. See <see cref="TransmitSelcalRequest"/>.
    /// </summary>
    public const string TransmitSelcalMessageType = $"{MailboxName}.transmit";

    // The actions that undo things performed during startup, in the opposite sequence of the startup
    readonly Stack<Action> _stopActions = new();

    // The JSON property names are not case-sensitive, so other plugins can send "code" or "Code"
    static readonly JsonMessageSerializer Json = new(new JsonSerializerOptions(JsonSerializerDefaults.Web));

    // The service collection already contains the logging services and ExtensionContext
    public void ConfigureExtension(IServiceCollection services, ExtensionContext context)
    {
        services
            // Write logs to a file in the vatSys Files folder, with a new file each day
            .AddLogging(logging => logging.AddFile(Path.Combine(Helpers.GetFilesFolder(), "SELCAL32Extension-{Date}.log")))
            .AddErrorWindow(Name)
            .AddPluginMessenger(MailboxName);
    }

    public Task StartAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var selcalTones = SelcalTones.Create();
        selcalTones.AddSelcal32Tones();
        _stopActions.Push(selcalTones.RemoveSelcal32Tones);

        var selcalWindowPatch = new SelcalWindowPatch(MailboxName);
        selcalWindowPatch.Apply();
        _stopActions.Push(selcalWindowPatch.Remove);

        // Add all the handlers before you start the messenger
        var messenger = serviceProvider.GetRequiredService<IPluginMessenger>();
        var transmitSelcalHandler = messenger.Handle(TransmitSelcalMessageType, TransmitSelcal);
        _stopActions.Push(transmitSelcalHandler.Dispose);
        messenger.Start();

        serviceProvider.GetRequiredService<ILogger<Extension>>().LogInformation("{Name} started", Name);
        return Task.CompletedTask;
    }

    // Undo all that StartAsync did.
    // After the extension is stopped, the extension host will dispose all services registered in IServiceProvider.
    // Anything that is not IDisposable and must be undone, must be undone here.
    public Task StopAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        while (_stopActions.Count > 0)
            _stopActions.Pop()();

        return Task.CompletedTask;
    }

    // The reply has no content. If the transmission fails, the requester receives a MessagingException with the reason.
    static async Task<MessageContent> TransmitSelcal(PluginMessage message, CancellationToken cancellationToken)
    {
        var request = message.Deserialize<TransmitSelcalRequest>(Json);
        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ArgumentException("The request has no SELCAL code");

        await SelcalTransmitter.TransmitAsync(request.Code, cancellationToken);
        return new MessageContent(string.Empty, []);
    }
}
