namespace CollatzSequence.Core;

/// <summary>
/// Stores a number as decimal digits, least significant first.
/// It provides only the operations the Collatz calculation needs.
/// </summary>
public class BigNumber
{
    private byte[] _value;

    public BigNumber(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input must not be empty");
        }

        // trim leading zeros
        string normalized = input.TrimStart('0');
        if (normalized.Length == 0)
        {
            normalized = "0";
        }

        var reversed = normalized.Reverse().ToArray();
        _value = new byte[normalized.Length];

        for (int i = 0; i < reversed.Length; i++)
        {
            var ch = reversed[i];

            if (!char.IsAsciiDigit(ch))
            {
                throw new ArgumentException("Input is not a number");
            }

            _value[i] = (byte)(ch - '0');
        }
    }

    private BigNumber(byte[] value)
    {
        _value = value;
    }

    public bool IsEven => _value[0] % 2 == 0;
    public bool IsZero => _value.Length == 1 && _value[0] == 0;
    public bool IsOne => _value.Length == 1 && _value[0] == 1;

    internal void DivideBy2()
    {
        var carry = 0;
        var trim = false;
        for (int i = _value.Length - 1; i >= 0; i--)
        {
            var currentValue = _value[i] + carry * 10;
            var newValue = currentValue / 2;
            _value[i] = (byte)newValue;

            carry = currentValue % 2;

            if (i == _value.Length - 1 && newValue == 0)
            {
                trim = true;
            }
        }

        if (trim && _value.Length > 1)
        {
            TrimArray();
        }
    }

    internal void MultiplyBy3()
    {
        var carry = 0;
        for (int i = 0; i < _value.Length; i++)
        {
            var currentValue = _value[i];
            var newValue = currentValue * 3 + carry;
            _value[i] = (byte)(newValue % 10);

            carry = newValue / 10;
        }

        if (carry > 0)
        {
            InflateArray();
            _value[_value.Length - 1] = (byte)carry;
        }
    }

    internal void Add1()
    {
        for (int i = 0; i < _value.Length; i++)
        {
            var currentValue = _value[i];
            var newValue = currentValue + 1;
            _value[i] = (byte)(newValue % 10);

            if (newValue < 10)
            {
                return;
            }
        }

        // resize array to fit one more element
        InflateArray();
        _value[_value.Length - 1] = 1;
    }

    /// <summary>
    /// Compares current value with other value
    /// </summary>
    /// <returns>
    /// -1, if this value is smaller than other;
    ///  0, if this value and other are equal;
    ///  1, if this value is greater than other
    /// </returns>
    public int CompareTo(BigNumber other)
    {
        if (_value.Length < other._value.Length)
            return -1;

        if (_value.Length > other._value.Length)
            return 1;

        for (int i = _value.Length - 1; i >= 0; i--)
        {
            var currentValueThis = _value[i];
            var currentValueOther = other._value[i];

            if (currentValueThis < currentValueOther)
                return -1;

            if (currentValueThis > currentValueOther)
                return 1;
        }

        return 0;
    }

    private void InflateArray()
    {
        Array.Resize(ref _value, _value.Length + 1);
    }

    private void TrimArray()
    {
        if (_value.Length == 0)
            return;

        Array.Resize(ref _value, _value.Length - 1);
    }

    public BigNumber Clone() => new((byte[])_value.Clone());

    public override string ToString()
    {
        return new string(_value.Reverse().Select(i => (char)(i + '0')).ToArray());
    }
}
