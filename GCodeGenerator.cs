using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImpresoraBraille;

public static class GCodeGenerator
{
    public static string GeneratorGCode(string text)
    {
        List<string> gcode = new();

        double xOffset = 0.0;
        double yOffset = 10.0;
        double xIncrementWord = 6.0;
        double yIncrementRow = 10.0;
        int limitWordRow = 29;
        double increment = 2.5;
        int[] mayor = { 0, 1, 0, 0, 0, 1 };
        int[] number = { 0, 1, 0, 1, 1, 1};

        gcode.Add("G21;");
        gcode.Add("G90;");
        gcode.Add("G17;");
        gcode.Add("G94;");
        gcode.Add("G10 P0 L20 Y0;");
        gcode.Add("G0 X0 Y0 F1000");


        List<(double X, double Y)> allPoints = new();

        foreach (char character in text)
        {
            if (char.IsUpper(character))
            {
                ProcessBrailleMatrix(mayor, ref xOffset, ref yOffset, ref limitWordRow, xIncrementWord, yIncrementRow, increment, allPoints);

                if (BrailleDictionary.BrailleChars.TryGetValue(char.ToLower(character), out var brailleMatrix))
                {
                    ProcessBrailleMatrix(brailleMatrix, ref xOffset, ref yOffset, ref limitWordRow, xIncrementWord, yIncrementRow, increment, allPoints);
                }
            }
            else if (char.IsDigit(character))
            {
                ProcessBrailleMatrix(number, ref xOffset, ref yOffset, ref limitWordRow, xIncrementWord, yIncrementRow, increment, allPoints);

                if (BrailleDictionary.BrailleChars.TryGetValue(character, out var brailleMatrix))
                {
                    ProcessBrailleMatrix(brailleMatrix, ref xOffset, ref yOffset, ref limitWordRow, xIncrementWord, yIncrementRow, increment, allPoints);
                }
            }
            else
            {
                if (BrailleDictionary.BrailleChars.TryGetValue(character, value: out var brailleMatrix))
                {
                    ProcessBrailleMatrix(brailleMatrix, ref xOffset, ref yOffset, ref limitWordRow, xIncrementWord, yIncrementRow, increment, allPoints);
                }
            }
        }

        var groupedPoints = allPoints
                .GroupBy(point => point.Y)
                .OrderBy(group => group.Key);

        bool direction = true;

        foreach (var group in groupedPoints)
        {
            var orderedPoints = direction
                ? group.OrderBy(point => point.X)
                : group.OrderByDescending(point => point.X);

            foreach (var (X, Y) in orderedPoints)
            {
                gcode.Add($"G1 X{X:F2} Y{Y:F2};");
                gcode.Add("M3 S500;");
                gcode.Add("G04 P0.1;");
                gcode.Add("M5");
            }

            direction = !direction;
        }

        gcode.Add("G90 G0 X0;");
        gcode.Add("G1 Y310.00;");
        gcode.Add("G10 P0 L20 Y0;");
        return string.Join("\n", gcode);
    }

    private static void ProcessBrailleMatrix(int[] brailleMatrix, ref double xOffset, ref double yOffset, ref int limitWordRow, double xIncrementWord, double yIncrementRow, double increment, List<(double X, double Y)> allPoints)
    {
        for (int index = 0; index < brailleMatrix.Length; index++)
        {
            if (brailleMatrix[index] == 1)
            {
                double finalX, finalY;
                switch (index)
                {
                    case 0:
                        finalX = xOffset;
                        finalY = yOffset;
                        break;

                    case 1:
                        finalX = xOffset + increment;
                        finalY = yOffset;
                        break;

                    case 2:
                        finalX = xOffset;
                        finalY = yOffset + increment;
                        break;

                    case 3:
                        finalX = xOffset + increment;
                        finalY = yOffset + increment;
                        break;

                    case 4:
                        finalX = xOffset;
                        finalY = yOffset + increment * 2;
                        break;

                    case 5:
                        finalX = xOffset + increment;
                        finalY = yOffset + increment * 2;
                        break;

                    default:
                        throw new InvalidOperationException("Índice no válido en la matriz Braille");
                }

                allPoints.Add((finalX, finalY));
            }
        }

        xOffset += xIncrementWord;
        limitWordRow--;

        if (limitWordRow == 0)
        {
            yOffset += yIncrementRow;
            xOffset = 0.0;
            limitWordRow = 29;
        }
    }
}
