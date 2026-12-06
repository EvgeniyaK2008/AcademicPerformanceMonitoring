using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using APM.Models;

namespace APM.Services;

public interface IGradeService
{
	ObservableCollection<SubjectGrade> Grades { get; }
	void Add(SubjectGrade item);
	void Remove(SubjectGrade item);
}

public class GradeService : IGradeService
{
	public ObservableCollection<SubjectGrade> Grades { get; } = new()
	{
		new SubjectGrade { Discipline = "Разработка программных модулей", Grade = 5, Credits = 144, ControlType = "Экзамен", Date = new DateTime(2026, 12, 5) },
		new SubjectGrade { Discipline = "Базы данных и SQL", Grade = 5, Credits = 108, ControlType = "Экзамен", Date = new DateTime(2026, 11, 20) },
		new SubjectGrade { Discipline = "Математическое моделирование", Grade = 4, Credits = 72, ControlType = "Диф. зачет", Date = new DateTime(2026, 10, 15) },
		new SubjectGrade { Discipline = "Операционные системы", Grade = 2, Credits = 72, ControlType = "Экзамен", Date = new DateTime(2026, 6, 18) }
	};

	public void Add(SubjectGrade item) => Grades.Add(item);
	public void Remove(SubjectGrade item) => Grades.Remove(item);
}