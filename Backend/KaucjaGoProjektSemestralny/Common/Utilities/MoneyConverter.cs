namespace KaucjaGoProjektSemestralny.Common.Utilities;

public static class MoneyConverter
{
    public static long ToMinor(decimal amount)
    {
        return checked((long)(amount * 100m));
    }

    public static decimal ToMajor(long amountMinor)
    {
        return amountMinor / 100m;
    }
}
