using System.ComponentModel;
using System.Runtime.CompilerServices;

public class SRMarketingOptions : INotifyPropertyChanged
{
	private static SRMarketingOptions _current;

	public static SRMarketingOptions Current => null;

	public event SRMarketingOptionsPropertyChanged PropertyChanged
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
