using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace APM.Services;

public interface IDialogService
{
	bool Confirm(string message, string title = "Подтверждение");
	void ShowInfo(string message, string title = "Информация");
}

public class WpfDialogService : IDialogService
{
	public bool Confirm(string message, string title = "Подтверждение")
	{
		return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
	}

	public void ShowInfo(string message, string title = "Информация")
	{
		MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
	}
}