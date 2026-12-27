using System.Reflection;
using SELCAL32Extension.Core;

namespace SELCAL32Extension;

/// <summary>
/// Adds the SELCAL32 tones to the SELCAL tone generator of the AFV client (GeoVR.Client.SelcalInput).
/// </summary>
/// <remarks>
/// SelcalInput keeps the frequency of each tone in a private static dictionary. It does not accept a code that has a
/// tone that is not in the dictionary. When the dictionary contains the SELCAL32 tones, vatSys transmits SELCAL32 codes
/// in the same way as SELCAL codes.
/// </remarks>
public class SelcalTones
{
    const string SelcalInputTypeName = "GeoVR.Client.SelcalInput, GeoVR.Client";
    const string CodeLookupFieldName = "codeLookup";

    readonly Dictionary<char, float> _codeLookup;

    // The tones that this class added. Do not remove the tones that were in the dictionary before.
    readonly List<char> _addedTones = new();

    SelcalTones(Dictionary<char, float> codeLookup)
    {
        _codeLookup = codeLookup;
    }

    public static SelcalTones Create()
    {
        var selcalInputType = Type.GetType(SelcalInputTypeName, throwOnError: true)!;
        var codeLookupField = selcalInputType.GetField(CodeLookupFieldName, BindingFlags.NonPublic | BindingFlags.Static);
        if (codeLookupField?.GetValue(null) is not Dictionary<char, float> codeLookup)
            throw new InvalidOperationException($"Cannot find the SELCAL tones in {selcalInputType.FullName}");

        return new SelcalTones(codeLookup);
    }

    public void AddSelcal32Tones()
    {
        foreach (var tone in Selcal32.AdditionalTones)
        {
            if (_codeLookup.ContainsKey(tone.Key))
                continue;

            _codeLookup.Add(tone.Key, tone.Value);
            _addedTones.Add(tone.Key);
        }
    }

    public void RemoveSelcal32Tones()
    {
        foreach (var tone in _addedTones)
            _codeLookup.Remove(tone);

        _addedTones.Clear();
    }
}
