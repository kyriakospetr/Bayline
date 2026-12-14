namespace WorkOrders.Domain.Enums;

public enum WorkOrderStatus
{
    Pending = 0,         
    InProgress = 1,       
    WaitingForParts = 2,  
    Completed = 3,       
    Cancelled = 4
}