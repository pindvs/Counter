namespace Counter.Views;

public partial class CounterPage : ContentPage
{
    int counter = 0;

    public CounterPage()
    {
        InitializeComponent();
    }

    private void OnIncrementClicked(object sender, EventArgs e)
    {
        counter++;
        CounterLabel.Text = counter.ToString();
    }

    private void OnDecrementClicked(object sender, EventArgs e)
    {
        counter--;
        CounterLabel.Text = counter.ToString();
    }
}