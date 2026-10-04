public interface IItem
{
    ItemDefinition ItemDefinition { get; }
    Action? OnStatsChanged { get; set; }
    IReadOnlyList<IItem> SocketedGems { get; }
    Dictionary<StatType, float> GetStats();
    int[,] GetShape();
    void UpdatePosition(int posX, int posY);
    void SocketGem(IItem gem);
    void RemoveSocketedGem(IItem gem);
    void RotateClockwise(ref int relativePosX, ref int relativePosY);
}
