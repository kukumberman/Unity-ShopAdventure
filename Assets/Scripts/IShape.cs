public interface IShape
{
    int Width { get; }

    int Height { get; }

    bool CellAt(int index);

    bool CellAt(int x, int y);
}
