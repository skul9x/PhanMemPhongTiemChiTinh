using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000018 RID: 24
	public abstract class XLShape : ICloneable
	{
		// Token: 0x06000119 RID: 281 RVA: 0x0000BA54 File Offset: 0x00008254
		internal XLShape()
		{
			this.\u001D = (\u001B\u008F\u0004.\u0001 | \u001B\u008F\u0004.\u0002 | \u001B\u008F\u0004.\u0003 | \u001B\u008F\u0004.\u0004);
			this.AnchorType = \u0017\u008F\u0004.\u0001;
			this.\u0014 = Color.Transparent;
			this.\u0015 = Color.Transparent;
			this.\u0018 = Color.Black;
			this.\u0011 = Color.Black;
			this.\u0016 = 65536;
			this.\u001E = -1L;
			this.\u0002 = -1;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000BAC0 File Offset: 0x000082C0
		internal XLShape(XLSheet sheet) : this()
		{
			this.\u0001 = sheet;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000BAD0 File Offset: 0x000082D0
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000BAD8 File Offset: 0x000082D8
		public XLShape Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000BAE4 File Offset: 0x000082E4
		internal virtual XLShape Clone(XLSheet sheet)
		{
			XLShape xlshape = (XLShape)base.MemberwiseClone();
			xlshape.\u0001 = sheet;
			return xlshape;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600011E RID: 286
		public abstract bool IsEmpty { get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000BB08 File Offset: 0x00008308
		public int Id
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000BB10 File Offset: 0x00008310
		public int Row
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000BB18 File Offset: 0x00008318
		public int Column
		{
			get
			{
				return this.\u0004;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000BB20 File Offset: 0x00008320
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000BB28 File Offset: 0x00008328
		public C1XLBook Workbook
		{
			get
			{
				if (this.\u0001 == null)
				{
					return null;
				}
				return this.\u0001.Book;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000BB40 File Offset: 0x00008340
		// (set) Token: 0x06000125 RID: 293 RVA: 0x0000BBDC File Offset: 0x000083DC
		public Rectangle Rectangle
		{
			get
			{
				Point point = new Point(Math.Min(this.\u0005.X, this.\u0006.X), Math.Min(this.\u0005.Y, this.\u0006.Y));
				int height = Math.Abs(this.\u0005.Y - this.\u0006.Y);
				int width = Math.Abs(this.\u0005.X - this.\u0006.X);
				return new Rectangle(point.X, point.Y, width, height);
			}
			set
			{
				if (value != this.Rectangle)
				{
					this.\u0005 = value.Location;
					this.\u0006 = new Point(value.Right, value.Bottom);
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000BC14 File Offset: 0x00008414
		// (set) Token: 0x06000127 RID: 295 RVA: 0x0000BC1C File Offset: 0x0000841C
		public float Rotation
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000BC28 File Offset: 0x00008428
		// (set) Token: 0x06000129 RID: 297 RVA: 0x0000BC30 File Offset: 0x00008430
		public float LineWidth
		{
			get
			{
				return this.\u0010;
			}
			set
			{
				this.\u0010 = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012A RID: 298 RVA: 0x0000BC3C File Offset: 0x0000843C
		// (set) Token: 0x0600012B RID: 299 RVA: 0x0000BC44 File Offset: 0x00008444
		public Color LineColor
		{
			get
			{
				return this.\u0011;
			}
			set
			{
				this.\u0011 = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000BC50 File Offset: 0x00008450
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000BC58 File Offset: 0x00008458
		public XLShapeLineStyleEnum LineStyle
		{
			get
			{
				return this.\u0012;
			}
			set
			{
				this.\u0012 = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000BC64 File Offset: 0x00008464
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000BC6C File Offset: 0x0000846C
		public XLShapeDashedLineStyleEnum DashedLineStyle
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000BC78 File Offset: 0x00008478
		// (set) Token: 0x06000131 RID: 305 RVA: 0x0000BC80 File Offset: 0x00008480
		internal Color ForeColor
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000BC8C File Offset: 0x0000848C
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000BC94 File Offset: 0x00008494
		internal Color ShadowColor
		{
			get
			{
				return this.\u0018;
			}
			set
			{
				this.\u0018 = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000BCA0 File Offset: 0x000084A0
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000BCA8 File Offset: 0x000084A8
		internal Color FillColor
		{
			get
			{
				return this.\u0015;
			}
			set
			{
				this.\u0017 = ((value != Color.Transparent) ? 1114128 : 0);
				this.\u0015 = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000BCCC File Offset: 0x000084CC
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0000BCD4 File Offset: 0x000084D4
		internal int FillOpacity
		{
			get
			{
				return this.\u0016;
			}
			set
			{
				this.\u0016 = Math.Max(0, Math.Min(value, 65536));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0000BCF0 File Offset: 0x000084F0
		// (set) Token: 0x06000139 RID: 313 RVA: 0x0000BD08 File Offset: 0x00008508
		public string Hyperlink
		{
			get
			{
				if (this.\u000E == null)
				{
					return string.Empty;
				}
				return this.\u000E;
			}
			set
			{
				this.\u000E = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0000BD14 File Offset: 0x00008514
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0000BD1C File Offset: 0x0000851C
		internal object Tag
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0000BD28 File Offset: 0x00008528
		// (set) Token: 0x0600013D RID: 317 RVA: 0x0000BD30 File Offset: 0x00008530
		internal Point StartPoint
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0000BD3C File Offset: 0x0000853C
		// (set) Token: 0x0600013F RID: 319 RVA: 0x0000BD44 File Offset: 0x00008544
		internal Point EndPoint
		{
			get
			{
				return this.\u0006;
			}
			set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0000BD50 File Offset: 0x00008550
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0000BD58 File Offset: 0x00008558
		internal virtual \u0017\u008F\u0004 AnchorType { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000142 RID: 322
		internal abstract \u0018\u008F\u0004 ShapeType { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000143 RID: 323
		internal abstract bool IsClientTextbox { get; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000BD64 File Offset: 0x00008564
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000BD7C File Offset: 0x0000857C
		internal string Name
		{
			get
			{
				if (this.\u0019 == null)
				{
					return string.Empty;
				}
				return this.\u0019;
			}
			set
			{
				this.\u0019 = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000BD88 File Offset: 0x00008588
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000BDA0 File Offset: 0x000085A0
		internal string Description
		{
			get
			{
				if (this.\u001A == null)
				{
					return string.Empty;
				}
				return this.\u001A;
			}
			set
			{
				this.\u001A = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000BDAC File Offset: 0x000085AC
		// (set) Token: 0x06000149 RID: 329 RVA: 0x0000BDB4 File Offset: 0x000085B4
		internal \u0016\u008F\u0004 Options
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000BDC0 File Offset: 0x000085C0
		// (set) Token: 0x0600014B RID: 331 RVA: 0x0000BDC8 File Offset: 0x000085C8
		internal \u008B\u008F\u0004 LinkRecord
		{
			get
			{
				return this.\u001B;
			}
			set
			{
				this.\u001B = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000BDD4 File Offset: 0x000085D4
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000BDDC File Offset: 0x000085DC
		internal byte[] ChildAnchorData
		{
			get
			{
				return this.\u001C;
			}
			set
			{
				this.\u001C = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000BDE8 File Offset: 0x000085E8
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000BDF0 File Offset: 0x000085F0
		internal \u001B\u008F\u0004 ObjectOptionFlags
		{
			get
			{
				return this.\u001D;
			}
			set
			{
				this.\u001D = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000150 RID: 336 RVA: 0x0000BDFC File Offset: 0x000085FC
		// (set) Token: 0x06000151 RID: 337 RVA: 0x0000BE64 File Offset: 0x00008664
		internal long ObjectOptionExFlags
		{
			get
			{
				if (this.\u001E != -1L)
				{
					return this.\u001E;
				}
				\u0018\u008F\u0004 u0018_u008F_u = this.ShapeType;
				switch (u0018_u008F_u)
				{
				case \u0018\u008F\u0004.\u0002:
				case \u0018\u008F\u0004.\u0003:
					break;
				default:
					if (u0018_u008F_u == \u0018\u008F\u0004.\u0017\u0002)
					{
						return 19860828L;
					}
					if (u0018_u008F_u != \u0018\u008F\u0004.\u0081\u0004)
					{
						return 19859168L;
					}
					break;
				}
				if (this.AnchorType == \u0017\u008F\u0004.\u0003)
				{
					return 0L;
				}
				return 96906900442913604L;
			}
			set
			{
				this.\u001E = value;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000BE70 File Offset: 0x00008670
		protected internal virtual IDictionary ParseProperties(IDictionary properties)
		{
			Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>();
			foreach (object obj in properties.Keys)
			{
				ushort num = (ushort)obj;
				int num2 = (int)properties[num];
				int num3 = (int)(num & 16383);
				if (num3 <= 387)
				{
					if (num3 == 4)
					{
						this.\u0008 = (float)num2 / 65536f;
						continue;
					}
					switch (num3)
					{
					case 385:
						this.\u0014 = XLStyle.\u009C\u009D\u0004(num2 & 65535);
						continue;
					case 386:
						this.FillOpacity = (num2 & 65535);
						continue;
					case 387:
						this.\u0015 = XLStyle.\u009C\u009D\u0004(num2 & 65535);
						continue;
					}
				}
				else
				{
					switch (num3)
					{
					case 447:
						this.\u0017 = num2;
						continue;
					case 448:
						this.\u0011 = XLStyle.\u009C\u009D\u0004(num2 & 65535);
						continue;
					default:
						switch (num3)
						{
						case 459:
							this.\u0010 = (float)num2 / 635f;
							continue;
						case 461:
							this.\u0012 = (XLShapeLineStyleEnum)num2;
							continue;
						case 462:
							this.\u0013 = (XLShapeDashedLineStyleEnum)num2;
							continue;
						}
						break;
					}
				}
				dictionary.Add(num, num2);
			}
			return dictionary;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000BFEC File Offset: 0x000087EC
		protected internal virtual void CreateProperties(IDictionary properties)
		{
			if (this.\u0008 != 0f)
			{
				properties.Add(4, (int)Math.Round((double)(this.\u0008 * 65536f), 0));
			}
			if (this.\u0014 != Color.Transparent)
			{
				int num = (int)XLStyle.\u009D\u009D\u0004(this.\u0014);
				properties.Add(385, num | 134217728);
			}
			if (this.\u0016 != 65536)
			{
				XLStyle.\u009D\u009D\u0004(this.\u0015);
				properties.Add(386, this.\u0016);
			}
			if (this.\u0015 != Color.Transparent)
			{
				int num2 = (int)XLStyle.\u009D\u009D\u0004(this.\u0015);
				properties.Add(387, num2 | 134217728);
			}
			if (this.\u0017 != 0)
			{
				properties.Add(447, this.\u0017);
			}
			if (this.\u0011 != Color.Black)
			{
				int num3 = (int)XLStyle.\u009D\u009D\u0004(this.\u0011);
				properties.Add(448, num3 | 134217728);
			}
			if (this.\u0010 > 0f)
			{
				properties.Add(459, (int)Math.Round((double)(this.\u0010 * 635f), 0));
			}
			if (this.\u0010 > 0f && this.\u0012 != XLShapeLineStyleEnum.Simple)
			{
				properties.Add(461, (int)this.\u0012);
			}
			if (this.\u0010 > 0f)
			{
				properties.Add(462, (int)this.\u0013);
			}
		}

		// Token: 0x040000F0 RID: 240
		internal XLSheet \u0001;

		// Token: 0x040000F1 RID: 241
		internal int \u0002;

		// Token: 0x040000F2 RID: 242
		internal int \u0003;

		// Token: 0x040000F3 RID: 243
		internal int \u0004;

		// Token: 0x040000F4 RID: 244
		private Point \u0005;

		// Token: 0x040000F5 RID: 245
		private Point \u0006;

		// Token: 0x040000F6 RID: 246
		private object \u0007;

		// Token: 0x040000F7 RID: 247
		private float \u0008;

		// Token: 0x040000F8 RID: 248
		private string \u000E;

		// Token: 0x040000F9 RID: 249
		private \u0016\u008F\u0004 \u000F;

		// Token: 0x040000FA RID: 250
		private float \u0010;

		// Token: 0x040000FB RID: 251
		private Color \u0011;

		// Token: 0x040000FC RID: 252
		private XLShapeLineStyleEnum \u0012;

		// Token: 0x040000FD RID: 253
		private XLShapeDashedLineStyleEnum \u0013;

		// Token: 0x040000FE RID: 254
		private Color \u0014;

		// Token: 0x040000FF RID: 255
		private Color \u0015;

		// Token: 0x04000100 RID: 256
		private int \u0016;

		// Token: 0x04000101 RID: 257
		private int \u0017;

		// Token: 0x04000102 RID: 258
		private Color \u0018;

		// Token: 0x04000103 RID: 259
		private string \u0019;

		// Token: 0x04000104 RID: 260
		private string \u001A;

		// Token: 0x04000105 RID: 261
		private \u008B\u008F\u0004 \u001B;

		// Token: 0x04000106 RID: 262
		private byte[] \u001C;

		// Token: 0x04000107 RID: 263
		private \u001B\u008F\u0004 \u001D;

		// Token: 0x04000108 RID: 264
		private long \u001E;

		// Token: 0x04000109 RID: 265
		[CompilerGenerated]
		private \u0017\u008F\u0004 \u001F;
	}
}
