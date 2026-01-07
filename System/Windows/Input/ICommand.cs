using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020003A1 RID: 929
	[TypeForwardedFrom("PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[ValueSerializer("System.Windows.Input.CommandValueSerializer, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[__DynamicallyInvokable]
	public interface ICommand
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06002293 RID: 8851
		// (remove) Token: 0x06002294 RID: 8852
		[__DynamicallyInvokable]
		event EventHandler CanExecuteChanged;

		// Token: 0x06002295 RID: 8853
		[__DynamicallyInvokable]
		bool CanExecute(object parameter);

		// Token: 0x06002296 RID: 8854
		[__DynamicallyInvokable]
		void Execute(object parameter);
	}
}
