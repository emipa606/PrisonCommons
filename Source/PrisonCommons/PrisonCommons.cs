using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace PrisonCommons;

[StaticConstructorOnStartup]
public static class PrisonCommons
{
    private static readonly HashSet<CompPrisonCommons> comps = [];

    static PrisonCommons()
    {
        new Harmony("Mlie.PrisonCommons").PatchAll(Assembly.GetExecutingAssembly());
    }

    public static bool IsPrisonCommons(Room room)
    {
        if (room.TouchesMapEdge)
        {
            return false; // room must be enclosed
        }

        foreach (var parent in comps.Select(comp => comp.parent))
        {
            if (!parent.Spawned || parent.Map != room.Map)
            {
                continue;
            }

            if (room == parent.GetRoom())
            {
                return true;
            }
        }

        return false;
    }

    internal static void SetPrisonCommons(CompPrisonCommons comp, bool add)
    {
        if (add)
        {
            comps.Add(comp);
        }
        else
        {
            comps.Remove(comp);
        }

        if (comp.parent.Spawned)
        {
            comp.parent.GetRoom()?.Notify_RoomShapeChanged();
        }
    }

    public static bool IsAllowedDoorway(Pawn p, Room room)
    {
        if (p == null || room is not { IsDoorway: true })
        {
            return false;
        }

        var prisonerBed = p.ownership.OwnedBed;
        Room prisonerBedroom = null;
        if (prisonerBed is { Spawned: true } && prisonerBed.Map == room.Map)
        {
            var bedRegion = prisonerBed.Map.regionGrid.GetRegionAt_NoRebuild_InvalidAllowed(prisonerBed.Position);
            if (bedRegion is not { valid: true } || bedRegion.Room == null)
            {
                return false;
            }

            prisonerBedroom = bedRegion.Room;
        }

        if (prisonerBedroom == null)
        {
            return false;
        }

        Room firstMatchingRoom = null;
        HashSet<Room> seenDoors = [room];
        Queue<Room> doorQueue = new();
        doorQueue.Enqueue(room);

        while (doorQueue.Count != 0)
        {
            var door = doorQueue.Dequeue();
            foreach (var neighborRoom in door.Districts[0].Regions[0].Neighbors.Select(neighbor => neighbor.Room))
            {
                if (neighborRoom == prisonerBedroom || IsPrisonCommons(neighborRoom))
                {
                    if (firstMatchingRoom is null)
                    {
                        firstMatchingRoom = neighborRoom;
                    }
                    else if (firstMatchingRoom != neighborRoom)
                    {
                        return true;
                    }
                }
                else if (neighborRoom.IsDoorway && seenDoors.Add(neighborRoom))
                {
                    doorQueue.Enqueue(neighborRoom);
                }
            }
        }

        return false;
    }
}