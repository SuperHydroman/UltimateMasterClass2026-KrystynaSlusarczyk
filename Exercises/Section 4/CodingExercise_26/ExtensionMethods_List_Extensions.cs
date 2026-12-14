using System;

namespace Coding.Exercise
{
    public static class ExtensionMethodsListExtensions
    {
        public static List<int> TakeEverySecond(this List<int> input)
        {
            var res =  new List<int>();

            for (int i = 0; i < input.Count; i++)
            {
                if (i % 2 == 0)
                   res.Add(input[i]);
                else continue;
            }
            
            return res;
        }
    }
}