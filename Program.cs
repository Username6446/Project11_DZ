namespace Project11_DZ
{

    public delegate int DelegateType1(int[] arr);

    public delegate void DelegateType2(int[] arr);

    public delegate void MenuOperation(int[] array);

    internal class Program
    {
        public static int CountNegative(int[] arr)
        {
            int count = 0;
            foreach (int i in arr)
            {
                if(i < 0)
                    count++;
            }
            return count;
        }
        public static int SumElements(int[] arr)
        {
            int sum = 0;
            foreach (int i in arr)
            {
                sum += i;
            }
            return sum;
        }
        public static int CountSimple(int[] arr)
        {
            int count = 0;
            foreach (int i in arr)
            {
                if (i < 2) continue;
                bool flag = true;
                for (int j = 2; j <= i / 2; j++)
                {
                    if (i % j == 0)
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    count++;
                }
            }
            return count;
        }
        public static int DoNothingInt(int[] arr)
        {
            return 0;
        }

        public static void ChangeNegatveToZero(int[] arr)
        {
            for(int i = 0; i < arr.Length; i++)
            {
                if(arr[i] < 0)
                {
                    arr[i] = 0;
                }
            }
        }
        public static void SortUp(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if( arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j+1] = temp;
                    }
                }
            }
        }
        public static void MovePairToStart(int[] arr)
        {
            int temp = 0;
            for (int i=0;i< arr.Length; i++)
            {
                for(int j = i+1;j < arr.Length;j++)
                {
                    if (arr[j] % 2 == 0)
                    {
                        temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                        break;
                    }
                }
            }
            
        }
        public static void DoNothingVoid(int[] arr)
        {
        
        }

        static void RunVoidMenu(int[] arr)
        {
            DelegateType2[] delegateType2Arr = {
                DoNothingVoid, ChangeNegatveToZero, SortUp, MovePairToStart,
            };
            int choice = 0;
            do
            {
                Console.WriteLine("=== Change Menu ===");
                Console.WriteLine("1 - ChangeNegatveToZero");
                Console.WriteLine("2 - SortUp");
                Console.WriteLine("3 - MovePairToStart");
                Console.WriteLine("0 - Exit");

                choice = int.Parse(Console.ReadLine()!);
                delegateType2Arr[choice]?.Invoke(arr);
                foreach (int i in arr) Console.Write(i + " "); Console.WriteLine();



            } while (choice != 0);
        }

        static void RunIntMenu(int[] arr)
        {
            DelegateType1[] delegateType1Arr = {
                DoNothingInt, CountNegative, SumElements, CountSimple,
            };
            int choice = 0;
            do
            {
                Console.WriteLine("=== Count Menu ===");
                Console.WriteLine("1 - CountNegative");
                Console.WriteLine("2 - SumElements");
                Console.WriteLine("3 - CountSimple");
                Console.WriteLine("0 - Exit");


                choice = int.Parse(Console.ReadLine()!);
                Console.WriteLine($"Result = {delegateType1Arr[choice]?.Invoke(arr)}\n");

            } while (choice != 0);
        }

        static void DoNothing(int[] arr) { }

        static void Main(string[] args)
        {

            int[] arr = { -5, 2, 3, -4, 5, 0, 10 };

            MenuOperation[] mainMenu = { DoNothing, RunIntMenu, RunVoidMenu };

            int mainChoice = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("=== Main Menu ===");
                Console.WriteLine("1 - (Count elements)");
                Console.WriteLine("2 - (Change elements)");
                Console.WriteLine("0 - Exit");
                Console.Write("Choice: ");

                mainChoice = int.Parse(Console.ReadLine()!);

                mainMenu[mainChoice]?.Invoke(arr);

            } while (mainChoice != 0);

        }
    }
}
