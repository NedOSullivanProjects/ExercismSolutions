public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string str, string splitOnString)
    {
        int index = str.IndexOf(splitOnString);
        if(index != -1)
        {
            return str[(index + splitOnString.Length) ..];
        }
        else return "substring not found in string.";
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type

    public static string SubstringBetween(this string str, string startString, string endString)
    {
        int firstIndex = str.IndexOf(startString);
        int lastIndex = str.IndexOf(endString);
        if(lastIndex != -1 && firstIndex != -1)
        {
            return str[(firstIndex + startString.Length) .. lastIndex];
        }
        else return "substring(s) not found in string.";
    }
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string log) => log[(log.IndexOf(":") + 1) ..].Trim();
    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string log) => log[(log.IndexOf("[")+1)..(log.IndexOf("]"))].Trim();
}