using System;
using System.Text;

public static class NumberToTextConverter
{
    private static readonly string[] BelowTwenty = {
        "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
        "seventeen", "eighteen", "nineteen"
    };

    private static readonly string[] Tens = {
        "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };

    private static readonly string[] Thousands = {
        "", "thousand", "million", "billion"
    };

    public static string NumberToText(int num)
    {
        if (num == 0) return "zero";

        int i = 0;
        StringBuilder word = new StringBuilder();

        while (num > 0)
        {
            if (num % 1000 != 0)
            {
                string chunk = Helper(num % 1000);
                if (chunk.Length > 0)
                {
                    if (word.Length > 0)
                        word.Insert(0, ", ");
                    word.Insert(0, chunk + (Thousands[i].Length > 0 ? " " + Thousands[i] : ""));
                }
            }
            num /= 1000;
            i++;
        }
        return word.ToString().Trim();
    }

    private static string Helper(int n)
    {
        if (n < 20)
        {
            return BelowTwenty[n];
        }
        else if (n < 100)
        {
            return Tens[n / 10] + (n % 10 != 0 ? "-" + BelowTwenty[n % 10] : "");
        }
        else
        {
            return BelowTwenty[n / 100] + " hundred" + (n % 100 != 0 ? " " + Helper(n % 100) : "");
        }
    }
}

// Example usage:
// Console.WriteLine(NumberToTextConverter.NumberToText(123456789));
// Output: "one hundred twenty-three million, four hundred fifty-six thousand, seven hundred eighty-nine"
