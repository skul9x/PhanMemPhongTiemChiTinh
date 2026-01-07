using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000224 RID: 548
	public class ChangeIntensityCommand : RasterCommand
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x0000639C File Offset: 0x0000579C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ChangeBitmapIntensity((_BITMAPHANDLE*)bitmap.ToPointer(), this.Brightness, 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00006344 File Offset: 0x00005744
		public ChangeIntensityCommand(int brightness)
		{
			this._brightness = brightness;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00006328 File Offset: 0x00005728
		public ChangeIntensityCommand()
		{
			this._brightness = 0;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00006360 File Offset: 0x00005760
		public override string ToString()
		{
			return "Change Intensity";
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00006374 File Offset: 0x00005774
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00006388 File Offset: 0x00005788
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

		// Token: 0x0400053B RID: 1339
		private int _brightness;
	}
}
