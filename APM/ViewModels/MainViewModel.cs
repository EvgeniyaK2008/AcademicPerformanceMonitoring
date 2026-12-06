using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Automation;
using APM.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace APM.ViewModels;

public partial class MainViewModel : ObservableObject
{
	public ObservableCollection<SubjectGrade> Grades { get; } = new();

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(DeleteGradeCommand))]
	private SubjectGrade? _selectedGrade;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddGradeCommand))]
	private string _discipline = string.Empty;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddGradeCommand))]
	private int _grade = 5;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(AddGradeCommand))]
	private int _credits = 72;

	[ObservableProperty]
	private string _controlType = "Экзамен";

	[ObservableProperty]
	private DateTime _date = DateTime.Today;

	public List<string> ControlTypes { get; } = new() { "Экзамен", "Зачет", "Диф. зачет", "Курсовая работа" };
	public List<int> AvailableGrades { get; } = new() { 5, 4, 3, 2 };

	public double Gpa => Grades.Count == 0 ? 0.0 : Math.Round(Grades.Average(g => g.Grade), 2);
	public int DebtsCount => Grades.Count(g => g.Grade == 2);

	public MainViewModel()
	{
		Grades.Add(new SubjectGrade { Discipline = "Разработка программных модулей", Grade = 5, Credits = 144, ControlType = "Экзамен", Date = new DateTime(2026, 12, 5) });
		Grades.Add(new SubjectGrade { Discipline = "Базы данных и SQL", Grade = 5, Credits = 108, ControlType = "Экзамен", Date = new DateTime(2026, 11, 20) });
		Grades.Add(new SubjectGrade { Discipline = "Математическое моделирование", Grade = 4, Credits = 72, ControlType = "Диф. зачет", Date = new DateTime(2026, 10, 15) });
		Grades.Add(new SubjectGrade { Discipline = "Операционные системы", Grade = 2, Credits = 72, ControlType = "Экзамен", Date = new DateTime(2026, 6, 18) });
	}

	[RelayCommand(CanExecute = nameof(CanAddGrade))]
	private void AddGrade()
	{
		Grades.Add(new SubjectGrade
		{
			Discipline = Discipline.Trim(),
			Grade = Grade,
			Credits = Credits,
			ControlType = ControlType,
			Date = Date
		});

		UpdateStatistics();
		ClearForm();
	}

	private bool CanAddGrade()
	{
		return !string.IsNullOrWhiteSpace(Discipline) && Grade >= 2 && Grade <= 5 && Credits > 0;
	}

	[RelayCommand(CanExecute = nameof(CanDeleteGrade))]
	private void DeleteGrade()
	{
		if (SelectedGrade != null)
		{
			Grades.Remove(SelectedGrade);
			UpdateStatistics();
		}
	}

	private bool CanDeleteGrade() => SelectedGrade != null;

	[RelayCommand]
	private void ClearForm()
	{
		Discipline = string.Empty;
		Grade = 5;
		Credits = 72;
		ControlType = "Экзамен";
		Date = DateTime.Today;
	}

	private void UpdateStatistics()
	{
		OnPropertyChanged(nameof(Gpa));
		OnPropertyChanged(nameof(DebtsCount));
	}
}
