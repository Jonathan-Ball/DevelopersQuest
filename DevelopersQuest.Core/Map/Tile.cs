namespace DevelopersQuest.Core.Map
{
    public readonly record struct Tile(TerrainType Terrain, PropType Prop = PropType.None);
}
