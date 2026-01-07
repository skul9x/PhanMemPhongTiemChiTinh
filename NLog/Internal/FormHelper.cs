using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NLog.Internal
{
	/// <summary>
	/// Form helper methods.
	/// </summary>
	// Token: 0x02000066 RID: 102
	internal class FormHelper
	{
		/// <summary>
		/// Creates RichTextBox and docks in parentForm.
		/// </summary>
		/// <param name="name">Name of RichTextBox.</param>
		/// <param name="parentForm">Form to dock RichTextBox.</param>
		/// <returns>Created RichTextBox.</returns>
		// Token: 0x06000288 RID: 648 RVA: 0x0000879C File Offset: 0x0000699C
		internal static RichTextBox CreateRichTextBox(string name, Form parentForm)
		{
			RichTextBox richTextBox = new RichTextBox();
			richTextBox.Dock = DockStyle.Fill;
			richTextBox.Location = new Point(0, 0);
			richTextBox.Name = name;
			richTextBox.Size = new Size(parentForm.Width, parentForm.Height);
			parentForm.Controls.Add(richTextBox);
			return richTextBox;
		}

		/// <summary>
		/// Finds control embedded on searchControl.
		/// </summary>
		/// <param name="name">Name of the control.</param>
		/// <param name="searchControl">Control in which we're searching for control.</param>
		/// <returns>A value of null if no control has been found.</returns>
		// Token: 0x06000289 RID: 649 RVA: 0x000087F0 File Offset: 0x000069F0
		internal static Control FindControl(string name, Control searchControl)
		{
			if (searchControl.Name == name)
			{
				return searchControl;
			}
			foreach (object obj in searchControl.Controls)
			{
				Control searchControl2 = (Control)obj;
				Control control = FormHelper.FindControl(name, searchControl2);
				if (control != null)
				{
					return control;
				}
			}
			return null;
		}

		/// <summary>
		/// Finds control of specified type embended on searchControl.
		/// </summary>
		/// <typeparam name="TControl">The type of the control.</typeparam>
		/// <param name="name">Name of the control.</param>
		/// <param name="searchControl">Control in which we're searching for control.</param>
		/// <returns>
		/// A value of null if no control has been found.
		/// </returns>
		// Token: 0x0600028A RID: 650 RVA: 0x00008868 File Offset: 0x00006A68
		internal static TControl FindControl<TControl>(string name, Control searchControl) where TControl : Control
		{
			if (searchControl.Name == name)
			{
				TControl tcontrol = searchControl as TControl;
				if (tcontrol != null)
				{
					return tcontrol;
				}
			}
			foreach (object obj in searchControl.Controls)
			{
				Control searchControl2 = (Control)obj;
				TControl tcontrol2 = FormHelper.FindControl<TControl>(name, searchControl2);
				if (tcontrol2 != null)
				{
					return tcontrol2;
				}
			}
			return default(TControl);
		}

		/// <summary>
		/// Creates a form.
		/// </summary>
		/// <param name="name">Name of form.</param>
		/// <param name="width">Width of form.</param>
		/// <param name="height">Height of form.</param>
		/// <param name="show">Auto show form.</param>
		/// <param name="showMinimized">If set to <c>true</c> the form will be minimized.</param>
		/// <param name="toolWindow">If set to <c>true</c> the form will be created as tool window.</param>
		/// <returns>Created form.</returns>
		// Token: 0x0600028B RID: 651 RVA: 0x00008908 File Offset: 0x00006B08
		internal static Form CreateForm(string name, int width, int height, bool show, bool showMinimized, bool toolWindow)
		{
			Form form = new Form
			{
				Name = name,
				Text = "NLog",
				Icon = FormHelper.GetNLogIcon()
			};
			if (toolWindow)
			{
				form.FormBorderStyle = FormBorderStyle.SizableToolWindow;
			}
			if (width > 0)
			{
				form.Width = width;
			}
			if (height > 0)
			{
				form.Height = height;
			}
			if (show)
			{
				if (showMinimized)
				{
					form.WindowState = FormWindowState.Minimized;
					form.Show();
				}
				else
				{
					form.Show();
				}
			}
			return form;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00008978 File Offset: 0x00006B78
		private static Icon GetNLogIcon()
		{
			Icon result;
			using (Stream manifestResourceStream = typeof(FormHelper).Assembly.GetManifestResourceStream("NLog.Resources.NLog.ico"))
			{
				result = new Icon(manifestResourceStream);
			}
			return result;
		}
	}
}
