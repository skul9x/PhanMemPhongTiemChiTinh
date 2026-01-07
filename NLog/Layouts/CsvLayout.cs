using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.Layouts
{
	/// <summary>
	/// A specialized layout that renders CSV-formatted events.
	/// </summary>
	// Token: 0x020000D6 RID: 214
	[Layout("CsvLayout")]
	[ThreadAgnostic]
	[AppDomainFixedOutput]
	public class CsvLayout : LayoutWithHeaderAndFooter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.CsvLayout" /> class.
		/// </summary>
		// Token: 0x060004F1 RID: 1265 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		public CsvLayout()
		{
			this.Columns = new List<CsvColumn>();
			this.WithHeader = true;
			this.Delimiter = CsvColumnDelimiterMode.Auto;
			this.Quoting = CsvQuotingMode.Auto;
			this.QuoteChar = "\"";
			base.Layout = this;
			base.Header = new CsvLayout.CsvHeaderLayout(this);
			base.Footer = null;
		}

		/// <summary>
		/// Gets the array of parameters to be passed.
		/// </summary>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000D82C File Offset: 0x0000BA2C
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000D834 File Offset: 0x0000BA34
		[ArrayParameter(typeof(CsvColumn), "column")]
		public IList<CsvColumn> Columns { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether CVS should include header.
		/// </summary>
		/// <value>A value of <c>true</c> if CVS should include header; otherwise, <c>false</c>.</value>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0000D83D File Offset: 0x0000BA3D
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0000D845 File Offset: 0x0000BA45
		public bool WithHeader { get; set; }

		/// <summary>
		/// Gets or sets the column delimiter.
		/// </summary>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000D84E File Offset: 0x0000BA4E
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0000D856 File Offset: 0x0000BA56
		[DefaultValue("Auto")]
		public CsvColumnDelimiterMode Delimiter { get; set; }

		/// <summary>
		/// Gets or sets the quoting mode.
		/// </summary>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000D85F File Offset: 0x0000BA5F
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0000D867 File Offset: 0x0000BA67
		[DefaultValue("Auto")]
		public CsvQuotingMode Quoting { get; set; }

		/// <summary>
		/// Gets or sets the quote Character.
		/// </summary>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000D870 File Offset: 0x0000BA70
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0000D878 File Offset: 0x0000BA78
		[DefaultValue("\"")]
		public string QuoteChar { get; set; }

		/// <summary>
		/// Gets or sets the custom column delimiter value (valid when ColumnDelimiter is set to 'Custom').
		/// </summary>
		/// <docgen category="CSV Options" order="10" />
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0000D881 File Offset: 0x0000BA81
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x0000D889 File Offset: 0x0000BA89
		public string CustomColumnDelimiter { get; set; }

		/// <summary>
		/// Initializes the layout.
		/// </summary>
		// Token: 0x060004FE RID: 1278 RVA: 0x0000D894 File Offset: 0x0000BA94
		protected override void InitializeLayout()
		{
			base.InitializeLayout();
			if (!this.WithHeader)
			{
				base.Header = null;
			}
			switch (this.Delimiter)
			{
			case CsvColumnDelimiterMode.Auto:
				this.actualColumnDelimiter = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
				break;
			case CsvColumnDelimiterMode.Comma:
				this.actualColumnDelimiter = ",";
				break;
			case CsvColumnDelimiterMode.Semicolon:
				this.actualColumnDelimiter = ";";
				break;
			case CsvColumnDelimiterMode.Tab:
				this.actualColumnDelimiter = "\t";
				break;
			case CsvColumnDelimiterMode.Pipe:
				this.actualColumnDelimiter = "|";
				break;
			case CsvColumnDelimiterMode.Space:
				this.actualColumnDelimiter = " ";
				break;
			case CsvColumnDelimiterMode.Custom:
				this.actualColumnDelimiter = this.CustomColumnDelimiter;
				break;
			}
			this.quotableCharacters = (this.QuoteChar + "\r\n" + this.actualColumnDelimiter).ToCharArray();
			this.doubleQuoteChar = this.QuoteChar + this.QuoteChar;
		}

		/// <summary>
		/// Formats the log event for write.
		/// </summary>
		/// <param name="logEvent">The log event to be formatted.</param>
		/// <returns>A string representation of the log event.</returns>
		// Token: 0x060004FF RID: 1279 RVA: 0x0000D980 File Offset: 0x0000BB80
		protected override string GetFormattedMessage(LogEventInfo logEvent)
		{
			string result;
			if (logEvent.TryGetCachedLayoutValue(this, out result))
			{
				return result;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (CsvColumn csvColumn in this.Columns)
			{
				if (!flag)
				{
					stringBuilder.Append(this.actualColumnDelimiter);
				}
				flag = false;
				string text = csvColumn.Layout.Render(logEvent);
				bool flag2;
				switch (this.Quoting)
				{
				case CsvQuotingMode.All:
					flag2 = true;
					break;
				case CsvQuotingMode.Nothing:
					flag2 = false;
					break;
				case CsvQuotingMode.Auto:
					goto IL_76;
				default:
					goto IL_76;
				}
				IL_8E:
				if (flag2)
				{
					stringBuilder.Append(this.QuoteChar);
				}
				if (flag2)
				{
					stringBuilder.Append(text.Replace(this.QuoteChar, this.doubleQuoteChar));
				}
				else
				{
					stringBuilder.Append(text);
				}
				if (flag2)
				{
					stringBuilder.Append(this.QuoteChar);
					continue;
				}
				continue;
				IL_76:
				flag2 = (text.IndexOfAny(this.quotableCharacters) >= 0);
				goto IL_8E;
			}
			return logEvent.AddCachedLayoutValue(this, stringBuilder.ToString());
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
		private string GetHeader()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (CsvColumn csvColumn in this.Columns)
			{
				if (!flag)
				{
					stringBuilder.Append(this.actualColumnDelimiter);
				}
				flag = false;
				string name = csvColumn.Name;
				bool flag2;
				switch (this.Quoting)
				{
				case CsvQuotingMode.All:
					flag2 = true;
					break;
				case CsvQuotingMode.Nothing:
					flag2 = false;
					break;
				case CsvQuotingMode.Auto:
					goto IL_61;
				default:
					goto IL_61;
				}
				IL_77:
				if (flag2)
				{
					stringBuilder.Append(this.QuoteChar);
				}
				if (flag2)
				{
					stringBuilder.Append(name.Replace(this.QuoteChar, this.doubleQuoteChar));
				}
				else
				{
					stringBuilder.Append(name);
				}
				if (flag2)
				{
					stringBuilder.Append(this.QuoteChar);
					continue;
				}
				continue;
				IL_61:
				flag2 = (name.IndexOfAny(this.quotableCharacters) >= 0);
				goto IL_77;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040001BF RID: 447
		private string actualColumnDelimiter;

		// Token: 0x040001C0 RID: 448
		private string doubleQuoteChar;

		// Token: 0x040001C1 RID: 449
		private char[] quotableCharacters;

		/// <summary>
		/// Header for CSV layout.
		/// </summary>
		// Token: 0x020000D7 RID: 215
		[ThreadAgnostic]
		private class CsvHeaderLayout : Layout
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.Layouts.CsvLayout.CsvHeaderLayout" /> class.
			/// </summary>
			/// <param name="parent">The parent.</param>
			// Token: 0x06000501 RID: 1281 RVA: 0x0000DB9C File Offset: 0x0000BD9C
			public CsvHeaderLayout(CsvLayout parent)
			{
				this.parent = parent;
			}

			/// <summary>
			/// Renders the layout for the specified logging event by invoking layout renderers.
			/// </summary>
			/// <param name="logEvent">The logging event.</param>
			/// <returns>The rendered layout.</returns>
			// Token: 0x06000502 RID: 1282 RVA: 0x0000DBAC File Offset: 0x0000BDAC
			protected override string GetFormattedMessage(LogEventInfo logEvent)
			{
				string result;
				if (logEvent.TryGetCachedLayoutValue(this, out result))
				{
					return result;
				}
				return logEvent.AddCachedLayoutValue(this, this.parent.GetHeader());
			}

			// Token: 0x040001C8 RID: 456
			private CsvLayout parent;
		}
	}
}
