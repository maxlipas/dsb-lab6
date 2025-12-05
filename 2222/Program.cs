//Библиотеки. Вариант 16. Средний уровень. 
using ds;
double[,] myMas = new double[4, 8];
for (int i = 0; i < myMas.GetLength(0); i++)
{
    for (int j = 0; j < myMas.GetLength(1); j++)
    {
         
        myMas[i, j] = ds.Matrix.Element(i+1,j+1);
        Console.Write($"{myMas[i, j]:F2} ");
    }
    Console.WriteLine();
}
int strminVek = ds.Matrix.Vektor(myMas);
Console.WriteLine($"строка минимального вектора: {strminVek}");

double sumvek = ds.Matrix.sumkv(myMas, strminVek);
Console.WriteLine($"Функция (Сумма квадратов отрицательных элементов вектора): {sumvek}");