using System;

class Program
{
	static void Main()
	{
		int n= int.Parse(Console.ReadLine());
		while(n<2 || n>20) {
			Console.WriteLine(" Enter Between 2 and 20");
			n= int.Parse(Console.ReadLine());
		}
		int[] arr = new int[n];
		String[] ar = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		for (int i=0; i<n; i++) {
			arr[i]=Convert.ToInt32(ar[i]);
		}
		Console.Write("Reversed: ");
		for(int i =n-1; i>=0; i--) {
			Console.Write(arr[i] + " ");
		}
		Console.WriteLine();

		int max = arr[0];
		for (int i = 1; i < n; i++)
		{
			if (arr[i] > max)
				max = arr[i];
		}
		int secondMax = arr[0];
		bool found = false;

		for (int i = 0; i < n; i++)
		{
			if (arr[i] == max)
				continue;

			if (!found || arr[i] > secondMax)
			{
				secondMax = arr[i];
				found = true;
			}
		}

		if (found)
			Console.WriteLine("Second largest = "+secondMax);
		else
			Console.WriteLine("No second largest.");

		int count = 0;
		Console.Write("Appear once:");

		for (int i = 0; i < n; i++)
		{
			int times = 0;

			for (int j = 0; j < n; j++)
			{
				if (arr[i] == arr[j])
					times++;
				if (times > 1)
					break;
			}

			if (times == 1)
			{
				Console.Write(" " + arr[i]);
				count++;
			}
		}

		Console.WriteLine();
		Console.WriteLine("Count = " + count);

		bool isSorted = true;
		for (int i = 0; i < n - 1; i++)
		{
			if (arr[i] > arr[i + 1])
			{
				isSorted = false;
				break;
			}
		}

		if (isSorted)
		{
			Console.WriteLine("Sorted");
		}
		else
		{
			Console.WriteLine("Not sorted");
		}
	}
}
