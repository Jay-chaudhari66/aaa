namespace q4
{
    class Matrix<T>
    {
        public T[,] data;
        public int rows;
        public int columns;

        public Matrix(int rows, int columns)
        {
            this.rows = rows;
            this.columns = columns;
            data = new T[rows, columns];
        }

        public void input()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write("enter value [" + i + "," + j + "]: ");
                    data[i, j] = (T)Convert.ChangeType(Console.ReadLine(), typeof(T));
                }
            }
        }

        public void display()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(data[i, j] + "\t");
                }

                Console.WriteLine();
            }
        }

        public static Matrix<T> Add(Matrix<T> a, Matrix<T> b)
        {
            Matrix<T> result = new Matrix<T>(a.rows, a.columns);

            for (int i = 0; i < a.rows; i++)
            {
                for (int j = 0; j < a.columns; j++)
                {
                    dynamic x = a.data[i, j];
                    dynamic y = b.data[i, j];

                    result.data[i, j] = x + y;
                }
            }

            return result;
        }

        public static Matrix<T> Subtract(Matrix<T> a, Matrix<T> b)
        {
            Matrix<T> result = new Matrix<T>(a.rows, a.columns);

            for (int i = 0; i < a.rows; i++)
            {
                for (int j = 0; j < a.columns; j++)
                {
                    dynamic x = a.data[i, j];
                    dynamic y = b.data[i, j];

                    result.data[i, j] = x - y;
                }
            }

            return result;
        }

        public static Matrix<T> Multiply(Matrix<T> a, Matrix<T> b)
        {
            Matrix<T> result = new Matrix<T>(a.rows, b.columns);

            for (int i = 0; i < a.rows; i++)
            {
                for (int j = 0; j < b.columns; j++)
                {
                    dynamic sum = 0;

                    for (int k = 0; k < a.columns; k++)
                    {
                        dynamic x = a.data[i, k];
                        dynamic y = b.data[k, j];

                        sum += x * y;
                    }

                    result.data[i, j] = (T)sum;
                }
            }

            return result;
        }

        public static Matrix<T> Divide(Matrix<T> a, Matrix<T> b)
        {
            Matrix<T> result = new Matrix<T>(a.rows, a.columns);

            for (int i = 0; i < a.rows; i++)
            {
                for (int j = 0; j < a.columns; j++)
                {
                    dynamic x = a.data[i, j];
                    dynamic y = b.data[i, j];

                    result.data[i, j] = x / y;
                }
            }

            return result;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter rows: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter columns: ");
            int columns = Convert.ToInt32(Console.ReadLine());

            Matrix<double> matrix1 = new Matrix<double>(rows, columns);
            Matrix<double> matrix2 = new Matrix<double>(rows, columns);

            Console.WriteLine("enter first matrix");
            matrix1.input();

            Console.WriteLine("enter second matrix");
            matrix2.input();

            Console.WriteLine();
            Console.WriteLine("first matrix");
            matrix1.display();

            Console.WriteLine();
            Console.WriteLine("second matrix");
            matrix2.display();

            Console.WriteLine();
            Console.WriteLine("addition");
            Matrix<double>.Add(matrix1, matrix2).display();

            Console.WriteLine();
            Console.WriteLine("subtraction");
            Matrix<double>.Subtract(matrix1, matrix2).display();

            Console.WriteLine();
            Console.WriteLine("multiplication");

            if (matrix1.columns == matrix2.rows)
            {
                Matrix<double>.Multiply(matrix1, matrix2).display();
            }
            else
            {
                Console.WriteLine("multiplication not possible");
            }

            Console.WriteLine();
            Console.WriteLine("division");
            Matrix<double>.Divide(matrix1, matrix2).display();
        }
    }
}