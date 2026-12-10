using System;

namespace Coding.Exercise
{
    public static class NumericTypesDescriber
    {
        public static string Describe(object someObject)
        {
            return someObject switch
            {
                int => $"Int of value {someObject}",
                decimal or double => $"{someObject.GetType().Name} of value {someObject}",
                _ => null!
            };
        }
    }
}