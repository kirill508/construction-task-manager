using System;
using System.Windows;
using System.Windows.Input;
using StroyPlan.Core.Models;
using StroyPlan.WPF.ViewModels;

using TaskModel = StroyPlan.Core.Models.Task;
using TaskStatusModel = StroyPlan.Core.Models.TaskStatus;

namespace StroyPlan.WPF.Views
{
    public partial class MainWindow : Window
    {
        private Point _startPoint;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Maximize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void TaskCard_Click(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(null);
            if (sender is FrameworkElement fe && fe.DataContext is TaskModel task)
            {
                if (DataContext is MainViewModel vm)
                {
                    vm.SelectedTask = task;
                }
            }
        }

        private void TaskCard_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Point currentPosition = e.GetPosition(null);
                if (Math.Abs(currentPosition.X - _startPoint.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(currentPosition.Y - _startPoint.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    if (sender is FrameworkElement fe && fe.DataContext is TaskModel task)
                    {
                        DragDrop.DoDragDrop(fe, task, DragDropEffects.Move);
                    }
                }
            }
        }

        private void Column_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = DragDropEffects.Move;
            e.Handled = true;
        }

        private void Column_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TaskModel)))
            {
                var task = (TaskModel)e.Data.GetData(typeof(TaskModel));
                if (sender is FrameworkElement fe && fe.Tag is string statusStr)
                {
                    if (Enum.TryParse<TaskStatusModel>(statusStr, out var newStatus))
                    {
                        if (DataContext is MainViewModel vm)
                        {
                            vm.MoveTask(task, newStatus);
                        }
                    }
                }
            }
        }
    }
}