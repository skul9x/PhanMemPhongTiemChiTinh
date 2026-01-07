using System;
using System.ComponentModel;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents target that supports string formatting using layouts.
	/// </summary>
	// Token: 0x020000F9 RID: 249
	public abstract class TargetWithLayout : Target
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.TargetWithLayout" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000799 RID: 1945 RVA: 0x00014EAD File Offset: 0x000130AD
		protected TargetWithLayout()
		{
			this.Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}";
		}

		/// <summary>
		/// Gets or sets the layout used to format log messages.
		/// </summary>
		/// <docgen category="Layout Options" order="1" />
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00014EC5 File Offset: 0x000130C5
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x00014ECD File Offset: 0x000130CD
		[RequiredParameter]
		[DefaultValue("${longdate}|${level:uppercase=true}|${logger}|${message}")]
		public virtual Layout Layout { get; set; }
	}
}
