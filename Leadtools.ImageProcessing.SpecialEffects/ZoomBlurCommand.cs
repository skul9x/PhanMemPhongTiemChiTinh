using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200026A RID: 618
	public class ZoomBlurCommand : RasterCommand
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x0000D828 File Offset: 0x0000CC28
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				result = <Module>.L_ZoomBlurBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, (uint)this.Stress, x, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0000D770 File Offset: 0x0000CB70
		public ZoomBlurCommand(int dimension, int stress, LeadPoint centerPoint)
		{
			this._dimension = dimension;
			this._stress = stress;
			this._centerPoint = centerPoint;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0000D748 File Offset: 0x0000CB48
		public ZoomBlurCommand()
		{
			this._stress = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0000D798 File Offset: 0x0000CB98
		public override string ToString()
		{
			return "Zoom Blur";
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0000D7AC File Offset: 0x0000CBAC
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0000D7C0 File Offset: 0x0000CBC0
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

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0000D7D4 File Offset: 0x0000CBD4
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x0000D7E8 File Offset: 0x0000CBE8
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

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0000D7FC File Offset: 0x0000CBFC
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0000D814 File Offset: 0x0000CC14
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

		// Token: 0x04000735 RID: 1845
		private int _dimension;

		// Token: 0x04000736 RID: 1846
		private int _stress;

		// Token: 0x04000737 RID: 1847
		private LeadPoint _centerPoint;
	}
}
