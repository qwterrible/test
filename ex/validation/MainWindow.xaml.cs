using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Windows;
using Word = Microsoft.Office.Interop.Word;

namespace validation
{
    public partial class MainWindow : Window
    {
        string fio;

        public MainWindow()
        {
            InitializeComponent();
        }

        void GetData(object sender, RoutedEventArgs e)
        {
            var req = WebRequest.Create("http://localhost:4444/TransferSimulator/fullName");
            var res = req.GetResponse();
            var sr = new StreamReader(res.GetResponseStream());
            string json = sr.ReadToEnd();
            sr.Close();
            res.Close();

            fio = json.Split('"')[3];
            FioBox.Text = fio;
        }

        void PushData(object sender, RoutedEventArgs e)
        {
            
            bool hasDigits = false;
            bool hasSpecChars = false;

            
            foreach (char c in fio)
                if (c >= '0' && c <= '9')
                    hasDigits = true;

            
            string spec = "!@#$%^&*();+/|=?:";
            foreach (char c in spec)
                if (fio.Contains(c))
                    hasSpecChars = true;

            bool isValid = !hasDigits && !hasSpecChars;

            string result;
            if (isValid)
            {
                result = "Успешно";
                ResultText.Text = "Успешно";
            }
            else
            {
                result = "Не успешно";
                ResultText.Text = "ФИО содержит запрещенные символы";
            }

            
            WriteToTestCase(fio, hasDigits || hasSpecChars, result);
        }

        private void WriteToTestCase(string fio, bool hasBadSymbols, string result)
        {
            string docPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ТестКейс.docx");
            string fullPath = Path.GetFullPath(docPath);

            if (!File.Exists(fullPath))
            {
                MessageBox.Show($"Файл не найден:\n{fullPath}");
                return;
            }

            Word.Application wordApp = new Word.Application();
            wordApp.Visible = false;

            Word.Document doc = wordApp.Documents.Open(fullPath);
            Word.Table table = doc.Tables[1];

            
            Word.Row newRow = table.Rows.Add();
            newRow.Cells[1].Range.Text = $"Ввод ФИО: {fio}";
            newRow.Cells[2].Range.Text = hasBadSymbols ? "ФИО содержит запрещенные символы" : "Успешно";
            newRow.Cells[3].Range.Text = result;

            doc.Save();
            doc.Close();
            wordApp.Quit();

            MessageBox.Show("Результат записан в ТестКейс.docx");
        }
    }
}