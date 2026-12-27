using HarmonyLib;
using SELCAL32Extension.Core;
using vatsys;

namespace SELCAL32Extension;

/// <summary>
/// Makes the vatSys SELCAL window accept SELCAL32 codes.
/// </summary>
/// <remarks>
/// The SELCAL window (vatsys.SELCALWindow) accepts only the 16 SELCAL tones (A to S). The window calls
/// CheckValidSelcal to enable the send button, and to find the aircraft that has the code. This patch replaces
/// CheckValidSelcal, so that the window also accepts the SELCAL32 tones.
/// </remarks>
public class SelcalWindowPatch
{
    const string SelcalWindowTypeName = "vatsys.SELCALWindow";
    const string CheckValidSelcalMethodName = "CheckValidSelcal";

    readonly Harmony _harmony;

    public SelcalWindowPatch(string harmonyId)
    {
        _harmony = new Harmony(harmonyId);
    }

    public void Apply()
    {
        var original = AccessTools.Method($"{SelcalWindowTypeName}:{CheckValidSelcalMethodName}");
        if (original is null)
            throw new InvalidOperationException($"Cannot find {SelcalWindowTypeName}.{CheckValidSelcalMethodName}");

        _harmony.Patch(original, prefix: new HarmonyMethod(typeof(SelcalWindowPatch), nameof(CheckValidSelcalPrefix)));
    }

    public void Remove()
    {
        _harmony.UnpatchAll(_harmony.Id);
    }

    // Harmony gives the private fields textField1 and textField2 of the window to the ___textField1 and ___textField2
    // parameters. The return value false tells Harmony not to run the original method.
    static bool CheckValidSelcalPrefix(TextField ___textField1, TextField ___textField2, ref bool __result)
    {
        __result = Selcal32.IsValidCode(___textField1.Text + ___textField2.Text);
        return false;
    }
}
