/******************************************************************************
 * Class name    : PIXEL_GRID_HELPER                                          *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 29.12.2026                                                 *
 * Time created  : 16:30                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Pomoćna klasa za operacije crtanja i iscrtavanja mreže piksela             *
 * (koriste ga Dizajner sprajtova 16x16 i Dizajner fonta 8x8).                *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/********************************************
 * List Of Revisions                        *
 ********************************************
 ********************************************/


namespace ORAO_BASKET.HELPERS;

//
// Zajednički pomoćnik za operacije crtanja i iscrtavanja mreže piksela
// (koriste ga Dizajner sprajtova 16x16 i Dizajner fonta 8x8).
//
public static class PIXEL_GRID_HELPER
{
    public static void EnableDoubleBuffer(Control control)
    {
        typeof(Control)
            .GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(control, true);
    }

    public static void ApplyPreviewEdges(
        int[,] grid,
        int size,
        string option,
        int startX,
        int startY,
        int endX,
        int endY)
    {
        ApplyShape(grid, size, option, startX, startY, endX, endY, isInvert: false, value: 0, rubberValue: 0, isPreviewFill: true);
    }

    public static void ApplyEdit(
        int[,] grid,
        int size,
        string option,
        int startX,
        int startY,
        int endX,
        int endY)
    {
        if (option == "Fill Area")
        {
            FloodFillToValue(grid, size, startX, startY, targetValue: -1, fillValue: 1);
            return;
        }

        ApplyShape(grid, size, option, startX, startY, endX, endY, isInvert: false, value: 1, rubberValue: -1, isPreviewFill: false);
    }

    public static void ApplyInvert(
        int[,] grid,
        int size,
        string option,
        int startX,
        int startY,
        int endX,
        int endY)
    {
        if (option == "Fill Area")
        {
            int targetColor = grid[startX, startY];
            if (targetColor == 0)
                return;

            FloodFillToValue(grid, size, startX, startY, targetValue: targetColor, fillValue: -targetColor);
            return;
        }

        ApplyShape(grid, size, option, startX, startY, endX, endY, isInvert: true, value: 0, rubberValue: 0, isPreviewFill: false);
    }

    public static void DrawGrid(
        Graphics graphics,
        int[,] grid,
        int size,
        int cellSize,
        int tableWidth,
        int tableHeight,
        Pen gridPen,
        Brush onBrush,
        Brush offBrush,
        Brush edgeBrush)
    {
        for (int x = 0; x <= tableWidth; x += cellSize)
            graphics.DrawLine(gridPen, x, 0, x, tableHeight);

        for (int y = 0; y <= tableHeight; y += cellSize)
            graphics.DrawLine(gridPen, 0, y, tableWidth, y);

        int inner = cellSize - 1;
        for (int x = 0; x < size; x++)
        {
            int px = x * cellSize + 1;
            for (int y = 0; y < size; y++)
            {
                int cell = grid[x, y];
                Brush? brush = cell switch
                {
                    1 => onBrush,
                    -1 => offBrush,
                    0 => edgeBrush,
                    _ => null
                };

                if (brush != null)
                    graphics.FillRectangle(brush, px, y * cellSize + 1, inner, inner);
            }
        }
    }

    private static void ApplyShape(
        int[,] grid,
        int size,
        string option,
        int sX,
        int sY,
        int eX,
        int eY,
        bool isInvert,
        int value,
        int rubberValue,
        bool isPreviewFill)
    {
        void WriteCell(int x, int y, int v)
        {
            grid[x, y] = isInvert ? -grid[x, y] : v;
        }

        switch (option)
        {
            case "Point":
                WriteCell(sX, sY, value);
                break;

            case "Fill Area":
                if (isPreviewFill)
                    grid[sX, sY] = value;
                break;

            case "Line":
                if (sX == eX)
                {
                    if (sY > eY)
                        (sY, eY) = (eY, sY);
                    for (int y = sY; y <= eY; y++)
                        WriteCell(sX, y, value);
                }
                else if (sY == eY)
                {
                    if (sX > eX)
                        (sX, eX) = (eX, sX);
                    for (int x = sX; x <= eX; x++)
                        WriteCell(x, sY, value);
                }
                else
                {
                    int stepX = eX > sX ? 1 : -1;
                    int stepY = eY > sY ? 1 : -1;
                    int x = sX;
                    int y = sY;
                    while (x >= 0 && x < size && y >= 0 && y < size && x != eX + stepX)
                    {
                        WriteCell(x, y, value);
                        x += stepX;
                        y += stepY;
                    }
                }
                break;

            case "Rectangle":
                if (sX > eX)
                    (sX, eX) = (eX, sX);
                if (sY > eY)
                    (sY, eY) = (eY, sY);

                if (isInvert && sX == eX && sY == eY)
                {
                    WriteCell(sX, sY, value);
                }
                else if (isInvert && eX - sX <= 1 && eY - sY <= 1)
                {
                    for (int x = sX; x <= eX; x++)
                        for (int y = sY; y <= eY; y++)
                            WriteCell(x, y, value);
                }
                else
                {
                    for (int x = sX; x <= eX; x++)
                    {
                        WriteCell(x, sY, value);
                        WriteCell(x, eY, value);
                    }
                    for (int y = sY + 1; y <= eY - 1; y++)
                    {
                        WriteCell(sX, y, value);
                        WriteCell(eX, y, value);
                    }
                }
                break;

            case "Filled Rectangle":
                if (sX > eX)
                    (sX, eX) = (eX, sX);
                if (sY > eY)
                    (sY, eY) = (eY, sY);
                for (int x = sX; x <= eX; x++)
                    for (int y = sY; y <= eY; y++)
                        WriteCell(x, y, value);
                break;

            case "Rubber":
                if (sX > eX)
                    (sX, eX) = (eX, sX);
                if (sY > eY)
                    (sY, eY) = (eY, sY);
                for (int x = sX; x <= eX; x++)
                    for (int y = sY; y <= eY; y++)
                        WriteCell(x, y, rubberValue);
                break;
        }
    }

    private static void FloodFillToValue(
        int[,] grid,
        int size,
        int startX,
        int startY,
        int targetValue,
        int fillValue)
    {
        // Uvek postavlja početno polje na fillValue i širi se na 4-povezane susede sa targetValue.
        grid[startX, startY] = fillValue;
        var queue = new Queue<(int x, int y)>();
        queue.Enqueue((startX, startY));

        while (queue.Count > 0)
        {
            var (x, y) = queue.Dequeue();

            if (x + 1 < size && grid[x + 1, y] == targetValue)
            {
                grid[x + 1, y] = fillValue;
                queue.Enqueue((x + 1, y));
            }
            if (x - 1 >= 0 && grid[x - 1, y] == targetValue)
            {
                grid[x - 1, y] = fillValue;
                queue.Enqueue((x - 1, y));
            }
            if (y + 1 < size && grid[x, y + 1] == targetValue)
            {
                grid[x, y + 1] = fillValue;
                queue.Enqueue((x, y + 1));
            }
            if (y - 1 >= 0 && grid[x, y - 1] == targetValue)
            {
                grid[x, y - 1] = fillValue;
                queue.Enqueue((x, y - 1));
            }
        }
    }
}
