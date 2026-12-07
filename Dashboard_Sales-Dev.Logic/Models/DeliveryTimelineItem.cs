namespace Dashboard_Sales_Dev.Logic.Models;

public record DeliveryTimelineItem(Deal Deal, DateTime ExpectedDelivery, int ProductionTimeInWeeks, int ReadyCount, int TweakCount, int CustomCount, int NotAssessedCount);
