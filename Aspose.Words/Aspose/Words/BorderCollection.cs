using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000011 RID: 17
	public class BorderCollection : IEnumerable
	{
		// Token: 0x06000077 RID: 119 RVA: 0x000032D4 File Offset: 0x000014D4
		internal BorderCollection(i000274 parent, SortedList possibleBorders)
		{
			this.f000a4c = parent;
			this.f001540 = possibleBorders;
		}

		// Token: 0x17000029 RID: 41
		public Border this[BorderType borderType]
		{
			get
			{
				object obj = this.f001540[borderType];
				if (obj == null)
				{
					throw new InvalidOperationException(string.Intern("The requested border is not available for this object."));
				}
				int num = (int)obj;
				Border border = (Border)this.f000a4c.m000818(num);
				if (border == null)
				{
					border = new Border(this.f000a4c, num);
					this.f000a4c.m00081a(num, border);
				}
				return border;
			}
		}

		// Token: 0x1700002A RID: 42
		public Border this[int index]
		{
			get
			{
				BorderType borderType = (BorderType)this.f001540.GetKey(index);
				return this[borderType];
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003380 File Offset: 0x00001580
		public Border Left
		{
			get
			{
				return this[BorderType.Left];
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000338C File Offset: 0x0000158C
		public Border Right
		{
			get
			{
				return this[BorderType.Right];
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003398 File Offset: 0x00001598
		public Border Top
		{
			get
			{
				return this[BorderType.Top];
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000033A4 File Offset: 0x000015A4
		public Border Bottom
		{
			get
			{
				return this[BorderType.Bottom];
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000033B0 File Offset: 0x000015B0
		public Border Horizontal
		{
			get
			{
				return this[BorderType.Horizontal];
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000033BC File Offset: 0x000015BC
		public Border Vertical
		{
			get
			{
				return this[BorderType.Vertical];
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000033C8 File Offset: 0x000015C8
		public int Count
		{
			get
			{
				return this.f001540.Count;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000033D8 File Offset: 0x000015D8
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000033E8 File Offset: 0x000015E8
		public double LineWidth
		{
			get
			{
				return this[0].LineWidth;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].LineWidth = value;
					}
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000345C File Offset: 0x0000165C
		// (set) Token: 0x06000084 RID: 132 RVA: 0x0000346C File Offset: 0x0000166C
		public LineStyle LineStyle
		{
			get
			{
				return this[0].LineStyle;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].LineStyle = value;
					}
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000034E0 File Offset: 0x000016E0
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000034F0 File Offset: 0x000016F0
		public Color Color
		{
			get
			{
				return this[0].Color;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].Color = value;
					}
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003564 File Offset: 0x00001764
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00003574 File Offset: 0x00001774
		internal bool p0002c6
		{
			get
			{
				return this[0].p0002c6;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].p0002c6 = value;
					}
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000035E8 File Offset: 0x000017E8
		internal bool m000bd6(BorderType p0)
		{
			return this.f001540.Contains(p0);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000035FC File Offset: 0x000017FC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000360C File Offset: 0x0000180C
		public double DistanceFromText
		{
			get
			{
				return this[0].DistanceFromText;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].DistanceFromText = value;
					}
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003680 File Offset: 0x00001880
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00003690 File Offset: 0x00001890
		public bool Shadow
		{
			get
			{
				return this[0].Shadow;
			}
			set
			{
				foreach (object obj in this.f001540)
				{
					BorderType borderType = (BorderType)((DictionaryEntry)obj).Key;
					if (BorderCollection.m000bd7(borderType))
					{
						this[borderType].Shadow = value;
					}
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003704 File Offset: 0x00001904
		public void ClearFormatting()
		{
			foreach (object obj in this)
			{
				Border border = (Border)obj;
				border.ClearFormatting();
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003758 File Offset: 0x00001958
		public IEnumerator GetEnumerator()
		{
			return new BorderCollection.c0003f6(this);
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003760 File Offset: 0x00001960
		internal bool p000235
		{
			get
			{
				foreach (object obj in this)
				{
					Border border = (Border)obj;
					if (border.IsVisible)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000037BC File Offset: 0x000019BC
		private static bool m000bd7(BorderType p0)
		{
			return p0 != BorderType.DiagonalDown && p0 != BorderType.DiagonalUp;
		}

		// Token: 0x0400001E RID: 30
		private readonly i000274 f000a4c;

		// Token: 0x0400001F RID: 31
		private readonly SortedList f001540;

		// Token: 0x02000012 RID: 18
		private class c0003f6 : IEnumerator
		{
			// Token: 0x06000092 RID: 146 RVA: 0x000037CC File Offset: 0x000019CC
			internal c0003f6(BorderCollection borders)
			{
				this.f000f61 = borders;
				this.f001541 = -1;
			}

			// Token: 0x06000093 RID: 147 RVA: 0x000037E4 File Offset: 0x000019E4
			public bool MoveNext()
			{
				this.f001541++;
				return this.f001541 < this.f000f61.Count;
			}

			// Token: 0x06000094 RID: 148 RVA: 0x00003808 File Offset: 0x00001A08
			public void Reset()
			{
				this.f001541 = -1;
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x06000095 RID: 149 RVA: 0x00003814 File Offset: 0x00001A14
			public object Current
			{
				get
				{
					return this.f000f61[this.f001541];
				}
			}

			// Token: 0x04000020 RID: 32
			private readonly BorderCollection f000f61;

			// Token: 0x04000021 RID: 33
			private int f001541;
		}
	}
}
