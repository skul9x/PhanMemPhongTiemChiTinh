using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The information about the running process.
	/// </summary>
	// Token: 0x020000B3 RID: 179
	[LayoutRenderer("processinfo")]
	public class ProcessInfoLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.ProcessInfoLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x0600042B RID: 1067 RVA: 0x0000C363 File Offset: 0x0000A563
		public ProcessInfoLayoutRenderer()
		{
			this.Property = ProcessInfoProperty.Id;
		}

		/// <summary>
		/// Gets or sets the property to retrieve.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000C372 File Offset: 0x0000A572
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000C37A File Offset: 0x0000A57A
		[DefaultValue("Id")]
		[DefaultParameter]
		public ProcessInfoProperty Property { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x0600042E RID: 1070 RVA: 0x0000C384 File Offset: 0x0000A584
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			this.propertyInfo = typeof(Process).GetProperty(this.Property.ToString());
			if (this.propertyInfo == null)
			{
				throw new ArgumentException("Property '" + this.propertyInfo + "' not found in System.Diagnostics.Process");
			}
			this.process = Process.GetCurrentProcess();
		}

		/// <summary>
		/// Closes the layout renderer.
		/// </summary>
		// Token: 0x0600042F RID: 1071 RVA: 0x0000C3EA File Offset: 0x0000A5EA
		protected override void CloseLayoutRenderer()
		{
			if (this.process != null)
			{
				this.process.Close();
				this.process = null;
			}
			base.CloseLayoutRenderer();
		}

		/// <summary>
		/// Renders the selected process information.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000430 RID: 1072 RVA: 0x0000C40C File Offset: 0x0000A60C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (this.propertyInfo != null)
			{
				builder.Append(Convert.ToString(this.propertyInfo.GetValue(this.process, null), CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0400014E RID: 334
		private Process process;

		// Token: 0x0400014F RID: 335
		private PropertyInfo propertyInfo;
	}
}
