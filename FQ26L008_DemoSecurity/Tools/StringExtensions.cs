using System.Security.Cryptography;
using System.Text;

namespace FQ26L008_DemoSecurity.Tools
{
    public static class StringExtensions
    {
        extension(string value)
        {
            public byte[] ToByteArray()
            {
                return Encoding.Unicode.GetBytes(value);
            }

            public byte[] Hash()
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                return SHA3_512.HashData(value.ToByteArray());
            }
        }
    }
}
