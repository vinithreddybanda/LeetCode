class ArraysAndStrings
{
    static void Main()
    {
        int[] arr = { 1, 2, 3, 4, 5 };
        string str = "Hello, World!";
        Console.WriteLine("Array elements:");
        foreach (int num in arr)
        {
            Console.WriteLine(num);
        }
        Console.WriteLine("String:");
        Console.WriteLine(str);
        Console.WriteLine("String length:");
        Console.WriteLine(str.Length);
        Console.WriteLine("First character of the string:");
        Console.WriteLine(str[0]);
        Console.WriteLine("Last character of the string:");
        Console.WriteLine(str[str.Length - 1]);
        Console.WriteLine("Reversed string:");
        char[] charArray = str.ToCharArray();
        Array.Reverse(charArray);
        Console.WriteLine(new string(charArray));
        Console.WriteLine("Array length:");
        Console.WriteLine(arr.Length);
        Console.WriteLine("First element of the array:");
        Console.WriteLine(arr[0]);
        Console.WriteLine("Last element of the array:");
        Console.WriteLine(arr[arr.Length - 1]);
        Console.WriteLine("Reversed array:");
        Array.Reverse(arr);
        foreach (int num in arr)
        {
            Console.WriteLine(num);
        }
        Console.WriteLine("Sum of array elements:");
        int sum = 0;
        foreach (int num in arr)
        {
            sum += num;
        }
        Console.WriteLine(sum);
        Console.WriteLine("Average of array elements:");
        Console.WriteLine(sum / arr.Length); 
    

    }
}