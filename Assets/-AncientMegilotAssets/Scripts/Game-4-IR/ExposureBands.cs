public static class ExposureBands
{
    public static ExposureBand FromValue(float value)
    {
        if (value < 1f / 3f)
            return ExposureBand.Low;

        return value < 2f / 3f ? ExposureBand.Mid : ExposureBand.High;
    }
}