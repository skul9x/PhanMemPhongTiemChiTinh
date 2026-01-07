using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000252 RID: 594
	public class RadialBlurCommand : RasterCommand
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0000BA34 File Offset: 0x0000AE34
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				result = <Module>.L_RadialBlurBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, (uint)this.Stress, x, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0000B97C File Offset: 0x0000AD7C
		public RadialBlurCommand(int dimension, int stress, LeadPoint centerPoint)
		{
			this._dimension = dimension;
			this._stress = stress;
			this._centerPoint = centerPoint;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0000B94C File Offset: 0x0000AD4C
		public RadialBlurCommand()
		{
			this._dimension = 1;
			this._stress = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0000B9A4 File Offset: 0x0000ADA4
		public override string ToString()
		{
			return "Radial Blur";
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0000B9B8 File Offset: 0x0000ADB8
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0000B9CC File Offset: 0x0000ADCC
		public int Dimension
		{
			get
			{
				return this._dimension;
			}
			set
			{
				this._dimension = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0000B9E0 File Offset: 0x0000ADE0
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0000B9F4 File Offset: 0x0000ADF4
		public int Stress
		{
			get
			{
				return this._stress;
			}
			set
			{
				this._stress = value;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0000BA08 File Offset: 0x0000AE08
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0000BA20 File Offset: 0x0000AE20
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

		// Token: 0x040006A9 RID: 1705
		private int _dimension;

		// Token: 0x040006AA RID: 1706
		private int _stress;

		// Token: 0x040006AB RID: 1707
		private LeadPoint _centerPoint;
	}
}
