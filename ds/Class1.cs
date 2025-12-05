namespace ds
{
    public class Matrix
    {
        public static double Element(int i, int j)
        {
            double res = Math.Pow(-2.8, i + j) * Math.Pow(Math.Log2(Math.Pow(3, (i + 5) / j)), 2) + Math.Pow(-0.2, i + j + 1) * Math.Pow(Math.PI, 2 * i);
            return res;
        }

        public static int Vektor(double[,] matrix)

        {
            int str = matrix.GetLength(0);
            int minVektor = 0;
            double minSum = VektorSum(matrix, 0);

            for (int i = 1; i < str; i++)
            {
                double currentSum = VektorSum(matrix, i);
                if (currentSum < minSum)
                {
                    minSum = currentSum;
                    minVektor = i;
                }
            }

            return minVektor;
        }
        public static double VektorSum(double[,] matrix, int rowIndex)
        {
            int cols = matrix.GetLength(1);
            double sum = 0;

            for (int j = 0; j < cols; j++)
            {
                sum += matrix[rowIndex, j];
            }

            return sum;
        }

        public static double sumkv(double[,] matrix, int str)
        {
            double sum = 0;
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                sum += Math.Pow(matrix[str, j], 2);
            }
            return sum;
        }
    }
}