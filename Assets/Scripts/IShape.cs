public interface IShape
{
    int Width { get; }

    int Height { get; }

    bool CellAt(int index);

    bool CellAt(int x, int y);

    void SetCellAt(int index, bool value);

    void SetCellAt(int x, int y, bool value);

    void Resize(int width, int height);
}
