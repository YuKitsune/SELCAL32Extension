namespace SELCAL32Extension.Core;

/// <summary>
/// The SELCAL32 tones and codes.
/// SELCAL32 adds 16 tones to the 16 SELCAL tones (A to S). The new tones are T to Z and 1 to 9.
/// </summary>
/// <remarks>
/// Source of the frequencies: https://asri.aero/?p=1308
/// </remarks>
public static class Selcal32
{
    /// <summary>
    /// The 16 SELCAL tones and the 16 SELCAL32 tones.
    /// </summary>
    public const string ValidCharacters = "ABCDEFGHJKLMPQRSTUVWXYZ123456789";

    /// <summary>
    /// The frequencies in Hz of the 16 tones that SELCAL32 adds.
    /// </summary>
    public static IReadOnlyDictionary<char, float> AdditionalTones { get; } = new Dictionary<char, float>
    {
        { 'T', 329.2f },
        { 'U', 365.2f },
        { 'V', 405.0f },
        { 'W', 449.3f },
        { 'X', 498.3f },
        { 'Y', 552.7f },
        { 'Z', 613.1f },
        { '1', 680.0f },
        { '2', 754.2f },
        { '3', 836.6f },
        { '4', 927.9f },
        { '5', 1029.2f },
        { '6', 1141.6f },
        { '7', 1266.2f },
        { '8', 1404.4f },
        { '9', 1557.8f },
    };

    /// <summary>
    /// Returns true if the code has 4 characters, and each character is a SELCAL or SELCAL32 tone.
    /// The code does not include the hyphen (for example, "AB1T").
    /// </summary>
    public static bool IsValidCode(string code)
    {
        return code.Length == 4 && code.All(c => ValidCharacters.Contains(c));
    }
}
