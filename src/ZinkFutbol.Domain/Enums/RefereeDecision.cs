namespace ZinkFutbol.Domain.Enums;

public enum RefereeDecision
{
    NoDecision = 0,
    PlayOn = 1,
    PenaltyGiven = 2,
    PenaltyNotGiven = 3,
    GoalGiven = 4,
    GoalCancelled = 5,
    YellowCard = 6,
    RedCard = 7,
    FoulGiven = 8,
    OffsideGiven = 9,
    Other = 99
}