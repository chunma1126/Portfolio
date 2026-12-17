using System.Collections.Generic;
using System;

public static class IDNumberFieldCreator
{
    private static HashSet<string> idList = new  HashSet<string>();
    private static Dictionary<int, string> idMap = new Dictionary<int, string>();
    
    private const string FORMAT = "nnnn";
    private const string CHARS = "0123456789";
        
    public static string CreateNewID(int seed)
    {
        if (idMap.TryGetValue(seed, out var id))
            return id;
        
        char[] result = FORMAT.ToCharArray();
        string newId = string.Empty;
        Random random = new Random(seed);
        do
        {
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = CHARS[random.Next(0, CHARS.Length)];
            }
            
            newId = new string(result);
        } while (idList.Contains(newId));
        
        idList.Add(newId);
        idMap.Add(seed,newId);
        return newId;
    }
}