namespace es_array_classe2
{
    internal class Program
    {
        static void Main(string[] args)
        {//primo esercizio con array
            int[] num = {1,2,3,25,5};

            for (int i = num.Length-1 ; i >= 0; i--)    
            {

                Console.WriteLine(num[i]);
            }
        }
    }
}
