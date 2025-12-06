using System;
using System.IO;


class Program {   
    static void Main(string args[]) {
        string filename;
        string[] turns = File.ReadAllLines(filename);

        int zero_count = 0;
        int dial_status = 50;
        int magnitude = 0;

		// if no path provided use default
		if(args.Length == 0) {
			filename = @"input.txt";
		} else {
			filename = args[0];
		}
        foreach (string turn in turns) {
            char direction = turn[0];
            if (Convert.ToString(direction) == "R") {
            	magnitude = Convert.ToInt32(turn[1..]);
            }
            else {
            	magnitude = Convert.ToInt32(turn[1..]) * -1;
            }

            if (magnitude > 0) {
                while (magnitude != 0) {
                    dial_status++;
                    magnitude--;
                    if ((dial_status == 0) || (dial_status % 100 == 0)) {
                        zero_count++;
                    }
                }
            }
            else {
                while (magnitude != 0) {
                    dial_status--;
                    magnitude++;
                    if ((dial_status == 0) || (dial_status % 100 == 0)) {
                        zero_count++;
                    }
                }   
            }
        }
        Console.WriteLine(zero_count);
    }
}
