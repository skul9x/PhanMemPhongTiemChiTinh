using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using \u0007\u0004\u0002;
using \u0017\u0004\u0002;
using C1.C1Excel.Design;
using \u0090\u009F\u0004;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000013 RID: 19
	[LicenseProvider(typeof(LicenseProvider))]
	[Designer(typeof(C1XLBookDesigner))]
	[ToolboxBitmap(typeof(C1XLBook), "C1XLBook.png")]
	public class C1XLBook : Component, ICloneable
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00008E58 File Offset: 0x00005658
		static C1XLBook()
		{
			try
			{
				C1XLBook.\u0082\u0013\u0018();
			}
			catch
			{
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00008E90 File Offset: 0x00005690
		private static void \u0082\u0013\u0018()
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00008E94 File Offset: 0x00005694
		public C1XLBook()
		{
			\u000E\u0004\u0002.\u0097\u0004\u0002(typeof(C1XLBook), this);
			this.Clear();
			this.\u0017 = true;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00008EBC File Offset: 0x000056BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ShowAboutBox()
		{
			\u000E\u0004\u0002.ShowAboutBox(this);
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00008EC4 File Offset: 0x000056C4
		[Browsable(false)]
		public XLSheetCollection Sheets
		{
			get
			{
				return this.\u0004;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00008ECC File Offset: 0x000056CC
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00008EDC File Offset: 0x000056DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Font DefaultFont
		{
			get
			{
				return this.\u0011.Font;
			}
			set
			{
				if (value == null)
				{
					value = new Font("Arial", 10f);
				}
				\u007F\u008F\u0004 u = this.\u0011;
				this.\u0011 = new \u007F\u008F\u0004(value, Color.Black);
				int u2 = this.\u0012;
				try
				{
					this.\u0012 = this.\u0095\u0098\u0004(value);
				}
				catch
				{
					this.\u0012 = (int)Math.Round((double)(value.SizeInPoints * 20f * 0.55f));
				}
				if (u2 > 0 && u2 != this.\u0012)
				{
					foreach (object obj in ((IEnumerable)this.Sheets))
					{
						XLSheet xlsheet = (XLSheet)obj;
						for (int i = 0; i < xlsheet.Columns.Count; i++)
						{
							int u3 = xlsheet.Columns[i].\u0002;
							if (u3 > 0)
							{
								xlsheet.Columns[i].\u0002 = u3 * u2 / this.\u0012;
							}
						}
						for (int j = 0; j < xlsheet.Rows.Count; j++)
						{
							for (int k = 0; k < xlsheet.Columns.Count; k++)
							{
								XLCell xlcell = xlsheet[j, k];
								if (xlcell != null)
								{
									XLStyle style = xlcell.Style;
									if (style != null && style.Font == u.Font)
									{
										style.Font = this.\u0011.Font;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000907C File Offset: 0x0000587C
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00009084 File Offset: 0x00005884
		[DefaultValue(true)]
		[\u0016\u0004\u0002("Specifies whether the component should preserve formulas when loading and saving XLS/XLSX files.")]
		public bool KeepFormulas
		{
			get
			{
				return this.\u0017;
			}
			set
			{
				this.\u0017 = value;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009090 File Offset: 0x00005890
		public void Clear()
		{
			this.\u0015\u0010\u0002();
			this.Sheets.Add();
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000090A4 File Offset: 0x000058A4
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000090AC File Offset: 0x000058AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Author
		{
			get
			{
				return this.\u0013;
			}
			set
			{
				this.\u0013 = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000090B8 File Offset: 0x000058B8
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000090C0 File Offset: 0x000058C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CalculationMode CalculationMode
		{
			get
			{
				return this.\u0014;
			}
			set
			{
				this.\u0014 = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000090CC File Offset: 0x000058CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public XLNamedRangeCollection NamedRanges
		{
			get
			{
				return this.\u001E;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000090D4 File Offset: 0x000058D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsLoading
		{
			get
			{
				return this.\u001B;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000090DC File Offset: 0x000058DC
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000090E4 File Offset: 0x000058E4
		[\u0016\u0004\u0002("Gets or sets limits on sheet size and the number of styles allowed per workbook.")]
		[DefaultValue(CompatibilityMode.Excel2003)]
		public CompatibilityMode CompatibilityMode
		{
			get
			{
				return this.\u0016;
			}
			set
			{
				this.\u0016 = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000090F0 File Offset: 0x000058F0
		internal int MaxRows
		{
			get
			{
				return C1XLBook.\u0017\u0090\u0003(this.CompatibilityMode);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00009100 File Offset: 0x00005900
		internal int MaxColumns
		{
			get
			{
				return C1XLBook.\u001D\u0098\u0004(this.CompatibilityMode);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00009110 File Offset: 0x00005910
		internal int MaxStyles
		{
			get
			{
				return C1XLBook.\u001E\u0098\u0004(this.CompatibilityMode);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00009120 File Offset: 0x00005920
		internal static int \u0017\u0090\u0003(CompatibilityMode mode)
		{
			switch (mode)
			{
			case CompatibilityMode.Excel2003:
				return 65536;
			case CompatibilityMode.NoLimits:
				return 1073741824;
			}
			return 1048576;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009154 File Offset: 0x00005954
		internal static int \u001D\u0098\u0004(CompatibilityMode mode)
		{
			switch (mode)
			{
			case CompatibilityMode.Excel2003:
				return 256;
			case CompatibilityMode.NoLimits:
				return 1073741824;
			}
			return 18278;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00009188 File Offset: 0x00005988
		private static int \u001E\u0098\u0004(CompatibilityMode mode)
		{
			switch (mode)
			{
			case CompatibilityMode.Excel2003:
				return 4050;
			case CompatibilityMode.NoLimits:
				return 1073741824;
			}
			return 65536;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000091BC File Offset: 0x000059BC
		private bool \u001F\u0098\u0004(CompatibilityMode mode)
		{
			return this.\u001F\u0098\u0004(C1XLBook.\u0017\u0090\u0003(mode), C1XLBook.\u001D\u0098\u0004(mode), C1XLBook.\u001E\u0098\u0004(mode));
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000091D8 File Offset: 0x000059D8
		private bool \u001F\u0098\u0004(int maxRows, int maxCols, int maxStyles)
		{
			if (this.\u0007.Count > maxStyles)
			{
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Cannot save this book using this format, it has too many styles."));
			}
			foreach (object obj in ((IEnumerable)this.Sheets))
			{
				XLSheet xlsheet = (XLSheet)obj;
				if (xlsheet.Rows.Count > maxRows)
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Cannot save this book using this format, at least one sheet has too many rows."));
				}
				if (xlsheet.Columns.Count > maxCols)
				{
					throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002("Cannot save this book using this format, at least one sheet has too many columns."));
				}
			}
			return true;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009288 File Offset: 0x00005A88
		private bool \u001F\u0098\u0004(FileFormat format)
		{
			CompatibilityMode compatibilityMode = this.CompatibilityMode;
			if (compatibilityMode != CompatibilityMode.NoLimits)
			{
				compatibilityMode = ((format == FileFormat.OpenXml) ? CompatibilityMode.Excel2007 : CompatibilityMode.Excel2003);
			}
			return this.\u001F\u0098\u0004(compatibilityMode);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000092B0 File Offset: 0x00005AB0
		public void Load(string fileName)
		{
			this.Load(fileName, C1XLBook.\u0083\u0098\u0004(fileName), true);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000092C0 File Offset: 0x00005AC0
		public void Load(string fileName, bool fillSheets)
		{
			this.Load(fileName, C1XLBook.\u0083\u0098\u0004(fileName), fillSheets);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000092D0 File Offset: 0x00005AD0
		public void Load(string fileName, FileFormat format)
		{
			this.Load(fileName, format, true);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000092DC File Offset: 0x00005ADC
		public void Load(string fileName, FileFormat format, bool fillSheets)
		{
			switch (format)
			{
			case FileFormat.Biff8:
				this.\u0084\u0098\u0004(fileName, fillSheets);
				return;
			case FileFormat.OpenXml:
				this.\u0086\u0098\u0004(fileName, fillSheets);
				return;
			default:
				return;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000930C File Offset: 0x00005B0C
		public void Save(string fileName)
		{
			this.Save(fileName, C1XLBook.\u0083\u0098\u0004(fileName));
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000931C File Offset: 0x00005B1C
		public void Save(string fileName, FileFormat format)
		{
			if (this.\u001F\u0098\u0004(format))
			{
				switch (format)
				{
				case FileFormat.Biff8:
					this.\u008D\u0098\u0004(fileName);
					break;
				case FileFormat.OpenXml:
					this.\u008E\u0098\u0004(fileName);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00009354 File Offset: 0x00005B54
		public void Load(Stream stream)
		{
			this.Load(stream, FileFormat.Biff8, true);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00009360 File Offset: 0x00005B60
		public void Load(Stream stream, bool fillSheets)
		{
			this.Load(stream, FileFormat.Biff8, fillSheets);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000936C File Offset: 0x00005B6C
		public void Load(Stream stream, FileFormat format)
		{
			this.Load(stream, format, true);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00009378 File Offset: 0x00005B78
		public void Load(Stream stream, FileFormat format, bool fillSheets)
		{
			switch (format)
			{
			case FileFormat.Biff8:
				this.\u0084\u0098\u0004(stream, fillSheets);
				return;
			case FileFormat.OpenXml:
				this.\u0086\u0098\u0004(stream, fillSheets);
				return;
			default:
				return;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000093A8 File Offset: 0x00005BA8
		public void Save(Stream stream)
		{
			this.Save(stream, FileFormat.Biff8);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000093B4 File Offset: 0x00005BB4
		public void Save(Stream stream, FileFormat format)
		{
			if (this.\u001F\u0098\u0004(format))
			{
				switch (format)
				{
				case FileFormat.Biff8:
					this.\u008D\u0098\u0004(stream);
					break;
				case FileFormat.OpenXml:
					this.\u008E\u0098\u0004(stream);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000093EC File Offset: 0x00005BEC
		public static int PixelsToTwips(double pix)
		{
			PointF pointF = C1XLBook.\u0081\u0098\u0004();
			return (int)(pix * 1440.0 / (double)pointF.X);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00009414 File Offset: 0x00005C14
		public static int TwipsToPixels(double twip)
		{
			PointF pointF = C1XLBook.\u0081\u0098\u0004();
			return (int)(twip / 1440.0 * (double)pointF.X);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000943C File Offset: 0x00005C3C
		private static PointF \u0081\u0098\u0004()
		{
			if (C1XLBook.\u007F.X == 0f)
			{
				using (Control control = new Control())
				{
					using (Graphics graphics = control.CreateGraphics())
					{
						C1XLBook.\u007F = new PointF(graphics.DpiX, graphics.DpiY);
					}
				}
			}
			return C1XLBook.\u007F;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000094B8 File Offset: 0x00005CB8
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000094C0 File Offset: 0x00005CC0
		public C1XLBook Clone()
		{
			C1XLBook c1XLBook = (C1XLBook)base.MemberwiseClone();
			c1XLBook.\u0007.Clear();
			foreach (XLStyle xlstyle in this.\u0007)
			{
				c1XLBook.\u0007.Add(xlstyle.Clone(c1XLBook));
			}
			this.\u0010.Clear();
			c1XLBook.\u0004 = this.Sheets.Clone(c1XLBook);
			c1XLBook.\u001E = this.NamedRanges.Clone(c1XLBook);
			return c1XLBook;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00009568 File Offset: 0x00005D68
		internal void \u0015\u0010\u0002()
		{
			this.\u0006 = new \u009D\u008F\u0004(this);
			this.\u0007 = new List<XLStyle>();
			this.\u0008 = new List<\u0003\u008F\u0004>();
			this.\u000E = new List<\u0093\u008F\u0004>();
			this.\u000F = new List<\u0015\u0003\u0010>();
			this.\u001C = new ArrayList();
			this.\u001D = new ArrayList();
			this.\u0018 = null;
			this.\u0019 = null;
			this.\u0004 = new XLSheetCollection(this);
			this.\u001E = new XLNamedRangeCollection(this);
			this.\u001F = new \u0088\u009F\u0004(this);
			this.\u0014 = CalculationMode.Auto;
			this.\u0015 = false;
			this.DefaultFont = new Font("Arial", 10f);
			this.\u0005 = new Dictionary<short, string>();
			IDictionary dictionary = \u000E\u008F\u0004.\u0096\u0098\u0004();
			foreach (object obj in dictionary.Keys)
			{
				short num = (short)obj;
				this.\u0005[num] = dictionary[num].ToString();
			}
			this.\u0010 = new List<\u007F\u008F\u0004>();
			this.\u0010.Add(this.\u0011);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000096A8 File Offset: 0x00005EA8
		internal int TwipsPerChar
		{
			get
			{
				return this.\u0012;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000096B0 File Offset: 0x00005EB0
		internal int \u008D\u0096\u0015(int value)
		{
			float num = (float)this.TwipsPerChar / 72f;
			int num2 = (int)Math.Truncate((double)((256f * (float)value - (float)((int)(128f / num))) / 256f * num));
			return num2 * 15;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000096F4 File Offset: 0x00005EF4
		internal int \u008E\u0096\u0015(int value)
		{
			float num = (float)this.TwipsPerChar / 72f;
			return (int)Math.Truncate((double)((float)value * 96f / num / 1440f) + 0.75 * (double)num);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00009734 File Offset: 0x00005F34
		internal static void \u008F(string msg)
		{
			C1XLBook.\u008F(msg, false);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00009740 File Offset: 0x00005F40
		internal static void \u008F(string msg, bool badArgument)
		{
			msg = C1XLBook.\u0086\u0005\u0002(msg);
			if (badArgument)
			{
				throw new ArgumentException(msg);
			}
			throw new FormatException(msg);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000975C File Offset: 0x00005F5C
		internal static string \u0086\u0005\u0002(string text)
		{
			return text;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00009760 File Offset: 0x00005F60
		internal static int \u008D\u0011\u0018(CultureInfo ci)
		{
			return ci.TextInfo.ANSICodePage;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00009770 File Offset: 0x00005F70
		private static FileFormat \u0083\u0098\u0004(string fileName)
		{
			string a;
			if ((a = Path.GetExtension(fileName).ToLower()) != null && (a == ".xlsx" || a == ".zip"))
			{
				return FileFormat.OpenXml;
			}
			return FileFormat.Biff8;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000097AC File Offset: 0x00005FAC
		private void \u0084\u0098\u0004(string fileName, bool fillSheets)
		{
			try
			{
				this.\u0016 = CompatibilityMode.Excel2003;
				using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0005\u0093\u0002(fileName))
				{
					this.\u0087\u0098\u0004(u0082_u008F_u, fillSheets);
				}
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147287038 && File.Exists(fileName))
				{
					C1XLBook.\u008F("Invalid file format.");
				}
				throw;
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000981C File Offset: 0x0000601C
		private void \u0084\u0098\u0004(Stream stream, bool fillSheets)
		{
			this.\u0016 = CompatibilityMode.Excel2003;
			using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0005\u0093\u0002(stream))
			{
				this.\u0087\u0098\u0004(u0082_u008F_u, fillSheets);
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000985C File Offset: 0x0000605C
		private void \u0086\u0098\u0004(string fileName, bool fillSheets)
		{
			this.\u0016 = CompatibilityMode.Excel2007;
			\u008C\u008F\u0004 u008C_u008F_u = new \u008C\u008F\u0004(this);
			u008C_u008F_u.Load(fileName, fillSheets);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00009880 File Offset: 0x00006080
		private void \u0086\u0098\u0004(Stream stream, bool fillSheets)
		{
			this.\u0016 = CompatibilityMode.Excel2007;
			\u008C\u008F\u0004 u008C_u008F_u = new \u008C\u008F\u0004(this);
			u008C_u008F_u.Load(stream, fillSheets);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000098A4 File Offset: 0x000060A4
		private void \u0087\u0098\u0004(\u0082\u008F\u0004 stg, bool fillSheets)
		{
			this.\u0089\u0098\u0004();
			try
			{
				using (\u0083\u008F\u0004 u0083_u008F_u = stg.\u0087\u009A\u0004("Workbook"))
				{
					this.\u0088\u0098\u0004(u0083_u008F_u, fillSheets);
				}
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147287038)
				{
					using (\u0083\u008F\u0004 u0083_u008F_u2 = stg.\u0087\u009A\u0004("BOOK"))
					{
						this.\u0088\u0098\u0004(u0083_u008F_u2, fillSheets);
					}
				}
			}
			if (fillSheets && this.\u001A != null)
			{
				try
				{
					using (\u0083\u008F\u0004 u0083_u008F_u3 = stg.\u0087\u009A\u0004("XML"))
					{
						using (StreamReader streamReader = new StreamReader(u0083_u008F_u3, Encoding.UTF8))
						{
							StringBuilder stringBuilder = new StringBuilder();
							for (;;)
							{
								string value = streamReader.ReadLine();
								stringBuilder.Append(value);
								XmlDocument xmlDocument = new XmlDocument();
								try
								{
									xmlDocument.LoadXml(stringBuilder.ToString());
								}
								catch (XmlException ex2)
								{
									if (!ex2.Message.StartsWith("Unexpected "))
									{
										throw new COMException();
									}
									continue;
								}
								break;
							}
							this.\u001A = stringBuilder.ToString();
						}
					}
				}
				catch (COMException)
				{
					this.\u001A = null;
				}
			}
			if (fillSheets)
			{
				this.\u008A\u0098\u0004();
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00009A18 File Offset: 0x00006218
		private void \u0088\u0098\u0004(Stream stream, bool fillSheets)
		{
			\u009F\u008E\u0004 u009F_u008E_u = new \u009F\u008E\u0004(stream);
			u009F_u008E_u.Read();
			if (u009F_u008E_u.Code != \u0007\u008F\u0004.\u0001)
			{
				C1XLBook.\u008F("Invalid file format.");
			}
			\u0002\u008F\u0004 u0002_u008F_u = new \u0002\u008F\u0004(u009F_u008E_u);
			if (u0002_u008F_u.StreamType != \u0008\u008F\u0004.\u0001 || !u0002_u008F_u.IsExcel97)
			{
				C1XLBook.\u008F("Invalid file format.");
			}
			int firstIndex = 0;
			int num = 0;
			short num2 = 0;
			for (;;)
			{
				u009F_u008E_u.Read();
				if (u009F_u008E_u.Code == \u0007\u008F\u0004.\u0002)
				{
					goto IL_57F;
				}
				\u0007\u008F\u0004 u0007_u008F_u = u009F_u008E_u.Code;
				if (u0007_u008F_u <= \u0007\u008F\u0004.\u0015\u0002)
				{
					if (u0007_u008F_u <= \u0007\u008F\u0004.\u0003)
					{
						if (u0007_u008F_u <= \u0007\u008F\u0004.\u000E\u0002)
						{
							if (u0007_u008F_u == \u0007\u008F\u0004.\u0080\u0002)
							{
								this.\u0014 = (CalculationMode)u009F_u008E_u.\u009F\u0097\u0004();
								continue;
							}
							switch (u0007_u008F_u)
							{
							case \u0007\u008F\u0004.\u0005\u0002:
							{
								int num3 = (int)u009F_u008E_u.\u0002\u0098\u0004();
								for (int i = 0; i < num3; i++)
								{
									this.\u000E.Add(new \u0093\u008F\u0004((int)u009F_u008E_u.\u009F\u0097\u0004(), (int)u009F_u008E_u.\u009F\u0097\u0004(), (int)u009F_u008E_u.\u009F\u0097\u0004()));
								}
								continue;
							}
							case \u0007\u008F\u0004.\u000E\u0002:
							{
								XLNamedRange xlnamedRange = new XLNamedRange(this, u009F_u008E_u);
								if (xlnamedRange.CellRange != null && !this.\u001E.Contains(xlnamedRange.Name))
								{
									this.\u001E.Add(xlnamedRange);
									continue;
								}
								continue;
							}
							default:
								continue;
							}
						}
						else
						{
							if (u0007_u008F_u == \u0007\u008F\u0004.\u001A\u0002)
							{
								continue;
							}
							switch (u0007_u008F_u)
							{
							case \u0007\u008F\u0004.\u0097\u0002:
								this.\u0015 = (u009F_u008E_u.\u009F\u0097\u0004() == 1);
								continue;
							case \u0007\u008F\u0004.\u0006\u0002:
								this.\u000F.Add(new \u0015\u0003\u0010(this, u009F_u008E_u, num2 == 14849));
								continue;
							default:
								switch (u0007_u008F_u)
								{
								case \u0007\u008F\u0004.\u0001\u0002:
									goto IL_222;
								case (\u0007\u008F\u0004)48:
									continue;
								case \u0007\u008F\u0004.\u0003:
								{
									\u007F\u008F\u0004 item = new \u007F\u008F\u0004(u009F_u008E_u);
									this.\u0010.Add(item);
									if (this.\u0010.Count == 5)
									{
										this.\u0010.Add(item);
										continue;
									}
									continue;
								}
								default:
									continue;
								}
								break;
							}
						}
					}
					else if (u0007_u008F_u <= \u0007\u008F\u0004.\u000E)
					{
						if (u0007_u008F_u == \u0007\u008F\u0004.\u009C)
						{
							u009F_u008E_u.\u009F\u0097\u0004();
							u009F_u008E_u.\u009F\u0097\u0004();
							u009F_u008E_u.\u009F\u0097\u0004();
							u009F_u008E_u.\u009F\u0097\u0004();
							u009F_u008E_u.\u009F\u0097\u0004();
							num = (int)u009F_u008E_u.\u009F\u0097\u0004();
							firstIndex = (int)u009F_u008E_u.\u009F\u0097\u0004();
							continue;
						}
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0007\u0002:
						case \u0007\u008F\u0004.\u0008\u0002:
							if (this.\u0018 == null)
							{
								this.\u0018 = new \u008A\u008F\u0004();
							}
							this.\u0018.Read(u009F_u008E_u);
							continue;
						case (\u0007\u008F\u0004)91:
						case \u0007\u008F\u0004.\u0018\u0002:
							continue;
						case \u0007\u008F\u0004.\u0084:
						{
							if (u009F_u008E_u.Size != 112)
							{
								continue;
							}
							int num4 = (int)u009F_u008E_u.\u009F\u0097\u0004();
							byte b = u009F_u008E_u.ReadByte();
							if (num4 < (int)u009F_u008E_u.Size && b == 0)
							{
								u009F_u008E_u.Position = 0L;
								this.\u0013 = u009F_u008E_u.\u001D\u0005\u0002().TrimEnd(new char[0]);
								continue;
							}
							continue;
						}
						default:
						{
							if (u0007_u008F_u != \u0007\u008F\u0004.\u000E)
							{
								continue;
							}
							XLSheet xlsheet = new XLSheet(this, u009F_u008E_u);
							if (xlsheet.IsWorkSheet)
							{
								this.\u0004.Add(xlsheet);
								continue;
							}
							continue;
						}
						}
					}
					else
					{
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0012\u0002:
						case (\u0007\u008F\u0004)156:
						case \u0007\u008F\u0004.\u0011\u0002:
						case \u0007\u008F\u0004.\u0010\u0002:
							continue;
						default:
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0006)
							{
								switch (u0007_u008F_u)
								{
								case \u0007\u008F\u0004.\u0013\u0002:
								case \u0007\u008F\u0004.\u0015\u0002:
									break;
								case \u0007\u008F\u0004.\u0014\u0002:
									continue;
								default:
									continue;
								}
							}
							else
							{
								XLStyle item2 = new XLStyle(this, u009F_u008E_u);
								this.\u0007.Add(item2);
								if (this.\u0007.Count == 1)
								{
									XLStyle xlstyle = this.\u0007[0];
									this.DefaultFont = xlstyle.Font;
									continue;
								}
								continue;
							}
							break;
						}
					}
				}
				else if (u0007_u008F_u <= \u0007\u008F\u0004.\u0005)
				{
					if (u0007_u008F_u <= \u0007\u008F\u0004.\u001E\u0002)
					{
						if (u0007_u008F_u == \u0007\u008F\u0004.\u0007)
						{
							this.\u0006.Load(u009F_u008E_u);
							continue;
						}
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0003\u0002:
							u009F_u008E_u.\u009F\u0097\u0004();
							if (u009F_u008E_u.Size <= 4)
							{
								num2 = u009F_u008E_u.\u009F\u0097\u0004();
								continue;
							}
							continue;
						case (\u0007\u008F\u0004)431:
						case \u0007\u008F\u0004.\u001D\u0002:
						case \u0007\u008F\u0004.\u001E\u0002:
							continue;
						default:
							continue;
						}
					}
					else
					{
						if (u0007_u008F_u == \u0007\u008F\u0004.\u0019\u0002)
						{
							continue;
						}
						switch (u0007_u008F_u)
						{
						case \u0007\u008F\u0004.\u0082\u0002:
						case \u0007\u008F\u0004.\u0083\u0002:
							break;
						default:
						{
							if (u0007_u008F_u != \u0007\u008F\u0004.\u0005)
							{
								continue;
							}
							\u0003\u008F\u0004 item3 = new \u0003\u008F\u0004(u009F_u008E_u);
							this.\u0008.Add(item3);
							continue;
						}
						}
					}
				}
				else if (u0007_u008F_u <= \u0007\u008F\u0004.\u0086\u0002)
				{
					if (u0007_u008F_u == \u0007\u008F\u0004.\u0004)
					{
						short key = u009F_u008E_u.\u009F\u0097\u0004();
						string value = u009F_u008E_u.\u001D\u0005\u0002();
						this.\u0005[key] = value;
						continue;
					}
					if (u0007_u008F_u == \u0007\u008F\u0004.\u0001)
					{
						while (u009F_u008E_u.Code != \u0007\u008F\u0004.\u0002)
						{
							u009F_u008E_u.Read();
						}
						continue;
					}
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0086\u0002)
					{
						continue;
					}
				}
				else if (u0007_u008F_u != \u0007\u008F\u0004.\u0016\u0002 && u0007_u008F_u != \u0007\u008F\u0004.\u0087\u0002)
				{
					if (u0007_u008F_u != \u0007\u008F\u0004.\u000F\u0002)
					{
						continue;
					}
					u009F_u008E_u.\u0002\u0098\u0004();
					u009F_u008E_u.Position += 10L;
					int len = (int)u009F_u008E_u.\u0002\u0098\u0004();
					int num5 = (int)u009F_u008E_u.\u0002\u0098\u0004();
					int num6 = this.\u001E.IndexOf(u009F_u008E_u.\u001D\u0005\u0002(len));
					if (num6 != -1 && num5 > 0)
					{
						this.\u001E[num6].Comment = u009F_u008E_u.\u001D\u0005\u0002(num5);
						continue;
					}
					continue;
				}
				if (u009F_u008E_u.Code == \u0007\u008F\u0004.\u0087\u0002)
				{
					this.\u001A = string.Empty;
				}
				if (this.\u0019 == null)
				{
					this.\u0019 = new \u008A\u008F\u0004();
				}
				this.\u0019.Read(u009F_u008E_u);
			}
			IL_222:
			string text = "This file cannot be read because it is password-protected.";
			text = \u0019\u0004\u0002.\u0086\u0005\u0002(text);
			throw new FileLoadException(text);
			IL_57F:
			this.\u008C\u0098\u0004();
			if (fillSheets)
			{
				foreach (object obj in ((IEnumerable)this.\u0004))
				{
					XLSheet xlsheet2 = (XLSheet)obj;
					xlsheet2.Load(stream);
				}
			}
			this.\u001E.\u0008\u0003\u0005();
			this.\u0005\u0003\u0005();
			if (num != this.Sheets.SelectedIndex)
			{
				this.Sheets.SelectedIndex = num;
			}
			this.Sheets.FirstIndex = firstIndex;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000A03C File Offset: 0x0000683C
		private void \u0005\u0003\u0005()
		{
			if (this.\u0018 == null)
			{
				return;
			}
			for (int i = 0; i < this.\u0018.Count; i++)
			{
				if (this.\u0018[i].\u0001 == \u0007\u008F\u0004.\u0007\u0002)
				{
					byte[] u = this.\u0018[i].\u0002;
					int num = ((int)u[1] << 8) + (int)u[0];
					if (num > 32767)
					{
						num = 65535 - num + 1;
					}
					int num2 = ((int)u[3] << 8) + (int)u[2];
					if (num2 < 0 || num2 >= this.Sheets.Count || num == 0)
					{
						this.\u0018.RemoveAt(i);
						while (num > 0 && this.\u0018[i].\u0001 == \u0007\u008F\u0004.\u0008\u0002)
						{
							this.\u0018.RemoveAt(i);
							num--;
						}
						i--;
					}
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000A110 File Offset: 0x00006910
		internal void \u0089\u0098\u0004()
		{
			this.\u001B = true;
			this.\u0015\u0010\u0002();
			this.\u0010.Clear();
			this.\u0006.Clear();
			this.\u0007.Clear();
			this.\u0008.Clear();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000A14C File Offset: 0x0000694C
		internal void \u008A\u0098\u0004()
		{
			XLStyle xlstyle = this.\u0007[0];
			this.DefaultFont = xlstyle.Font;
			this.\u0010.Clear();
			this.\u0005.Clear();
			this.\u0006.Clear();
			this.\u0007.Clear();
			this.\u0008.Clear();
			this.\u001B = false;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000A1B0 File Offset: 0x000069B0
		internal void \u008B\u0098\u0004()
		{
			if (this.\u0019 == null)
			{
				this.\u0019 = new \u008A\u008F\u0004();
			}
			\u0088\u008F\u0004 u0088_u008F_u = new \u0088\u008F\u0004(this.\u0019, this);
			u0088_u008F_u.\u0002\u001B();
			if (this.\u0019.Count == 0)
			{
				this.\u0019 = null;
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000A1F8 File Offset: 0x000069F8
		internal void \u008C\u0098\u0004()
		{
			if (this.\u0019 != null && this.\u0019.Count > 0)
			{
				\u0089\u008F\u0004 u0089_u008F_u = new \u0089\u008F\u0004(this.\u0019, this);
				u0089_u008F_u.\u0013\u0006\u0004();
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000A230 File Offset: 0x00006A30
		private void \u008D\u0098\u0004(string fileName)
		{
			this.\u0090\u0098\u0004();
			using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0002\u001B(fileName))
			{
				using (\u0083\u008F\u0004 u0083_u008F_u = u0082_u008F_u.\u0086\u009A\u0004("Workbook"))
				{
					this.\u008F\u0098\u0004(u0083_u008F_u);
				}
				if (!string.IsNullOrEmpty(this.\u001A))
				{
					using (\u0083\u008F\u0004 u0083_u008F_u2 = u0082_u008F_u.\u0086\u009A\u0004("XML"))
					{
						using (new MemoryStream())
						{
							byte[] bytes = Encoding.UTF8.GetBytes(this.\u001A);
							u0083_u008F_u2.Write(bytes, 0, bytes.Length);
						}
					}
				}
			}
			this.\u0091\u0098\u0004();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000A308 File Offset: 0x00006B08
		private void \u008D\u0098\u0004(Stream stream)
		{
			this.\u0090\u0098\u0004();
			using (\u0082\u008F\u0004 u0082_u008F_u = \u0082\u008F\u0004.\u0002\u001B(stream))
			{
				using (\u0083\u008F\u0004 u0083_u008F_u = u0082_u008F_u.\u0086\u009A\u0004("Workbook"))
				{
					this.\u008F\u0098\u0004(u0083_u008F_u);
				}
			}
			this.\u0091\u0098\u0004();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000A370 File Offset: 0x00006B70
		private void \u008E\u0098\u0004(string fileName)
		{
			this.\u0090\u0098\u0004();
			\u008D\u008F\u0004 u008D_u008F_u = new \u008D\u008F\u0004(this);
			u008D_u008F_u.Save(fileName);
			this.\u0091\u0098\u0004();
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000A398 File Offset: 0x00006B98
		private void \u008E\u0098\u0004(Stream stream)
		{
			this.\u0090\u0098\u0004();
			\u008D\u008F\u0004 u008D_u008F_u = new \u008D\u008F\u0004(this);
			u008D_u008F_u.Save(stream);
			this.\u0091\u0098\u0004();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000A3C0 File Offset: 0x00006BC0
		private void \u008F\u0098\u0004(Stream stream)
		{
			if (this.Sheets.Count == 0)
			{
				C1XLBook.\u008F("Cannot save empty book (need at least one sheet).", true);
			}
			\u0001\u008F\u0004 u0001_u008F_u = new \u0001\u008F\u0004(stream);
			\u0002\u008F\u0004 u0002_u008F_u = new \u0002\u008F\u0004(\u0008\u008F\u0004.\u0001);
			u0002_u008F_u.Save(u0001_u008F_u);
			if (this.\u0013 != null && this.\u0013.Length > 0)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0084);
				string text = this.\u0013;
				if (text.Length < 109)
				{
					text += new string(' ', 109 - text.Length);
				}
				u0001_u008F_u.Write(text);
				u0001_u008F_u.Close();
			}
			short num = (short)Math.Max(0, this.Sheets.FirstIndex);
			while ((int)num < this.Sheets.Count - 2 && !this.Sheets[(int)num].Visible)
			{
				num += 1;
			}
			int num2 = Math.Max((int)num, this.Sheets.SelectedIndex);
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u009C);
			u0001_u008F_u.Write(100);
			u0001_u008F_u.Write(100);
			u0001_u008F_u.Write(9000);
			u0001_u008F_u.Write(8000);
			u0001_u008F_u.Write(56);
			u0001_u008F_u.Write((short)num2);
			u0001_u008F_u.Write(num);
			u0001_u008F_u.Write(1);
			u0001_u008F_u.Write(600);
			u0001_u008F_u.Close();
			for (int i = 0; i < this.\u0010.Count; i++)
			{
				if (i != 4)
				{
					this.\u0010[i].Save(u0001_u008F_u);
				}
			}
			foreach (short num3 in this.\u0005.Keys)
			{
				if (num3 >= 176)
				{
					u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0004);
					u0001_u008F_u.Write(num3);
					u0001_u008F_u.Write(this.\u0005[num3]);
					u0001_u008F_u.Close();
				}
			}
			foreach (XLStyle xlstyle in this.\u0007)
			{
				xlstyle.Save(u0001_u008F_u);
			}
			foreach (\u0003\u008F\u0004 u0003_u008F_u in this.\u0008)
			{
				u0003_u008F_u.Save(u0001_u008F_u);
			}
			long position = stream.Position;
			foreach (object obj in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet = (XLSheet)obj;
				xlsheet.\u0098\u009D\u0004(u0001_u008F_u);
			}
			if (this.KeepFormulas && this.\u0018 != null)
			{
				this.\u0018.Save(u0001_u008F_u);
			}
			this.\u008B\u0098\u0004();
			if (this.\u0019 != null)
			{
				this.\u0019.Save(u0001_u008F_u);
			}
			if (this.\u000F.Count > 0)
			{
				foreach (\u0015\u0003\u0010 u0015_u0003_u in this.\u000F)
				{
					if (u0015_u0003_u.AddInFunction)
					{
						u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0003\u0002);
						u0001_u008F_u.Write(1);
						u0001_u008F_u.Write(14849);
						u0001_u008F_u.Close();
					}
					u0015_u0003_u.Save(u0001_u008F_u);
				}
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0003\u0002);
			u0001_u008F_u.Write((short)this.\u0004.Count);
			u0001_u008F_u.Write(1025);
			u0001_u008F_u.Close();
			if (this.\u000E.Count > 0)
			{
				u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0005\u0002);
				u0001_u008F_u.Write((ushort)this.\u000E.Count);
				foreach (\u0093\u008F\u0004 u0093_u008F_u in this.\u000E)
				{
					u0001_u008F_u.Write(u0093_u008F_u.\u0001);
					u0001_u008F_u.Write(u0093_u008F_u.\u0002);
					u0001_u008F_u.Write(u0093_u008F_u.\u0003);
				}
				u0001_u008F_u.Close();
			}
			foreach (object obj2 in ((IEnumerable)this.\u001E))
			{
				XLNamedRange xlnamedRange = (XLNamedRange)obj2;
				xlnamedRange.Save(u0001_u008F_u);
			}
			if (this.\u0006.Count > 0)
			{
				this.\u0006.Save(u0001_u008F_u);
			}
			u0001_u008F_u.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0002);
			u0001_u008F_u.Close();
			foreach (object obj3 in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet2 = (XLSheet)obj3;
				xlsheet2.Save(stream);
			}
			stream.Position = position;
			foreach (object obj4 in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet3 = (XLSheet)obj4;
				xlsheet3.\u0098\u009D\u0004(u0001_u008F_u);
			}
			foreach (object obj5 in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet4 = (XLSheet)obj5;
				for (int j = 0; j < xlsheet4.Shapes.Count; j++)
				{
					XLShape xlshape = xlsheet4.Shapes[j];
					if (xlshape is XLPictureShape)
					{
						XLCell cell = xlsheet4.GetCell(xlshape.Row, xlshape.Column);
						if (cell != null && (cell.Value as XLShape == xlshape || cell.Value as Image == ((XLPictureShape)xlshape).Image))
						{
							xlsheet4.Shapes.Remove(xlshape);
							continue;
						}
					}
				}
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000AA00 File Offset: 0x00007200
		private void \u0090\u0098\u0004()
		{
			if (this.Sheets.Count == 0)
			{
				C1XLBook.\u008F("Cannot save empty book (need at least one sheet).", true);
			}
			bool flag = false;
			foreach (object obj in ((IEnumerable)this.Sheets))
			{
				XLSheet xlsheet = (XLSheet)obj;
				if (xlsheet.Visible)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				C1XLBook.\u008F("Cannot save book without any visible sheets.", true);
			}
			this.\u0005.Clear();
			IDictionary dictionary = \u000E\u008F\u0004.\u0096\u0098\u0004();
			foreach (object obj2 in dictionary.Keys)
			{
				short num = (short)obj2;
				this.\u0005[num] = dictionary[num].ToString();
			}
			this.\u0010.Clear();
			this.\u0010.Add(this.\u0011);
			this.\u0010.Add(this.\u0011);
			this.\u0010.Add(this.\u0011);
			this.\u0010.Add(this.\u0011);
			this.\u0010.Add(this.\u0011);
			this.\u0008.Clear();
			this.\u0008.Add(new \u0003\u008F\u0004(4294934544U, 3, 255));
			this.\u0008.Add(new \u0003\u008F\u0004(4294934545U, 6, 255));
			this.\u0008.Add(new \u0003\u008F\u0004(4294934546U, 4, 255));
			this.\u0008.Add(new \u0003\u008F\u0004(4294934547U, 7, 255));
			this.\u0008.Add(new \u0003\u008F\u0004(4294934528U, 0, 255));
			this.\u0008.Add(new \u0003\u008F\u0004(4294934548U, 5, 255));
			this.\u0007.Clear();
			this.\u0007.Add(new XLStyle(this, 0, 0, -11, 252));
			this.\u0007.Add(new XLStyle(this, 1, 0, -11, 8));
			this.\u0007.Add(new XLStyle(this, 1, 0, -11, 8));
			this.\u0007.Add(new XLStyle(this, 2, 0, -11, 8));
			this.\u0007.Add(new XLStyle(this, 2, 0, -11, 8));
			for (int i = 5; i <= 14; i++)
			{
				this.\u0007.Add(new XLStyle(this, 0, 0, -11, 8));
			}
			this.\u0007.Add(new XLStyle(this, 0, 0, 1, 0));
			this.\u0007.Add(new XLStyle(this, 1, 43, -11, 4));
			this.\u0007.Add(new XLStyle(this, 1, 41, -11, 4));
			this.\u0007.Add(new XLStyle(this, 1, 44, -11, 4));
			this.\u0007.Add(new XLStyle(this, 1, 42, -11, 4));
			this.\u0007.Add(new XLStyle(this, 1, 9, -11, 4));
			this.\u0006.Clear();
			List<\u008F\u009F\u0004> list = new List<\u008F\u009F\u0004>();
			short num2 = 0;
			this.\u000E.Clear();
			for (int j = 0; j < this.Sheets.Count; j++)
			{
				if (this.Sheets[j].Visible)
				{
					\u0093\u008F\u0004.Add(this, (int)num2);
					num2 += 1;
				}
			}
			int selectedIndex = this.Sheets.SelectedIndex;
			if (selectedIndex > -1 && selectedIndex < this.Sheets.Count && !this.Sheets[selectedIndex].Visible)
			{
				for (int k = 0; k < this.Sheets.Count; k++)
				{
					if (this.Sheets[k].Visible)
					{
						this.Sheets.SelectedIndex = k;
						break;
					}
				}
			}
			foreach (object obj3 in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet2 = (XLSheet)obj3;
				XLPrintSettings printSettings = xlsheet2.PrintSettings;
				if (printSettings != null)
				{
					if (printSettings.HeaderPictureLeft is XLPictureShape)
					{
						((XLPictureShape)printSettings.HeaderPictureLeft).Name = "LH";
						((XLPictureShape)printSettings.HeaderPictureLeft).\u0001 = xlsheet2;
					}
					if (printSettings.HeaderPictureCenter is XLPictureShape)
					{
						((XLPictureShape)printSettings.HeaderPictureCenter).Name = "CH";
						((XLPictureShape)printSettings.HeaderPictureCenter).\u0001 = xlsheet2;
					}
					if (printSettings.HeaderPictureRight is XLPictureShape)
					{
						((XLPictureShape)printSettings.HeaderPictureRight).Name = "RH";
						((XLPictureShape)printSettings.HeaderPictureRight).\u0001 = xlsheet2;
					}
					if (printSettings.FooterPictureLeft is XLPictureShape)
					{
						((XLPictureShape)printSettings.FooterPictureLeft).Name = "LF";
						((XLPictureShape)printSettings.FooterPictureLeft).\u0001 = xlsheet2;
					}
					if (printSettings.FooterPictureCenter is XLPictureShape)
					{
						((XLPictureShape)printSettings.FooterPictureCenter).Name = "CF";
						((XLPictureShape)printSettings.FooterPictureCenter).\u0001 = xlsheet2;
					}
					if (printSettings.FooterPictureRight is XLPictureShape)
					{
						((XLPictureShape)printSettings.FooterPictureRight).Name = "RF";
						((XLPictureShape)printSettings.FooterPictureRight).\u0001 = xlsheet2;
					}
				}
				for (int l = 0; l < xlsheet2.Columns.Count; l++)
				{
					XLColumn xlcolumn = xlsheet2.Columns[l];
					if (xlcolumn != null)
					{
						xlcolumn.\u0007 = this.\u0093\u0098\u0004(xlcolumn.Style);
					}
				}
				for (int m = 0; m < xlsheet2.Rows.Count; m++)
				{
					XLRow xlrow = xlsheet2.Rows[m];
					if (xlrow != null)
					{
						int num3 = (xlrow.\u000E != null) ? xlrow.\u000E.Count : 0;
						if (num3 != 0 || xlrow.\u0006 != null || xlrow.Height != -1 || !xlrow.Visible)
						{
							if (xlrow.\u0006 != null)
							{
								xlrow.\u0007 = this.\u0093\u0098\u0004(xlrow.Style);
							}
							for (int n = 0; n < num3; n++)
							{
								XLCell cell = xlsheet2.GetCell(m, n);
								if (cell != null)
								{
									cell.\u0003 = this.\u0093\u0098\u0004(cell.Style);
									if (cell.Value != null && cell.Value is string && ((string)cell.Value).Length > 0)
									{
										string value = (string)cell.Value;
										this.\u0006.Add(value);
									}
									if (cell.Value is XLShape)
									{
										XLShape xlshape = ((XLShape)cell.Value).Clone();
										xlshape.Tag = this.\u0010;
										if (xlshape.\u0003 == 0 && xlshape.\u0004 == 0)
										{
											xlshape.\u0003 = m;
											xlshape.\u0004 = n;
										}
										xlsheet2.Shapes.Add(xlshape);
									}
									else if (cell.Value is Image)
									{
										XLPictureShape xlpictureShape = new XLPictureShape((Image)cell.Value);
										xlpictureShape.Tag = this.\u0010;
										xlpictureShape.\u0003 = m;
										xlpictureShape.\u0004 = n;
										xlsheet2.Shapes.Add(xlpictureShape);
									}
									if (cell.\u0005 != null)
									{
										if (cell.\u0005.Sheet == null)
										{
											cell.\u0005.Sheet = xlsheet2;
											try
											{
												cell.\u0005.Text = (string)cell.\u0005.Value;
											}
											catch (Exception)
											{
												cell.\u0005 = null;
												goto IL_7CD;
											}
										}
										foreach (\u008F\u009F\u0004 u008F_u009F_u in cell.\u0005.Tokens)
										{
											if (u008F_u009F_u is \u0089\u0001\u0005)
											{
												list.Add(u008F_u009F_u);
											}
										}
									}
								}
								IL_7CD:;
							}
						}
					}
				}
			}
			foreach (\u008F\u009F\u0004 u008F_u009F_u2 in list)
			{
				if (u008F_u009F_u2 is \u008A\u0001\u0005)
				{
					\u008A\u0001\u0005 u008A_u0001_u = (\u008A\u0001\u0005)u008F_u009F_u2;
					u008A_u0001_u.ExtSheetIndex = \u0093\u008F\u0004.Add(this, u008A_u0001_u.SheetIndex, u008A_u0001_u.SheetIndexLast);
				}
				else if (u008F_u009F_u2 is \u0089\u0001\u0005)
				{
					\u0089\u0001\u0005 u0089_u0001_u = (\u0089\u0001\u0005)u008F_u009F_u2;
					u0089_u0001_u.ExtSheetIndex = \u0093\u008F\u0004.Add(this, u0089_u0001_u.SheetIndex);
				}
			}
			foreach (object obj4 in ((IEnumerable)this.NamedRanges))
			{
				XLNamedRange xlnamedRange = (XLNamedRange)obj4;
				foreach (XLCellRange xlcellRange in xlnamedRange.CellRanges)
				{
					xlcellRange.ExtSheetIndex = \u0093\u008F\u0004.Add(this, xlnamedRange.CellRange.SheetFrom, xlnamedRange.CellRange.SheetTo);
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000B3C0 File Offset: 0x00007BC0
		private void \u0091\u0098\u0004()
		{
			this.\u0010.Clear();
			this.\u0005.Clear();
			this.\u0006.Clear();
			this.\u0007.Clear();
			this.\u0008.Clear();
			foreach (object obj in ((IEnumerable)this.\u0004))
			{
				XLSheet xlsheet = (XLSheet)obj;
				for (int i = 0; i < xlsheet.Shapes.Count; i++)
				{
					XLShape xlshape = xlsheet.Shapes[i];
					if (xlshape.Tag == this.\u0010)
					{
						xlsheet.Shapes.RemoveAt(i);
						i--;
					}
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000B490 File Offset: 0x00007C90
		private int \u0093\u0098\u0004(XLStyle style)
		{
			int num = this.\u0094\u0098\u0004(style);
			if (num >= 0)
			{
				return num;
			}
			this.\u0007.Add(style);
			return this.\u0007.Count - 1;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000B4C4 File Offset: 0x00007CC4
		private int \u0094\u0098\u0004(XLStyle style)
		{
			if (style == null)
			{
				return 0;
			}
			style.\u0002\u009E\u0004(this);
			for (int i = 0; i < this.\u0007.Count; i++)
			{
				if (style.Equals(this.\u0007[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000B50C File Offset: 0x00007D0C
		private int \u0095\u0098\u0004(Font font)
		{
			int result = (int)Math.Round((double)(font.SizeInPoints * 20f * 0.55f));
			using (Control control = new Control())
			{
				using (Graphics graphics = control.CreateGraphics())
				{
					string text = new string('0', 10);
					IntPtr hdc = graphics.GetHdc();
					IntPtr obj = C1XLBook.\u008A\u0003\u0013(font);
					IntPtr obj2 = C1XLBook.\u0013\u008E\u0003(hdc, obj);
					Size size = default(Size);
					if (C1XLBook.\u001D\u001D\u0004(hdc, text, text.Length, ref size))
					{
						result = C1XLBook.PixelsToTwips((double)size.Width) / text.Length;
					}
					C1XLBook.\u0013\u008E\u0003(hdc, obj2);
					C1XLBook.\u0014\u008E\u0003(obj);
					graphics.ReleaseHdc(hdc);
				}
			}
			return result;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000B5E4 File Offset: 0x00007DE4
		private static IntPtr \u008A\u0003\u0013(Font font)
		{
			C1XLBook.\u0002\u0089\u0003 u0002_u0089_u = new C1XLBook.\u0002\u0089\u0003();
			using (Bitmap bitmap = new Bitmap(1, 1))
			{
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					font.ToLogFont(u0002_u0089_u, graphics);
				}
			}
			return C1XLBook.\u000E\u001C\u0004(u0002_u0089_u);
		}

		// Token: 0x0600010E RID: 270
		[DllImport("user32.dll", EntryPoint = "GetDC")]
		private static extern IntPtr \u0008\u008E\u0003(IntPtr hWnd);

		// Token: 0x0600010F RID: 271
		[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
		private static extern int \u000E\u008E\u0003(IntPtr hWnd, IntPtr hDC);

		// Token: 0x06000110 RID: 272
		[DllImport("Gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateFontIndirect")]
		internal static extern IntPtr \u000E\u001C\u0004(C1XLBook.\u0002\u0089\u0003 lplf);

		// Token: 0x06000111 RID: 273
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "GetTextExtentPoint32")]
		internal static extern bool \u001D\u001D\u0004(IntPtr hdc, string lpString, int cbString, ref Size lpSize);

		// Token: 0x06000112 RID: 274
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		internal static extern IntPtr \u0013\u008E\u0003(IntPtr hdc, IntPtr obj);

		// Token: 0x06000113 RID: 275
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		internal static extern int \u0014\u008E\u0003(IntPtr obj);

		// Token: 0x0400004D RID: 77
		internal const int \u0001 = 176;

		// Token: 0x0400004E RID: 78
		internal const int \u0002 = 8224;

		// Token: 0x0400004F RID: 79
		internal const bool \u0003 = true;

		// Token: 0x04000050 RID: 80
		internal XLSheetCollection \u0004;

		// Token: 0x04000051 RID: 81
		internal Dictionary<short, string> \u0005;

		// Token: 0x04000052 RID: 82
		internal \u009D\u008F\u0004 \u0006;

		// Token: 0x04000053 RID: 83
		internal List<XLStyle> \u0007;

		// Token: 0x04000054 RID: 84
		internal List<\u0003\u008F\u0004> \u0008;

		// Token: 0x04000055 RID: 85
		internal List<\u0093\u008F\u0004> \u000E;

		// Token: 0x04000056 RID: 86
		internal List<\u0015\u0003\u0010> \u000F;

		// Token: 0x04000057 RID: 87
		internal List<\u007F\u008F\u0004> \u0010;

		// Token: 0x04000058 RID: 88
		internal \u007F\u008F\u0004 \u0011;

		// Token: 0x04000059 RID: 89
		internal int \u0012;

		// Token: 0x0400005A RID: 90
		internal string \u0013;

		// Token: 0x0400005B RID: 91
		internal CalculationMode \u0014;

		// Token: 0x0400005C RID: 92
		internal bool \u0015;

		// Token: 0x0400005D RID: 93
		internal CompatibilityMode \u0016;

		// Token: 0x0400005E RID: 94
		internal bool \u0017;

		// Token: 0x0400005F RID: 95
		private \u008A\u008F\u0004 \u0018;

		// Token: 0x04000060 RID: 96
		private \u008A\u008F\u0004 \u0019;

		// Token: 0x04000061 RID: 97
		private string \u001A;

		// Token: 0x04000062 RID: 98
		internal bool \u001B;

		// Token: 0x04000063 RID: 99
		internal ArrayList \u001C;

		// Token: 0x04000064 RID: 100
		internal ArrayList \u001D;

		// Token: 0x04000065 RID: 101
		internal XLNamedRangeCollection \u001E;

		// Token: 0x04000066 RID: 102
		internal \u0088\u009F\u0004 \u001F;

		// Token: 0x04000067 RID: 103
		private static PointF \u007F = Point.Empty;

		// Token: 0x02000014 RID: 20
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal class \u0002\u0089\u0003
		{
			// Token: 0x04000068 RID: 104
			public int \u0001;

			// Token: 0x04000069 RID: 105
			public int \u0002;

			// Token: 0x0400006A RID: 106
			public int \u0003;

			// Token: 0x0400006B RID: 107
			public int \u0004;

			// Token: 0x0400006C RID: 108
			public int \u0005;

			// Token: 0x0400006D RID: 109
			public byte \u0006;

			// Token: 0x0400006E RID: 110
			public byte \u0007;

			// Token: 0x0400006F RID: 111
			public byte \u0008;

			// Token: 0x04000070 RID: 112
			public byte \u000E;

			// Token: 0x04000071 RID: 113
			public byte \u000F;

			// Token: 0x04000072 RID: 114
			public byte \u0010;

			// Token: 0x04000073 RID: 115
			public byte \u0011;

			// Token: 0x04000074 RID: 116
			public byte \u0012;

			// Token: 0x04000075 RID: 117
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string \u0013;
		}
	}
}
