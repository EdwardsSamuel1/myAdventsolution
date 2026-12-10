// DAY 1 PART 2
namespace Program {
    class Aoc1 {
        public static void Main(string[] args)
        {
            Dictionary<int,int> dict = new Dictionary<int,int>();
            string[] numbers = File.ReadAllLines($"{args[0]}");
            // the bottom three to be multiplied
            int[] bottom = [ 0, 0, 0 ];
            int count = 0;

            foreach(string s in numbers)
            {
                int num = int.Parse(s);
                if(dict.ContainsKey(num))
                { dict[num]++; }
                else { dict.Add(num, 1); }
            }

            // C# magic
            foreach (KeyValuePair<int,int> kp in dict.OrderBy(key => key.Value))
            {
                Console.WriteLine($"{kp.Key} {kp.Value}");
                if (count == 3)
                    break;
                bottom[count] = kp.Key;
                count++;
            }

            Console.WriteLine(bottom[0] * bottom[1] * bottom[2]);
        }
    }
}

