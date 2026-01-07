using System;
using System.Collections;
using System.Diagnostics;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000010 RID: 16
	public class Border : i00026f, i000273
	{
		// Token: 0x0600003E RID: 62 RVA: 0x000026F4 File Offset: 0x000008F4
		internal Border()
		{
			this.ClearFormatting();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002704 File Offset: 0x00000904
		internal Border(LineStyle lineStyle, int rawLineWidth, Color color)
		{
			this.f00072e = lineStyle;
			this.f001539 = rawLineWidth;
			this.f000105 = color;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002724 File Offset: 0x00000924
		internal Border(i000274 parent, int key)
		{
			this.f000a4c = parent;
			this.f000924 = key;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000273C File Offset: 0x0000093C
		static Border()
		{
			Border.f00153c = new Hashtable();
			Border.f00153c.Add(LineStyle.Dot, new float[]
			{
				1f,
				1f
			});
			Border.f00153c.Add(LineStyle.DashSmallGap, new float[]
			{
				4f,
				1f
			});
			Border.f00153c.Add(LineStyle.DashLargeGap, new float[]
			{
				4f,
				4f
			});
			Border.f00153c.Add(LineStyle.DotDash, new float[]
			{
				7f,
				3f,
				3f,
				3f
			});
			Border.f00153c.Add(LineStyle.DotDotDash, new float[]
			{
				6f,
				2f,
				2f,
				2f,
				2f,
				2f
			});
			Border.f00153d = new Hashtable();
			Border.f00153d.Add(LineStyle.Dot, 2f);
			Border.f00153d.Add(LineStyle.DashSmallGap, 5f);
			Border.f00153d.Add(LineStyle.DashLargeGap, 8f);
			Border.f00153d.Add(LineStyle.DotDash, 16f);
			Border.f00153d.Add(LineStyle.DotDotDash, 16f);
			Border.f00153e = new Hashtable();
			Border.f00153e.Add(LineStyle.Double, new float[]
			{
				1f,
				1f,
				1f
			});
			Border.f00153e.Add(LineStyle.Triple, new float[]
			{
				1f,
				1f,
				1f,
				1f,
				1f
			});
			Border.f00153e.Add(LineStyle.ThinThickSmallGap, new float[]
			{
				1f,
				-0.75f,
				-0.75f
			});
			Border.f00153e.Add(LineStyle.ThickThinSmallGap, new float[]
			{
				-0.75f,
				-0.75f,
				1f
			});
			Border.f00153e.Add(LineStyle.ThinThickMediumGap, new float[]
			{
				1f,
				0.5f,
				0.5f
			});
			Border.f00153e.Add(LineStyle.ThickThinMediumGap, new float[]
			{
				0.5f,
				0.5f,
				1f
			});
			Border.f00153e.Add(LineStyle.ThinThickLargeGap, new float[]
			{
				-1.5f,
				1f,
				-0.75f
			});
			Border.f00153e.Add(LineStyle.ThickThinLargeGap, new float[]
			{
				-0.75f,
				1f,
				-1.5f
			});
			Border.f00153e.Add(LineStyle.ThinThickThinSmallGap, new float[]
			{
				-0.75f,
				-0.75f,
				1f,
				-0.75f,
				-0.75f
			});
			Border.f00153e.Add(LineStyle.ThinThickThinMediumGap, new float[]
			{
				0.5f,
				0.5f,
				1f,
				0.5f,
				0.5f
			});
			Border.f00153e.Add(LineStyle.ThinThickThinLargeGap, new float[]
			{
				-0.75f,
				1f,
				-1.5f,
				1f,
				-0.75f
			});
			Border.f00153e.Add(LineStyle.Emboss3D, new float[]
			{
				0.25f,
				0f,
				1f,
				0f,
				0.25f
			});
			Border.f00153e.Add(LineStyle.Engrave3D, new float[]
			{
				0.25f,
				0f,
				1f,
				0f,
				0.25f
			});
			Border.f00153f = new Hashtable();
			Border.f00153f.Add(LineStyle.ThinThickSmallGap, LineStyle.ThickThinSmallGap);
			Border.f00153f.Add(LineStyle.ThinThickMediumGap, LineStyle.ThickThinMediumGap);
			Border.f00153f.Add(LineStyle.ThinThickLargeGap, LineStyle.ThickThinLargeGap);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002ABC File Offset: 0x00000CBC
		public void ClearFormatting()
		{
			this.f000a4c = null;
			this.f00072e = LineStyle.None;
			this.f001539 = 0;
			this.f000105 = c00019b.f00009e;
			this.f00153a = 0;
			this.f0000fe = false;
			this.f00153b = false;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002AF4 File Offset: 0x00000CF4
		bool i000273.Equals(i000273 p0)
		{
			return this.Equals((Border)p0);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002B04 File Offset: 0x00000D04
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002B20 File Offset: 0x00000D20
		public LineStyle LineStyle
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f00072e;
				}
				return this.p0002ce.LineStyle;
			}
			set
			{
				this.m000bd0();
				this.f00072e = value;
				if (value == LineStyle.None)
				{
					this.LineWidth = 0.0;
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002B44 File Offset: 0x00000D44
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002B78 File Offset: 0x00000D78
		public double LineWidth
		{
			get
			{
				if (this.p0002cc)
				{
					return this.p0002ce.LineWidth;
				}
				if (!this.p0002c4)
				{
					return c00026e.m000805(this.f001539);
				}
				return (double)this.f001539;
			}
			set
			{
				this.m000bc9(value, true);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002B84 File Offset: 0x00000D84
		internal double p0002c3
		{
			get
			{
				double lineWidth = this.LineWidth;
				if (lineWidth != 0.0)
				{
					return lineWidth;
				}
				if (!this.IsVisible)
				{
					return 0.0;
				}
				return 0.25;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002BC4 File Offset: 0x00000DC4
		internal bool p0002c4
		{
			get
			{
				return this.LineStyle >= (LineStyle)64;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public bool IsVisible
		{
			get
			{
				return this.LineStyle != LineStyle.None;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002BE4 File Offset: 0x00000DE4
		internal static bool m000bc7(LineStyle p0, float p1)
		{
			return p0 != LineStyle.None && p1 > 0f;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002BF4 File Offset: 0x00000DF4
		internal float p0000e6
		{
			get
			{
				return Border.m000bd5(this.LineStyle, (float)this.p0002c3);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002C08 File Offset: 0x00000E08
		internal float p0002c5
		{
			get
			{
				if (this.IsVisible)
				{
					float num = this.p0000e6;
					if (this.Shadow)
					{
						num *= 2f;
					}
					return num + (float)this.DistanceFromText;
				}
				return 0f;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002C48 File Offset: 0x00000E48
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002C64 File Offset: 0x00000E64
		public Color Color
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f000105;
				}
				return this.p0002ce.Color;
			}
			set
			{
				this.m000bd0();
				this.f000105 = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002C74 File Offset: 0x00000E74
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002C94 File Offset: 0x00000E94
		public double DistanceFromText
		{
			get
			{
				if (!this.p0002cc)
				{
					return (double)this.f00153a;
				}
				return this.p0002ce.DistanceFromText;
			}
			set
			{
				this.m000bcb(value, true);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002CBC File Offset: 0x00000EBC
		public bool Shadow
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f0000fe;
				}
				return this.p0002ce.Shadow;
			}
			set
			{
				this.m000bd0();
				this.f0000fe = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002CCC File Offset: 0x00000ECC
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002CE8 File Offset: 0x00000EE8
		internal bool p0002c6
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f00153b;
				}
				return this.p0002ce.p0002c6;
			}
			set
			{
				this.m000bd0();
				this.f00153b = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002CF8 File Offset: 0x00000EF8
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002D00 File Offset: 0x00000F00
		internal string p0002c7
		{
			get
			{
				return this.f000106;
			}
			set
			{
				this.f000106 = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002D14 File Offset: 0x00000F14
		internal string p0002c8
		{
			get
			{
				return this.f000107;
			}
			set
			{
				this.f000107 = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002D20 File Offset: 0x00000F20
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002D28 File Offset: 0x00000F28
		internal string p0002c9
		{
			get
			{
				return this.f000108;
			}
			set
			{
				this.f000108 = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002D34 File Offset: 0x00000F34
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002D3C File Offset: 0x00000F3C
		internal int p0002ca
		{
			get
			{
				return this.f001539;
			}
			set
			{
				this.f001539 = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002D50 File Offset: 0x00000F50
		internal int p0002cb
		{
			get
			{
				return this.f00153a;
			}
			set
			{
				this.f00153a = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002D5C File Offset: 0x00000F5C
		internal bool p0002cc
		{
			get
			{
				return this.f000a4c != null;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002D6C File Offset: 0x00000F6C
		internal int p0002cd
		{
			get
			{
				float[] array = (float[])Border.f00153e[this.LineStyle];
				if (array != null)
				{
					return array.Length;
				}
				return 1;
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002D9C File Offset: 0x00000F9C
		internal void m000bc8(double p0)
		{
			this.m000bc9(p0, false);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002DA8 File Offset: 0x00000FA8
		private void m000bc9(double p0, bool p1)
		{
			if (p0 < 0.0)
			{
				if (p1)
				{
					throw new ArgumentOutOfRangeException("lineWidth");
				}
				p0 = 0.0;
			}
			else if (p0 > 31.0)
			{
				if (p1)
				{
					throw new ArgumentOutOfRangeException("lineWidth");
				}
				p0 = 31.0;
			}
			this.m000bd0();
			if (!this.p0002c4)
			{
				this.p0002ca = c00026e.m000804(p0);
			}
			else
			{
				this.p0002ca = (int)p0;
			}
			if (p0 > 0.0 && this.LineStyle == LineStyle.None)
			{
				this.LineStyle = LineStyle.Single;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002E40 File Offset: 0x00001040
		internal void m000bca(double p0)
		{
			this.m000bcb(p0, false);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002E4C File Offset: 0x0000104C
		private void m000bcb(double p0, bool p1)
		{
			if (p0 < 0.0)
			{
				if (p1)
				{
					throw new ArgumentOutOfRangeException("distanceFromText");
				}
				p0 = 0.0;
			}
			else if (p0 > 31.0)
			{
				if (p1)
				{
					throw new ArgumentOutOfRangeException("distanceFromText");
				}
				p0 = 31.0;
			}
			this.m000bd0();
			this.p0002cb = (int)p0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002EB4 File Offset: 0x000010B4
		internal bool Equals(Border rhs)
		{
			return this.LineStyle == rhs.LineStyle && this.LineWidth == rhs.LineWidth && this.Color == rhs.Color && this.DistanceFromText == rhs.DistanceFromText && this.p0002c6 == rhs.p0002c6 && this.Shadow == rhs.Shadow;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002F1C File Offset: 0x0000111C
		internal bool m000bcc(Border p0)
		{
			return this.IsVisible && this.Equals(p0);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002F30 File Offset: 0x00001130
		internal bool m000bcd(Border p0)
		{
			return Border.m000bce(this.LineStyle, p0.LineStyle);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002F44 File Offset: 0x00001144
		internal static bool m000bce(LineStyle p0, LineStyle p1)
		{
			return (Border.f00153f.ContainsKey(p0) && (LineStyle)Border.f00153f[p0] == p1) || (Border.f00153f.ContainsKey(p1) && (LineStyle)Border.f00153f[p1] == p0);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002FAC File Offset: 0x000011AC
		internal bool m000bcf(Border p0, out bool p1)
		{
			if (!this.IsVisible || this.p0002cd == 1)
			{
				p1 = false;
				return false;
			}
			p1 = this.m000bcd(p0);
			return (this.LineStyle == p0.LineStyle || p1) && this.LineWidth == p0.LineWidth && this.p0002c6 == p0.p0002c6;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003008 File Offset: 0x00001208
		private Border p0002ce
		{
			get
			{
				return (Border)this.f000a4c.m000819(this.f000924);
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003020 File Offset: 0x00001220
		bool i00026f.m000813()
		{
			return this.p0002cc;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003028 File Offset: 0x00001228
		internal Border m0000f3()
		{
			if (this.p0002cc)
			{
				throw new InvalidOperationException(string.Intern("Cannot clone an inherited attribute."));
			}
			return (Border)base.MemberwiseClone();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003050 File Offset: 0x00001250
		i00026f i00026f.m0000f3()
		{
			return this.m0000f3();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003058 File Offset: 0x00001258
		private void m000bd0()
		{
			if (this.p0002cc)
			{
				this.m000b7f(this.p0002ce);
				this.f000a4c = null;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003078 File Offset: 0x00001278
		private void m000b7f(Border p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("src");
			}
			this.f000a4c = p0.f000a4c;
			this.f000924 = p0.f000924;
			this.f00072e = p0.LineStyle;
			this.f001539 = p0.p0002ca;
			this.f000105 = p0.Color;
			this.f00153a = p0.p0002cb;
			this.f0000fe = p0.Shadow;
			this.f00153b = p0.p0002c6;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000030F4 File Offset: 0x000012F4
		internal static float[] m000bd1(LineStyle p0, float p1)
		{
			float[] array = (float[])Border.f00153c[p0];
			if (array == null)
			{
				return null;
			}
			array = (float[])array.Clone();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] *= p1;
			}
			return array;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003144 File Offset: 0x00001344
		internal static float m000bd2(LineStyle p0, float p1)
		{
			return (float)Border.f00153d[p0];
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000315C File Offset: 0x0000135C
		internal static float[] m000bd3(LineStyle p0, float p1)
		{
			float[] array = (float[])Border.f00153e[p0];
			if (array == null)
			{
				return new float[]
				{
					p1
				};
			}
			array = (float[])array.Clone();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= 0f)
				{
					array[i] *= p1;
				}
				else
				{
					array[i] = Math.Abs(array[i]);
				}
			}
			return array;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000031D0 File Offset: 0x000013D0
		internal static int m000bd4(LineStyle p0)
		{
			float[] array = (float[])Border.f00153e[p0];
			if (array != null)
			{
				return array.Length;
			}
			return 1;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000031FC File Offset: 0x000013FC
		internal static float m000bd5(LineStyle p0, float p1)
		{
			switch (p0)
			{
			case LineStyle.None:
				return 0f;
			case LineStyle.Single:
			case LineStyle.Dot:
			case LineStyle.DashLargeGap:
			case LineStyle.DotDash:
			case LineStyle.DotDotDash:
			case LineStyle.DashSmallGap:
				return p1;
			case LineStyle.Thick:
			case LineStyle.Hairline:
				return 0.75f;
			case LineStyle.Double:
			case LineStyle.Triple:
			case LineStyle.ThinThickSmallGap:
			case LineStyle.ThickThinSmallGap:
			case LineStyle.ThinThickThinSmallGap:
			case LineStyle.ThinThickMediumGap:
			case LineStyle.ThickThinMediumGap:
			case LineStyle.ThinThickThinMediumGap:
			case LineStyle.ThinThickLargeGap:
			case LineStyle.ThickThinLargeGap:
			case LineStyle.ThinThickThinLargeGap:
			case LineStyle.Emboss3D:
			case LineStyle.Engrave3D:
			{
				float[] array = Border.m000bd3(p0, p1);
				float num = 0f;
				foreach (float num2 in array)
				{
					num += num2;
				}
				return num;
			}
			case LineStyle.Wave:
				return 2.5f * p1;
			case LineStyle.DoubleWave:
				return 6.75f * p1;
			case LineStyle.DashDotStroker:
			case LineStyle.Outset:
				return p1;
			}
			return p1;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000032D0 File Offset: 0x000014D0
		[Conditional("ASPOSE_EDITOR")]
		private void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x0400000C RID: 12
		private const int f001538 = 31;

		// Token: 0x0400000D RID: 13
		private const int f00072c = 31;

		// Token: 0x0400000E RID: 14
		private i000274 f000a4c;

		// Token: 0x0400000F RID: 15
		private int f000924;

		// Token: 0x04000010 RID: 16
		private LineStyle f00072e;

		// Token: 0x04000011 RID: 17
		private int f001539;

		// Token: 0x04000012 RID: 18
		private Color f000105;

		// Token: 0x04000013 RID: 19
		private int f00153a;

		// Token: 0x04000014 RID: 20
		private bool f0000fe;

		// Token: 0x04000015 RID: 21
		private bool f00153b;

		// Token: 0x04000016 RID: 22
		private string f000106;

		// Token: 0x04000017 RID: 23
		private string f000107;

		// Token: 0x04000018 RID: 24
		private string f000108;

		// Token: 0x04000019 RID: 25
		private static readonly Hashtable f00153c;

		// Token: 0x0400001A RID: 26
		private static readonly Hashtable f00153d;

		// Token: 0x0400001B RID: 27
		private static readonly Hashtable f00153e;

		// Token: 0x0400001C RID: 28
		private static readonly Hashtable f00153f;

		// Token: 0x0400001D RID: 29
		internal static readonly Border f0014c8 = new Border();
	}
}
