using System;

class Program
{
	static void Main()
	{
		int n = Convert.ToInt32(Console.ReadLine());
		while (n < 1 || n > 20)
		{
			Console.WriteLine("Invalid N. Please enter a value between 1 and 20:");
			n = Convert.ToInt32(Console.ReadLine());
		}

		int[] arr = new int[n];
		string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < n; i++)
		{
			arr[i] = int.Parse(parts[i]);
		}

		int sum = 0;
		int largest = arr[0];
		int smallest = arr[0];
		int positive = 0, negative = 0, zero = 0;

		for (int i = 0; i < n; i++)
		{
			sum += arr[i];

			if (arr[i] > largest)
				largest = arr[i];

			if (arr[i] < smallest)
				smallest = arr[i];

			if (arr[i] > 0)
				positive++;
			else if (arr[i] < 0)
				negative++;
			else
				zero++;
		}

		double average = (double)sum / n;

		Console.WriteLine("Sum = " + sum);
		Console.WriteLine("Average = " + average.ToString("F2"));
		Console.WriteLine("Largest = " + largest);
		Console.WriteLine("Smallest = " + smallest);
		Console.WriteLine("Positive = " + positive + ", Negative = "+ negative + ", Zero = " + zero);

		Console.Write("Above average:");
		for (int i = 0; i < n; i++)
		{
			if (arr[i] > average)
			{
				Console.Write(arr[i] + " ");
			}
		}
		Console.WriteLine();
	}
}
