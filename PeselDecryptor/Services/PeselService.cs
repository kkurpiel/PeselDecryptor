using NLog;
using PeselDecryptor.Models;
using PeselDecryptor.Utils;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace PeselDecryptor.Services
{
    public class PeselService
    {
        /// <summary>
        /// Logger
        /// </summary>
        private Logger logger;

        /// <summary>
        /// Obiekt pesel
        /// </summary>
        private Pesel pesel;

        /// <summary>
        /// Początek programu
        /// </summary>
        public PeselService()
        {
            pesel = new Pesel();
            logger = LogManager.GetCurrentClassLogger();
            Console.WriteLine($"========== PESEL DECRYPTOR ==========\n");
        }

        /// <summary>
        /// Pobieranie i walidacja wprowadzonego numeru PESEL oraz rozszyfrowywanie numeru PESEL
        /// </summary>
        public void DecryptPesel()
        {
            string peselString = string.Empty;
            try
            {
                Console.Write("Wpisz numer PESEL: ");
                peselString = Regex.Replace(Console.ReadLine(), "[^0-9]", "");

                logger.Info($"Wpisany numer PESEL: {peselString}");

                if (string.IsNullOrEmpty(peselString))
                    throw new ArgumentNullException("Nie podano numeru PESEL");

                if (peselString.Trim().Length != 11)
                    throw new ArgumentException("Długość wprowadzonego numeru PESEL jest nieodpowiednia (PESEL powinien składać się z 11 znaków)");

                if (!peselString.All(char.IsDigit))
                    throw new Exception("Numer PESEL powinien składać się tylko z cyfr.");
            }
            catch (Exception ex)
            {
                logger.Error($"Podczas pobierania numeru PESEL wystąpił błąd:\n{ex}");
                Console.WriteLine($"Podczas pobierania numeru PESEL wystąpił błąd:\n{ex.Message}");
            }

            try
            {
                int[] peselArray = peselString.Select(x => x - '0').ToArray();
                Console.WriteLine($"{peselArray.Length}");
                if (!Extensions.PeselCheckSumValidator(peselArray))
                    throw new Exception("Nieprawidłowy numer PESEL");

                this.pesel.pesel = peselArray;
                string peselInfo = Extensions.PeselToString(this.pesel);
                logger.Info($"Informacje o wprowadzonym numeru PESEL:\n{peselInfo}");
                Console.WriteLine($"\n{peselInfo}");
            }
            catch (Exception ex)
            {
                logger.Error($"Podczas rozszyfrowywania numeru PESEL wystąpił błąd:\n{ex}");
                Console.WriteLine($"Podczas rozszyfrowywania numeru PESEL wystąpił błąd:\n{ex.Message}");
            }
        }
    }
}
