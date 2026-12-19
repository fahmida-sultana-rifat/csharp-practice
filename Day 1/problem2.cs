using System;

class Program
{
	static void Main()
	{
		int n = Convert.ToInt32(Console.ReadLine());
		while (n< 1 || n> 20) {
			Console.WriteLine(" Enter Beteen 1 to 20");
			n = Convert.ToInt32(Console.ReadLine());
		}
		int[] marks = new int[n];
		string[] mark = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

		for (int i =0 ; i< n ; i++) {
			int value = Convert.ToInt32(mark[i]);

			while(value <0 || value >100 ) {
				Console.WriteLine( "Invalid Marks. Enter between 0 and 100:");
				value = Convert.ToInt32(Console.ReadLine());
			}
			marks[i] = value;
		}
		int A=0;
		int B=0; 
		int C=0;
		int D=0;
		int F=0;
		int hm =marks[0];
		int h =0;
		int sum =0;

		for(int i =0; i<n; i++) {
			if(marks[i]>=80) {
				Console.WriteLine(" Student "+ (i+1)+": "+ marks[i] + "-> A");
				A++;
				
			}
			else if(marks[i]>=70) {
				Console.WriteLine(" Student "+ (i+1) +": "+marks[i]+ "-> B");
				B++;
			}
			else if(marks[i]>=60) {
				Console.WriteLine(" Student "+ (i+1)+": "+marks[i]+ "-> C");
				C++;
			}
			else if(marks[i]>=50) {
				Console.WriteLine(" Student "+ (i+1) +": "+marks[i]+ "-> D");
				D++;
			}
			else {
				Console.WriteLine(" Student "+(i+1)+": "+marks[i]+ "-> F");
				F++;
			}
			
			if(hm<marks[i]){
			    hm = marks[i];
			    h=i;
			}
			sum+=marks[i];
		}
		double Avg = (double)sum/n;
		
		Console.WriteLine("A="+A+", B="+B+", C="+C+", D="+D+", F="+ F);
		Console.WriteLine("Highest = "+ hm +" (Student "+ (h+1) +")");
		Console.WriteLine(" Average = "+ Avg.ToString("F2"));
		Console.WriteLine("Passed = "+ (A+ B+C+D)+", Failed = "+ F);
	}
}
