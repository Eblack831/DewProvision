namespace DewProvision.Portal.Models;

public sealed class OnboardingRequest
{

    // Halo Workflow Fields

    public bool HaloAgentAccessRequired { get; set; }

    public bool IsDmsEucResource { get; set; }

    public bool IsDmsNocEngineer { get; set; }


    public string ApprovalStatus { get; set; }
        = "Pending";

    public Guid Id { get; set; } = Guid.NewGuid();


    public OnboardingStatus Status { get; set; }
        = OnboardingStatus.Draft;


    public DateTime CreatedDate { get; set; }
        = DateTime.UtcNow;


    public List<ProvisioningTask> Tasks { get; set; }
        = [];



    // Organization

    public Guid OrganizationId { get; set; }

    public Organization? Organization { get; set; }

    // Employee


    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string JobTitle { get; set; } = string.Empty;

    public string Supervisor { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }



    // Microsoft Graph

    public string GraphUserId { get; set; } = string.Empty;

    public string UserPrincipalName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    // Hardware


    public bool HardwareRequired { get; set; }

    public string HardwareType { get; set; } = string.Empty;

    public List<string> Peripherals { get; set; } = [];


    // Software

    public List<Guid> RequestedSoftware { get; set; } = [];

    public string OtherSoftware { get; set; } = string.Empty;

    public string SoftwareNotes { get; set; } = string.Empty;


    // Access

    public bool SharedDriveRequired { get; set; }

    public string? SharedDrivePath { get; set; }

    public string AccessType { get; set; } = string.Empty;


    // Security

    public bool KnowBe4Required { get; set; }

    public bool AdminRightsRequested { get; set; }

    public string? AdminRightsJustification { get; set; }


    // Shipping

    public bool NeedShipped { get; set; }

    public string ShippingAddress { get; set; } = string.Empty;


    public string? Comments { get; set; }
}





