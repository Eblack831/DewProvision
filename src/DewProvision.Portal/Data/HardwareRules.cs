namespace DewProvision.Portal.Data;

public static class HardwareRules
{
    public static List<string> GetRequiredPeripherals(string hardwareType)
    {
        if(
            hardwareType.Equals(
                "Desktop",
                StringComparison.OrdinalIgnoreCase))
        {
            return
            [
                "Monitor",
                "Wired Keyboard",
                "Wired Mouse"
            ];
        }


        return [];
    }
}
