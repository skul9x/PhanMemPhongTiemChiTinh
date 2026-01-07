using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020B RID: 523
	public class BendCommand : RasterCommand
	{
		// Token: 0x06000379 RID: 889 RVA: 0x000054CC File Offset: 0x000048CC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				RasterColor fillColor = this.FillColor;
				RasterColor fillColor2 = this.FillColor;
				RasterColor fillColor3 = this.FillColor;
				uint num = (uint)((uint)fillColor2.G << 8);
				uint num2 = (uint)((int)fillColor3.B << 16 | (int)num);
				uint num3 = (uint)fillColor.R | num2;
				result = <Module>.L_BendingBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Value, x, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000053E0 File Offset: 0x000047E0
		public BendCommand(int value, LeadPoint centerPoint, RasterColor fillColor, BendCommandFlags flags)
		{
			this._value = value;
			this._centerPoint = centerPoint;
			this._flags = flags;
			this._fillColor = fillColor;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000053A0 File Offset: 0x000047A0
		public BendCommand()
		{
			this._value = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._flags = BendCommandFlags.WithoutRotate;
			RasterColor fillColor = new RasterColor(0, 0, 0);
			this._fillColor = fillColor;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00005410 File Offset: 0x00004810
		public override string ToString()
		{
			return "Bend";
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00005424 File Offset: 0x00004824
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00005438 File Offset: 0x00004838
		public int Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000544C File Offset: 0x0000484C
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00005464 File Offset: 0x00004864
		public LeadPoint CenterPoint
		{
			get
			{
				return this._centerPoint;
			}
			set
			{
				this._centerPoint = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00005478 File Offset: 0x00004878
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00005490 File Offset: 0x00004890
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000383 RID: 899 RVA: 0x000054A4 File Offset: 0x000048A4
		// (set) Token: 0x06000384 RID: 900 RVA: 0x000054B8 File Offset: 0x000048B8
		public BendCommandFlags Flags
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

		// Token: 0x040004F8 RID: 1272
		private int _value;

		// Token: 0x040004F9 RID: 1273
		private LeadPoint _centerPoint;

		// Token: 0x040004FA RID: 1274
		private BendCommandFlags _flags;

		// Token: 0x040004FB RID: 1275
		private RasterColor _fillColor;
	}
}
