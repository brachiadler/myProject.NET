using System.Windows;

namespace ClientApp;

public partial class AddBorrowerWindow : Window
{
    private ListWindow? _listWindow;

    public AddBorrowerWindow()
    {
        InitializeComponent();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
            string.IsNullOrWhiteSpace(PhoneBox.Text) ||
            string.IsNullOrWhiteSpace(CityBox.Text))
        {
            MessageBox.Show("יש למלא את כל השדות");
            return;
        }

        BorrowerStore.Borrowers.Add(new Borrower
        {
            FullName = FullNameBox.Text.Trim(),
            Phone = PhoneBox.Text.Trim(),
            City = CityBox.Text.Trim()
        });

        FullNameBox.Clear();
        PhoneBox.Clear();
        CityBox.Clear();
        MessageBox.Show("הלווה נוסף בהצלחה");
    }

    private void ShowList_Click(object sender, RoutedEventArgs e)
    {
        if (_listWindow == null || !_listWindow.IsLoaded)
        {
            _listWindow = new ListWindow();
            _listWindow.Show();
        }
        else
        {
            _listWindow.Activate();
        }
    }
}