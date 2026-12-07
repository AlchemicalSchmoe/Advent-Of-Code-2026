using System;
using System.IO;
using System.Reflection.Metadata.Ecma335;
namespace Dusty_Shed;

public class DayOne
{
    public static void Main(string[] args)
    {
        //Console.WriteLine("The product of the number of gizmos, apparatuses, and contraptions is " + FindTopThreeProduct(CreateIDHash("sample_dusty_shed_input.txt"), true));
        //Console.WriteLine("The product othe number of thingamabobs, thingamajigs, and screws is " + FindTopThreeProduct(CreateIDHash("sample_dusty_shed_input.txt"), false));
        Console.WriteLine("The product of the number of gizmos, apparatuses, and contraptions is " + FindTopThreeProduct(CreateIDHash("dusty_shed_input.txt"), true));
        Console.WriteLine("The product othe number of thingamabobs, thingamajigs, and screws is " + FindTopThreeProduct(CreateIDHash("dusty_shed_input.txt"), false));

    }

    public static Dictionary<int, int> CreateIDHash(string fileName)
    {
        Dictionary<int,int> hash = new Dictionary<int,int>();
        using (var fileStream = File.OpenRead(fileName))
        using (var streamReader = new StreamReader(fileStream))
        {
            String line;
            while ((line = streamReader.ReadLine()) != null)
            {
                int num = 0;
                int.TryParse(line, out num);
                if (hash.ContainsKey(num))
                {
                    hash[num]++;
                }
                else
                {
                    hash.Add(num, 1);
                }
            }
        }
        return hash;
    }

    public static int FindTopThreeProduct(Dictionary<int, int> hash, bool top)
    {
        // Saves number of times each integer appears in the list
        int[] Keys = hash.Keys.ToArray();
        int[] Values = hash.Values.ToArray();
        // Use insertion sort to sort Keys and Values arrays based on 
        // each value in hash.
        for (int i = 0; i < Values.Length - 1; i++)
        {
            for (int j = i + 1; j > 0; j--)
            {
                if (Values[j - 1] > Values[j])
                {
                    int valueTemp = (int)Values[j - 1];
                    int keyTemp = (int)Keys[j - 1];
                    Values[j - 1] = Values[j];
                    Values[j] = valueTemp;
                    Keys[j - 1] = Keys[j];
                    Keys[j] = keyTemp;
                }
            }
        }
        return top ? (Keys[Keys.Length - 3] * Keys[Keys.Length - 2] * Keys[Keys.Length - 1]) : (Keys[0] * Keys[1] * Keys[2]);
    }
    public static int DoubleInsertionSort(Dictionary<int, int> hash)
    {
        // Saves number of times each integer appears in the list
        int[] Keys = hash.Keys.ToArray();
        int[] Values = hash.Values.ToArray();
        // Use insertion sort to sort Keys and Values arrays based on 
        // each value in hash.
        for (int i = 0; i < Values.Length - 1; i++)
        {
            for (int j = i + 1; j > 0; j--)
            {
                if (Values[j - 1] > Values[j])
                {
                    int valueTemp = (int) Values[j - 1];
                    int keyTemp = (int)Keys[j - 1];
                    Values[j - 1] = Values[j];
                    Values[j] = valueTemp;
                    Keys[j] = Keys[j - 1];
                    Keys[j] = keyTemp;
                }
            }
        }
        return Keys[Keys.Length - 3] * Keys[Keys.Length - 2] * Keys[Keys.Length - 1];
    }
}
