using System.Windows;

namespace ClientApp;

public partial class ListWindow : Window
{
    public ListWindow()
    {
        InitializeComponent();
        BorrowersGrid.ItemsSource = BorrowerStore.Borrowers;
    }
}