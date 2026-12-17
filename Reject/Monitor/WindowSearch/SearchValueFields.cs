using System.Collections.Generic;
using UnityEngine;

public class SearchValueFields
{
    private const string NONE_KEY = "None";

    private readonly Dictionary<InspectionCategory, InspectionFieldSO> FIELDS = new Dictionary<InspectionCategory, InspectionFieldSO>();

    private T GetField<T>(InspectionCategory category) where T : InspectionFieldSO
    {
        if (FIELDS.TryGetValue(category, out InspectionFieldSO field) && field != null)
            return (T)field;

        T newField = ScriptableObject.CreateInstance<T>();
        newField.SetCategory(category);
        FIELDS[category] = newField;
        return newField;
    }

    public DateFieldSO Date(InspectionCategory category, int value)
    {
        if (value == 0)
            return null;

        DateFieldSO field = GetField<DateFieldSO>(category);
        field.SetValue(value);
        return field;
    }

    public IssuingDepartmentFieldSO Department(InspectionCategory category, IssuingDepartment value)
    {
        if (value == IssuingDepartment.None)
            return null;

        IssuingDepartmentFieldSO field = GetField<IssuingDepartmentFieldSO>(category);
        field.SetValue(value);
        return field;
    }

    public IntFieldSO Number(InspectionCategory category, int value)
    {
        if (value == 0)
            return null;

        IntFieldSO field = GetField<IntFieldSO>(category);
        field.SetValue(value);
        return field;
    }

    public StringFieldSO Text(InspectionCategory category, string value)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        StringFieldSO field = GetField<StringFieldSO>(category);
        field.SetValue(value);
        return field;
    }

    public PermitStatusFieldSO Status(InspectionCategory category, PermitStatusType value)
    {
        PermitStatusFieldSO field = GetField<PermitStatusFieldSO>(category);
        field.SetValue(value);
        return field;
    }

    public LocalKeyFieldSO LocalKey(InspectionCategory category, string key)
    {
        if (key == NONE_KEY)
            return null;

        LocalKeyFieldSO field = GetField<LocalKeyFieldSO>(category);
        field.SetValue(key);
        return field;
    }

    public void Clear()
    {
        foreach (InspectionFieldSO field in FIELDS.Values)
            Object.Destroy(field);

        FIELDS.Clear();
    }
}
