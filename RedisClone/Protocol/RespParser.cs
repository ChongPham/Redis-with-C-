using System.Text;

namespace RedisClone.Protocol;

public static class RespParser
{
    public static string[] ParseCommand(string input)
    {
        if (string.IsNullOrEmpty(input))
            return Array.Empty<string>();

        var lines = input.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0)
            return Array.Empty<string>();

        // Handle array format (*2\r\n$4\r\nECHO\r\n$5\r\nhello\r\n)
        if (lines[0].StartsWith('*'))
        {
            return ParseArray(lines);
        }

        // Handle simple command format (PING)
        return input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    private static string[] ParseArray(string[] lines)
    {
        if (!int.TryParse(lines[0][1..], out int count))
            return Array.Empty<string>();

        var result = new List<string>();
        int lineIndex = 1;

        for (int i = 0; i < count && lineIndex < lines.Length; i++)
        {
            if (lines[lineIndex].StartsWith('$'))
            {
                if (int.TryParse(lines[lineIndex][1..], out int length))
                {
                    lineIndex++;
                    if (lineIndex < lines.Length)
                    {
                        result.Add(lines[lineIndex]);
                    }
                }
                lineIndex++;
            }
            else
            {
                result.Add(lines[lineIndex]);
                lineIndex++;
            }
        }

        return result.ToArray();
    }

    public static string SerializeSimpleString(string value)
    {
        return $"+{value}\r\n";
    }

    public static string SerializeError(string message)
    {
        return $"-{message}\r\n";
    }

    public static string SerializeInteger(long value)
    {
        return $":{value}\r\n";
    }

    public static string SerializeBulkString(string? value)
    {
        if (value == null)
        {
            return "$-1\r\n";
        }
        
        var bytes = Encoding.UTF8.GetBytes(value);
        return $"${bytes.Length}\r\n{value}\r\n";
    }

    public static string SerializeArray(string[]? values)
    {
        if (values == null)
        {
            return "*-1\r\n";
        }

        var sb = new StringBuilder();
        sb.Append($"*{values.Length}\r\n");
        
        foreach (var value in values)
        {
            sb.Append(SerializeBulkString(value));
        }
        
        return sb.ToString();
    }

    public static string SerializeArray(List<string>? values)
    {
        return SerializeArray(values?.ToArray());
    }
}