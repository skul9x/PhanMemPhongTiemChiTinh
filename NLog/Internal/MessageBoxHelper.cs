using System;
using System.Windows.Forms;

namespace NLog.Internal
{
	/// <summary>
	/// Message Box helper.
	/// </summary>
	// Token: 0x0200006C RID: 108
	internal class MessageBoxHelper
	{
		/// <summary>
		/// Shows the specified message using platform-specific message box.
		/// </summary>
		/// <param name="message">The message.</param>
		/// <param name="caption">The caption.</param>
		// Token: 0x0600029E RID: 670 RVA: 0x000089FF File Offset: 0x00006BFF
		public static void Show(string message, string caption)
		{
			MessageBox.Show(message, caption);
		}
	}
}
