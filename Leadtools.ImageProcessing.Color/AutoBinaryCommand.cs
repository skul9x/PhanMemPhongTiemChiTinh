using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000215 RID: 533
	public class AutoBinaryCommand : RasterCommand
	{
		// Token: 0x06000382 RID: 898 RVA: 0x000054B0 File Offset: 0x000048B0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_AutoBinaryBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000549C File Offset: 0x0000489C
		public override string ToString()
		{
			return "Auto Binary Segmentation";
		}
	}
}
