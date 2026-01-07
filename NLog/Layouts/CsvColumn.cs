using System;
using NLog.Config;

namespace NLog.Layouts
{
	/// <summary>
	/// A column in the CSV.
	/// </summary>
	// Token: 0x020000D2 RID: 210
	[NLogConfigurationItem]
	[ThreadAgnostic]
	public class CsvColumn
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.CsvColumn" /> class.
		/// </summary>
		// Token: 0x060004D3 RID: 1235 RVA: 0x0000D62F File Offset: 0x0000B82F
		public CsvColumn() : this(null, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.CsvColumn" /> class.
		/// </summary>
		/// <param name="name">The name of the column.</param>
		/// <param name="layout">The layout of the column.</param>
		// Token: 0x060004D4 RID: 1236 RVA: 0x0000D639 File Offset: 0x0000B839
		public CsvColumn(string name, Layout layout)
		{
			this.Name = name;
			this.Layout = layout;
		}

		/// <summary>
		/// Gets or sets the name of the column.
		/// </summary>
		/// <docgen category="CSV Column Options" order="10" />
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000D64F File Offset: 0x0000B84F
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0000D657 File Offset: 0x0000B857
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the layout of the column.
		/// </summary>
		/// <docgen category="CSV Column Options" order="10" />
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000D660 File Offset: 0x0000B860
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0000D668 File Offset: 0x0000B868
		[RequiredParameter]
		public Layout Layout { get; set; }
	}
}
