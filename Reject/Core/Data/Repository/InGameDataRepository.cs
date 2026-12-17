using Data;

public class InGameDataRepository : IBuild
{
    private DataboxFacade databox;

    private static string DayRow(int day)
    {
        return $"Day{day}";
    }

    public void Build(DataboxFacade databox)
    {
        this.databox = databox;
        databox.ResetRuntime(Table.INGAME_TABLE);
    }

    public void SaveData(string column, int value)
    {
        databox.SetDataInt(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, value);
    }

    public void SaveData(int day, string column, int value)
    {
        databox.SetDataInt(Table.INGAME_TABLE, Sheet.INGAME_DATA, DayRow(day), column, value);
    }

    public void AddData(string column, int value)
    {
        SaveData(column, LoadInt(column) + value);
    }

    public void SaveData(string column, float value)
    {
        databox.SetDataFloat(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, value);
    }

    public void SaveData(string column, string value)
    {
        databox.SetDataString(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, value);
    }

    public void SaveData(string column, bool value)
    {
        databox.SetDataBool(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, value);
    }

    public int LoadInt(string column, int defaultValue = 0)
    {
        return databox.GetDataInt(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, defaultValue);
    }

    public int LoadInt(int day, string column, int defaultValue = 0)
    {
        return databox.GetDataInt(Table.INGAME_TABLE, Sheet.INGAME_DATA, DayRow(day), column, defaultValue);
    }

    public float LoadFloat(string column, float defaultValue = 0f)
    {
        return databox.GetDataFloat(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, defaultValue);
    }

    public string LoadString(string column, string defaultValue = "")
    {
        return databox.GetDataString(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, defaultValue);
    }

    public bool LoadBool(string column, bool defaultValue = false)
    {
        return databox.GetDataBool(Table.INGAME_TABLE, Sheet.INGAME_DATA, Row.INGAME_ROW, column, defaultValue);
    }
}