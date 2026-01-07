using System;
using System.Runtime.InteropServices;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Outputs log messages through the ASP Response object.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/AspResponse_target">Documentation on NLog Wiki</seealso>
	// Token: 0x020000FA RID: 250
	[Target("AspResponse")]
	public sealed class AspResponseTarget : TargetWithLayout
	{
		/// <summary>
		/// Gets or sets a value indicating whether to add &lt;!-- --&gt; comments around all written texts.
		/// </summary>
		/// <docgen category="Layout Options" order="100" />
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00014ED6 File Offset: 0x000130D6
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x00014EDE File Offset: 0x000130DE
		public bool AddComments { get; set; }

		/// <summary>
		/// Outputs the rendered logging event through the <c>OutputDebugString()</c> Win32 API.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x0600079E RID: 1950 RVA: 0x00014EE8 File Offset: 0x000130E8
		protected override void Write(LogEventInfo logEvent)
		{
			AspHelper.IResponse responseObject = AspHelper.GetResponseObject();
			if (responseObject != null)
			{
				if (this.AddComments)
				{
					responseObject.Write("<!-- " + this.Layout.Render(logEvent) + "-->");
				}
				else
				{
					responseObject.Write(this.Layout.Render(logEvent));
				}
				Marshal.ReleaseComObject(responseObject);
			}
		}
	}
}
