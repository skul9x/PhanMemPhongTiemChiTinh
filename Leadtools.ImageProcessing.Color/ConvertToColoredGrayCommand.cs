using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200023A RID: 570
	public class ConvertToColoredGrayCommand : RasterCommand
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x00008160 File Offset: 0x00007560
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_ConvertToColoredGray((_BITMAPHANDLE*)bitmap.ToPointer(), this.RedFactor, this.GreenFactor, this.BlueFactor, this.RedGrayFactor, this.GreenGrayFactor, this.BlueGrayFactor, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000080D4 File Offset: 0x000074D4
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000805C File Offset: 0x0000745C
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000080E8 File Offset: 0x000074E8
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00008070 File Offset: 0x00007470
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x000080FC File Offset: 0x000074FC
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00008084 File Offset: 0x00007484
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00008110 File Offset: 0x00007510
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00008098 File Offset: 0x00007498
		public int RedGrayFactor
		{
			get
			{
				return this._redGrayFactor;
			}
			set
			{
				this._redGrayFactor = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00008124 File Offset: 0x00007524
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x000080AC File Offset: 0x000074AC
		public int GreenGrayFactor
		{
			get
			{
				return this._greenGrayFactor;
			}
			set
			{
				this._greenGrayFactor = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00008138 File Offset: 0x00007538
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x000080C0 File Offset: 0x000074C0
		public int BlueGrayFactor
		{
			get
			{
				return this._blueGrayFactor;
			}
			set
			{
				this._blueGrayFactor = value;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000801C File Offset: 0x0000741C
		public ConvertToColoredGrayCommand(int redFactor, int greenFactor, int blueFactor, int redGrayFactor, int greenGrayFactor, int blueGrayFactor)
		{
			this._redFactor = redFactor;
			this._greenFactor = greenFactor;
			this._blueFactor = blueFactor;
			this._redGrayFactor = redGrayFactor;
			this._greenGrayFactor = greenGrayFactor;
			this._blueGrayFactor = blueGrayFactor;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00007FCC File Offset: 0x000073CC
		public ConvertToColoredGrayCommand()
		{
			this._redFactor = 250;
			this._greenFactor = 625;
			this._blueFactor = 125;
			this._redGrayFactor = 200;
			this._greenGrayFactor = 300;
			this._blueGrayFactor = 100;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000814C File Offset: 0x0000754C
		public override string ToString()
		{
			return "Convert To Colored Gray";
		}

		// Token: 0x04000585 RID: 1413
		private int _redFactor;

		// Token: 0x04000586 RID: 1414
		private int _greenFactor;

		// Token: 0x04000587 RID: 1415
		private int _blueFactor;

		// Token: 0x04000588 RID: 1416
		private int _redGrayFactor;

		// Token: 0x04000589 RID: 1417
		private int _greenGrayFactor;

		// Token: 0x0400058A RID: 1418
		private int _blueGrayFactor;
	}
}
