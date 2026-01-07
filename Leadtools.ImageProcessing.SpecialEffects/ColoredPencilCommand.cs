using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000218 RID: 536
	public class ColoredPencilCommand : RasterCommand
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x000069B4 File Offset: 0x00005DB4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ColoredPencilBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Ratio, (uint)this.Dimension, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000692C File Offset: 0x00005D2C
		public ColoredPencilCommand(int ratio, int dimension)
		{
			this._ratio = ratio;
			this._dimension = dimension;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00006908 File Offset: 0x00005D08
		public ColoredPencilCommand()
		{
			this._ratio = 0;
			this._dimension = 0;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00006950 File Offset: 0x00005D50
		public override string ToString()
		{
			return "Colored Pencil";
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00006964 File Offset: 0x00005D64
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00006978 File Offset: 0x00005D78
		public int Ratio
		{
			get
			{
				return this._ratio;
			}
			set
			{
				this._ratio = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x0000698C File Offset: 0x00005D8C
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x000069A0 File Offset: 0x00005DA0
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

		// Token: 0x04000555 RID: 1365
		private int _ratio;

		// Token: 0x04000556 RID: 1366
		private int _dimension;
	}
}
