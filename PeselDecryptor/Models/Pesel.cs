using System;

namespace PeselDecryptor.Models
{
    public class Pesel
    {
        /// <summary>
        /// Numer PESEL
        /// </summary>
        public int[] pesel { get; set; } = new int[11];

        /// <summary>
        /// Rok urodzenia
        /// </summary>
        public int year => pesel[2] < 2 ? 1900 + pesel[0] * 10 + pesel[1] : 2000 + pesel[0] * 10 + pesel[1];

        /// <summary>
        /// Miesiąc urodzenia
        /// </summary>
        public int month => pesel[2] < 2 ? pesel[2] * 10 + pesel[3] : pesel[2] * 10 + pesel[3] - 20;

        /// <summary>
        /// Dzień urodzenia
        /// </summary>
        public int day => pesel[4] * 10 + pesel[5];

        /// <summary>
        /// Identyfikator (liczba porządkowa)
        /// </summary>
        public string identifier => $"{pesel[6]}{pesel[7]}{pesel[8]}{pesel[9]}";

        /// <summary>
        /// Cyfra kontrolna
        /// </summary>
        public int controlDigit => pesel[10];

        /// <summary>
        /// Kod płci
        /// </summary>
        public char genderChar => pesel[9] % 2 == 0 ? 'K' : 'M';

        /// <summary>
        /// Płeć
        /// </summary>
        public string gender => pesel[9] % 2 == 0 ? "kobieta" : "mężczyzna";
        
        /// <summary>
        /// Data urodzenia
        /// </summary>
        public DateTime birthDate => new DateTime(year, month, day);
    }
}
