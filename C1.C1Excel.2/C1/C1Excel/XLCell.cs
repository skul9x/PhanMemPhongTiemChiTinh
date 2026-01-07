using System;
using System.Drawing;
using System.Globalization;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200002B RID: 43
	public class XLCell : ICloneable
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x0000D568 File Offset: 0x00009D68
		internal XLCell()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000D570 File Offset: 0x00009D70
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000D578 File Offset: 0x00009D78
		public XLCell Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000D584 File Offset: 0x00009D84
		internal XLCell Clone(XLSheet sheet)
		{
			XLCell xlcell = (XLCell)base.MemberwiseClone();
			if (this.\u0001 is ICloneable)
			{
				xlcell.\u0001 = ((ICloneable)this.\u0001).Clone();
			}
			xlcell.\u0005 = null;
			if (this.\u0005 != null && sheet != null && sheet.\u0002 != null)
			{
				xlcell.\u0005 = this.\u0005.Clone(sheet.\u0002);
			}
			return xlcell;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000D5F4 File Offset: 0x00009DF4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000D5FC File Offset: 0x00009DFC
		public object Value
		{
			get
			{
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
				if (this.\u0005 != null && this.\u0005.SharedIndex != -1)
				{
					\u0094\u008F\u0004[] array = this.\u0005.SharedArea.CellReferences;
					for (int i = array[0].Row; i <= array[1].Row; i++)
					{
						for (int j = array[0].Column; j <= array[1].Column; j++)
						{
							XLCell xlcell = this.\u0005.Sheet[i, j];
							if (xlcell != null && xlcell != this)
							{
								xlcell.\u0005 = null;
							}
						}
					}
					this.\u0005.Sheet.\u001E.Remove(this.\u0005);
				}
				this.\u0005 = null;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000D6B8 File Offset: 0x00009EB8
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000D6C0 File Offset: 0x00009EC0
		public XLStyle Style
		{
			get
			{
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000D6CC File Offset: 0x00009ECC
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000D6D4 File Offset: 0x00009ED4
		public string Hyperlink
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
				if (this.\u0001 == null)
				{
					this.\u0001 = value;
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000D6EC File Offset: 0x00009EEC
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000D708 File Offset: 0x00009F08
		public string Formula
		{
			get
			{
				if (this.\u0005 == null)
				{
					return string.Empty;
				}
				return this.\u0005.Text;
			}
			set
			{
				this.\u0005 = (string.IsNullOrEmpty(value) ? null : new \u009D\u008E\u0004(value));
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000D724 File Offset: 0x00009F24
		public void SetValue(object value, XLStyle style)
		{
			this.Value = value;
			this.Style = style;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000D734 File Offset: 0x00009F34
		public string Text
		{
			get
			{
				if (this.\u0001 is string)
				{
					return (string)this.\u0001;
				}
				if (this.\u0001 is Exception)
				{
					return ((Exception)this.\u0001).Message;
				}
				if (this.\u0001 == null)
				{
					return string.Empty;
				}
				if (this.\u0001 is DateTime)
				{
					return ((DateTime)this.\u0001).ToShortDateString();
				}
				return Convert.ToDouble(this.\u0001).ToString();
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000D7BC File Offset: 0x00009FBC
		internal static void Read(XLSheet sheet, \u009F\u008E\u0004 br)
		{
			\u0007\u008F\u0004 u0007_u008F_u = br.Code;
			if (u0007_u008F_u <= \u0007\u008F\u0004.\u0019)
			{
				if (u0007_u008F_u != \u0007\u008F\u0004.\u001A)
				{
					switch (u0007_u008F_u)
					{
					case \u0007\u008F\u0004.\u0018:
					case \u0007\u008F\u0004.\u0019:
						XLCell.\u0001\u009A\u0004(sheet, br);
						return;
					default:
						return;
					}
				}
			}
			else if (u0007_u008F_u != \u0007\u008F\u0004.\u0015)
			{
				switch (u0007_u008F_u)
				{
				case \u0007\u008F\u0004.\u001E:
				case \u0007\u008F\u0004.\u0016:
				case \u0007\u008F\u0004.\u007F:
				case \u0007\u008F\u0004.\u001F:
					break;
				case (\u0007\u008F\u0004)514:
					return;
				default:
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0017)
					{
						return;
					}
					break;
				}
			}
			XLCell.\u009D\u0099\u0004(sheet, br);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000D834 File Offset: 0x0000A034
		internal static int \u0097\u0099\u0004(XLSheet sheet, \u0001\u008F\u0004 bw, int rowIndex, int colIndex)
		{
			int num = XLCell.\u0098\u0099\u0004(sheet, rowIndex, colIndex);
			if (num > 1)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0019);
				bw.Write((short)rowIndex);
				bw.Write((short)colIndex);
				for (int i = 0; i < num; i++)
				{
					XLCell cell = sheet.GetCell(rowIndex, colIndex + i);
					int num2 = (cell != null) ? cell.\u0003 : 0;
					if (num2 == 0)
					{
						num2 = sheet.Rows[rowIndex].\u0007;
					}
					if (num2 == 0)
					{
						num2 = sheet.Columns[colIndex + i].\u0007;
					}
					bw.Write((ushort)num2);
				}
				bw.Write((short)(colIndex + num - 1));
				bw.Close();
				return num;
			}
			int num3 = XLCell.\u0099\u0099\u0004(sheet, rowIndex, colIndex);
			if (num3 > 1)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0018);
				bw.Write((short)rowIndex);
				bw.Write((short)colIndex);
				for (int j = 0; j < num3; j++)
				{
					XLCell cell2 = sheet.GetCell(rowIndex, colIndex + j);
					int num4 = (cell2 != null) ? cell2.\u0003 : 0;
					if (num4 == 0)
					{
						num4 = sheet.Rows[rowIndex].\u0007;
					}
					if (num4 == 0)
					{
						num4 = sheet.Columns[colIndex + j].\u0007;
					}
					bw.Write((ushort)num4);
					double num5 = Convert.ToDouble(cell2.Value);
					int value = (int)num5 << 2 | 2;
					bw.Write(value);
				}
				bw.Write((short)(colIndex + num3 - 1));
				bw.Close();
				return num3;
			}
			XLCell.\u009C\u0099\u0004(sheet, bw, rowIndex, colIndex);
			return 1;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000D9B0 File Offset: 0x0000A1B0
		private static int \u0098\u0099\u0004(XLSheet sheet, int rowIndex, int colIndex)
		{
			int i;
			for (i = colIndex; i < sheet.Columns.Count; i++)
			{
				XLCell cell = sheet.GetCell(rowIndex, i);
				if (cell != null && (cell == null || cell.\u0005 != null || cell.Value != null || cell.Hyperlink != null))
				{
					break;
				}
			}
			return i - colIndex;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000DA00 File Offset: 0x0000A200
		private static int \u0099\u0099\u0004(XLSheet sheet, int rowIndex, int colIndex)
		{
			int i;
			for (i = colIndex; i < sheet.Columns.Count; i++)
			{
				XLCell cell = sheet.GetCell(rowIndex, i);
				if (cell == null || !cell.IsRKValue || cell.Hyperlink != null)
				{
					break;
				}
			}
			return i - colIndex;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000DA44 File Offset: 0x0000A244
		private bool IsRKValue
		{
			get
			{
				if (this.\u0005 != null)
				{
					return false;
				}
				if (this.\u0001 is byte || this.\u0001 is sbyte || this.\u0001 is short || this.\u0001 is ushort || this.\u0001 is int || this.\u0001 is uint || this.\u0001 is long || this.\u0001 is ulong || this.\u0001 is float || this.\u0001 is double || this.\u0001 is decimal)
				{
					double number = Convert.ToDouble(this.\u0001);
					return XLCell.\u009B\u0099\u0004(number);
				}
				return false;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000DB04 File Offset: 0x0000A304
		private static bool \u009B\u0099\u0004(double number)
		{
			int num = (int)number << 2 | 2;
			return number == (double)(num >> 2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000DB20 File Offset: 0x0000A320
		private static void \u009C\u0099\u0004(XLSheet sheet, \u0001\u008F\u0004 bw, int rowIndex, int colIndex)
		{
			XLRow xlrow = sheet.Rows[rowIndex];
			if (xlrow.\u000E == null || colIndex >= xlrow.\u000E.Count)
			{
				return;
			}
			XLCell xlcell = xlrow.\u000E[colIndex];
			if (xlcell == null)
			{
				return;
			}
			if (xlcell.Hyperlink != null && xlcell.Hyperlink.Length > 0)
			{
				int num = 1;
				int num2 = colIndex + 1;
				while (num2 < sheet.Columns.Count && xlcell.Hyperlink.Equals(sheet[rowIndex, num2].Hyperlink))
				{
					sheet[rowIndex, num2].Hyperlink = null;
					num++;
					num2++;
				}
				int num3 = 1;
				for (int i = rowIndex + 1; i < sheet.Rows.Count; i++)
				{
					int num4 = 0;
					for (int j = colIndex; j < colIndex + num; j++)
					{
						if (xlcell.Hyperlink.Equals(sheet[i, j].Hyperlink))
						{
							sheet[i, j].Hyperlink = null;
							num4++;
						}
					}
					if (num4 != num)
					{
						break;
					}
					num3++;
				}
				\u0080\u008F\u0004 u0080_u008F_u = new \u0080\u008F\u0004(rowIndex, colIndex, num3, num, xlcell.Hyperlink);
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0083);
				u0080_u008F_u.Save(bw);
				bw.Close();
			}
			object obj = xlcell.Value;
			if ((obj == null || obj == DBNull.Value || obj.Equals(string.Empty) || obj is Image || obj is XLShape) && xlcell.Style == null)
			{
				return;
			}
			int num5 = xlcell.\u0003;
			if (num5 == 0)
			{
				num5 = sheet.Rows[rowIndex].\u0007;
			}
			if (num5 == 0)
			{
				num5 = sheet.Columns[colIndex].\u0007;
			}
			if (xlcell.\u0005 != null)
			{
				if (xlcell.\u0005.Sheet == null)
				{
					xlcell.\u0005.Sheet = sheet;
					try
					{
						xlcell.\u0005.Text = (string)xlcell.\u0005.Value;
					}
					catch (Exception)
					{
						xlcell.\u0005 = null;
						throw;
					}
				}
				byte[] array = xlcell.\u0005.Data;
				if (array == null)
				{
					return;
				}
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001A);
				bw.Write((ushort)rowIndex);
				bw.Write((ushort)colIndex);
				bw.Write((ushort)num5);
				if (obj is string)
				{
					bw.Write(0);
					bw.Write(0);
					bw.Write(0);
					bw.Write(ushort.MaxValue);
				}
				else if (obj is bool)
				{
					bw.Write(1);
					bw.Write(0);
					bw.Write(((bool)obj) ? 1 : 0);
					bw.Write(0);
					bw.Write(0);
					bw.Write(ushort.MaxValue);
				}
				else if (obj is Exception)
				{
					obj = XLCell.\u009F\u0099\u0004((Exception)obj);
					bw.Write(2);
					bw.Write(0);
					bw.Write((byte)obj);
					bw.Write(0);
					bw.Write(0);
					bw.Write(ushort.MaxValue);
				}
				else if (obj == null)
				{
					bw.Write(3);
					bw.Write(0);
					bw.Write(0);
					bw.Write(ushort.MaxValue);
				}
				else if (obj is DateTime)
				{
					bw.Write(XLCell.\u0004\u009A\u0004((DateTime)obj));
				}
				else
				{
					bw.Write(Convert.ToDouble(obj));
				}
				ushort num6 = (ushort)(xlcell.\u0005.Options & (\u009E\u008E\u0004)255);
				bw.Write(num6);
				bw.Write(0);
				bw.Write(array);
				bw.Close();
				byte[] array2 = xlcell.\u0005.SharedData;
				if (array2 != null)
				{
					bw.\u0005\u0093\u0002(xlcell.\u0005.IsArray ? \u0007\u008F\u0004.\u001C : \u0007\u008F\u0004.\u001B);
					bw.Write(array2);
					bw.Close();
				}
				else if (xlcell.\u0005.IsMainTable)
				{
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001D);
					\u0094\u008F\u0004[] array3 = xlcell.\u0005.SharedArea.CellReferences;
					bw.Write((ushort)array3[0].Row);
					bw.Write((ushort)((array3.Length > 1) ? array3[1].Row : array3[0].Row));
					bw.Write((byte)array3[0].Column);
					bw.Write((byte)((array3.Length > 1) ? array3[1].Column : array3[0].Column));
					num6 |= (ushort)(xlcell.\u0005.Options >> 16);
					bw.Write(num6);
					bw.Write((ushort)xlcell.\u0005.InputRow);
					bw.Write((ushort)xlcell.\u0005.InputColumn);
					bw.Write((ushort)xlcell.\u0005.SharedRow);
					bw.Write((ushort)xlcell.\u0005.SharedColumn);
					bw.Close();
				}
				if (obj is string)
				{
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0081);
					bw.Write((string)obj);
					bw.Close();
				}
				return;
			}
			else
			{
				if (obj == null || obj == DBNull.Value || obj.Equals(string.Empty) || obj is Image || obj is XLShape)
				{
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001E);
					bw.Write((ushort)rowIndex);
					bw.Write((ushort)colIndex);
					bw.Write((ushort)num5);
					bw.Close();
					return;
				}
				if (obj is string)
				{
					int num7 = sheet.Book.\u0006.IndexOf((string)obj);
					if (num7 > -1)
					{
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0015);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write(num7);
						bw.Close();
						return;
					}
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u007F);
					bw.Write((ushort)rowIndex);
					bw.Write((ushort)colIndex);
					bw.Write((ushort)num5);
					bw.Write((string)obj);
					bw.Close();
					return;
				}
				else if (obj is byte || obj is sbyte || obj is short || obj is ushort || obj is int || obj is uint || obj is long || obj is ulong || obj is float || obj is double || obj is decimal)
				{
					if (obj is float)
					{
						obj = Convert.ToDecimal(obj);
					}
					double num8 = Convert.ToDouble(obj);
					if (double.IsNaN(num8) || double.IsInfinity(num8))
					{
						int num9 = double.IsNaN(num8) ? 36 : 7;
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001F);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write((byte)num9);
						bw.Write(1);
						bw.Close();
						return;
					}
					if (XLCell.\u009B\u0099\u0004(num8))
					{
						int value = (int)num8 << 2 | 2;
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0017);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write(value);
						bw.Close();
						return;
					}
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0016);
					bw.Write((ushort)rowIndex);
					bw.Write((ushort)colIndex);
					bw.Write((ushort)num5);
					bw.Write(num8);
					bw.Close();
					return;
				}
				else
				{
					if (obj is bool)
					{
						obj = (((bool)obj) ? 1 : 0);
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001F);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write((byte)obj);
						bw.Write(0);
						bw.Close();
						return;
					}
					if (obj is DateTime)
					{
						obj = XLCell.\u0004\u009A\u0004((DateTime)obj);
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0016);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write((double)obj);
						bw.Close();
						return;
					}
					if (obj is Exception)
					{
						obj = XLCell.\u009F\u0099\u0004((Exception)obj);
						bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u001F);
						bw.Write((ushort)rowIndex);
						bw.Write((ushort)colIndex);
						bw.Write((ushort)num5);
						bw.Write((byte)obj);
						bw.Write(1);
						bw.Close();
						return;
					}
					XLStyle style = xlcell.Style;
					obj = ((obj is IFormattable && style != null && style.Format != null && style.Format.Length > 0) ? ((IFormattable)obj).ToString(style.Format, CultureInfo.InvariantCulture) : obj.ToString());
					bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u007F);
					bw.Write((ushort)rowIndex);
					bw.Write((ushort)colIndex);
					bw.Write((ushort)num5);
					bw.Write((string)obj);
					bw.Close();
					return;
				}
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000E3F0 File Offset: 0x0000ABF0
		private static void \u009D\u0099\u0004(XLSheet sheet, \u009F\u008E\u0004 br)
		{
			C1XLBook book = sheet.Book;
			int num = (int)br.\u0002\u0098\u0004();
			int num2 = (int)br.\u0002\u0098\u0004();
			int ixfe = (int)br.\u0005\u0098\u0004();
			object value = null;
			\u009D\u008E\u0004 u009D_u008E_u = null;
			\u0007\u008F\u0004 u0007_u008F_u = br.Code;
			if (u0007_u008F_u <= \u0007\u008F\u0004.\u0015)
			{
				if (u0007_u008F_u != \u0007\u008F\u0004.\u001A)
				{
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0015)
					{
						return;
					}
					int num3 = br.\u0001\u0098\u0004();
					if (num3 > -1 && num3 < book.\u0006.Count)
					{
						value = book.\u0006[num3];
					}
				}
				else
				{
					byte b = br.ReadByte();
					br.ReadByte();
					byte b2 = br.ReadByte();
					br.\u001D\u001E\u0004(3);
					ushort num4 = br.\u0002\u0098\u0004();
					if (num4 != 65535)
					{
						br.Position = 6L;
						value = br.\u0083\u001E\u0004();
					}
					else
					{
						switch (b)
						{
						case 0:
							value = string.Empty;
							break;
						case 1:
							value = (b2 != 0);
							break;
						case 2:
							value = XLCell.\u009E\u0099\u0004((short)b2);
							break;
						case 3:
							value = null;
							break;
						}
					}
					u009D_u008E_u = new \u009D\u008E\u0004(sheet, br);
					if (u009D_u008E_u.IsShared)
					{
						u009D_u008E_u.SharedRow = num;
						u009D_u008E_u.SharedColumn = num2;
						if (u009D_u008E_u.IsParentShared)
						{
							sheet.\u001E.Add(u009D_u008E_u);
						}
					}
					else if (u009D_u008E_u.IsMainTable)
					{
						sheet.\u001F.Add(u009D_u008E_u);
					}
					if (num4 == 65535 && b == 0)
					{
						br.Read();
						if (br.Code == \u0007\u008F\u0004.\u0081)
						{
							value = br.\u001D\u0005\u0002();
						}
					}
				}
			}
			else
			{
				switch (u0007_u008F_u)
				{
				case \u0007\u008F\u0004.\u001E:
					break;
				case (\u0007\u008F\u0004)514:
					return;
				case \u0007\u008F\u0004.\u0016:
					value = br.\u0083\u001E\u0004();
					break;
				case \u0007\u008F\u0004.\u007F:
					value = br.\u001D\u0005\u0002();
					break;
				case \u0007\u008F\u0004.\u001F:
				{
					byte b3 = br.ReadByte();
					if (br.ReadByte() == 0)
					{
						value = (b3 != 0);
					}
					else
					{
						value = XLCell.\u009E\u0099\u0004((short)b3);
					}
					break;
				}
				default:
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0017)
					{
						return;
					}
					value = br.\u0004\u0098\u0004();
					break;
				}
			}
			XLCell.\u0002\u009A\u0004(sheet, num, num2, ixfe, value, u009D_u008E_u);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000E618 File Offset: 0x0000AE18
		internal static Exception \u009E\u0099\u0004(short errorCode)
		{
			if (errorCode <= 15)
			{
				if (errorCode == 0)
				{
					return new Exception("#NULL!");
				}
				if (errorCode == 7)
				{
					return new Exception("#DIV/0!");
				}
				if (errorCode == 15)
				{
					return new Exception("#VALUE!");
				}
			}
			else if (errorCode <= 29)
			{
				if (errorCode == 23)
				{
					return new Exception("#REF!");
				}
				if (errorCode == 29)
				{
					return new Exception("#NAME?");
				}
			}
			else
			{
				if (errorCode == 36)
				{
					return new Exception("#NUM!");
				}
				if (errorCode == 42)
				{
					return new Exception("#N/A!");
				}
			}
			return new Exception("#N/A!");
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000E6B0 File Offset: 0x0000AEB0
		internal static byte \u009F\u0099\u0004(Exception x)
		{
			string text = x.Message.ToUpper();
			if (text.IndexOf("NULL") >= 0)
			{
				return 0;
			}
			if (text.IndexOf("DIV") >= 0)
			{
				return 7;
			}
			if (text.IndexOf("VALUE") >= 0)
			{
				return 15;
			}
			if (text.IndexOf("REF") >= 0)
			{
				return 23;
			}
			if (text.IndexOf("NAME") >= 0)
			{
				return 29;
			}
			if (text.IndexOf("NUM") >= 0)
			{
				return 36;
			}
			if (text.IndexOf("N/A") >= 0)
			{
				return 42;
			}
			return 42;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000E740 File Offset: 0x0000AF40
		private static void \u0001\u009A\u0004(XLSheet sheet, \u009F\u008E\u0004 br)
		{
			int row = (int)br.\u0002\u0098\u0004();
			int num = (int)br.\u0002\u0098\u0004();
			double[] array = null;
			int num2;
			ushort[] array2;
			switch (br.Code)
			{
			case \u0007\u008F\u0004.\u0018:
				num2 = (int)((br.\u0004 - 6) / 6);
				array2 = new ushort[num2];
				array = new double[num2];
				for (int i = 0; i < num2; i++)
				{
					array2[i] = br.\u0005\u0098\u0004();
					array[i] = br.\u0004\u0098\u0004();
				}
				break;
			case \u0007\u008F\u0004.\u0019:
				num2 = (int)((br.\u0004 - 6) / 2);
				array2 = new ushort[num2];
				for (int j = 0; j < num2; j++)
				{
					array2[j] = br.\u0005\u0098\u0004();
				}
				break;
			default:
				return;
			}
			br.\u009F\u0097\u0004();
			object value = null;
			for (int k = 0; k < num2; k++)
			{
				if (array != null)
				{
					value = array[k];
				}
				XLCell.\u0002\u009A\u0004(sheet, row, num + k, (int)array2[k], value, null);
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000E82C File Offset: 0x0000B02C
		private static void \u0002\u009A\u0004(XLSheet sheet, int row, int col, int ixfe, object value, \u009D\u008E\u0004 formula)
		{
			XLStyle xlstyle = sheet.Book.\u0007[ixfe];
			if (value is double && xlstyle != null && xlstyle.Format != null)
			{
				string text = XLStyle.FormatXLToDotNet(xlstyle.Format);
				text = text.ToLower();
				if (xlstyle.\u0014)
				{
					value = XLCell.\u0003\u009A\u0004((double)value, sheet.Book.\u0015);
				}
			}
			XLCell xlcell = sheet[row, col];
			xlcell.\u0001 = value;
			xlcell.\u0002 = xlstyle;
			xlcell.\u0005 = (sheet.Book.KeepFormulas ? formula : null);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000E8C8 File Offset: 0x0000B0C8
		internal static DateTime \u0003\u009A\u0004(double value, bool use1904DateSystem)
		{
			DateTime dateTime = DateTime.FromOADate(value);
			if (use1904DateSystem)
			{
				dateTime = dateTime.AddYears(4).AddDays(1.0);
			}
			if (dateTime < XLCell.\u0006)
			{
				dateTime = dateTime.AddDays(1.0);
			}
			return dateTime;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000E918 File Offset: 0x0000B118
		internal static double \u0004\u009A\u0004(DateTime date)
		{
			double num = date.ToOADate();
			if (date < XLCell.\u0006 && num > 1.0)
			{
				num -= 1.0;
			}
			return num;
		}

		// Token: 0x04000265 RID: 613
		internal object \u0001;

		// Token: 0x04000266 RID: 614
		internal XLStyle \u0002;

		// Token: 0x04000267 RID: 615
		internal int \u0003;

		// Token: 0x04000268 RID: 616
		internal string \u0004;

		// Token: 0x04000269 RID: 617
		internal \u009D\u008E\u0004 \u0005;

		// Token: 0x0400026A RID: 618
		private static DateTime \u0006 = new DateTime(1900, 3, 1);
	}
}
