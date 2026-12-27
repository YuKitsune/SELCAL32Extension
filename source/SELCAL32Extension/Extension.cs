using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using vatsys;
using VatSysExtensions.Hosting;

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
    /// The ID of the extension. Should be the same as the ID in extension.json.
    /// </summary>
    public const string MailboxName = "dev.eoinmotherway.selcal32";

    // The actions that undo things performed during startup, in the opposite sequence of the startup
    readonly Stack<Action> _stopActions = new();

    // The service collection already contains the logging services and ExtensionContext
    public void ConfigureExtension(IServiceCollection services, ExtensionContext context)
    {
        // Write logs to a file in the vatSys Files folder, with a new file each day
        services.AddLogging(logging => logging.AddFile(Path.Combine(Helpers.GetFilesFolder(), "SELCAL32Extension-{Date}.log")));
    }

    public Task StartAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var selcalTones = SelcalTones.Create();
        selcalTones.AddSelcal32Tones();
        _stopActions.Push(selcalTones.RemoveSelcal32Tones);

        var selcalWindowPatch = new SelcalWindowPatch(MailboxName);
        selcalWindowPatch.Apply();
        _stopActions.Push(selcalWindowPatch.Remove);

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
}
