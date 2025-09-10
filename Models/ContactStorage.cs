using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WpfApp1.Models;
using System.Linq;

namespace WpfApp1.Models
{
    public static class ContactStorage
    {
        private static readonly string FilePath = "contacts.json";

        public static List<Contact> ChargerContacts()
        {
            if (!File.Exists(FilePath))
                return new List<Contact>();

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<Contact>>(json) ?? new List<Contact>();
        }

        public static void SauvegarderContacts(IEnumerable<Contact> contacts)
        {
            var json = JsonSerializer.Serialize(contacts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
    }
}