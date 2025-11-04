namespace auta
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();


                
            WyborKoloru.Items.Add("szary");
            WyborKoloru.Items.Add("czerwony");
            WyborKoloru.Items.Add("zielony");
            WyborKoloru.Items.Add("żółty");
            WyborKoloru.Items.Add("granatowy");

        }

       /* private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }*/
    }
}
