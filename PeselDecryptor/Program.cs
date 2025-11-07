using PeselDecryptor.Services;

namespace PeselDecryptor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PeselService peselService = new PeselService();
            peselService.DecryptPesel();
        }
    }
}
