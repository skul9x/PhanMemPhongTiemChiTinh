using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200023B RID: 571
	public class DesaturateCommand : RasterCommand
	{
		// Token: 0x06000481 RID: 1153 RVA: 0x000081DC File Offset: 0x000075DC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_DesaturateBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x000081C8 File Offset: 0x000075C8
		public override string ToString()
		{
			return "Desaturate";
		}
	}
}
