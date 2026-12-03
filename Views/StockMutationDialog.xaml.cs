using Microsoft.UI.Xaml.Controls;

namespace E3_Barroc_Intens.Views
{
    // Scherm 20, dialoog 'Voorraad wijzigen'. De lege methodes hieronder vul je in bij S1-17.
    public sealed partial class StockMutationDialog : ContentDialog
    {
        public StockMutationDialog()
        {
            InitializeComponent();
        }

        // S1-17: nieuwe voorraad uitrekenen, onder 0 negativeStockTextBlock tonen en Opslaan uitzetten
        private void quantityNumberBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
        }

        // S1-17: StockMutation opslaan met datum, aantal en reden (args.Cancel = true houdt de dialoog open)
        private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
        }
    }
}
