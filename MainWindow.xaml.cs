using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SeatMap
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CreateSeats();
        }

        private void CreateSeats()
        {
            int seatNumber = 1;
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Button seat = new Button
                    {
                        Content = seatNumber.ToString(),
                        Width = 60,
                        Height = 60,
                        Margin = new Thickness(5),
                        Background = Brushes.Green,
                        Tag = "Available"
                    };

                    seat.Click += Seat_Click;

                    SeatsGrid.Children.Add(seat);
                    seatNumber++;
                }
            }
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            var seat = sender as Button;
            if (seat == null) return;

            var tag = seat.Tag as string;
            if (tag == "Available")
            {
                seat.Background = Brushes.Purple;
                seat.Tag = "Selected";
            }
            else if (tag == "Selected")
            {
                seat.Background = Brushes.Green;
                seat.Tag = "Available";
            }
        }

        private void DoneButton_Click(object sender, RoutedEventArgs e)
        {
            // We only added Button children, so this cast is safe.
            foreach (Button seat in SeatsGrid.Children)
            {
                if ((seat.Tag as string) == "Selected")
                {
                    seat.Background = Brushes.Gray;
                    seat.Tag = "Taken";
                    seat.IsEnabled = false;
                }
            }
        }
    }
}
