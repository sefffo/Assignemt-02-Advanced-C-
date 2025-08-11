using System.Collections;

namespace Assignment02_Advanced_C_
{
    internal class Program
    { 
        static void OptimizedBubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                // Last i elements are already sorted
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Swap
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                // If no elements were swapped, break the loop
                if (!swapped)
                    break;
            }
        }

        static void ReverseArrayList(ArrayList arr)
        {
            int left = 0;
            int right = arr.Count - 1;

            while (left < right)
            {
                // Swap
                object temp = arr[left];
                arr[left] = arr[right];
                arr[right] = temp;

                left++;
                right--;
            }
        }

        static void ReverseQueue(Queue<int> queue)
        {
            Stack<int> stack = new Stack<int>();

            // Step 1: Move all elements from queue to stack
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }

            // Step 2: Move all elements from stack back to queue
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }
        }
        static bool IsBalanced(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char ch in input)
            {
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.Count == 0) return false;

                    char top = stack.Pop();
                    if ((ch == ')' && top != '(') ||
                        (ch == ']' && top != '[') ||
                        (ch == '}' && top != '{'))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }

        static int[] RemoveDuplicates(int[] arr)
        {
            List<int> uniqueList = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                bool exists = false;
                for (int j = 0; j < uniqueList.Count; j++)
                {
                    if (arr[i] == uniqueList[j])
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    uniqueList.Add(arr[i]);
                }
            }

            return uniqueList.ToArray();
        }

        static void RemoveOddNumbers(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if ((int)list[i] % 2 != 0) // Odd check
                {
                    list.RemoveAt(i);
                }
            }
        }

        static void MixedTypeQueueDemo()
        {
            Queue mixedQueue = new Queue();

            mixedQueue.Enqueue(1);
            mixedQueue.Enqueue("Apple");
            mixedQueue.Enqueue(5.28);

            Console.WriteLine("Mixed Queue contents:");
            foreach (var item in mixedQueue)
            {
                Console.WriteLine(item);
            }
        }

        // Q10: Push integers onto a stack and search for a target
        static void SearchInStack(Stack<int> stack, int target)
        {
            int count = 0;
            bool found = false;

            while (stack.Count > 0)
            {
                count++;
                int top = stack.Pop();
                if (top == target)
                {
                    found = true;
                    Console.WriteLine($"Target was found successfully and the count = {count}");
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Target was not found");
            }
        }

        // Q11: Find intersection of two arrays (with duplicates)
        static int[] ArrayIntersection(int[] arr1, int[] arr2)
        {
            List<int> intersection = new List<int>();
            List<int> arr2List = new List<int>(arr2);

            foreach (int num in arr1)
            {
                if (arr2List.Contains(num))
                {
                    intersection.Add(num);
                    arr2List.Remove(num);
                }
            }

            return intersection.ToArray();
        }

        // Q12: Contiguous sublist sum
        static List<int> FindSublistWithSum(ArrayList list, int targetSum)
        {
            for (int start = 0; start < list.Count; start++)
            {
                int sum = 0;
                List<int> sublist = new List<int>();

                for (int end = start; end < list.Count; end++)
                {
                    sum += (int)list[end];
                    sublist.Add((int)list[end]);

                    if (sum == targetSum)
                        return sublist;
                    if (sum > targetSum)
                        break;
                }
            }
            return null;
        }

        // Q13: Reverse first K elements of a queue
        static void ReverseFirstKElements(Queue<int> queue, int k)
        {
            if (k <= 0 || k > queue.Count) return;

            Stack<int> stack = new Stack<int>();

            // Step 1: Push first K elements to stack
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }

            // Step 2: Enqueue elements from stack back to queue
            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            // Step 3: Move remaining elements to the back to keep order
            int remaining = queue.Count - k;
            for (int i = 0; i < remaining; i++)
            {
                queue.Enqueue(queue.Dequeue());
            }
        }

        static void Main(string[] args)
        {
            #region Q1
            //int[] arr = { 3, 5, 7, 8, 2 };

            //OptimizedBubbleSort(arr);
            //for (int i = 0; i < arr.Length; i++)
            //{

            //    Console.WriteLine(arr[i]);
            //}
            #endregion

            #region Q2

            //ArrayList arr = new ArrayList();

            //arr.Add(1);
            //arr.Add(2);
            //arr.Add(3);
            //arr.Add(4);
            //arr.Add(5);

            ////Console.Write($"Count : {arr.Count}");

            //ReverseArrayList(arr);

            //foreach (int i in arr)
            //{

            //    Console.WriteLine(i);
            //}

            #endregion

            #region Q3

            //bool flag1 = int.TryParse(Console.ReadLine(), out int ArrSize);
            //bool flag2 = int.TryParse(Console.ReadLine(), out int QSize);

            //int[] arr = new int[ArrSize];

            //for (int i = 0; i < ArrSize; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //for (int i = 0; i < QSize; i++)
            //{
            //    int x = int.Parse(Console.ReadLine());
            //    int count = 0;

            //    for (int j = 0; j < arr.Length; j++)
            //    {
            //        if (arr[j] > x)
            //        {
            //            count++;
            //        }
            //    }
            //    Console.WriteLine(count);
            //}

            #endregion

            #region  Q4
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //bool isPalindrome = true;

            //for (int left = 0, right = n - 1; left < right; left++, right--)
            //{
            //    if (arr[left] != arr[right])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isPalindrome ? "YES" : "NO");

            #endregion

            #region Q5 
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);

            //Console.WriteLine("Original Queue: " + string.Join(", ", q));

            //ReverseQueue(q);

            //Console.WriteLine("Reversed Queue: " + string.Join(", ", q));
            #endregion

            #region Q6
            //string input = "[()]{ }"; // spaces ignored
            //input = input.Replace(" ", ""); // remove spaces if needed

            //Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");
            #endregion

            #region  Q7

            //int[] arr = { 1, 2, 2, 3, 4, 4, 5 };

            //Console.WriteLine("Original array: " + string.Join(", ", arr));

            //int[] noDuplicates = RemoveDuplicates(arr);

            //Console.WriteLine("Array without duplicates: " + string.Join(", ", noDuplicates));

            #endregion

            #region  Q8

            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5, 6, 7 };

            //Console.WriteLine("Original ArrayList: " + string.Join(", ", numbers.ToArray()));

            //RemoveOddNumbers(numbers);

            //Console.WriteLine("After removing odd numbers: " + string.Join(", ", numbers.ToArray()));
            #endregion

            #region Q9
            //MixedTypeQueueDemo();
            #endregion

            #region Q10
            //Stack<int> s = new Stack<int>();
            //s.Push(1);
            //s.Push(3);
            //s.Push(5);
            //s.Push(7);
            //Console.Write("Enter target: ");
            //int target = int.Parse(Console.ReadLine());
            //SearchInStack(s, target);
            #endregion

            #region Q11
            //int[] arr1 = { 1, 2, 3, 4, 4 };
            //int[] arr2 = { 10, 4, 4 };
            //int[] inter = ArrayIntersection(arr1, arr2);
            //Console.WriteLine("Intersection: " + string.Join(", ", inter));
            #endregion

            #region Q12
            //ArrayList nums = new ArrayList() { 1, 2, 3, 7, 5 };
            //int targetSum = 12;
            //List<int> result = FindSublistWithSum(nums, targetSum);
            //Console.WriteLine(result != null ? $"[{string.Join(", ", result)}]" : "No sublist found");
            #endregion

            #region Q13
            //Queue<int> q13 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
            //ReverseFirstKElements(q13, 3);
            //Console.WriteLine("After reversing first K elements: " + string.Join(", ", q13));
            #endregion

        }
    }
}
