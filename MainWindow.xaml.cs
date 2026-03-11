using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KonyvtarApp
{
    public partial class MainWindow : Window
    {
        KonyvtarContext db = new KonyvtarContext();
        Book selectedBook;

        public MainWindow()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            dgBooks.ItemsSource = db.Books.ToList(); // nagy B
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            tbTitle.Text = "";
            tbAuthor.Text = "";
            tbYear.Text = "";
            tbPrice.Text = "";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            Book book = new Book
            {
                Title = tbTitle.Text,   // nagy T
                Author = tbAuthor.Text, // nagy A
                Year = int.Parse(tbYear.Text),
                Price = int.Parse(tbPrice.Text)
            };

            db.Books.Add(book);
            db.SaveChanges();

            LoadBooks();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (selectedBook != null)
            {
                selectedBook.Title = tbTitle.Text;
                selectedBook.Author = tbAuthor.Text;
                selectedBook.Year = int.Parse(tbYear.Text);
                selectedBook.Price = int.Parse(tbPrice.Text);

                db.SaveChanges();
                LoadBooks();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedBook != null)
            {
                db.Books.Remove(selectedBook);
                db.SaveChanges();
                LoadBooks();
            }
        }

        private void dgBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedBook = dgBooks.SelectedItem as Book;

            if (selectedBook != null)
            {
                tbTitle.Text = selectedBook.Title;
                tbAuthor.Text = selectedBook.Author;
                tbYear.Text = selectedBook.Year.ToString();
                tbPrice.Text = selectedBook.Price.ToString();
            }
        }
    }
}