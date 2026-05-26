namespace Astronomy.Pages;

[QueryProperty(nameof(Name), "name")]
[QueryProperty(nameof(Type), "type")]
[QueryProperty(nameof(ExtraData), "Details")]
[QueryProperty(nameof(AstroName), "astroName")]
public partial class AstronomicalBodyPage : ContentPage
{
    public string Name { set => lblName.Text = value; }
    public string Type { set => lblType.Text = value; }
    public string ExtraData { set => lblDetails.Text = value; }

    string astroName;
    public string AstroName
    {
        get => astroName;
        set
        {
            astroName = value;
            UpdateAstroBodyUI(astroName);
        }
    }

    public AstronomicalBodyPage()
    {
        InitializeComponent();
    }

    private void UpdateAstroBodyUI(string name)
    {
        switch (name?.ToLower())
        {
            case "sun": lblIcon.Text = "Sun"; break;
            case "earth": lblIcon.Text = "Earth"; break;
            case "moon": lblIcon.Text = "Moon"; break;
            case "comet": lblIcon.Text = "Comet"; break;
            default: lblIcon.Text = "Star"; break;
        }
    }
}