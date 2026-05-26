namespace Astronomy.Pages;

public partial class AstronomicalBodiesPage : ContentPage
{
    public AstronomicalBodiesPage()
    {
        InitializeComponent();
        btnSun.Clicked += btnSun_Clicked;
        btnEarth.Clicked += btnEarth_Clicked;
        btnMoon.Clicked += btnMoon_Clicked;
        btnComet.Clicked += btnComet_Clicked;
    }

    async void btnSun_Clicked(object sender, EventArgs e)
    {
        var details = new Dictionary<string, object>
        {
            { "Details", "Сонце — це центральна зоря нашої системи. Складається з водню та гелію." },
            { "Discovery", "Відомо з давнини" }
        };
        await Shell.Current.GoToAsync("astronomicalbodydetails?astroName=sun&name=Sun&type=Star", details);
    }

    async void btnEarth_Clicked(object sender, EventArgs e)
    {
        var details = new Dictionary<string, object>
        {
            { "Details", "Земля — третя від Сонця планета, єдина відома, що має життя." },
            { "Discovery", "4.5 млрд років тому" }
        };
        await Shell.Current.GoToAsync("astronomicalbodydetails?astroName=earth&name=Earth&type=Planet", details);
    }

    async void btnMoon_Clicked(object sender, EventArgs e)
    {
        var details = new Dictionary<string, object>
        {
            { "Details", "Місяць впливає на припливи та відливи на Землі." },
            { "Discovery", "Відомо з давнини" }
        };
        await Shell.Current.GoToAsync("astronomicalbodydetails?astroName=moon&name=Moon&type=Satellite", details);
    }

    async void btnComet_Clicked(object sender, EventArgs e)
    {
        var details = new Dictionary<string, object>
        {
            { "Details", "Комета Галлея повертається до Землі кожні 75–76 років." },
            { "Discovery", "1705 рік (Едмунд Галлей)" }
        };
        await Shell.Current.GoToAsync("astronomicalbodydetails?astroName=comet&name=Halley&type=Comet", details);
    }
}