using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000224 RID: 548
	public class FreeHandShearCommand : RasterCommand
	{
		// Token: 0x06000470 RID: 1136 RVA: 0x0000795C File Offset: 0x00006D5C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			ref int int32& = (this.Amplitudes == null) ? 0L : ref this.Amplitudes[0];
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				int num4;
				if (this.Amplitudes != null)
				{
					num4 = this.Amplitudes.Length;
				}
				else
				{
					num4 = 0;
				}
				result = <Module>.L_FreeHandShearBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, (uint)num4, (uint)this.Scale, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00007874 File Offset: 0x00006C74
		public FreeHandShearCommand(int[] amplitudes, int scale, RasterColor fillColor, FreeHandShearCommandFlags flags)
		{
			this._amplitudes = amplitudes;
			this._scale = scale;
			this._fillColor = fillColor;
			this._flags = flags;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00007834 File Offset: 0x00006C34
		public FreeHandShearCommand()
		{
			this._amplitudes = new int[100];
			this._scale = 100;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
			this._flags = FreeHandShearCommandFlags.Horizontal;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x000078A4 File Offset: 0x00006CA4
		public override string ToString()
		{
			return "Free Hand Shear";
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000078B8 File Offset: 0x00006CB8
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x000078CC File Offset: 0x00006CCC
		public int[] Amplitudes
		{
			get
			{
				return this._amplitudes;
			}
			set
			{
				this._amplitudes = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x000078E0 File Offset: 0x00006CE0
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x000078F4 File Offset: 0x00006CF4
		public int Scale
		{
			get
			{
				return this._scale;
			}
			set
			{
				this._scale = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00007908 File Offset: 0x00006D08
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00007920 File Offset: 0x00006D20
		public RasterColor FillColor
		{
			get
			{
				return this._fillColor;
			}
			set
			{
				this._fillColor = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00007934 File Offset: 0x00006D34
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00007948 File Offset: 0x00006D48
		public FreeHandShearCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x0400058E RID: 1422
		private int[] _amplitudes;

		// Token: 0x0400058F RID: 1423
		private int _scale;

		// Token: 0x04000590 RID: 1424
		private RasterColor _fillColor;

		// Token: 0x04000591 RID: 1425
		private FreeHandShearCommandFlags _flags;
	}
}
