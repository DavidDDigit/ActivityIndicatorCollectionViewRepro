namespace ActivityIndicatorCollectionViewRepro;

public partial class LabelCollectionPage : ContentPage
{
  public LabelCollectionPage()
  {
    InitializeComponent();
    ItemsView.ItemsSource = Enumerable.Range(1, 1000).Select(index => $"Item {index}").ToArray();
  }
}
