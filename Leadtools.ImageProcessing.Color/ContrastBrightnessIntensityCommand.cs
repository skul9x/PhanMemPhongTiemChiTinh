using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000239 RID: 569
	public class ContrastBrightnessIntensityCommand : RasterCommand
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00007F74 File Offset: 0x00007374
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ContBrightIntBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this._contrast, this._brightness, this._intensity, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00007EC0 File Offset: 0x000072C0
		public ContrastBrightnessIntensityCommand(int contrast, int brightness, int intensity)
		{
			this._contrast = contrast;
			this._brightness = brightness;
			this._intensity = intensity;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00007E98 File Offset: 0x00007298
		public ContrastBrightnessIntensityCommand()
		{
			this._contrast = 0;
			this._brightness = 0;
			this._intensity = 0;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00007EE8 File Offset: 0x000072E8
		public override string ToString()
		{
			return "Contrast Brightness Intensity";
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00007EFC File Offset: 0x000072FC
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00007F10 File Offset: 0x00007310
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00007F24 File Offset: 0x00007324
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00007F38 File Offset: 0x00007338
		public int Brightness
		{
			get
			{
				return this._brightness;
			}
			set
			{
				this._brightness = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00007F4C File Offset: 0x0000734C
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00007F60 File Offset: 0x00007360
		public int Intensity
		{
			get
			{
				return this._intensity;
			}
			set
			{
				this._intensity = value;
			}
		}

		// Token: 0x04000582 RID: 1410
		private int _contrast;

		// Token: 0x04000583 RID: 1411
		private int _brightness;

		// Token: 0x04000584 RID: 1412
		private int _intensity;
	}
}
