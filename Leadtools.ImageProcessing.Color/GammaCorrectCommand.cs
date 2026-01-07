using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200023D RID: 573
	public class GammaCorrectCommand : RasterCommand
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x00008390 File Offset: 0x00007790
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			if (this._gamma < 1)
			{
				return -13;
			}
			int result;
			try
			{
				result = <Module>.L_GammaCorrectBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Gamma, 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00008338 File Offset: 0x00007738
		public GammaCorrectCommand(int gamma)
		{
			this._gamma = gamma;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000831C File Offset: 0x0000771C
		public GammaCorrectCommand()
		{
			this._gamma = 0;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00008354 File Offset: 0x00007754
		public override string ToString()
		{
			return "Gamma Correct";
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00008368 File Offset: 0x00007768
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0000837C File Offset: 0x0000777C
		public int Gamma
		{
			get
			{
				return this._gamma;
			}
			set
			{
				this._gamma = value;
			}
		}

		// Token: 0x0400058D RID: 1421
		private int _gamma;
	}
}
