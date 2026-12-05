using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Terminal
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static List<Common.News> News = new List<Common.News>();
        public MainWindow()
        {
            InitializeComponent();
        }

        public void LoadNews()
        {
            ParentNews.Items.Clear();
            foreach (var New in News) ParentNews.Items.Add(New);
        }
    }
}