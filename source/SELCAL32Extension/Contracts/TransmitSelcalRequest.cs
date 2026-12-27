namespace SELCAL32Extension.Contracts;

/// <summary>
/// Tells the extension to transmit a SELCAL or SELCAL32 code on the frequencies that are set to transmit.
/// Other plugins send this request as JSON (for example, <c>{ "code": "AB-1T" }</c>).
/// </summary>
/// <param name="Code">The SELCAL code, with or without the hyphen (for example, "AB-1T" or "AB1T").</param>
public record TransmitSelcalRequest(string Code);
