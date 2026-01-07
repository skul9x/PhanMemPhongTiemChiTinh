using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using \u000E;
using \u0017\u0004\u0002;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x0200005C RID: 92
	public class XLStyle : ICloneable
	{
		// Token: 0x0600045E RID: 1118 RVA: 0x0002A55C File Offset: 0x00026D5C
		internal static Color \u009C\u009D\u0004(int index)
		{
			if (index == 65)
			{
				return SystemColors.Window;
			}
			if (index == 64)
			{
				return SystemColors.WindowFrame;
			}
			if (index == 32767)
			{
				return SystemColors.WindowText;
			}
			if (index == 80)
			{
				return SystemColors.Info;
			}
			if (index == 0)
			{
				return Color.Transparent;
			}
			if (index >= XLStyle.\u0005.Length)
			{
				return Color.Black;
			}
			int num = XLStyle.\u0005[index];
			return Color.FromArgb(255, (int)((byte)(num & 255)), (int)((byte)((num & 65280) >> 8)), (int)((byte)((num & 16711680) >> 16)));
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0002A5E0 File Offset: 0x00026DE0
		internal static short \u009D\u009D\u0004(Color color)
		{
			if (color == SystemColors.Window)
			{
				return 65;
			}
			if (color == SystemColors.WindowFrame)
			{
				return 64;
			}
			if (color == SystemColors.WindowText)
			{
				return short.MaxValue;
			}
			if (color == SystemColors.Info)
			{
				return 80;
			}
			if (XLStyle.\u008C\u009E\u0004(color))
			{
				return 65;
			}
			int num = 0;
			int num2 = int.MaxValue;
			int num3 = 64;
			int num4 = 8;
			int num5 = num4;
			while (num5 < num3 && num2 > 0)
			{
				Color color2 = XLStyle.\u009C\u009D\u0004(num5);
				int num6 = (int)(color.R - color2.R);
				int num7 = (int)(color.G - color2.G);
				int num8 = (int)(color.B - color2.B);
				int num9 = num6 * num6 + num7 * num7 + num8 * num8;
				if (num9 < num2)
				{
					num2 = num9;
					num = num5;
				}
				num5++;
			}
			return (short)num;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0002A6B8 File Offset: 0x00026EB8
		internal static string \u0090\u0011\u0018(Color clr)
		{
			return clr.ToArgb().ToString("X8");
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0002A6DC File Offset: 0x00026EDC
		internal static string \u009B\u0096\u0015(Color clr)
		{
			int num = (int)XLStyle.\u009D\u009D\u0004(clr);
			if (clr != XLStyle.\u009C\u009D\u0004(num))
			{
				if (clr == SystemColors.ButtonFace)
				{
					return "buttonFace [67]";
				}
				return string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", new object[]
				{
					clr.A,
					clr.R,
					clr.G,
					clr.B
				});
			}
			else
			{
				int num2 = num;
				if (num2 == 80)
				{
					return "infoBackground [80]";
				}
				if (num2 == 32767)
				{
					return "windowText [64]";
				}
				return "infoBackground [80]";
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0002A780 File Offset: 0x00026F80
		internal static Color \u009C\u0096\u0015(string text)
		{
			if (text != null)
			{
				if (text == "white [9]")
				{
					return Color.White;
				}
				if (text == "windowText [64]")
				{
					return SystemColors.WindowText;
				}
				if (text == "infoBackground [80]")
				{
					return SystemColors.Info;
				}
				if (text == "buttonFace [67]")
				{
					return SystemColors.ButtonFace;
				}
			}
			return SystemColors.Info;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0002A7E8 File Offset: 0x00026FE8
		public XLStyle(C1XLBook book)
		{
			if (book == null)
			{
				string key = "Invalid parameter in XLStyle ctor ('book' must be non-null).";
				throw new ArgumentException(\u0019\u0004\u0002.\u0086\u0005\u0002(key));
			}
			this.\u0006 = book;
			this.Locked = true;
			this.BackColor = Color.Transparent;
			this.PatternColor = Color.Transparent;
			this.AlignVert = XLAlignVertEnum.Undefined;
			this.AlignHorz = XLAlignHorzEnum.Undefined;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0002A844 File Offset: 0x00027044
		internal XLStyle(C1XLBook book, \u009F\u008E\u0004 rc)
		{
			this.\u0006 = book;
			this.\u0015 = rc.\u009F\u0097\u0004();
			this.\u0016 = rc.\u009F\u0097\u0004();
			this.\u0017 = rc.\u009F\u0097\u0004();
			this.\u0018 = rc.ReadByte();
			this.\u0019 = rc.ReadByte();
			this.\u001A = rc.ReadByte();
			this.\u001B = rc.ReadByte();
			this.\u001C = rc.\u0001\u0098\u0004();
			this.\u001D = rc.\u0001\u0098\u0004();
			this.\u001E = rc.\u009F\u0097\u0004();
			this.\u0001\u009E\u0004();
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0002A8DC File Offset: 0x000270DC
		internal XLStyle(C1XLBook book, int ifnt, int ifmt, int flocked, int used)
		{
			this.\u0006 = book;
			this.\u0015 = (short)ifnt;
			this.\u0016 = (short)ifmt;
			this.\u0017 = (short)flocked;
			this.\u0018 = 32;
			this.\u0019 = 0;
			this.\u001A = 0;
			this.\u001B = (byte)used;
			this.\u001C = 0;
			this.\u001D = 0;
			this.\u001E = 8384;
			this.\u0001\u009E\u0004();
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0002A950 File Offset: 0x00027150
		internal XLStyle Parent
		{
			get
			{
				int num = this.\u0017 >> 4 & 4095;
				if (num != 4095 && num < this.\u0006.\u0007.Count)
				{
					return this.\u0006.\u0007[num];
				}
				return null;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0002A99C File Offset: 0x0002719C
		internal bool IsStyleXF
		{
			get
			{
				return (this.\u0017 & 4) != 0;
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0002A9AC File Offset: 0x000271AC
		internal void \u0017\u007F\u0004(\u009E\u008F\u0004 att, bool value)
		{
			if (value)
			{
				this.\u001B |= (byte)att;
				return;
			}
			this.\u001B &= (byte)(~(byte)att);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0002A9D4 File Offset: 0x000271D4
		internal bool \u009F\u009D\u0004(\u009E\u008F\u0004 att)
		{
			return (this.\u001B & (byte)att) != 0;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0002A9E4 File Offset: 0x000271E4
		internal void Save(\u0001\u008F\u0004 bw)
		{
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0006);
			bw.Write(this.\u0015);
			bw.Write(this.\u0016);
			bw.Write(this.\u0017);
			bw.Write(this.\u0018);
			bw.Write((this.AlignHorz != XLAlignHorzEnum.Fill && this.AlignHorz != XLAlignHorzEnum.Selection) ? this.\u0019 : 0);
			bw.Write(this.\u001A);
			bw.Write(this.\u001B);
			bw.Write(this.\u001C);
			bw.Write(this.\u001D);
			bw.Write(this.\u001E);
			bw.Close();
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0002AA90 File Offset: 0x00027290
		private void \u0001\u009E\u0004()
		{
			this.\u000F = XLStyle.\u009C\u009D\u0004((int)(this.\u001E & 127));
			this.\u000E = XLStyle.\u009C\u009D\u0004((this.\u001E & 16256) >> 7);
			this.\u0011 = (XLAlignHorzEnum)(this.\u0018 & 7);
			this.\u0012 = (XLAlignVertEnum)((this.\u0018 & 48) >> 4);
			this.\u0013 = ((this.\u0018 & 8) != 0);
			\u007F\u008F\u0004 u007F_u008F_u = ((int)this.\u0015 < this.\u0006.\u0010.Count) ? this.\u0006.\u0010[(int)this.\u0015] : this.\u0006.\u0011;
			if (u007F_u008F_u != null)
			{
				this.\u0007 = u007F_u008F_u.Font;
				this.\u0008 = XLStyle.\u009C\u009D\u0004(u007F_u008F_u.ColorIndex);
			}
			this.\u0010 = this.\u0006.\u0005[this.\u0016];
			this.\u0014 = (XLStyle.\u008B\u009E\u0004(this.\u0010, XLStyle.\u007F) < 0 && XLStyle.\u008B\u009E\u0004(this.\u0010, XLStyle.\u001F) > -1);
			if (this.IsStyleXF || this.\u001B == 0)
			{
				this.\u001B = ~this.\u001B;
			}
			this.\u001B &= 252;
			if (this.Parent == null || this.Locked)
			{
				return;
			}
			if (!this.\u009F\u009D\u0004(\u009E\u008F\u0004.\u0005) || this.BackPattern == XLPatternEnum.None)
			{
				this.BackColor = Color.Transparent;
				this.PatternColor = Color.Transparent;
			}
			if (!this.\u009F\u009D\u0004(\u009E\u008F\u0004.\u0002))
			{
				this.Font = null;
				this.ForeColor = Color.Transparent;
			}
			if (!this.\u009F\u009D\u0004(\u009E\u008F\u0004.\u0003))
			{
				this.AlignHorz = XLAlignHorzEnum.Undefined;
				this.AlignVert = XLAlignVertEnum.Undefined;
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0002AC44 File Offset: 0x00027444
		internal void \u0002\u009E\u0004(C1XLBook book)
		{
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0006, true);
			this.\u0016 = -1;
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0001, false);
			if (this.Format != null && this.Format.Length > 0)
			{
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0001, true);
				string format = this.Format;
				short num = 0;
				foreach (short num2 in book.\u0005.Keys)
				{
					num = Math.Max(num, num2);
					if (num2 >= 176 || CultureInfo.CurrentUICulture.Name.Equals("en-us"))
					{
						string text = book.\u0005[num2];
						if (text.Equals(format))
						{
							this.\u0016 = num2;
							break;
						}
					}
				}
				if (this.\u0016 < 0)
				{
					int num3 = Math.Max(176, (int)(num + 1));
					this.\u0016 = (short)num3;
					book.\u0005[this.\u0016] = format;
				}
			}
			if (this.\u0016 < 0)
			{
				this.\u0016 = 0;
			}
			this.\u0015 = -1;
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0002, false);
			if (this.Font != null || !XLStyle.\u008C\u009E\u0004(this.ForeColor))
			{
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0002, true);
				Font font = this.Font;
				Color color = this.ForeColor;
				if (font == null)
				{
					font = book.DefaultFont;
				}
				if (XLStyle.\u008C\u009E\u0004(color))
				{
					color = ((this.BackColor != Color.Transparent) ? this.BackColor : SystemColors.Window);
				}
				int num4 = (int)XLStyle.\u009D\u009D\u0004(color);
				short num5 = 0;
				while ((int)num5 < book.\u0010.Count)
				{
					\u007F\u008F\u0004 u007F_u008F_u = book.\u0010[(int)num5];
					if (u007F_u008F_u.Font.Equals(font) && u007F_u008F_u.ColorIndex == num4)
					{
						this.\u0015 = num5;
						break;
					}
					num5 += 1;
				}
				if (this.\u0015 < 0)
				{
					\u007F\u008F\u0004 item = new \u007F\u008F\u0004(font, color);
					book.\u0010.Add(item);
					this.\u0015 = (short)(book.\u0010.Count - 1);
				}
			}
			if (this.\u0015 < 0)
			{
				this.\u0015 = 0;
			}
			this.\u0018 = 32;
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, false);
			if (this.AlignHorz != XLAlignHorzEnum.Undefined || this.AlignVert != XLAlignVertEnum.Undefined || this.WordWrap)
			{
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, true);
				this.\u0018 = (this.WordWrap ? 8 : 0);
				XLAlignHorzEnum xlalignHorzEnum = (this.AlignHorz != XLAlignHorzEnum.Undefined) ? this.AlignHorz : XLAlignHorzEnum.General;
				this.\u0018 |= (byte)(xlalignHorzEnum & (XLAlignHorzEnum)7);
				XLAlignVertEnum xlalignVertEnum = (this.AlignVert != XLAlignVertEnum.Undefined) ? this.AlignVert : XLAlignVertEnum.Bottom;
				this.\u0018 |= (byte)((int)xlalignVertEnum << 4 & (XLAlignVertEnum)48);
			}
			this.\u001E = 8384;
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0005, false);
			if (!XLStyle.\u008C\u009E\u0004(this.BackColor) || !XLStyle.\u008C\u009E\u0004(this.PatternColor))
			{
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0005, true);
				int num6 = (int)XLStyle.\u009D\u009D\u0004(this.BackColor);
				int num7 = (int)XLStyle.\u009D\u009D\u0004(this.PatternColor);
				this.\u001E = (short)((num7 & 127) | (num6 << 7 & 16256));
			}
			if (this.BorderTop != XLLineStyleEnum.None && XLStyle.\u008C\u009E\u0004(this.BorderColorTop))
			{
				this.BorderColorTop = Color.Black;
			}
			if (this.BorderBottom != XLLineStyleEnum.None && XLStyle.\u008C\u009E\u0004(this.BorderColorBottom))
			{
				this.BorderColorBottom = Color.Black;
			}
			if (this.BorderLeft != XLLineStyleEnum.None && XLStyle.\u008C\u009E\u0004(this.BorderColorLeft))
			{
				this.BorderColorLeft = Color.Black;
			}
			if (this.BorderRight != XLLineStyleEnum.None && XLStyle.\u008C\u009E\u0004(this.BorderColorRight))
			{
				this.BorderColorRight = Color.Black;
			}
			if (this.Diagonal != XLDiagonalFlags.None && this.DiagonalStyle != XLLineStyleEnum.None && XLStyle.\u008C\u009E\u0004(this.DiagonalColor))
			{
				this.DiagonalColor = Color.Black;
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0002B020 File Offset: 0x00027820
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0002B028 File Offset: 0x00027828
		public XLStyle Clone()
		{
			return this.Clone(this.\u0006);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0002B038 File Offset: 0x00027838
		internal XLStyle Clone(C1XLBook book)
		{
			XLStyle xlstyle = (XLStyle)base.MemberwiseClone();
			xlstyle.\u0006 = book;
			return xlstyle;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0002B05C File Offset: 0x0002785C
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x0002B064 File Offset: 0x00027864
		public Font Font
		{
			get
			{
				return this.\u0007;
			}
			set
			{
				this.\u0007 = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0002B070 File Offset: 0x00027870
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0002B090 File Offset: 0x00027890
		public Color ForeColor
		{
			get
			{
				if (!(this.\u0008 != Color.Empty))
				{
					return SystemColors.WindowText;
				}
				return this.\u0008;
			}
			set
			{
				this.\u0008 = (XLStyle.\u008C\u009E\u0004(value) ? Color.Transparent : value);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0002B0A8 File Offset: 0x000278A8
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0002B0B0 File Offset: 0x000278B0
		public Color BackColor
		{
			get
			{
				return this.\u000E;
			}
			set
			{
				if (XLStyle.\u008C\u009E\u0004(value) || value == SystemColors.Window)
				{
					this.\u000E = Color.Transparent;
					this.BackPattern = XLPatternEnum.None;
					return;
				}
				this.\u000E = value;
				this.BackPattern = XLPatternEnum.Solid;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0002B0E8 File Offset: 0x000278E8
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x0002B0F4 File Offset: 0x000278F4
		public XLPatternEnum BackPattern
		{
			get
			{
				return (XLPatternEnum)(this.\u001D >> 26);
			}
			set
			{
				long num = (long)this.\u001D & 67108863L;
				this.\u001D = ((int)num | (int)((int)value << 26));
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0002B120 File Offset: 0x00027920
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x0002B128 File Offset: 0x00027928
		public Color PatternColor
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = (XLStyle.\u008C\u009E\u0004(value) ? Color.Transparent : value);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0002B140 File Offset: 0x00027940
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0002B158 File Offset: 0x00027958
		public string Format
		{
			get
			{
				if (this.\u0010 == null)
				{
					return string.Empty;
				}
				return this.\u0010;
			}
			set
			{
				this.\u0010 = value;
				this.\u0014 = (XLStyle.\u008B\u009E\u0004(this.\u0010, XLStyle.\u007F) < 0 && XLStyle.\u008B\u009E\u0004(this.\u0010, XLStyle.\u001F) > -1);
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0002B190 File Offset: 0x00027990
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0002B198 File Offset: 0x00027998
		public XLAlignHorzEnum AlignHorz
		{
			get
			{
				return this.\u0011;
			}
			set
			{
				this.\u0011 = value;
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, value != XLAlignHorzEnum.Undefined);
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x0002B1B0 File Offset: 0x000279B0
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0002B1B8 File Offset: 0x000279B8
		public XLAlignVertEnum AlignVert
		{
			get
			{
				return this.\u0012;
			}
			set
			{
				this.\u0012 = value;
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, value != XLAlignVertEnum.Undefined);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0002B1D0 File Offset: 0x000279D0
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x0002B1D8 File Offset: 0x000279D8
		public bool WordWrap
		{
			get
			{
				return this.\u0013;
			}
			set
			{
				this.\u0013 = value;
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, true);
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0002B1EC File Offset: 0x000279EC
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0002B1F4 File Offset: 0x000279F4
		public int Rotation
		{
			get
			{
				return (int)this.\u0019;
			}
			set
			{
				if (value < 0 || (value > 180 && value != 255))
				{
					value = 0;
				}
				this.\u0019 = (byte)value;
				this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0003, true);
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0002B220 File Offset: 0x00027A20
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x0002B230 File Offset: 0x00027A30
		public bool Locked
		{
			get
			{
				return (this.\u0017 & 1) != 0;
			}
			set
			{
				int num = (int)(this.\u0017 & -2);
				if (value)
				{
					num |= 1;
				}
				this.\u0017 = (short)num;
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0002B258 File Offset: 0x00027A58
		public void SetBorderStyle(XLLineStyleEnum style)
		{
			this.BorderLeft = style;
			this.BorderTop = style;
			this.BorderRight = style;
			this.BorderBottom = style;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0002B278 File Offset: 0x00027A78
		public void SetBorderColor(Color color)
		{
			this.BorderColorLeft = color;
			this.BorderColorTop = color;
			this.BorderColorRight = color;
			this.BorderColorBottom = color;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0002B298 File Offset: 0x00027A98
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0002B2A4 File Offset: 0x00027AA4
		public XLLineStyleEnum BorderLeft
		{
			get
			{
				return (XLLineStyleEnum)(this.\u001C & 15);
			}
			set
			{
				this.\u001C &= -16;
				this.\u001C |= (int)value;
				this.\u0016\u009E\u0004();
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0002B2CC File Offset: 0x00027ACC
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x0002B2E0 File Offset: 0x00027AE0
		public XLLineStyleEnum BorderRight
		{
			get
			{
				return (XLLineStyleEnum)((this.\u001C & 240) >> 4);
			}
			set
			{
				this.\u001C &= -241;
				this.\u001C |= (int)((int)value << 4);
				this.\u0016\u009E\u0004();
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0002B30C File Offset: 0x00027B0C
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0002B320 File Offset: 0x00027B20
		public XLLineStyleEnum BorderTop
		{
			get
			{
				return (XLLineStyleEnum)((this.\u001C & 3840) >> 8);
			}
			set
			{
				this.\u001C &= -3841;
				this.\u001C |= (int)((int)value << 8);
				this.\u0016\u009E\u0004();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0002B34C File Offset: 0x00027B4C
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0002B360 File Offset: 0x00027B60
		public XLLineStyleEnum BorderBottom
		{
			get
			{
				return (XLLineStyleEnum)((this.\u001C & 61440) >> 12);
			}
			set
			{
				this.\u001C &= -61441;
				this.\u001C |= (int)((int)value << 12);
				this.\u0016\u009E\u0004();
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0002B38C File Offset: 0x00027B8C
		private void \u0016\u009E\u0004()
		{
			bool value = true;
			if (this.BorderLeft == XLLineStyleEnum.None && this.BorderRight == XLLineStyleEnum.None && this.BorderTop == XLLineStyleEnum.None && this.BorderBottom == XLLineStyleEnum.None)
			{
				value = false;
			}
			this.\u0017\u007F\u0004(\u009E\u008F\u0004.\u0004, value);
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0002B3C8 File Offset: 0x00027BC8
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0002B3E0 File Offset: 0x00027BE0
		public Color BorderColorLeft
		{
			get
			{
				return XLStyle.\u009C\u009D\u0004((this.\u001C & 8323072) >> 16);
			}
			set
			{
				this.\u001C &= -8323073;
				if (!XLStyle.\u008C\u009E\u0004(value))
				{
					this.\u001C |= (int)XLStyle.\u009D\u009D\u0004(value) << 16;
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0002B414 File Offset: 0x00027C14
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0002B42C File Offset: 0x00027C2C
		public Color BorderColorRight
		{
			get
			{
				return XLStyle.\u009C\u009D\u0004((this.\u001C & 1065353216) >> 23);
			}
			set
			{
				this.\u001C &= -1065353217;
				if (!XLStyle.\u008C\u009E\u0004(value))
				{
					this.\u001C |= (int)XLStyle.\u009D\u009D\u0004(value) << 23;
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0002B460 File Offset: 0x00027C60
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x0002B470 File Offset: 0x00027C70
		public Color BorderColorTop
		{
			get
			{
				return XLStyle.\u009C\u009D\u0004(this.\u001D & 127);
			}
			set
			{
				this.\u001D &= -128;
				if (!XLStyle.\u008C\u009E\u0004(value))
				{
					this.\u001D |= (int)((ushort)XLStyle.\u009D\u009D\u0004(value));
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0002B4A0 File Offset: 0x00027CA0
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x0002B4B8 File Offset: 0x00027CB8
		public Color BorderColorBottom
		{
			get
			{
				return XLStyle.\u009C\u009D\u0004((this.\u001D & 16256) >> 7);
			}
			set
			{
				this.\u001D &= -16257;
				if (!XLStyle.\u008C\u009E\u0004(value))
				{
					this.\u001D |= (int)XLStyle.\u009D\u009D\u0004(value) << 7;
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0002B4EC File Offset: 0x00027CEC
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0002B500 File Offset: 0x00027D00
		public XLDiagonalFlags Diagonal
		{
			get
			{
				return (XLDiagonalFlags)(((long)this.\u001C & (long)((ulong)-1073741824)) >> 30);
			}
			set
			{
				this.\u001C &= 1073741823;
				this.\u001C |= (int)((int)value << 30);
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0002B528 File Offset: 0x00027D28
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x0002B53C File Offset: 0x00027D3C
		public XLLineStyleEnum DiagonalStyle
		{
			get
			{
				return (XLLineStyleEnum)((this.\u001D & 31457280) >> 21);
			}
			set
			{
				this.\u001D &= -31457281;
				this.\u001D |= (int)((int)value << 21);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0002B564 File Offset: 0x00027D64
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0002B57C File Offset: 0x00027D7C
		public Color DiagonalColor
		{
			get
			{
				return XLStyle.\u009C\u009D\u0004((this.\u001D & 2080768) >> 14);
			}
			set
			{
				this.\u001D &= -2080769;
				if (!XLStyle.\u008C\u009E\u0004(value))
				{
					this.\u001D |= (int)XLStyle.\u009D\u009D\u0004(value) << 14;
				}
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0002B5B0 File Offset: 0x00027DB0
		public static string FormatDotNetToXL(string fmt, Type dataType)
		{
			fmt = XLStyle.\u0087\u009E\u0004(fmt, dataType);
			if (dataType == typeof(DateTime) && fmt.IndexOf("$-") < 0)
			{
				if (XLStyle.\u0080 < 0)
				{
					try
					{
						XLStyle.\u0080 = Application.CurrentCulture.LCID;
					}
					catch
					{
						XLStyle.\u0080 = 0;
					}
				}
				if (XLStyle.\u0080 == 1041)
				{
					fmt = "[$-411]" + fmt;
				}
			}
			return fmt;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0002B630 File Offset: 0x00027E30
		public static string FormatDotNetToXL(string fmt)
		{
			return XLStyle.\u0087\u009E\u0004(fmt, null);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0002B63C File Offset: 0x00027E3C
		public static string FormatXLToDotNet(string fmt)
		{
			return XLStyle.\u0089\u009E\u0004(fmt);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002B644 File Offset: 0x00027E44
		private static string \u0087\u009E\u0004(string fmt, Type dataType)
		{
			if (fmt != null && fmt.Length != 0)
			{
				bool flag = dataType == null || dataType == typeof(object) || dataType == typeof(DateTime);
				NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
				DateTimeFormatInfo dateTimeFormat = CultureInfo.CurrentCulture.DateTimeFormat;
				int num = numberFormat.NumberDecimalDigits;
				if (fmt.StartsWith("c") || fmt.StartsWith("C"))
				{
					num = numberFormat.CurrencyDecimalDigits;
				}
				if (XLStyle.\u0084.Match(fmt).Success && int.TryParse(fmt.Substring(1), out num))
				{
					fmt = fmt.Substring(0, 1);
					flag = false;
				}
				string text = string.Empty;
				if (num > 0)
				{
					text = "." + new string('0', num);
				}
				string key;
				switch (key = fmt)
				{
				case "c":
				case "C":
					return XLStyle.\u0088\u009E\u0004(numberFormat, text);
				case "n":
				case "N":
					return string.Format("#,##0{0}", text);
				case "p":
				case "P":
					return string.Format("0{0}%", text);
				case "e":
				case "E":
					if (text.Length <= 0)
					{
						return "000000E+000";
					}
					return string.Format("0{0}E+000", text);
				case "x":
				case "X":
					return string.Empty;
				}
				string a;
				if (!flag && (a = fmt) != null)
				{
					if (a == "D" || a == "d")
					{
						return new string('0', Math.Max(1, num));
					}
					if (a == "f" || a == "F")
					{
						return string.Format("0{0}", text);
					}
					if (a == "g" || a == "G")
					{
						return string.Empty;
					}
				}
				string key2;
				if (flag && (key2 = fmt) != null)
				{
					if (\u0081\u0013\u0018.\u0080 == null)
					{
						\u0081\u0013\u0018.\u0080 = new Dictionary<string, int>(17)
						{
							{
								"D",
								0
							},
							{
								"d",
								1
							},
							{
								"t",
								2
							},
							{
								"T",
								3
							},
							{
								"f",
								4
							},
							{
								"F",
								5
							},
							{
								"g",
								6
							},
							{
								"G",
								7
							},
							{
								"m",
								8
							},
							{
								"M",
								9
							},
							{
								"r",
								10
							},
							{
								"R",
								11
							},
							{
								"s",
								12
							},
							{
								"u",
								13
							},
							{
								"U",
								14
							},
							{
								"y",
								15
							},
							{
								"Y",
								16
							}
						};
					}
					int num3;
					if (\u0081\u0013\u0018.\u0080.TryGetValue(key2, out num3))
					{
						switch (num3)
						{
						case 0:
							fmt = dateTimeFormat.LongDatePattern;
							break;
						case 1:
							fmt = dateTimeFormat.ShortDatePattern;
							break;
						case 2:
							fmt = dateTimeFormat.ShortTimePattern;
							break;
						case 3:
							fmt = dateTimeFormat.LongTimePattern;
							break;
						case 4:
							fmt = string.Format("{0} {1}", dateTimeFormat.LongDatePattern, dateTimeFormat.ShortTimePattern);
							break;
						case 5:
							fmt = string.Format("{0} {1}", dateTimeFormat.LongDatePattern, dateTimeFormat.LongTimePattern);
							break;
						case 6:
							fmt = string.Format("{0} {1}", dateTimeFormat.ShortDatePattern, dateTimeFormat.ShortTimePattern);
							break;
						case 7:
							fmt = string.Format("{0} {1}", dateTimeFormat.ShortDatePattern, dateTimeFormat.LongTimePattern);
							break;
						case 8:
						case 9:
							fmt = dateTimeFormat.MonthDayPattern;
							break;
						case 10:
						case 11:
							fmt = dateTimeFormat.RFC1123Pattern;
							break;
						case 12:
							fmt = dateTimeFormat.SortableDateTimePattern;
							break;
						case 13:
							fmt = dateTimeFormat.UniversalSortableDateTimePattern;
							break;
						case 14:
							fmt = dateTimeFormat.FullDateTimePattern;
							break;
						case 15:
						case 16:
							fmt = dateTimeFormat.YearMonthPattern;
							break;
						}
					}
				}
				if (flag)
				{
					string s = fmt.ToLower();
					if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0081) > -1)
					{
						fmt = XLStyle.\u008A\u009E\u0004(fmt, ".ff", ".00");
						fmt = XLStyle.\u008A\u009E\u0004(fmt, ".f", ".0");
						if (fmt.IndexOf('t') > -1)
						{
							fmt = XLStyle.\u008A\u009E\u0004(fmt, "h", "H");
						}
					}
					if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0082) > -1)
					{
						fmt = XLStyle.\u008A\u009E\u0004(fmt, "M", "m");
						fmt = XLStyle.\u008A\u009E\u0004(fmt, "d", "D");
						fmt = XLStyle.\u008A\u009E\u0004(fmt, "y", "Y");
					}
					fmt = XLStyle.\u008A\u009E\u0004(fmt, "tt", "AM/PM");
					fmt = XLStyle.\u008A\u009E\u0004(fmt, "t", "A/P");
					if (CultureInfo.CurrentCulture.LCID == 1041)
					{
						fmt = "[$-411]" + fmt;
					}
				}
				fmt = fmt.Replace("'", "\"");
				return fmt;
			}
			if (dataType != typeof(DateTime))
			{
				return string.Empty;
			}
			return "d";
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0002BBFC File Offset: 0x000283FC
		private static string \u0088\u009E\u0004(NumberFormatInfo nfi, string strDigits)
		{
			string text = string.Empty;
			string text2 = (nfi.CurrencyGroupSizes.Length > 0 && nfi.CurrencyGroupSizes[0] > 0) ? "#,##0" : "0";
			text2 += strDigits;
			switch (nfi.CurrencyPositivePattern)
			{
			case 1:
				text = text2 + "$;";
				break;
			case 2:
				text = "$ " + text2 + ";";
				break;
			case 3:
				text = text2 + " $;";
				break;
			default:
				text = "$" + text2 + ";";
				break;
			}
			switch (nfi.CurrencyNegativePattern)
			{
			case 1:
				text = text + "-$" + text2;
				break;
			case 2:
				text = text + "$-" + text2;
				break;
			case 3:
				text = text + "$" + text2 + "-";
				break;
			case 4:
				text = text + "(" + text2 + "$)";
				break;
			case 5:
				text = text + "-" + text2 + "$";
				break;
			case 6:
				text = text + text2 + "-$";
				break;
			case 7:
				text = text + text2 + "$-";
				break;
			case 8:
				text = text + "-" + text2 + " $";
				break;
			case 9:
				text = text + "-$ " + text2;
				break;
			case 10:
				text = text + text2 + " $-";
				break;
			case 11:
				text = text + "$ " + text2 + "-";
				break;
			case 12:
				text = text + "$ -" + text2;
				break;
			case 13:
				text = text + text2 + "- $";
				break;
			case 14:
				text = text + "($ " + text2 + ")";
				break;
			case 15:
				text = text + "(" + text2 + " $)";
				break;
			default:
				text = text + "($" + text2 + ")";
				break;
			}
			if (nfi.CurrencySymbol != "$")
			{
				text = text.Replace("$", "\"" + nfi.CurrencySymbol + "\"");
			}
			return text;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0002BE4C File Offset: 0x0002864C
		private static string \u0089\u009E\u0004(string fmt)
		{
			if (fmt == null || fmt.Length == 0)
			{
				return fmt;
			}
			fmt = XLStyle.\u0083.Replace(fmt, "'$1'");
			fmt = XLStyle.\u0086.Replace(fmt, string.Empty);
			fmt = XLStyle.\u0087.Replace(fmt, ".####");
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "*", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "\\", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "_(", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "_)", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "_-", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "_", string.Empty);
			fmt = XLStyle.\u008A\u009E\u0004(fmt, "@", string.Empty);
			string s = fmt.ToLower();
			if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0081) > -1)
			{
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "h", "H");
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "S", "s");
				fmt = XLStyle.\u008A\u009E\u0004(fmt, ".00", ".ff");
				fmt = XLStyle.\u008A\u009E\u0004(fmt, ".0", ".f");
				if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0082) > -1)
				{
					fmt = XLStyle.\u008A\u009E\u0004(fmt, ":MM", ":mm");
					fmt = XLStyle.\u008A\u009E\u0004(fmt, ":M", ":m");
				}
				else
				{
					fmt = XLStyle.\u008A\u009E\u0004(fmt, "M", "m");
				}
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "am/pm", "tt", true);
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "a/p", "t", true);
				if (fmt.IndexOf('t') > -1)
				{
					fmt = XLStyle.\u008A\u009E\u0004(fmt, "H", "h");
				}
				int num = fmt.IndexOf(';');
				if (num > -1)
				{
					fmt = fmt.Substring(0, num);
				}
			}
			if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0082) > -1)
			{
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "m", "M");
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "D", "d");
				fmt = XLStyle.\u008A\u009E\u0004(fmt, "Y", "y");
				if (XLStyle.\u008B\u009E\u0004(s, XLStyle.\u0081) > -1)
				{
					fmt = XLStyle.\u008A\u009E\u0004(fmt, ":MM", ":mm");
					fmt = XLStyle.\u008A\u009E\u0004(fmt, ":M", ":m");
				}
				int num2 = fmt.IndexOf(';');
				if (num2 > -1)
				{
					fmt = fmt.Substring(0, num2);
				}
			}
			fmt = fmt.Replace("\"", "'");
			return fmt;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0002C0BC File Offset: 0x000288BC
		internal static string \u008A\u009E\u0004(string s, string find, string replace)
		{
			return XLStyle.\u008A\u009E\u0004(s, find, replace, false);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0002C0C8 File Offset: 0x000288C8
		internal static string \u008A\u009E\u0004(string s, string find, string replace, bool ignoreCase)
		{
			if (!ignoreCase && s.IndexOf(find) < 0)
			{
				return s;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				bool flag4 = !flag && !flag2 && !flag3;
				int length = find.Length;
				if (flag4 && string.Compare(s, i, find, 0, length, ignoreCase) == 0)
				{
					i += length - 1;
					stringBuilder.Append(replace);
				}
				else
				{
					stringBuilder.Append(c);
					flag3 = (!flag3 && c == '\\');
					if (c == '\'' && !flag)
					{
						flag2 = !flag2;
					}
					if (c == '"' && !flag2)
					{
						flag = !flag;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0002C188 File Offset: 0x00028988
		internal static int \u008B\u009E\u0004(string s, params char[] chars)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				bool flag5 = !flag && !flag2 && !flag3 && !flag4;
				if (flag5)
				{
					foreach (char c2 in chars)
					{
						if (c == c2)
						{
							return i;
						}
					}
				}
				flag3 = (!flag3 && c == '\\');
				if (c == '\'' && !flag)
				{
					flag2 = !flag2;
				}
				if (c == '"' && !flag2)
				{
					flag = !flag;
				}
				if (c == '[' && !flag && !flag2)
				{
					flag4 = true;
				}
				if (c == ']' && !flag && !flag2)
				{
					flag4 = false;
				}
			}
			return -1;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0002C24C File Offset: 0x00028A4C
		private static bool \u008C\u009E\u0004(Color clr)
		{
			return clr.A == 0;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0002C258 File Offset: 0x00028A58
		internal XLStyle \u0083\u0090(XLStyle style)
		{
			return this.\u0083\u0090(style, true);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0002C264 File Offset: 0x00028A64
		internal XLStyle \u0083\u0090(XLStyle style, bool full)
		{
			if (style == null)
			{
				return this;
			}
			XLStyle xlstyle = style.Clone();
			if (xlstyle.Font == null && this.Font != null)
			{
				xlstyle.Font = this.Font;
			}
			if (full && XLStyle.\u008C\u009E\u0004(xlstyle.ForeColor) && xlstyle.ForeColor != this.ForeColor)
			{
				xlstyle.ForeColor = this.ForeColor;
			}
			if (full && XLStyle.\u008C\u009E\u0004(xlstyle.BackColor) && xlstyle.BackColor != this.BackColor)
			{
				xlstyle.BackColor = this.BackColor;
			}
			if (full && xlstyle.Format == string.Empty && xlstyle.Format != this.Format)
			{
				xlstyle.Format = this.Format;
			}
			if (full && xlstyle.AlignHorz == XLAlignHorzEnum.Undefined && xlstyle.AlignHorz != this.AlignHorz)
			{
				xlstyle.AlignHorz = this.AlignHorz;
			}
			if (full && xlstyle.AlignVert == XLAlignVertEnum.Undefined && xlstyle.AlignVert != this.AlignVert)
			{
				xlstyle.AlignVert = this.AlignVert;
			}
			if (full && !xlstyle.WordWrap && xlstyle.WordWrap != this.WordWrap)
			{
				xlstyle.WordWrap = true;
			}
			if (full && xlstyle.Rotation == 0 && xlstyle.Rotation != this.Rotation)
			{
				xlstyle.Rotation = this.Rotation;
			}
			if (xlstyle.BorderLeft == XLLineStyleEnum.None && xlstyle.BorderLeft != this.BorderLeft)
			{
				xlstyle.BorderLeft = this.BorderLeft;
			}
			if (xlstyle.BorderTop == XLLineStyleEnum.None && xlstyle.BorderTop != this.BorderTop)
			{
				xlstyle.BorderTop = this.BorderTop;
			}
			if (xlstyle.BorderRight == XLLineStyleEnum.None && xlstyle.BorderRight != this.BorderRight)
			{
				xlstyle.BorderRight = this.BorderRight;
			}
			if (xlstyle.BorderBottom == XLLineStyleEnum.None && xlstyle.BorderBottom != this.BorderBottom)
			{
				xlstyle.BorderBottom = this.BorderBottom;
			}
			if (XLStyle.\u008C\u009E\u0004(xlstyle.BorderColorLeft) && xlstyle.BorderColorLeft != this.BorderColorLeft)
			{
				xlstyle.BorderColorLeft = this.BorderColorLeft;
			}
			if (XLStyle.\u008C\u009E\u0004(xlstyle.BorderColorTop) && xlstyle.BorderColorTop != this.BorderColorTop)
			{
				xlstyle.BorderColorTop = this.BorderColorTop;
			}
			if (XLStyle.\u008C\u009E\u0004(xlstyle.BorderColorRight) && xlstyle.BorderColorRight != this.BorderColorRight)
			{
				xlstyle.BorderColorRight = this.BorderColorRight;
			}
			if (XLStyle.\u008C\u009E\u0004(xlstyle.BorderColorBottom) && xlstyle.BorderColorBottom != this.BorderColorBottom)
			{
				xlstyle.BorderColorBottom = this.BorderColorBottom;
			}
			if (full && xlstyle.Diagonal == XLDiagonalFlags.None && xlstyle.Diagonal != this.Diagonal)
			{
				xlstyle.Diagonal = this.Diagonal;
			}
			if (full && xlstyle.DiagonalStyle == XLLineStyleEnum.None && xlstyle.DiagonalStyle != this.DiagonalStyle)
			{
				xlstyle.DiagonalStyle = this.DiagonalStyle;
			}
			if (full && XLStyle.\u008C\u009E\u0004(xlstyle.DiagonalColor) && xlstyle.DiagonalColor != this.DiagonalColor)
			{
				xlstyle.DiagonalColor = this.DiagonalColor;
			}
			if (full && xlstyle.BackPattern == XLPatternEnum.None && xlstyle.BackPattern != this.BackPattern)
			{
				xlstyle.BackPattern = this.BackPattern;
			}
			if (full && XLStyle.\u008C\u009E\u0004(xlstyle.PatternColor) && xlstyle.PatternColor != this.PatternColor)
			{
				xlstyle.PatternColor = this.PatternColor;
			}
			if (full && !xlstyle.Locked && xlstyle.Locked != this.Locked)
			{
				xlstyle.Locked = true;
			}
			return xlstyle;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0002C5E4 File Offset: 0x00028DE4
		public override bool Equals(object obj)
		{
			XLStyle xlstyle = obj as XLStyle;
			return xlstyle != null && (xlstyle.Font != null || this.Font == null) && (xlstyle.Font == null || this.Font != null) && (xlstyle.Font == null || xlstyle.Font.Equals(this.Font)) && !(xlstyle.ForeColor != this.ForeColor) && !(xlstyle.BackColor != this.BackColor) && !(xlstyle.Format != this.Format) && xlstyle.AlignHorz == this.AlignHorz && xlstyle.AlignVert == this.AlignVert && xlstyle.WordWrap == this.WordWrap && xlstyle.Rotation == this.Rotation && xlstyle.BorderLeft == this.BorderLeft && xlstyle.BorderTop == this.BorderTop && xlstyle.BorderRight == this.BorderRight && xlstyle.BorderBottom == this.BorderBottom && !(xlstyle.BorderColorLeft != this.BorderColorLeft) && !(xlstyle.BorderColorTop != this.BorderColorTop) && !(xlstyle.BorderColorRight != this.BorderColorRight) && !(xlstyle.BorderColorBottom != this.BorderColorBottom) && xlstyle.Diagonal == this.Diagonal && xlstyle.DiagonalStyle == this.DiagonalStyle && !(xlstyle.DiagonalColor != this.DiagonalColor) && xlstyle.BackPattern == this.BackPattern && !(xlstyle.PatternColor != this.PatternColor) && xlstyle.Locked == this.Locked;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0002C7BC File Offset: 0x00028FBC
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040003E0 RID: 992
		private const int \u0001 = 64;

		// Token: 0x040003E1 RID: 993
		private const int \u0002 = 65;

		// Token: 0x040003E2 RID: 994
		private const int \u0003 = 80;

		// Token: 0x040003E3 RID: 995
		private const int \u0004 = 32767;

		// Token: 0x040003E4 RID: 996
		private static int[] \u0005 = new int[]
		{
			0,
			16777215,
			255,
			65280,
			16711680,
			65535,
			16711935,
			16776960,
			0,
			16777215,
			255,
			65280,
			16711680,
			65535,
			16711935,
			16776960,
			132,
			34304,
			8650752,
			34436,
			8650884,
			8685056,
			13027270,
			8685188,
			16752284,
			6498460,
			13565951,
			16777166,
			6488163,
			8685311,
			13525248,
			16764878,
			8650752,
			16711935,
			65535,
			16776960,
			8650884,
			132,
			8685056,
			16711680,
			16764672,
			16777166,
			13565902,
			10289151,
			16764828,
			13541119,
			16752334,
			10276863,
			16736561,
			13553457,
			53148,
			53247,
			40703,
			25087,
			10248547,
			9737876,
			6498304,
			6528561,
			10240,
			10289,
			75932,
			6498460,
			10233905,
			3221553,
			16777215,
			16777215,
			0,
			14609903,
			0,
			16777215,
			10070188,
			12937777,
			0,
			13160660,
			0,
			16777215,
			0,
			0,
			16777215,
			0
		};

		// Token: 0x040003E5 RID: 997
		private C1XLBook \u0006;

		// Token: 0x040003E6 RID: 998
		private Font \u0007;

		// Token: 0x040003E7 RID: 999
		private Color \u0008;

		// Token: 0x040003E8 RID: 1000
		private Color \u000E;

		// Token: 0x040003E9 RID: 1001
		private Color \u000F;

		// Token: 0x040003EA RID: 1002
		private string \u0010;

		// Token: 0x040003EB RID: 1003
		private XLAlignHorzEnum \u0011;

		// Token: 0x040003EC RID: 1004
		private XLAlignVertEnum \u0012;

		// Token: 0x040003ED RID: 1005
		private bool \u0013;

		// Token: 0x040003EE RID: 1006
		internal bool \u0014;

		// Token: 0x040003EF RID: 1007
		internal short \u0015;

		// Token: 0x040003F0 RID: 1008
		internal short \u0016;

		// Token: 0x040003F1 RID: 1009
		internal short \u0017;

		// Token: 0x040003F2 RID: 1010
		internal byte \u0018;

		// Token: 0x040003F3 RID: 1011
		internal byte \u0019;

		// Token: 0x040003F4 RID: 1012
		internal byte \u001A;

		// Token: 0x040003F5 RID: 1013
		internal byte \u001B;

		// Token: 0x040003F6 RID: 1014
		internal int \u001C;

		// Token: 0x040003F7 RID: 1015
		internal int \u001D;

		// Token: 0x040003F8 RID: 1016
		internal short \u001E;

		// Token: 0x040003F9 RID: 1017
		private static char[] \u001F = new char[]
		{
			'd',
			'm',
			'y',
			's',
			'D',
			'M',
			'Y',
			'S'
		};

		// Token: 0x040003FA RID: 1018
		private static char[] \u007F = new char[]
		{
			'0',
			'#'
		};

		// Token: 0x040003FB RID: 1019
		private static int \u0080 = -1;

		// Token: 0x040003FC RID: 1020
		private static char[] \u0081 = new char[]
		{
			's',
			'a',
			':'
		};

		// Token: 0x040003FD RID: 1021
		private static char[] \u0082 = new char[]
		{
			'd',
			'y',
			'/'
		};

		// Token: 0x040003FE RID: 1022
		private static Regex \u0083 = new Regex("\\[\\$([^\\-\\]]+)[^\\]]*\\]", RegexOptions.Compiled);

		// Token: 0x040003FF RID: 1023
		private static Regex \u0084 = new Regex("^[A-Za-z][0-9]+$", RegexOptions.Compiled);

		// Token: 0x04000400 RID: 1024
		private static Regex \u0086 = new Regex("\\[[^\\]]*\\]", RegexOptions.Compiled);

		// Token: 0x04000401 RID: 1025
		private static Regex \u0087 = new Regex(" \\?+/[0-9\\?]+$", RegexOptions.Compiled);
	}
}
