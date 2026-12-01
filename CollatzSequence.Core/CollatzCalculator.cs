namespace CollatzSequence.Core;

public class CollatzCalculator
{
    public static CollatzResult Calculate(string input)
    {
        // parse string to BigNumber
        var n = new BigNumber(input);

        if (n.IsZero)
        {
            throw new ArgumentException("Input must be a positive integer");
        }

        var max = n.Clone();
        long evenOperations = 0;
        long oddOperations = 0;

        while (true)
        {
            if (n.IsOne)
                break;

            if (n.IsEven)
            {
                n.DivideBy2();
                evenOperations++;
            }
            else
            {
                n.MultiplyBy3();
                n.Add1();
                oddOperations++;
            }

            if (n.CompareTo(max) == 1)
                max = n.Clone();
        }

        return new CollatzResult
        {
            Input = input,
            Operations2k = evenOperations,
            Operations3k1 = oddOperations,
            MaximumMember = max
        };
    }
}
