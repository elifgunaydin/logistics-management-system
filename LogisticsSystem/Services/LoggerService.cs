using System;
using System.Collections.Generic;
using System.IO;

namespace LogisticsSystem.Services
{
    // Ekranda (View'da) göstereceğimiz her bir log satırını temsil eden model sınıfı
    public class LogItem
    {
        public DateTime Tarih { get; set; }
        public string Islem { get; set; }
        public string Kullanici { get; set; }
    }

    // sealed: Bu sınıftan kalıtım (miras) alınmasını engeller
    public sealed class LoggerService
    {
        // 1. Kendi nesnesini tutacak static referans
        private static LoggerService _instance;

        // 2. Thread-safety (çoklu işlem güvenliği) için kilit nesnesi
        private static readonly object _lock = new object();

        private readonly string _logFilePath;

        // YENİ: Logları arayüze (Web sayfasına) çekebilmek için tuttuğumuz liste
        public List<LogItem> Loglar { get; private set; } = new List<LogItem>();

        // 3. Constructor (Yapıcı metot) private olmalı! (Dışarıdan new kelimesiyle üretilemez)
        private LoggerService()
        {
            // Logların yazılacağı "Logs" klasörünün ve dosyanın yolunu belirliyoruz
            string logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            _logFilePath = Path.Combine(logDirectory, "sistem_loglari.txt");
        }

        // 4. Nesneye dışarıdan erişimi sağlayan tekil nokta (Singleton Instance)
        public static LoggerService Instance
        {
            get
            {
                // Double-check locking (Performanslı ve güvenli nesne üretimi)
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new LoggerService();
                        }
                    }
                }
                return _instance;
            }
        }

        // Hem listeye (hafızaya) hem de fiziksel dosyaya log yazma işlemi
        public void Log(string message, string user)
        {
            var tarih = DateTime.Now;

            // 1. Arayüzde (Admin Panelinde) göstermek için listeye ekliyoruz
            var logModel = new LogItem { Tarih = tarih, Islem = message, Kullanici = user };
            Loglar.Add(logModel);

            // 2. Fiziksel dosyaya yazma formatı: [Tarih] - KULLANICI: user | İŞLEM: message
            string logEntry = $"[{tarih:yyyy-MM-dd HH:mm:ss}] - KULLANICI: {user} | İŞLEM: {message}{Environment.NewLine}";

            // Aynı anda birden fazla sipariş/işlem gelirse dosyanın kilitlenmesini önler
            lock (_lock)
            {
                File.AppendAllText(_logFilePath, logEntry);
            }
        }
    }
}