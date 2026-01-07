using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200022E RID: 558
	public class ColorReplaceCommandColor
	{
		// Token: 0x06000438 RID: 1080 RVA: 0x000074EC File Offset: 0x000068EC
		internal unsafe ColorReplaceCommandColor(IntPtr value)
		{
			IntPtr intPtr = value;
			_COLORREPLACE* ptr = (_COLORREPLACE*)intPtr.ToPointer();
			RasterColor color = RasterColor.FromColorRef((uint)(*(int*)(ptr + 4L / (long)sizeof(_COLORREPLACE))));
			this._color = color;
			this._fuzziness = *(int*)(ptr + 8L / (long)sizeof(_COLORREPLACE));
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000074C8 File Offset: 0x000068C8
		public ColorReplaceCommandColor(RasterColor replacedColor, int fuzziness)
		{
			this._color = replacedColor;
			this._fuzziness = fuzziness;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00007490 File Offset: 0x00006890
		public ColorReplaceCommandColor()
		{
			RasterColor color = new RasterColor(255, 255, 255);
			this._color = color;
			this._fuzziness = 100;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0000752C File Offset: 0x0000692C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_COLORREPLACE* ptr = (_COLORREPLACE*)value.ToPointer();
			RasterColor color = RasterColor.FromColorRef((uint)(*(int*)(ptr + 4L / (long)sizeof(_COLORREPLACE))));
			this._color = color;
			this._fuzziness = *(int*)(ptr + 8L / (long)sizeof(_COLORREPLACE));
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00007564 File Offset: 0x00006964
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_COLORREPLACE* ptr = (_COLORREPLACE*)value.ToPointer();
			*(int*)ptr = 12;
			uint num = (uint)((uint)this._color.G << 8);
			uint num2 = (uint)((int)this._color.B << 16 | (int)num);
			*(int*)(ptr + 4L / (long)sizeof(_COLORREPLACE)) = (int)((uint)this._color.R | num2);
			*(int*)(ptr + 8L / (long)sizeof(_COLORREPLACE)) = this._fuzziness;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x000075C4 File Offset: 0x000069C4
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x000075DC File Offset: 0x000069DC
		public RasterColor Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x000075F0 File Offset: 0x000069F0
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00007604 File Offset: 0x00006A04
		public int Fuzziness
		{
			get
			{
				return this._fuzziness;
			}
			set
			{
				this._fuzziness = value;
			}
		}

		// Token: 0x04000559 RID: 1369
		private RasterColor _color;

		// Token: 0x0400055A RID: 1370
		private int _fuzziness;
	}
}
