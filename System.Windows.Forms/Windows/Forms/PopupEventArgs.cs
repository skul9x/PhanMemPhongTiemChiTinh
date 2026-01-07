using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.ToolTip.Popup" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200031C RID: 796
	public class PopupEventArgs : CancelEventArgs
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Windows.Forms.PopupEventArgs" /> class.</summary>
		/// <param name="associatedWindow">The <see cref="T:System.Windows.Forms.IWin32Window" /> that the ToolTip is bound to.</param>
		/// <param name="associatedControl">The <see cref="T:System.Windows.Forms.Control" /> that the ToolTip is being created for.</param>
		/// <param name="isBalloon">true to indicate that the associated ToolTip window has a balloon-style appearance; otherwise, false to indicate that the ToolTip window has a standard rectangular appearance.</param>
		/// <param name="size">The <see cref="T:System.Drawing.Size" /> of the ToolTip.</param>
		// Token: 0x060032F1 RID: 13041 RVA: 0x000E3852 File Offset: 0x000E1A52
		public PopupEventArgs(IWin32Window associatedWindow, Control associatedControl, bool isBalloon, Size size)
		{
			this.associatedWindow = associatedWindow;
			this.size = size;
			this.associatedControl = associatedControl;
			this.isBalloon = isBalloon;
		}

		/// <summary>Gets the window to which this <see cref="T:System.Windows.Forms.ToolTip" /> is bound.</summary>
		/// <returns>The window which owns the <see cref="T:System.Windows.Forms.ToolTip" />.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x060032F2 RID: 13042 RVA: 0x000E3877 File Offset: 0x000E1A77
		public IWin32Window AssociatedWindow
		{
			get
			{
				return this.associatedWindow;
			}
		}

		/// <summary>Gets the control for which the <see cref="T:System.Windows.Forms.ToolTip" /> is being drawn.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.Control" /> that is associated with the <see cref="T:System.Windows.Forms.ToolTip" />, or null if the ToolTip is not associated with a control.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x000E387F File Offset: 0x000E1A7F
		public Control AssociatedControl
		{
			get
			{
				return this.associatedControl;
			}
		}

		/// <summary>Gets a value indicating whether the ToolTip is displayed as a standard rectangular or a balloon window.</summary>
		/// <returns>true if the ToolTip is displayed in a balloon window; otherwise, false if a standard rectangular window is used.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060032F4 RID: 13044 RVA: 0x000E3887 File Offset: 0x000E1A87
		public bool IsBalloon
		{
			get
			{
				return this.isBalloon;
			}
		}

		/// <summary>Gets or sets the size of the ToolTip.</summary>
		/// <returns>The <see cref="T:System.Drawing.Size" /> of the <see cref="T:System.Windows.Forms.ToolTip" /> window.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x000E388F File Offset: 0x000E1A8F
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x000E3897 File Offset: 0x000E1A97
		public Size ToolTipSize
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x04001E9B RID: 7835
		private IWin32Window associatedWindow;

		// Token: 0x04001E9C RID: 7836
		private Size size;

		// Token: 0x04001E9D RID: 7837
		private Control associatedControl;

		// Token: 0x04001E9E RID: 7838
		private bool isBalloon;
	}
}
