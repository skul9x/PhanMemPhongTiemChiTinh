using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000240 RID: 576
	public class GrayScaleExtendedCommand : RasterCommand
	{
		// Token: 0x0600049A RID: 1178 RVA: 0x000085D0 File Offset: 0x000079D0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_GrayScaleBitmapExt((_BITMAPHANDLE*)bitmap.ToPointer(), this.RedFactor, this.GreenFactor, this.BlueFactor, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00008580 File Offset: 0x00007980
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x00008544 File Offset: 0x00007944
		public int RedFactor
		{
			get
			{
				return this._redFactor;
			}
			set
			{
				this._redFactor = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00008594 File Offset: 0x00007994
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x00008558 File Offset: 0x00007958
		public int GreenFactor
		{
			get
			{
				return this._greenFactor;
			}
			set
			{
				this._greenFactor = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x000085A8 File Offset: 0x000079A8
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x0000856C File Offset: 0x0000796C
		public int BlueFactor
		{
			get
			{
				return this._blueFactor;
			}
			set
			{
				this._blueFactor = value;
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000851C File Offset: 0x0000791C
		public GrayScaleExtendedCommand(int redFactor, int greenFactor, int blueFactor)
		{
			this._redFactor = redFactor;
			this._greenFactor = greenFactor;
			this._blueFactor = blueFactor;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000084E8 File Offset: 0x000078E8
		public GrayScaleExtendedCommand()
		{
			this._redFactor = 250;
			this._greenFactor = 625;
			this._blueFactor = 125;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000085BC File Offset: 0x000079BC
		public override string ToString()
		{
			return "Gray Scale Extended";
		}

		// Token: 0x04000593 RID: 1427
		private int _redFactor;

		// Token: 0x04000594 RID: 1428
		private int _greenFactor;

		// Token: 0x04000595 RID: 1429
		private int _blueFactor;
	}
}
