using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3.Classes
{
    public class splitWord
    {
       private string? input { get; set; }
       private Dictionary<char, int> dic = new();

        public void countChar(string str)
        {
            str = str.Trim().ToLower();
            foreach(var item in str)
            {
                if (dic.ContainsKey(item))
                {
                    dic[item]++;
                } else
                {
                    dic.Add(item, 1);
                }
            }
            
        }
        public void printWord()
        {
            foreach (var item in dic)
            {
                if (item.Key == ' ')
                {
                    dic.Remove(item.Key);
                }
                else
                {
                    Console.WriteLine($"{item.Key} : {item.Value}");
                }
            }
        }
        public void clearDic()
        {
            dic.Clear();
        }
        public splitWord()
        {
            Console.WriteLine("Enter your input :");
            input = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(input)) {
                Console.WriteLine("Enter your input :");
                input = Console.ReadLine();
            }
            countChar(input);
            printWord();

        }




    }
}
