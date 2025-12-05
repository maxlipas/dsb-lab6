//Функции. Вариант 16. Высокий уровень. 
string sist(int num1, int num2)
{
    string res = "";
    do
    {
        res = (num1 % num2) + res;
        num1 /= num2;
    } while (num1 > 0);
    return res;
}
try
{
    Console.Write("Введите число: ");
    int n = int.Parse(Console.ReadLine());
    Console.Write("Введите систему счисления: ");
    int p = int.Parse(Console.ReadLine());
    if (n < 0) Console.WriteLine("введите положительное число");
    else if (p < 2 || p > 9) throw new ArgumentException("Основание должно быть от 2 до 9");
    else Console.WriteLine($"число {n} в {p}-ичной системе счисления: {sist(n,p)}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}