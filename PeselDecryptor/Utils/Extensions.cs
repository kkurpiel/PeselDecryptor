using PeselDecryptor.Models;

namespace PeselDecryptor.Utils
{
    public static class Extensions
    {
        /// <summary>
        /// Obliczanie 
        /// </summary>
        public static bool PeselCheckSumValidator(int[] pesel)
        {
            return (1 * pesel[0] +
                    3 * pesel[1] +
                    7 * pesel[2] +
                    9 * pesel[3] +
                    1 * pesel[4] +
                    3 * pesel[5] +
                    7 * pesel[6] +
                    9 * pesel[7] +
                    1 * pesel[8] +
                    3 * pesel[9] +
                    1 * pesel[10]) % 10 == 0;
        }

        /// <summary>
        /// Metoda wypisujaca na podstawie obiektu pesel wartosci uzyskane
        /// </summary>
        public static string PeselToString(Pesel pesel)
        {
            return $@"
                Numer PESEL: {string.Join("", pesel.pesel)},
                Data urodzenia: {pesel.birthDate.ToString("yyyy-MM-dd")},
                Liczba porządkowa: {pesel.identifier},
                Płeć: {pesel.gender} ({pesel.genderChar})";
        }
    }
}
