using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000228 RID: 552
	public class FreePlaneBendCommand : RasterCommand
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x00007DA4 File Offset: 0x000071A4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int[] curve = this._curve;
			int num;
			if (curve != null)
			{
				num = curve.Length;
			}
			else
			{
				num = 0;
			}
			ref int int32& = (this.Curve == null) ? 0L : ref this.Curve[0];
			int result;
			try
			{
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num2 = (uint)((uint)fillColor2.G << 8);
				uint num3 = (uint)((int)fillColor3.B << 16 | (int)num2);
				uint num4 = (uint)fillColor.R | num3;
				result = <Module>.L_FreePlaneBendBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, (uint)num, (uint)this.Scale, num4, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00007CBC File Offset: 0x000070BC
		public FreePlaneBendCommand(int[] curve, int scale, RasterColor fillColor, FreePlaneBendCommandFlags flags)
		{
			this._curve = curve;
			this._scale = scale;
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00007C78 File Offset: 0x00007078
		public FreePlaneBendCommand()
		{
			this._curve = new int[100];
			this._scale = 100;
			this._flags = FreePlaneBendCommandFlags.HorizontalVertical;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00007CEC File Offset: 0x000070EC
		public override string ToString()
		{
			return "Free Plane Bend";
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00007D00 File Offset: 0x00007100
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00007D14 File Offset: 0x00007114
		public int[] Curve
		{
			get
			{
				return this._curve;
			}
			set
			{
				this._curve = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00007D28 File Offset: 0x00007128
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00007D3C File Offset: 0x0000713C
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00007D50 File Offset: 0x00007150
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00007D68 File Offset: 0x00007168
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00007D7C File Offset: 0x0000717C
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00007D90 File Offset: 0x00007190
		public FreePlaneBendCommandFlags Flags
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

		// Token: 0x040005A4 RID: 1444
		private int[] _curve;

		// Token: 0x040005A5 RID: 1445
		private int _scale;

		// Token: 0x040005A6 RID: 1446
		private RasterColor _fillColor;

		// Token: 0x040005A7 RID: 1447
		private FreePlaneBendCommandFlags _flags;
	}
}
