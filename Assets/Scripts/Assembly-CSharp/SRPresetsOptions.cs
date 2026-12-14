using System.ComponentModel;
using System.Runtime.CompilerServices;

public class SRPresetsOptions : INotifyPropertyChanged
{
	private static SRPresetsOptions _current;

	public static SRPresetsOptions Current => null;

	public event SRPresetsOptionsPropertyChanged PropertyChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private event PropertyChangedEventHandler InterfacePropertyChangedEventHandler
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public void OnPropertyChanged(string propertyName)
	{
	}
}
