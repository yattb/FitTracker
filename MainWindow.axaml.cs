using Avalonia.Controls;
using Avalonia.Interactivity;
using FitTracker.Data;
using FitTracker.Models;
using System;
using System.Linq;

namespace FitTracker;

public partial class MainWindow : Window
{
    private AppDbContext _db = new();

    public MainWindow()
    {
        InitializeComponent();

        LoadTrainings();
    }

    private void LoadTrainings()
    {
        var trainings = _db.Trainings
            .OrderByDescending(x => x.Date)
            .ToList();
        TrainingGrid.ItemsSource = trainings;
        TrainingCountText.Text = $"Всего тренировок: {trainings.Count}";
    }

    private void AddTraining(object? sender, RoutedEventArgs e)
    {
        try
        {
            var training = new Training
            {
                Exercise = ExerciseBox.Text ?? "",
                Weight = double.Parse(WeightBox.Text ?? "0"),
                Reps = int.Parse(RepsBox.Text ?? "0"),
                Date = DateTime.Now
            };

            _db.Trainings.Add(training);

            _db.SaveChanges();

            LoadTrainings();

            ExerciseBox.Text = "";
            WeightBox.Text = "";
            RepsBox.Text = "";
        }
        catch
        {
            Console.WriteLine("Ошибка добавления");
        }
    }
    private void DeleteTraining(object? sender, RoutedEventArgs e)
    {
        try
        {
            var selectedTraining = TrainingGrid.SelectedItem as Training;

            if (selectedTraining == null)
                return;

            _db.Trainings.Remove(selectedTraining);
            _db.SaveChanges();
            LoadTrainings();
        }
        catch (Exception ex)
            {
              Console.WriteLine($"Ошибка: {ex.Message}");
            }
    }

    private void DeleteTrainingItem(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (sender is Button button && button.DataContext is Training training)
            {
                _db.Trainings.Remove(training);
                _db.SaveChanges();
                LoadTrainings();
            }
        }
        catch
        {
            Console.WriteLine("Ошибка удаления записи");
        }
    }
}