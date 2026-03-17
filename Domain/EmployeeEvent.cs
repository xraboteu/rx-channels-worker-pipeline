namespace EmployeeEvents.Domain;

public record EmployeeEvent(Guid EmployeeId, string EventType, DateTime OccurredAt);
