namespace ActivityIndicatorCollectionViewRepro;

public partial class SpinnerCollectionPage : ContentPage
{
  public SpinnerCollectionPage()
  {
    InitializeComponent();
    ItemsView.ItemsSource = Enumerable.Range(1, 1000).ToArray();
  }
}
