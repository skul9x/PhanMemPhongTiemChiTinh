using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000248 RID: 584
	public class HistogramContrastCommand : RasterCommand
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x00008EC0 File Offset: 0x000082C0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_HistoContrastBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Contrast, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00008E98 File Offset: 0x00008298
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x00008E84 File Offset: 0x00008284
		public int Contrast
		{
			get
			{
				return this._contrast;
			}
			set
			{
				this._contrast = value;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00008E68 File Offset: 0x00008268
		public HistogramContrastCommand(int contrast)
		{
			this._contrast = contrast;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00008E4C File Offset: 0x0000824C
		public HistogramContrastCommand()
		{
			this._contrast = 100;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00008EAC File Offset: 0x000082AC
		public override string ToString()
		{
			return "Histogram Contrast";
		}

		// Token: 0x040005B0 RID: 1456
		private int _contrast;
	}
}
