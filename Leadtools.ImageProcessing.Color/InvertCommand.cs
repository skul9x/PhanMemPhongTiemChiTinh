using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200024C RID: 588
	public class InvertCommand : RasterCommand
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0000927C File Offset: 0x0000867C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_InvertBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00009268 File Offset: 0x00008668
		public override string ToString()
		{
			return "Invert";
		}
	}
}
