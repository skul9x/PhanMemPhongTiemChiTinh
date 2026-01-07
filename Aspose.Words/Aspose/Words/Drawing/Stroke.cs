using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200003B RID: 59
	public class Stroke
	{
		// Token: 0x06000416 RID: 1046 RVA: 0x0000A754 File Offset: 0x00008954
		internal Stroke(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000A764 File Offset: 0x00008964
		static Stroke()
		{
			Stroke.f00153c = new Hashtable();
			Stroke.f00153c.Add(DashStyle.ShortDash, new float[]
			{
				2f,
				1f
			});
			Stroke.f00153c.Add(DashStyle.ShortDot, new float[]
			{
				1f,
				1f
			});
			Stroke.f00153c.Add(DashStyle.ShortDashDot, new float[]
			{
				2f,
				1f,
				1f,
				1f
			});
			Stroke.f00153c.Add(DashStyle.ShortDashDotDot, new float[]
			{
				2f,
				1f,
				1f,
				1f,
				1f,
				1f
			});
			Stroke.f00153c.Add(DashStyle.Dot, new float[]
			{
				1f,
				1f
			});
			Stroke.f00153c.Add(DashStyle.Dash, new float[]
			{
				4f,
				3f
			});
			Stroke.f00153c.Add(DashStyle.LongDash, new float[]
			{
				7f,
				3f
			});
			Stroke.f00153c.Add(DashStyle.DashDot, new float[]
			{
				4f,
				3f,
				1f,
				3f
			});
			Stroke.f00153c.Add(DashStyle.LongDashDot, new float[]
			{
				7f,
				3f,
				1f,
				3f
			});
			Stroke.f00153c.Add(DashStyle.LongDashDotDot, new float[]
			{
				7f,
				3f,
				1f,
				3f,
				1f,
				3f
			});
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000A8F8 File Offset: 0x00008AF8
		internal static float[] m000bd1(DashStyle p0, float p1)
		{
			float[] array = (float[])Stroke.f00153c[p0];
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000A948 File Offset: 0x00008B48
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0000A95C File Offset: 0x00008B5C
		public bool On
		{
			get
			{
				return (bool)this.m0006a1(508);
			}
			set
			{
				this.m0006a2(508, value);
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000A970 File Offset: 0x00008B70
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0000A988 File Offset: 0x00008B88
		public double Weight
		{
			get
			{
				return c00026e.m00080d((int)this.m0006a1(459));
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(459, c00026e.m00080c(value));
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000A9CC File Offset: 0x00008BCC
		public Color Color
		{
			get
			{
				return (Color)this.m0006a1(448);
			}
			set
			{
				this.m0006a2(448, value);
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000A9E0 File Offset: 0x00008BE0
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		public Color Color2
		{
			get
			{
				return (Color)this.m0006a1(450);
			}
			set
			{
				this.m0006a2(450, value);
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000AA08 File Offset: 0x00008C08
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000AA1C File Offset: 0x00008C1C
		internal enum000295 p0002eb
		{
			get
			{
				return (enum000295)this.m0006a1(452);
			}
			set
			{
				this.m0006a2(452, value);
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000AA30 File Offset: 0x00008C30
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000AA44 File Offset: 0x00008C44
		public DashStyle DashStyle
		{
			get
			{
				return (DashStyle)this.m0006a1(462);
			}
			set
			{
				this.m0006a2(462, value);
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000AA58 File Offset: 0x00008C58
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000AA6C File Offset: 0x00008C6C
		public JoinStyle JoinStyle
		{
			get
			{
				return (JoinStyle)this.m0006a1(470);
			}
			set
			{
				this.m0006a2(470, value);
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000AA80 File Offset: 0x00008C80
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000AA94 File Offset: 0x00008C94
		public EndCap EndCap
		{
			get
			{
				return (EndCap)this.m0006a1(471);
			}
			set
			{
				this.m0006a2(471, value);
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000AAA8 File Offset: 0x00008CA8
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0000AABC File Offset: 0x00008CBC
		public ShapeLineStyle LineStyle
		{
			get
			{
				return (ShapeLineStyle)this.m0006a1(461);
			}
			set
			{
				this.m0006a2(461, value);
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0000AAE4 File Offset: 0x00008CE4
		public ArrowType StartArrowType
		{
			get
			{
				return (ArrowType)this.m0006a1(464);
			}
			set
			{
				this.m0006a2(464, value);
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0000AAF8 File Offset: 0x00008CF8
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0000AB0C File Offset: 0x00008D0C
		public ArrowType EndArrowType
		{
			get
			{
				return (ArrowType)this.m0006a1(465);
			}
			set
			{
				this.m0006a2(465, value);
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000AB20 File Offset: 0x00008D20
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x0000AB34 File Offset: 0x00008D34
		public ArrowWidth StartArrowWidth
		{
			get
			{
				return (ArrowWidth)this.m0006a1(466);
			}
			set
			{
				this.m0006a2(466, value);
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000AB48 File Offset: 0x00008D48
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0000AB5C File Offset: 0x00008D5C
		public ArrowLength StartArrowLength
		{
			get
			{
				return (ArrowLength)this.m0006a1(467);
			}
			set
			{
				this.m0006a2(467, value);
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000AB70 File Offset: 0x00008D70
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0000AB84 File Offset: 0x00008D84
		public ArrowWidth EndArrowWidth
		{
			get
			{
				return (ArrowWidth)this.m0006a1(468);
			}
			set
			{
				this.m0006a2(468, value);
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000AB98 File Offset: 0x00008D98
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0000ABAC File Offset: 0x00008DAC
		public ArrowLength EndArrowLength
		{
			get
			{
				return (ArrowLength)this.m0006a1(469);
			}
			set
			{
				this.m0006a2(469, value);
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000ABC0 File Offset: 0x00008DC0
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000ABD8 File Offset: 0x00008DD8
		public double Opacity
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(449));
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(449, c00026e.m000812(value));
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000AC14 File Offset: 0x00008E14
		public byte[] ImageBytes
		{
			get
			{
				return (byte[])this.m0006a1(4110);
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0000AC28 File Offset: 0x00008E28
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000AC38 File Offset: 0x00008E38
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x0400027C RID: 636
		private readonly i00019a f000a4c;

		// Token: 0x0400027D RID: 637
		private static readonly Hashtable f00153c = new Hashtable();
	}
}
