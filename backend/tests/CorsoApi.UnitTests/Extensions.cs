using System.Text;

namespace CorsoApi.UnitTests;

public static class Extensions
{
    public static MemoryStream ToMemoryStream(this string content) 
        => new(Encoding.UTF8.GetBytes(content));
}
