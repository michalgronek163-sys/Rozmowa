using System;
using System.Windows.Forms;

namespace Rozmowa
{
    public partial class Form1 : Form
    {
        private string wygenerowaneHaslo = "";
        public Form1()
        {
            InitializeComponent();
        }

        /// Nazwa funkcji: button2_Click
        /// Parametry wejściowe: object sender, EventArgs e
        /// Wartość zwracana: void
        /// Informacje: Generuje losowe hasło na podstawie ustawień checkboxów
        /// Autor: Michał Gronek

        private void button2_Click(object sender, EventArgs e)
        {
            string maleLitery = "abcdefghijklmnopqrstuvwxyz";
            string wielkieLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string cyfry = "0123456789";
            string znakiSpecjalne = "!@#$%^&*()_+-=";

            
            if (!int.TryParse(textBox3.Text, out int dlugosc) || dlugosc <= 0)
            {
                MessageBox.Show("Podaj poprawną ilość znaków większą niż 0.");
                return; 
            }

            Random rand = new Random();
            char[] haslo = new char[dlugosc];

            
            for (int i = 0; i < dlugosc; i++)
            {
                haslo[i] = maleLitery[rand.Next(maleLitery.Length)];
            }

            
            if (checkBox1.Checked && dlugosc > 0)
            {
                haslo[0] = wielkieLitery[rand.Next(wielkieLitery.Length)];
            }

            
            if (checkBox2.Checked && dlugosc > 1)
            {
                haslo[1] = cyfry[rand.Next(cyfry.Length)];
            }

            
            if (checkBox3.Checked && dlugosc > 2)
            {
                
                int index = rand.Next(2, dlugosc);
                haslo[index] = znakiSpecjalne[rand.Next(znakiSpecjalne.Length)];
            }

            wygenerowaneHaslo = new string(haslo);
            MessageBox.Show("Wygenerowane hasło: " + wygenerowaneHaslo);
        }

        /// Nazwa funkcji: button1_Click
        /// Parametry wejściowe: object sender, EventArgs e
        /// Wartość zwracana: void
        /// Informacje: Wyświetla dane pracownika wraz z wygenerowanym hasłem
        /// Autor: Michał Gronek
        private void button1_Click(object sender, EventArgs e)
        {
            string imie = textBox1.Text;
            string nazwisko = textBox2.Text;
            string wybraneStanowisko = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(wygenerowaneHaslo))
            {
                MessageBox.Show("Uzupełni wszytkie dane");
                return;
            }
            MessageBox.Show(
                $"Dane pracownika:\n" +
                $"Imię: {imie}\n" +
                $"Nazwisko: {nazwisko}\n" +
                $"Stanowisko: {wybraneStanowisko}\n" +
                $"Hasło: {wygenerowaneHaslo}",
                "Potwierdzenie"
                );
        }
    }
}
