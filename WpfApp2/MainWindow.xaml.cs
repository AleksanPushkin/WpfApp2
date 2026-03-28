using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ToDoListApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            string task = TaskTextBox.Text.Trim();

            if (string.IsNullOrEmpty(task))
            {
                MessageBox.Show("Введите задачу!");
                return;
            }

            ListBoxItem item = new ListBoxItem();
            item.Content = task;

            TaskListBox.Items.Add(item);
            TaskTextBox.Clear();
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу для удаления!");
                return;
            }

            TaskListBox.Items.Remove(TaskListBox.SelectedItem);
        }

        private void ClearTaskButton_Click(object sender, RoutedEventArgs e)
        {
            TaskListBox.Items.Clear();
        }

        private void MarkDoneButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу!");
                return;
            }

            ListBoxItem item = (ListBoxItem)TaskListBox.SelectedItem;

            if (item.Foreground == Brushes.Green)
            {
                item.Foreground = Brushes.Black;
                item.FontStyle = FontStyles.Normal;
            }
            else
            {
                item.Foreground = Brushes.Green;
                item.FontStyle = FontStyles.Italic;
            }
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            var sorted = TaskListBox.Items
                .Cast<ListBoxItem>()
                .OrderBy(i => i.Content.ToString())
                .ToList();

            TaskListBox.Items.Clear();

            foreach (var item in sorted)
            {
                TaskListBox.Items.Add(item);
            }
        }
    }
}