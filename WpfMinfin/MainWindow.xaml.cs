using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Windows;
using WpfMinfin.AuthenticationMinfin;


namespace WpfMinfin;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    private readonly AuthenticationWpf _authenticationWpf;
    public MainWindow()
    {
        InitializeComponent();
        X509Store store = new X509Store(StoreLocation.CurrentUser);
        store.Open(OpenFlags.ReadOnly);
        X509Certificate2 cert = store.Certificates.OfType<X509Certificate2>().First(x => x.SerialNumber == "00EB1E547D9D78B728DDCD3D683E31FAEE"); //Заменить SerialNumber на свой
        if (cert != null)
        {
            _authenticationWpf = new AuthenticationWpf(cert, TextBoxLog);
        }
    }

    private async void  Button_Click(object sender, RoutedEventArgs e)
    {
        var locationUrl = await _authenticationWpf.Authorization();
        var uri = new Uri(locationUrl);
        var queryParams = HttpUtility.ParseQueryString(uri.Query);
        _authenticationWpf.ConnectUrlButtonAutoRedirect(locationUrl, queryParams);
    }
}