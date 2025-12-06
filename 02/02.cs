using System;
using System.IO;

class Program {
    static void Main(string[] args) {
        string path;
        long total = 0;

        if (args.Length == 0) {
            path = @"input.txt";
        } else {
            path = args[0];
        }

        // read all lines
        string[] lines = File.ReadAllLines(path);

        // take the first line
        string firstLine = lines[0];

        // split on comma
        string[] ranges = firstLine.Split(',');

        // print each token
        foreach (string range in ranges) {
        	// split and convert to longs for enumeration
            string[] line = range.Split('-');
            long start = long.Parse(line[0]);
            long end = long.Parse(line[1]);

            for (long i = start; i < end + 1; i++) {
            	string numbers = i.ToString();
				if (IsRepeatedBlock(numbers)) {
					total += i;
				}
				
            }
        }
        Console.WriteLine($"Total: {total}");
    }

     // returns true if s == A repeated k times for some integer k >= 2.
    static bool IsRepeatedBlock(string s)
    {
        int n = s.Length;
        if (n <= 1) return false; // single-digit can't be repeated >=2 times

        int[] pi = PrefixFunction(s);
        int lastPi = pi[n - 1];
        int period = n - lastPi;

        return period < n && (n % period == 0);
    }

    // KMP prefix-function (pi[i] = length of longest proper prefix of 
    // s[0..i] that is also a suffix)
    static int[] PrefixFunction(string s)
    {
        int n = s.Length;
        int[] pi = new int[n];
        pi[0] = 0;
        for (int i = 1; i < n; i++)
        {
            int j = pi[i - 1];
            while (j > 0 && s[i] != s[j]) j = pi[j - 1];
            if (s[i] == s[j]) j++;
            pi[i] = j;
        }
        return pi;
    }
}
