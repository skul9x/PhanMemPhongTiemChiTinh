using System;
using System.ComponentModel;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents a parameter to a Database target.
	/// </summary>
	// Token: 0x02000106 RID: 262
	[NLogConfigurationItem]
	public class DatabaseParameterInfo
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DatabaseParameterInfo" /> class.
		/// </summary>
		// Token: 0x06000819 RID: 2073 RVA: 0x000161EE File Offset: 0x000143EE
		public DatabaseParameterInfo() : this(null, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DatabaseParameterInfo" /> class.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="parameterLayout">The parameter layout.</param>
		// Token: 0x0600081A RID: 2074 RVA: 0x000161F8 File Offset: 0x000143F8
		public DatabaseParameterInfo(string parameterName, Layout parameterLayout)
		{
			this.Name = parameterName;
			this.Layout = parameterLayout;
		}

		/// <summary>
		/// Gets or sets the database parameter name.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0001620E File Offset: 0x0001440E
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x00016216 File Offset: 0x00014416
		[RequiredParameter]
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the layout that should be use to calcuate the value for the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0001621F File Offset: 0x0001441F
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00016227 File Offset: 0x00014427
		[RequiredParameter]
		public Layout Layout { get; set; }

		/// <summary>
		/// Gets or sets the database parameter size.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00016230 File Offset: 0x00014430
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x00016238 File Offset: 0x00014438
		[DefaultValue(0)]
		public int Size { get; set; }

		/// <summary>
		/// Gets or sets the database parameter precision.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00016241 File Offset: 0x00014441
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x00016249 File Offset: 0x00014449
		[DefaultValue(0)]
		public byte Precision { get; set; }

		/// <summary>
		/// Gets or sets the database parameter scale.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00016252 File Offset: 0x00014452
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x0001625A File Offset: 0x0001445A
		[DefaultValue(0)]
		public byte Scale { get; set; }
	}
}
