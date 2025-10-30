namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int[] array;
        private int N;
        private Random rnd = new Random();
        private int K = 30; 

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            N = (int)(20 + 0.6 * K); 
            array = new int[N];
            for (int i = 0; i < N; i++)
            {
                array[i] = rnd.Next(10, 101);
            }
            DisplayArray("Вихідний масив:");
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Спочатку згенеруйте масив!");
                return;
            }
            SelectionSort(array);
            DisplayArray("Відсортований масив:");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Спочатку згенеруйте та відсортуйте масив!");
                return;
            }
            if (!int.TryParse(txtKey.Text, out int key))
            {
                MessageBox.Show("Введіть ціле число як ключ!");
                return;
            }

            int countBinary = CountOccurrencesBinary(array, key);
            lblBinaryCount.Text = $"Кількість входжень (бінарний пошук): {countBinary}";

            int countSequential = CountOccurrencesSequential(array, key);
            lblSequentialCount.Text = $"Кількість входжень (послідовний пошук): {countSequential}";
        }

        private void txtKey_TextChanged(object sender, EventArgs e)
        {
        }

        private void SelectionSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }

        private int CountOccurrencesBinary(int[] arr, int key)
        {
            int first = FindFirstOccurrence(arr, key);
            if (first == -1) return 0;
            int last = FindLastOccurrence(arr, key);
            return last - first + 1;
        }

        private int FindFirstOccurrence(int[] arr, int key)
        {
            int low = 0, high = arr.Length - 1, result = -1;
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                if (arr[mid] == key)
                {
                    result = mid;
                    high = mid - 1;
                }
                else if (arr[mid] < key) low = mid + 1;
                else high = mid - 1;
            }
            return result;
        }

        private int FindLastOccurrence(int[] arr, int key)
        {
            int low = 0, high = arr.Length - 1, result = -1;
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                if (arr[mid] == key)
                {
                    result = mid;
                    low = mid + 1;
                }
                else if (arr[mid] < key) low = mid + 1;
                else high = mid - 1;
            }
            return result;
        }

        private int CountOccurrencesSequential(int[] arr, int key)
        {
            int count = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == key) count++;
            }
            return count;
        }

        private void DisplayArray(string header)
        {
            if (array == null) return;
            string arrayText = string.Join(" ", array);
            rtbArray.Text = header + "\r\n" + arrayText;
        }
    }
}