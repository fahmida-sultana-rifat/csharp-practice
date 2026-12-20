using System;
class HelloWorld {
	static void Main() {
		int n = int.Parse(Console.ReadLine());
		while(n<0 || n>20) {
			Console.WriteLine(" Enter Between 1 to 20");
			n = int.Parse(Console.ReadLine());
		}
		String[] nu= Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		int[] num = new int[n];

		for(int i=0; i<n; i++) {
			num[i]= Convert.ToInt32(nu[i]);

		}
		int even=0;
		int odd =0;
		int Esum=0;
		int Osum=0;
		int Largest =num[1];
		int Smallest =num[1];
		int Lp=1;
		int Sp=1;

		for(int i=0; i<n; i++) {
			if(num[i]%2==0)
			{
				Console.WriteLine(num[i]+" -> Even");
				even++;
				Esum+= num[i];
			}
			else {
				Console.WriteLine(num[i]+" -> Odd");
				odd++;
				Osum += num[i];
			}

			if(num[i]>Largest) {
				Largest = num[i];
				Lp= i+1;
			}
			if(num[i]<Smallest) {
				Smallest= num[i];
				Sp= i+1;
			}
		}

		Console.WriteLine("Even: Count = " + even + ", Sum = "+ Esum);
		Console.WriteLine("Odd: Count = " + odd + ", Sum = "+ Osum);
		Console.WriteLine("Largest = " + Largest + ", Position = "+ Lp);
		Console.WriteLine("Smallest = " + Smallest + ", Position = "+ Sp);
	}
}
