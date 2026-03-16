using System.IO.Ports;

namespace PortSerieGPS
{
    internal class Program
    {
        static SerialPort portToWrite;
        //static SerialPort portToRead;

        static void Main(string[] args)
        {
            // Configuration des ports série
            string portWriteName = "COM1"; // Remplacez par votre port d'écriture
            //string portReadName = "COM5"; // Remplacez par votre port d'écriture

            portToWrite = new SerialPort(portWriteName, 9600, Parity.None, 8, StopBits.One);
            //portToRead = new SerialPort(portReadName, 9600, Parity.None, 8, StopBits.One);

            // Ouverture des ports
            portToWrite.Open();
            //portToRead.Open();

            //portToRead.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);


            // Envoi  toutes les secondes sur le port série d'écriture
            Timer writeTimer = new Timer(WriteGPS, null, 0, 1000);

            // Attente de l'entrée utilisateur pour fermer proprement l'application
            Console.WriteLine("Appuyez sur une touche pour arrêter...");
            Console.ReadKey();

            // Fermeture des ports à la fin
            portToWrite.Close();
        }


        // Cette méthode est appelée chaque seconde pour écrire une trame GPS
        private static void WriteGPS(object state)
        {
            if (portToWrite.IsOpen)
            {
                DateTime utcNow = DateTime.UtcNow;
                string formattedTime = utcNow.ToString("HHmmss");
                portToWrite.WriteLine("$GPGGA," + formattedTime + ",5037.2947,N,00535.2579,E,1,10,0.8,100.0,M,45.0,M,,*6A");
                
                Console.WriteLine("Message GPS envoyé ");
            }
        }
        /*
        private static void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // Lire les données reçues du port série
                string data = portToRead.ReadLine(); // Lit une ligne de texte (si les données sont texte)
                Console.WriteLine($"Donnée reçue : {data}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du traitement des données : {ex.Message}");
            }
        }

        */
    }
}
