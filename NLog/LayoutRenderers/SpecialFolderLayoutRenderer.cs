using System;
using System.IO;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// System special folder path (includes My Documents, My Music, Program Files, Desktop, and more).
	/// </summary>
	// Token: 0x020000BA RID: 186
	[LayoutRenderer("specialfolder")]
	[AppDomainFixedOutput]
	public class SpecialFolderLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the system special folder to use.
		/// </summary>
		/// <remarks>
		/// Full list of options is available at <a href="http://msdn2.microsoft.com/en-us/system.environment.specialfolder.aspx">MSDN</a>.
		/// The most common ones are:
		/// <ul>
		/// <li><b>ApplicationData</b> - roaming application data for current user.</li>
		/// <li><b>CommonApplicationData</b> - application data for all users.</li>
		/// <li><b>MyDocuments</b> - My Documents</li>
		/// <li><b>DesktopDirectory</b> - Desktop directory</li>
		/// <li><b>LocalApplicationData</b> - non roaming application data</li>
		/// <li><b>Personal</b> - user profile directory</li>
		/// <li><b>System</b> - System directory</li>
		/// </ul>
		/// </remarks>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000C928 File Offset: 0x0000AB28
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000C930 File Offset: 0x0000AB30
		[DefaultParameter]
		public Environment.SpecialFolder Folder { get; set; }

		/// <summary>
		/// Gets or sets the name of the file to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000C939 File Offset: 0x0000AB39
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0000C941 File Offset: 0x0000AB41
		public string File { get; set; }

		/// <summary>
		/// Gets or sets the name of the directory to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000C94A File Offset: 0x0000AB4A
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0000C952 File Offset: 0x0000AB52
		public string Dir { get; set; }

		/// <summary>
		/// Renders the directory where NLog is located and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000456 RID: 1110 RVA: 0x0000C95C File Offset: 0x0000AB5C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string folderPath = Environment.GetFolderPath(this.Folder);
			if (this.File != null)
			{
				builder.Append(Path.Combine(folderPath, this.File));
				return;
			}
			if (this.Dir != null)
			{
				builder.Append(Path.Combine(folderPath, this.Dir));
				return;
			}
			builder.Append(folderPath);
		}
	}
}
