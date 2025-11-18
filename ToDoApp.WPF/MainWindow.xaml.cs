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
using ToDoApp.Data;
using TaskEntity = ToDoApp.Data.Task;

namespace ToDoApp.WPF
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
        }
        private void LoadTasks()
        {
            tasksList.ItemsSource = null;
            tasksList.ItemsSource = ToDoListDbContext.Instance.GetAllTasks();
        }
        private void addButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(titleBox.Text))
            {
                MessageBox.Show("Title is required.");
                return;
            }

            var task = new TaskEntity
            {
                Title = titleBox.Text,
                Description = descriptionBox.Text,
                IsDone = false
            };
            ToDoListDbContext.Instance.AddTask(task);

            titleBox.Text = "";
            descriptionBox.Text = "";
            LoadTasks();
            

        }   

        private void updateButton_Click(object sender, RoutedEventArgs e)
        {
            if (tasksList.SelectedItem is TaskEntity selected)
            {
                selected.IsDone = !selected.IsDone;

                ToDoListDbContext.Instance.UpdateTask(selected);

                LoadTasks();
            }
            else
            {
                MessageBox.Show("Please select a task from the list first.");
            }
        }
        private void deleteButton_Click(object sender, RoutedEventArgs e)
        {
             if (tasksList.SelectedItem is TaskEntity selected)
            {
                ToDoListDbContext.Instance.DeleteTask(selected);
                LoadTasks();
            }
        }
    }
}