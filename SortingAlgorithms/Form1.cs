namespace SortingAlgorithms
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int[] array = new int[50];
        public Form1()
        {
            InitializeComponent();
            RandomArrayGeneration(array);
            ArrayScrambler(array);
            BubbleSort(array);
            DisplayArray(array);
            RandomArrayGeneration(array);
            ArrayScrambler(array);
            InsertionSort(array);
            DisplayArray(array);
        } 

        public void RandomArrayGeneration(int[] arrayNum)
        {
            for (int i = 0; i < arrayNum.Length; i++)
            {
                int randInt = rnd.Next(0,1000);
                arrayNum[i] = randInt;
            }
        }

        public void ArrayScrambler(int[] arrayNum)
        {
            for (int i = 0; i < arrayNum.Length * 2; i++)
            {
                int tempSwap1 = rnd.Next(0, arrayNum.Length);
                int tempSwap2 = rnd.Next(0, arrayNum.Length);
                int tempHold = arrayNum[tempSwap1];
                arrayNum[tempSwap1] = arrayNum[tempSwap2];
                arrayNum[tempSwap2] = tempHold;
            }
        }

        public void BubbleSort(int[] arrayNum)
        {
            int swaps = 1;
            while (swaps != 0)
            {
                swaps = 0;
                for(int i = 0; i < arrayNum.Length - 1; i++)
                {
                    if(arrayNum[i] > arrayNum[i + 1])
                    {
                        int temp = arrayNum[i];
                        arrayNum[i] = arrayNum[i + 1];
                        arrayNum[i + 1] = temp;
                        swaps++;
                    }
                }
            }
        }

        public void InsertionSort(int[] arrayNum)
        {
            int[] newArray = new int[arrayNum.Length];

            for (int i = 0; i < arrayNum.Length; i++)
            {
                int current = arrayNum[i];
                int j = i - 1;

                while (j >= 0 && newArray[j] > current)
                {
                    newArray[j + 1] = newArray[j];
                    j--;
                }

                newArray[j + 1] = current;
            }

            for (int i = 0; i < arrayNum.Length; i++)
            {
                arrayNum[i] = newArray[i];
            }
        }

        public void DisplayArray(int[] arrayNum)
        {
            string display = "";
            for (int i = 0; i < arrayNum.Length; i ++)
            {
                display = display + $" {arrayNum[i]}";
            }
            MessageBox.Show(display);
        }
    }
}
