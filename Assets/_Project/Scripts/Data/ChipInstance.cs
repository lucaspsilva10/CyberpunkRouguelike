[System.Serializable]
public class ChipInstance
{
    public ChipData data;
    public int level;

    public ChipInstance(ChipData chipData)
    {
        data = chipData;
        level = 1;
    }

    public void LevelUp()
    {
        if (data != null && level < data.maxLevel)
        {
            level++;
        }
    }
}