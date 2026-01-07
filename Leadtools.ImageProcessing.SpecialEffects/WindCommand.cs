using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000267 RID: 615
	public class WindCommand : RasterCommand
	{
		// Token: 0x060006C2 RID: 1730 RVA: 0x0000D458 File Offset: 0x0000C858
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_WindBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Dimension, this.Angle, (uint)this.Opacity, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0000D3A4 File Offset: 0x0000C7A4
		public WindCommand(int dimension, int angle, int opacity)
		{
			this._dimension = dimension;
			this._angle = angle;
			this._opacity = opacity;
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0000D37C File Offset: 0x0000C77C
		public WindCommand()
		{
			this._dimension = 5;
			this._angle = 0;
			this._opacity = 0;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0000D3CC File Offset: 0x0000C7CC
		public override string ToString()
		{
			return "Wind";
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0000D3E0 File Offset: 0x0000C7E0
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0000D3F4 File Offset: 0x0000C7F4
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0000D408 File Offset: 0x0000C808
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0000D41C File Offset: 0x0000C81C
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0000D430 File Offset: 0x0000C830
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x0000D444 File Offset: 0x0000C844
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x04000725 RID: 1829
		private int _dimension;

		// Token: 0x04000726 RID: 1830
		private int _angle;

		// Token: 0x04000727 RID: 1831
		private int _opacity;
	}
}
