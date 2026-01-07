using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000228 RID: 552
	public class ColorCountCommand : RasterCommand
	{
		// Token: 0x06000416 RID: 1046 RVA: 0x000068C0 File Offset: 0x00005CC0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				int colorCount;
				int num = <Module>.L_GetBitmapColorCount((_BITMAPHANDLE*)bitmap.ToPointer(), (uint*)(&colorCount), 0U);
				this._colorCount = colorCount;
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00006898 File Offset: 0x00005C98
		public int ColorCount
		{
			get
			{
				return this._colorCount;
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000687C File Offset: 0x00005C7C
		public ColorCountCommand()
		{
			this._colorCount = 0;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000068AC File Offset: 0x00005CAC
		public override string ToString()
		{
			return "Color Count";
		}

		// Token: 0x04000544 RID: 1348
		private int _colorCount;
	}
}
