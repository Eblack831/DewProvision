using DewProvision.Portal.Models;

namespace DewProvision.Portal.Services;

public sealed class HardwareRuleService
{
    public void ApplyRules(OnboardingRequest request)
    {
        if(!request.HardwareRequired)
            return;


        if(request.HardwareType.Equals(
            "Desktop",
            StringComparison.OrdinalIgnoreCase))
        {

            AddPeripheral(
                request,
                "Monitor");


            AddPeripheral(
                request,
                "Wired Keyboard");


            AddPeripheral(
                request,
                "Wired Mouse");
        }
    }



    private static void AddPeripheral(
        OnboardingRequest request,
        string peripheral)
    {
        if(!request.Peripherals.Contains(peripheral))
        {
            request.Peripherals.Add(peripheral);
        }
    }
}
