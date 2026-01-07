using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000261 RID: 609
	public class SolarizeCommand : RasterCommand
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0000A818 File Offset: 0x00009C18
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_SolarizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Threshold, 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0000A7C0 File Offset: 0x00009BC0
		public SolarizeCommand(int threshold)
		{
			this._threshold = threshold;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0000A7A4 File Offset: 0x00009BA4
		public SolarizeCommand()
		{
			this._threshold = 0;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0000A7DC File Offset: 0x00009BDC
		public override string ToString()
		{
			return "Solarize";
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000A7F0 File Offset: 0x00009BF0
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0000A804 File Offset: 0x00009C04
		public int Threshold
		{
			get
			{
				return this._threshold;
			}
			set
			{
				this._threshold = value;
			}
		}

		// Token: 0x0400060F RID: 1551
		private int _threshold;
	}
}
