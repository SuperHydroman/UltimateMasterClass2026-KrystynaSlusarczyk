using ExtensionMethods.Extensions;

var multiLineString = @"aaaa
bbbb
cccc
dddd";
    
Console.WriteLine("Count of lines is " + multiLineString.CountLines());
Console.WriteLine("Count of lines is " + StringExtensions.CountLines(multiLineString));

Console.WriteLine();

Console.WriteLine("Next after Spring is " + Season.Spring.Next());
Console.WriteLine("Next after Summer is " + Season.Summer.Next());
Console.WriteLine("Next after Autum is " + Season.Autumn.Next());
Console.WriteLine("Next after Winter is " + Season.Winter.Next());
Console.WriteLine("Next after TestOne is " + Season.TestOne.Next());
Console.WriteLine("Next after TestTwo is " + Season.TestTwo.Next());
Console.WriteLine("Next after TestThree is " + Season.TestThree.Next());
Console.WriteLine("Next after TestFour is " + Season.TestFour.Next());

Console.ReadKey();

public enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter,
    TestOne,
    TestTwo,
    TestThree,
    TestFour
}