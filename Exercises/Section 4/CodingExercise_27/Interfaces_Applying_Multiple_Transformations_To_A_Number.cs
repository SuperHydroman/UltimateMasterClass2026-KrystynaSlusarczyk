using System;

namespace Coding.Exercise
{
    public static class Exercise27
    {
        public static int Transform(int number)
        {
            var transformations = new List<INumericTransformation>
            {
                new By1Incrementer(),
                new By2Multiplier(),
                new ToPowerOf2Raiser()
            };
            
            var result = number;
            foreach(var transformation in transformations)
            {
                result = transformation.Transform(result);
            }
            return result;
        }
    }

    public class By1Incrementer : INumericTransformation
    {
        public int Transform(int number) =>
            ++number;
    }

    public class By2Multiplier : INumericTransformation
    {
        public int Transform(int number) =>
            number * 2;
    }

    public class ToPowerOf2Raiser : INumericTransformation
    {
        public int Transform(int number) =>
            number * number;
    }
    
    public interface INumericTransformation
    {
        int Transform(int number);
    }
}