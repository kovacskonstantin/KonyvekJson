using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KonyvekJson
{

    /*
     {
      "cim": "A gyűrűk ura",
      "szerzok": ["J.R.R. Tolkien"],
      "kiado": {
        "nev": "Európa",
        "kiadas_ev": 1954,
        "orszag": "Magyarország"
      },
    "oldalszam": 1178,
      "kategoriak": ["Fantasy", "Kaland"],
      "ar": 12990,
      "elkeszult": true
    },*/


    public class Konyv
    {
        public String cim { get; set; }
        public List<String> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<String> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public Konyv(string cim, List<string> szerzok, Kiado kiado, int oldalszam, List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

        [JsonIgnore]
        public string szerzokSzoveg => string.Join(", ", szerzok);
        [JsonIgnore]
        public string kategoriakSzoveg => string.Join(", ", kategoriak);
    }

    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public override string? ToString()
        {
            return nev + " " + kiadas_ev + " " + orszag;
        }
    }

    public class Konyvtar
    {
        public List<Konyv> konyvtar { get; set; }

        public Konyvtar(List<Konyv> konyvtar)
        {
            this.konyvtar = konyvtar;
        }
    }
    public partial class MainWindow : Window
    {
        Konyvtar konyvek;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Adatlekeres(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<Konyvtar>(jsonfile);
            dataGrid.ItemsSource = konyvek.konyvtar;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                Kiado kiado = new Kiado(kiadoneve.Text, int.Parse(kiadaseve.Text), orszag.Text);
                List<string> szerzoLista = szerzok.Text.Split(',').Select(s => s.Trim()).ToList();
                List<string> kategoriaLista = kategoriak.Text.Split(',').Select(s => s.Trim()).ToList();

                Konyv ujkonyv = new Konyv(cim.Text, szerzoLista, kiado, int.Parse(oldalszam.Text), kategoriaLista, int.Parse(ar.Text), elkeszült.IsChecked == true);
                konyvek.konyvtar.Add(ujkonyv);
                jsonkiiras();
                dataGrid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void jsonkiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<Konyvtar>(konyvek, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
        private void torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                konyvek.konyvtar.Remove((Konyv)dataGrid.SelectedItem);
                dataGrid.Items.Refresh();
                jsonkiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            torles(sender, e);
            hozzaadas(sender, e);
            cim.Text = "";
            szerzok.Text = "";
            kiadoneve.Text = "";
            kiadaseve.Text = "";
            orszag.Text = "";
            oldalszam.Text = "";
            kategoriak.Text = "";
            ar.Text = "";
            elkeszült.IsChecked = false;
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Konyv)
            {
                Konyv k = (Konyv)dataGrid.SelectedItem;
                cim.Text = k.cim;
                szerzok.Text = string.Join(", ", k.szerzok);
                kiadoneve.Text = k.kiado.nev;
                kiadaseve.Text = "" + k.kiado.kiadas_ev;
                orszag.Text = k.kiado.orszag;
                oldalszam.Text = "" + k.oldalszam;
                kategoriak.Text = string.Join(", ", k.kategoriak);
                ar.Text = "" + k.ar;
                elkeszült.IsChecked = k.elkeszult;
            }
        }
    }
}