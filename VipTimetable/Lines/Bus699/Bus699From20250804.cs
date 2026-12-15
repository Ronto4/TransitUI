using Timetable;
using static VipTimetable.Minutes;

namespace VipTimetable.Lines.Bus699;

public class Bus699From20250804 : ILineInstance
{
    public DateOnly ValidFrom { get; } = new(2025, 8, 4);
    private static Bus699From20250203 Previous { get; } = new();

    public Line Line { get; } = Previous.Line with
    {
        TripsCreate = Previous.Line.TripsCreate.Select(trip =>
            trip.RouteIndex.Equals(2) && trip.StartTime > new TimeOnly(20, 30)
                ? trip with
                {
                    Connections =
                    [
                        new Line.TripCreate.Connection
                        {
                            ConnectingLineIdentifier = "bus694",
                            ConnectingRouteIndex = Data.From694RouteIds[trip.StartTime],
                            Delay = M0,
                            Type = Line.Trip.ConnectionType.ComesAs,
                        },
                    ],
                }
                : trip.RouteIndex.Equals(0) && (trip.StartTime > new TimeOnly(20, 50) || trip.StartTime < new TimeOnly(1, 0))
                ? trip with
                {
                    StartTime = trip.StartTime.AddMinutes(trip.StartTime > new TimeOnly(20, 30) ? 5 : 3),
                    Connections =
                    [
                        new Line.TripCreate.Connection
                        {
                            ConnectingLineIdentifier = "bus694",
                            ConnectingRouteIndex = Data.To694RouteIds[trip.StartTime],
                            Delay = M0,
                            Type = Line.Trip.ConnectionType.ContinuesAs,
                        },
                    ],
                } : trip).ToArray(),
    };
}

file static class Data
{
    public static Dictionary<TimeOnly, Index> From694RouteIds { get; } = new()
    {
        [new TimeOnly(20, 54)] = 23,
        [new TimeOnly(21, 14)] = 22,
        [new TimeOnly(21, 54)] = 23,
        [new TimeOnly(22, 54)] = 25,
        [new TimeOnly(23, 54)] = 25,
    };
    public static Dictionary<TimeOnly, Index> To694RouteIds { get; } = new()
    {
        [new TimeOnly(20, 51)] = 27,
        [new TimeOnly(21, 11)] = 26,
        [new TimeOnly(21, 31)] = 28,
        [new TimeOnly(21, 51)] = 28,
        [new TimeOnly(22, 31)] = 28,
        [new TimeOnly(23, 31)] = 28,
        [new TimeOnly(0, 33)] = 28,
    };
}
