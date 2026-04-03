using Lesson8;
using Lesson8.AdditionalVikings;
using Viking = Lesson8.Viking;

class Algorithms
{
    static void Main()
    {

        int[] array = [1,2,3,4,5];
        
        // [1,2,4,5]
        
        Viking tom = new Viking("tom", 36);
        Viking john = new Viking("john", 42);
        
        Viking v2 = new Viking("v2", 42);
        Viking v3 = new Viking("v2", 42);
        
        
        tom.AddWeapon("Sword");

        john.AddWeapon("Knife");
        john.AddWeapon("Gun");
        
        string johnFullInformation = john.GetFullInformation();
        //
        // Console.WriteLine(johnFullInformation);

        bool isGoodViking = Viking.IsGoodViking(39,
            "knife",
            "shield",
            "sdsdsd",
            "xxsdfdfdf");
        
        isGoodViking = Viking.IsGoodViking(39, 7);
        
        Console.WriteLine(isGoodViking);

        Math.Max(6, 7);




































        //int[] arr = { 5, 2, 9, 1, 5, 6 };
        //
        // BubbleSort(arr);
        // Console.WriteLine("Bubble: " + string.Join(", ", arr));

        // int[] arr2 = { 3, 7, 4, 9, 5, 2 };
        // SelectionSort(arr2);
        // Console.WriteLine("Selection: " + string.Join(", ", arr2));
        //
        // int[] arr3 = { 8, 3, 1, 7, 0, 10, 2 };
        // InsertionSort(arr3);
        // Console.WriteLine("Insertion: " + string.Join(", ", arr3));
        //
        // int[] arr4 = { 38, 27, 43, 3, 9, 82, 10 };
        // MergeSort(arr4, 0, arr4.Length - 1);
        // Console.WriteLine("Merge: " + string.Join(", ", arr4));
        //
        // int[] arr5 = { 10, 7, 8, 9, 1, 5 };
        // QuickSort(arr5, 0, arr5.Length - 1);
        // Console.WriteLine("Quick: " + string.Join(", ", arr5));
        //
        // int[] sorted = { 1, 2, 3, 4, 5, 6, 7 };
        // int index = BinarySearch(sorted, 4);
        // Console.WriteLine("Binary search index: " + index);
        //
        // int gcd = GCD(48, 18);
        // Console.WriteLine("GCD: " + gcd);
    }

    // // Bubble Sort
    // static void BubbleSort(int[] arr)
    // {
    //     int n = arr.Length;
    //     for (int i = 0; i < n - 1; i++)
    //     {
    //         for (int j = 0; j < n - i - 1; j++)
    //         {
    //             if (arr[j] > arr[j + 1])
    //             {
    //                 (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
    //             }
    //         }
    //     }
    // }
    //
    // // Selection Sort
    // static void SelectionSort(int[] arr)
    // {
    //     int n = arr.Length;
    //     for (int i = 0; i < n - 1; i++)
    //     {
    //         int minIdx = i;
    //         for (int j = i + 1; j < n; j++)
    //         {
    //             if (arr[j] < arr[minIdx])
    //                 minIdx = j;
    //         }
    //         (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
    //     }
    // }
    //
    // // Insertion Sort
    // static void InsertionSort(int[] arr)
    // {
    //     for (int i = 1; i < arr.Length; i++)
    //     {
    //         int key = arr[i];
    //         int j = i - 1;
    //
    //         while (j >= 0 && arr[j] > key)
    //         {
    //             arr[j + 1] = arr[j];
    //             j--;
    //         }
    //         arr[j + 1] = key;
    //     }
    // }
    //
    // // Merge Sort
    // static void MergeSort(int[] arr, int left, int right)
    // {
    //     if (left >= right) return;
    //
    //     int mid = (left + right) / 2;
    //     MergeSort(arr, left, mid);
    //     MergeSort(arr, mid + 1, right);
    //     Merge(arr, left, mid, right);
    // }
    //
    // static void Merge(int[] arr, int left, int mid, int right)
    // {
    //     int[] temp = new int[right - left + 1];
    //     int i = left, j = mid + 1, k = 0;
    //
    //     while (i <= mid && j <= right)
    //     {
    //         if (arr[i] <= arr[j])
    //             temp[k++] = arr[i++];
    //         else
    //             temp[k++] = arr[j++];
    //     }
    //
    //     while (i <= mid)
    //         temp[k++] = arr[i++];
    //
    //     while (j <= right)
    //         temp[k++] = arr[j++];
    //
    //     Array.Copy(temp, 0, arr, left, temp.Length);
    // }
    //
    // // Quick Sort
    // static void QuickSort(int[] arr, int low, int high)
    // {
    //     if (low < high)
    //     {
    //         int pi = Partition(arr, low, high);
    //         QuickSort(arr, low, pi - 1);
    //         QuickSort(arr, pi + 1, high);
    //     }
    // }
    //
    // static int Partition(int[] arr, int low, int high)
    // {
    //     int pivot = arr[high];
    //     int i = low - 1;
    //
    //     for (int j = low; j < high; j++)
    //     {
    //         if (arr[j] < pivot)
    //         {
    //             i++;
    //             (arr[i], arr[j]) = (arr[j], arr[i]);
    //         }
    //     }
    //
    //     (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
    //     return i + 1;
    // }
    //
    // // Binary Search (iterative)
    // static int BinarySearch(int[] arr, int target)
    // {
    //     int left = 0, right = arr.Length - 1;
    //
    //     while (left <= right)
    //     {
    //         int mid = left + (right - left) / 2;
    //
    //         if (arr[mid] == target)
    //             return mid;
    //         else if (arr[mid] < target)
    //             left = mid + 1;
    //         else
    //             right = mid - 1;
    //     }
    //
    //     return -1; // not found
    // }
    //
    // // Euclidean Algorithm (GCD)
    // static int GCD(int a, int b)
    // {
    //     while (b != 0)
    //     {
    //         int temp = b;
    //         b = a % b;
    //         a = temp;
    //     }
    //     return a;
    // }
}