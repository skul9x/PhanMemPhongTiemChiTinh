using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000217 RID: 535
	public class ColorLevelCommand : RasterCommand
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00006FD4 File Offset: 0x000063D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_LVLCLR lvlclr = 84;
				ColorLevelCommandData master = this._master;
				if (master != null)
				{
					*(ref lvlclr + 4) = master.MinimumInput;
					*(ref lvlclr + 8) = master.MaximumInput;
					*(ref lvlclr + 12) = master.MinimumOutput;
					*(ref lvlclr + 16) = master.MaximumOutput;
					*(ref lvlclr + 20) = master.Gamma;
				}
				ColorLevelCommandData red = this._red;
				if (red != null)
				{
					*(ref lvlclr + 24) = red.MinimumInput;
					*(ref lvlclr + 28) = red.MaximumInput;
					*(ref lvlclr + 32) = red.MinimumOutput;
					*(ref lvlclr + 36) = red.MaximumOutput;
					*(ref lvlclr + 40) = red.Gamma;
				}
				ColorLevelCommandData green = this._green;
				if (green != null)
				{
					*(ref lvlclr + 44) = green.MinimumInput;
					*(ref lvlclr + 48) = green.MaximumInput;
					*(ref lvlclr + 52) = green.MinimumOutput;
					*(ref lvlclr + 56) = green.MaximumOutput;
					*(ref lvlclr + 60) = green.Gamma;
				}
				ColorLevelCommandData blue = this._blue;
				if (blue != null)
				{
					*(ref lvlclr + 64) = blue.MinimumInput;
					*(ref lvlclr + 68) = blue.MaximumInput;
					*(ref lvlclr + 72) = blue.MinimumOutput;
					*(ref lvlclr + 76) = blue.MaximumOutput;
					*(ref lvlclr + 80) = blue.Gamma;
				}
				result = <Module>.L_ColorLevelBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &lvlclr, (uint)this._flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00006EC0 File Offset: 0x000062C0
		public ColorLevelCommand(ColorLevelCommandData master, ColorLevelCommandData red, ColorLevelCommandData green, ColorLevelCommandData blue, ColorLevelCommandFlags flags)
		{
			this._master = master;
			this._red = red;
			this._green = green;
			this._blue = blue;
			this._flags = flags;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00006E78 File Offset: 0x00006278
		public ColorLevelCommand(ColorLevelCommandFlags flags)
		{
			this._master = new ColorLevelCommandData();
			this._red = new ColorLevelCommandData();
			this._green = new ColorLevelCommandData();
			this._blue = new ColorLevelCommandData();
			this._flags = flags;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00006E2C File Offset: 0x0000622C
		public ColorLevelCommand()
		{
			this._master = new ColorLevelCommandData();
			this._red = new ColorLevelCommandData();
			this._green = new ColorLevelCommandData();
			this._blue = new ColorLevelCommandData();
			this._flags = ColorLevelCommandFlags.Master;
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00006EF8 File Offset: 0x000062F8
		public override string ToString()
		{
			return "Color Level";
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00006F0C File Offset: 0x0000630C
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00006F20 File Offset: 0x00006320
		public ColorLevelCommandData Master
		{
			get
			{
				return this._master;
			}
			set
			{
				this._master = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00006F34 File Offset: 0x00006334
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00006F48 File Offset: 0x00006348
		public ColorLevelCommandData Red
		{
			get
			{
				return this._red;
			}
			set
			{
				this._red = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00006F5C File Offset: 0x0000635C
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00006F70 File Offset: 0x00006370
		public ColorLevelCommandData Green
		{
			get
			{
				return this._green;
			}
			set
			{
				this._green = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00006F84 File Offset: 0x00006384
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00006F98 File Offset: 0x00006398
		public ColorLevelCommandData Blue
		{
			get
			{
				return this._blue;
			}
			set
			{
				this._blue = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00006FAC File Offset: 0x000063AC
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00006FC0 File Offset: 0x000063C0
		public ColorLevelCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x0400050C RID: 1292
		private ColorLevelCommandData _master;

		// Token: 0x0400050D RID: 1293
		private ColorLevelCommandData _red;

		// Token: 0x0400050E RID: 1294
		private ColorLevelCommandData _green;

		// Token: 0x0400050F RID: 1295
		private ColorLevelCommandData _blue;

		// Token: 0x04000510 RID: 1296
		private ColorLevelCommandFlags _flags;
	}
}
