namespace WebApi.Settings;

public class RootValues
{
    public string RootValueString { get; set; }
    public bool RootValueBool { get; set; }
    public int RootValueInt { get; set; }
    public decimal RootValueDecimal { get; set; }
    public string[] RootValueArray { get; set; }
    public RootObject RootObject { get; set; }
    public RootObject[] RootObjectArray  { get; set; }
}

public class RootObject
{
    public string Name { get; set; }
    public bool Active  { get; set; }
    public long Id  { get; set; }
    public decimal Value { get; set; }
}