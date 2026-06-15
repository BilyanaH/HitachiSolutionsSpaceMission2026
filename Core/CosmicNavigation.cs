using Hitachi_Solutions_2026.Algorithms;
using Hitachi_Solutions_2026.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Hitachi_Solutions_2026.Core
{
    internal static class CosmicNavigation
    {
        private static readonly IFindPath pathfinder = new FindPathBasic();

        private static Map map;

        private static List<(AstronautId Id, List<Position> Path, int Cost)> successfulMissions;
        private static List<AstronautId> failedMissions;

        public static void StartProgram()
        {
            try
            {
                successfulMissions = new List<(AstronautId Id, List<Position> Path, int Cost)>();
                failedMissions = new List<AstronautId>();
                InitializeMap();
                FindPaths();
                PrintPaths();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Input error: {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format. Please enter valid numbers.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        private static void InitializeMap()
        {
            Console.Write("Map rows:");
            if (!int.TryParse(Console.ReadLine(), out int mapRows) || mapRows < Map.MinMapSize || mapRows > Map.MaxMapSize)
            {
                throw new ArgumentOutOfRangeException("Map rows must be between " + Map.MinMapSize + " and " + Map.MaxMapSize);
            }

            Console.Write("Map columns:");
            if (!int.TryParse(Console.ReadLine(), out int mapColumns) || mapColumns < Map.MinMapSize || mapColumns > Map.MaxMapSize)
            {
                throw new ArgumentOutOfRangeException("Map columns must be between " + Map.MinMapSize + " and " + Map.MaxMapSize);
            }

            map = new Map(mapRows, mapColumns);

            Console.WriteLine("Cosmic map:");

            int stationCount = 0;
            for (int i = 0; i < mapRows; i++)
            {
                ValidateMapRow(i, ref stationCount);
            }

            if (stationCount != 1)
            {
                throw new ArgumentException("The cosmic map must contain exactly one Space Station (F).");
            }
            if (!map.Astronauts.Any(a => a.Key == AstronautId.S1))
            {
                throw new ArgumentException("The map must always contain at least one astronaut (S1).");
            }
        }
        private static void ValidateMapRow(int rowIndex, ref int stationCount)
        {
            string[] row = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (row.Length != map.ColumnsCount)
            {
                throw new ArgumentException("Each row must have " + map.ColumnsCount + " columns");
            }

            if (row.Any(x => !pathfinder.SupportedSymbols.Contains(x)))
            {
                throw new ArgumentException("Detected invalid symbol. Valid symbols are " + string.Join(", ", pathfinder.SupportedSymbols));
            }

            for (int columnIndex = 0; columnIndex < map.ColumnsCount; columnIndex++)
            {
                if (Regex.IsMatch(row[columnIndex], @"^S[1-3]$"))
                {
                    AstronautId id = Enum.Parse<AstronautId>(row[columnIndex]);
                    if (map.Astronauts.Any(a => a.Key == id))
                    {
                        throw new ArgumentException($"Duplicate astronaut {id} detected on the map!");
                    }
                    map.Astronauts.Add(id, new Astronaut(id, rowIndex, columnIndex));
                }
                else if (String.Compare(row[columnIndex], "F") == 0)
                {
                    stationCount++;
                    map.StationPosition = new Position(rowIndex, columnIndex);
                }
            }
            map.Matrix[rowIndex] = row;
        }

        private static void FindPaths()
        {
            foreach (var astronaut in map.Astronauts)
            {
                (List<Position> Steps, int TotalCost) path = pathfinder.FindShortestPath(map, astronaut.Key);
                if (path.TotalCost == 0)
                {
                    failedMissions.Add(astronaut.Key);
                    continue;
                }
                successfulMissions.Add((astronaut.Key, path.Steps, path.TotalCost));
            }
            successfulMissions = successfulMissions.OrderBy(x => x.Cost).ToList();
            failedMissions = failedMissions.Order().ToList();
        }

        private static void PrintPaths()
        {
            Console.WriteLine(Environment.NewLine + "--- NAVIGATION RESULTS ---");

            foreach (var failedAstronaut in failedMissions)
            {
                Console.WriteLine($"Mission failed — Astronaut {failedAstronaut} lost in space!");
            }

            foreach (var successfulMission in successfulMissions)
            {
                Console.WriteLine($"Astronaut {successfulMission.Id} - Shortest path: {successfulMission.Cost} steps");
                PrintMapWithPath(successfulMission.Path, successfulMission.Id);
                Console.WriteLine();
            }
        }
        private static void PrintMapWithPath(List<Position> path, AstronautId astronautId)
        {
            HashSet<Position> pathSet = new HashSet<Position>(path);

            for (int i = 0; i < map.RowsCount; i++)
            {
                StringBuilder rowStrings = new StringBuilder();
                for (int j = 0; j < map.ColumnsCount; j++)
                {
                    Position currentPosition = new Position(i, j);
                    string originalSymbol = map.Matrix[i][j];

                    if (pathSet.Contains(currentPosition) && originalSymbol != "F" && originalSymbol != astronautId.ToString())
                    {
                        rowStrings.Append("* ");
                    }
                    else
                    {
                        rowStrings.Append(originalSymbol).Append(" ");
                    }
                }
                Console.WriteLine(rowStrings.ToString().TrimEnd());
            }
        }
    }
}
