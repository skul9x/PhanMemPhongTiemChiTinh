using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000262 RID: 610
	public class StretchIntensityCommand : RasterCommand
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x0000A878 File Offset: 0x00009C78
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_StretchBitmapIntensity((_BITMAPHANDLE*)bitmap.ToPointer(), 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0000A864 File Offset: 0x00009C64
		public override string ToString()
		{
			return "Stretch Intensity";
		}
	}
}
