using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000254 RID: 596
	public class PosterizeCommand : RasterCommand
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x00009C64 File Offset: 0x00009064
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_PosterizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Levels, 0U);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
			}
			return result;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00009C0C File Offset: 0x0000900C
		public PosterizeCommand(int levels)
		{
			this._levels = levels;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00009BF0 File Offset: 0x00008FF0
		public PosterizeCommand()
		{
			this._levels = 0;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00009C28 File Offset: 0x00009028
		public override string ToString()
		{
			return "Posterize";
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00009C3C File Offset: 0x0000903C
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00009C50 File Offset: 0x00009050
		public int Levels
		{
			get
			{
				return this._levels;
			}
			set
			{
				this._levels = value;
			}
		}

		// Token: 0x040005D8 RID: 1496
		private int _levels;
	}
}
