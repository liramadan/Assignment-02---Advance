using System;



class Program

{
    static void ReverseQueue(Queue<int> q)
    {
        Stack<int> stack = new Stack<int>();


        while (q.Count > 0)
        {
            stack.Push(q.Dequeue());
        }


        while (stack.Count > 0)
        {
            q.Enqueue(stack.Pop());
        }
    }
    static bool IsBalanced(string str)
    {
        Stack<char> stack = new Stack<char>();

        foreach (char ch in str)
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
        HashSet<int> set = new HashSet<int>(arr);
        int[] result = new int[set.Count];
        set.CopyTo(result);
        return result;
    }
    static void RemoveOddNumbers(List<int> numbers)
    {
        numbers.RemoveAll(n => n % 2 != 0);
    }






    static void Main()
    {
        #region Q1
        //var firstLine = Console.ReadLine().Split();
        // int n = int.Parse(firstLine[0]);
        // int q = int.Parse(firstLine[1]);


        // var numbers = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
        //   for (int i = 0; i < q; i++)
        // {
        //     int x = int.Parse(Console.ReadLine());
        //     int count = 0;

        //     foreach (int num in numbers)
        //     {
        //         if (num > x)
        //             count++;
        //     }

        //     Console.WriteLine(count);
        // }
        #endregion

        #region Q2

        //int N = int.Parse(Console.ReadLine());
        //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        //bool isPalindrome = true;
        //for (int i = 0; i < N / 2; i++)
        //{
        //    if (arr[i] != arr[N - i - 1])
        //    {
        //        isPalindrome = false;
        //        break;
        //    }
        //}

        //Console.WriteLine(isPalindrome ? "YES" : "NO");
        #endregion

        #region Q3
        //Queue<int> q = new Queue<int>();
        //q.Enqueue(10);
        //q.Enqueue(20);
        //q.Enqueue(30);
        //q.Enqueue(40);

        //Console.WriteLine("قبل العكس: " + string.Join(" ", q));

        //ReverseQueue(q);

        //Console.WriteLine("بعد العكس: " + string.Join(" ", q));


        #endregion

        #region Q4
        //string input = Console.ReadLine();

        //Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");
        #endregion

        #region Q5
        //int[] arr = { 1, 2, 3, 2, 4, 1, 5 };

        //int[] uniqueArr = RemoveDuplicates(arr);

        //Console.WriteLine("Array without duplicates: " + string.Join(" ", uniqueArr));

        #endregion

        #region Q6
        //List<int> numbers = new List<int> { 1, 4, 7, 10, 15, 20 };
        //List<int> evens = new List<int>();

        //foreach (int num in numbers)
        //{
        //    if (num % 2 == 0) 
        //    {
        //        evens.Add(num);
        //    }
        //}

        //Console.WriteLine(string.Join(", ", evens));

        #endregion

        #region Q7
        //Queue<object> queue = new Queue<object>();

        //queue.Enqueue(1);           
        //queue.Enqueue("Apple");     
        //queue.Enqueue(5.28);        

        //foreach (var item in queue)
        //{
        //    Console.WriteLine(item);
        //}
        #endregion

        #region Q8
        //    Stack<int> stack = new Stack<int>();

        //    PushIntegers(stack, new int[] { 10, 20, 30, 40, 50 });


        //    SearchTarget(stack, 30);
        //    SearchTarget(stack, 99);
        //}

        //static void PushIntegers(Stack<int> stack, int[] numbers)
        //{
        //    foreach (int num in numbers)
        //    {
        //        stack.Push(num);
        //    }
        //}

        //static void SearchTarget(Stack<int> stack, int target)
        //{
        //    int count = 0;
        //    bool found = false;

        //    foreach (int num in stack)
        //    {
        //        count++;
        //        if (num == target)
        //        {
        //            Console.WriteLine($"Target was found successfully and the count = {count}");
        //            found = true;
        //            break;
        //        }
        //    }

        //    if (!found)
        //    {
        //        Console.WriteLine("Target was not found");
        //    }
        #endregion
    }






}



