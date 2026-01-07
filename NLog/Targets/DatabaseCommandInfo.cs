using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Information about database command + parameters.
	/// </summary>
	// Token: 0x02000105 RID: 261
	[NLogConfigurationItem]
	public class DatabaseCommandInfo
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.DatabaseCommandInfo" /> class.
		/// </summary>
		// Token: 0x0600080E RID: 2062 RVA: 0x0001617F File Offset: 0x0001437F
		public DatabaseCommandInfo()
		{
			this.Parameters = new List<DatabaseParameterInfo>();
			this.CommandType = CommandType.Text;
		}

		/// <summary>
		/// Gets or sets the type of the command.
		/// </summary>
		/// <value>The type of the command.</value>
		/// <docgen category="Command Options" order="10" />
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00016199 File Offset: 0x00014399
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x000161A1 File Offset: 0x000143A1
		[DefaultValue(CommandType.Text)]
		[RequiredParameter]
		public CommandType CommandType { get; set; }

		/// <summary>
		/// Gets or sets the connection string to run the command against. If not provided, connection string from the target is used.
		/// </summary>
		/// <docgen category="Command Options" order="10" />
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000161AA File Offset: 0x000143AA
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x000161B2 File Offset: 0x000143B2
		public Layout ConnectionString { get; set; }

		/// <summary>
		/// Gets or sets the command text.
		/// </summary>
		/// <docgen category="Command Options" order="10" />
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x000161BB File Offset: 0x000143BB
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x000161C3 File Offset: 0x000143C3
		[RequiredParameter]
		public Layout Text { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore failures.
		/// </summary>
		/// <docgen category="Command Options" order="10" />
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x000161CC File Offset: 0x000143CC
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x000161D4 File Offset: 0x000143D4
		public bool IgnoreFailures { get; set; }

		/// <summary>
		/// Gets the collection of parameters. Each parameter contains a mapping
		/// between NLog layout and a database named or positional parameter.
		/// </summary>
		/// <docgen category="Command Options" order="10" />
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000161DD File Offset: 0x000143DD
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x000161E5 File Offset: 0x000143E5
		[ArrayParameter(typeof(DatabaseParameterInfo), "parameter")]
		public IList<DatabaseParameterInfo> Parameters { get; private set; }
	}
}
