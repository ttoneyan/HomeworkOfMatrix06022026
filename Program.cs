using System.Security.Cryptography;
using static System.Console;

RunMatrixTable();
static void RunMatrixTable()
{
    Write("Enter the size of the matrix:");
    string? str = ReadLine();
    bool num = int.TryParse(str, out int size);
    if (num)
    {
        GenerateTriangleVPD(size);
        GenerateTriangleVPU(size);
        GenerateTriangleVPL(size);
        GenerateTriangleVPR(size);

    }
    else
    {
        Write("Invalid input. Please enter a valid integer.");
    }
}
static void PrintTriangle(string[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Write(matrix[i, j] + " ");
        }
        WriteLine("\n");
    }
}
#region TriangleVPD
static void GenerateTriangleVPD(int size)
{
    int width = 2 * size - 1;
    string[,] matrix = new string[size, width];
    int mid = size - 1;
    for (int i = 0; i < matrix.GetLength(0); ++i)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (j >= i && j < width - i)
            {
                matrix[i, j] = " * ";
            }
            else
            {
                matrix[i, j] = "   ";
            }
        }
    }
    PrintTriangle(matrix);
}
#endregion
#region TriangleVPU
static void GenerateTriangleVPU(int size)
{
    int width = 2 * size - 1;
    string[,] matrix = new string[size, width];
    int mid = size - 1;
    for (int i = 0; i < matrix.GetLength(0); ++i)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (j >= mid - i && j <= mid + i)
            {
                matrix[i, j] = " * ";
            }
            else
            {
                matrix[i, j] = "   ";
            }
        }
    }
    PrintTriangle(matrix);
}
#endregion
#region TriangleVPL
static void GenerateTriangleVPL(int size)
{
    int height = 2 * size - 1;
    string[,] matrix = new string[height, size];

    for (int i = 0; i < matrix.GetLength(0); ++i)
    {
        int starsinRow = i < size ? i + 1 : height - i;
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (j >= size - starsinRow)
            {
                matrix[i, j] = " * ";
            }
            else
            {
                matrix[i, j] = "   ";
            }
        }
    }
    PrintTriangle(matrix);
}
#endregion
#region TriangleVPR
static void GenerateTriangleVPR(int size)
{
    int height = 2 * size - 1;
    string[,] matrix = new string[height, size];

    for (int i = 0; i < matrix.GetLength(0); ++i)
    {
        int starsinRow = i < size ? i + 1 : height - i;
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (j < starsinRow)
            {
                matrix[i, j] = " * ";
            }
            else
            {
                matrix[i, j] = "   ";
            }
        }
    }
    PrintTriangle(matrix);
}
#endregion 
