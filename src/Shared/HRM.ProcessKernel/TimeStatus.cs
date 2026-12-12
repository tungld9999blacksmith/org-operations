namespace HRM.ProcessKernel;

/// <summary>
/// Time status is calculated by the server (BR-ONB-20, BR-OFB-17, ADR-006). Names match the <c>TimeStatus</c> enum in openapi.yaml.
/// Not stored in the database: calculated on read from the deadline, completion time and the server clock.
/// </summary>
public enum TimeStatus
{
    OnTrack,
    DueSoon,
    Overdue,
    DoneOnTime,
    DoneLate,
}
