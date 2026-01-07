using System;
using System.ComponentModel;
using System.Security.Principal;
using System.Text;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Thread Windows identity information (username).
	/// </summary>
	// Token: 0x020000C2 RID: 194
	[LayoutRenderer("windows-identity")]
	public class WindowsIdentityLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.WindowsIdentityLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000474 RID: 1140 RVA: 0x0000CD9F File Offset: 0x0000AF9F
		public WindowsIdentityLayoutRenderer()
		{
			this.UserName = true;
			this.Domain = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether domain name should be included.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000CDB5 File Offset: 0x0000AFB5
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000CDBD File Offset: 0x0000AFBD
		[DefaultValue(true)]
		public bool Domain { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether username should be included.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000CDC6 File Offset: 0x0000AFC6
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000CDCE File Offset: 0x0000AFCE
		[DefaultValue(true)]
		public bool UserName { get; set; }

		/// <summary>
		/// Renders the current thread windows identity information and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000479 RID: 1145 RVA: 0x0000CDD8 File Offset: 0x0000AFD8
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			if (current != null)
			{
				string value = string.Empty;
				if (this.UserName)
				{
					if (this.Domain)
					{
						value = current.Name;
					}
					else
					{
						int num = current.Name.LastIndexOf('\\');
						if (num >= 0)
						{
							value = current.Name.Substring(num + 1);
						}
						else
						{
							value = current.Name;
						}
					}
				}
				else
				{
					if (!this.Domain)
					{
						return;
					}
					int num2 = current.Name.IndexOf('\\');
					if (num2 >= 0)
					{
						value = current.Name.Substring(0, num2);
					}
					else
					{
						value = current.Name;
					}
				}
				builder.Append(value);
			}
		}
	}
}
