using System;

public sealed class Pagination
{
    public int PageSize;
    public int Length;

    public int GetPageCount()
    {
        return (int)Math.Ceiling((float)Length / PageSize);
    }

    public bool GetPage(int pageIndex, out int startIndex, out int count)
    {
        startIndex = 0;
        count = 0;

        var validIndex = pageIndex >= 0 && pageIndex < GetPageCount();

        if (!validIndex)
        {
            return false;
        }

        startIndex = pageIndex * PageSize;

        var endIndex = startIndex + PageSize;

        count = endIndex <= Length ? PageSize : Length % PageSize;

        return true;
    }
}
