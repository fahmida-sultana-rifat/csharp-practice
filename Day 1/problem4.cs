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
		bool isAscending = true;
		bool isDescending = true;

		for (int i = 0; i < n - 1; i++)
		{
			if (arr[i] > arr[i + 1])
			{
				isAscending = false;
			}

			if (arr[i] < arr[i + 1])
			{
				isDescending = false;
			}
		}

		if (isAscending)
		{
			Console.WriteLine("Ascending");
		}
		else if (isDescending)
		{
			Console.WriteLine("Descending");
		}
		else
		{
			Console.WriteLine("Not sorted");
		}
	}
}
