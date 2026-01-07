using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200021E RID: 542
	public class ChangeContrastCommand : RasterCommand
	{
		// Token: 0x060003C8 RID: 968 RVA: 0x00005C8C File Offset: 0x0000508C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ChangeBitmapContrast((_BITMAPHANDLE*)bitmap.ToPointer(), this.Contrast, 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00005C34 File Offset: 0x00005034
		public ChangeContrastCommand(int contrast)
		{
			this._contrast = contrast;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00005C18 File Offset: 0x00005018
		public ChangeContrastCommand()
		{
			this._contrast = 0;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00005C50 File Offset: 0x00005050
		public override string ToString()
		{
			return "Change Contrast";
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00005C64 File Offset: 0x00005064
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00005C78 File Offset: 0x00005078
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

		// Token: 0x0400052E RID: 1326
		private int _contrast;
	}
}
