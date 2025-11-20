using System;

public class ParameterDemo
{
    // ref method
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    // out method
    public void GetFullName(out string fullname)
    {
        fullname = "John Doe";
    }

    // params method
    public int SumAll(params int[] numbers)
    {
        int sum = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            sum = sum + numbers[i];
        }

        return sum;
    }
}
