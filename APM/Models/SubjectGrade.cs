using System;
using System.Collections.Generic;
using System.Text;

namespace APM.Models;

	public class SubjectGrade
	{
		public string Discipline { get; set; } = string.Empty;
		public int Grade { get; set; }
		public int Credits { get; set; }
		public string ControlType { get; set; } = string.Empty;
		public DateTime Date { get; set; } = DateTime.Today;

		public bool IsDebt => Grade == 2;

	public string Semester
	{
		get
		{
			if (Date.Month >= 9)
				return $"1 семестр ({Date.Year})";

			return $"2 семестр ({Date.Year - 1}/{Date.Year})";
		}
	}
}

