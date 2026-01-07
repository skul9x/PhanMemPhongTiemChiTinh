using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200021D RID: 541
	public class BalanceColorsCommand : RasterCommand
	{
		// Token: 0x060003BE RID: 958 RVA: 0x00005B0C File Offset: 0x00004F0C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BALANCING balancing = 28;
				_BALANCING balancing2 = 28;
				_BALANCING balancing3 = 28;
				*(ref balancing + 4) = this.RedFactor.ToRed;
				*(ref balancing + 12) = this.RedFactor.ToGreen;
				*(ref balancing + 20) = this.RedFactor.ToBlue;
				*(ref balancing2 + 4) = this.GreenFactor.ToRed;
				*(ref balancing2 + 12) = this.GreenFactor.ToGreen;
				*(ref balancing2 + 20) = this.GreenFactor.ToBlue;
				*(ref balancing3 + 4) = this.BlueFactor.ToRed;
				*(ref balancing3 + 12) = this.BlueFactor.ToGreen;
				*(ref balancing3 + 20) = this.BlueFactor.ToBlue;
				result = <Module>.L_BalanceColors((_BITMAPHANDLE*)bitmap.ToPointer(), &balancing, &balancing2, &balancing3, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00005ABC File Offset: 0x00004EBC
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00005A80 File Offset: 0x00004E80
		public BalanceColorCommandFactor RedFactor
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00005AD0 File Offset: 0x00004ED0
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00005A94 File Offset: 0x00004E94
		public BalanceColorCommandFactor GreenFactor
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00005AE4 File Offset: 0x00004EE4
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00005AA8 File Offset: 0x00004EA8
		public BalanceColorCommandFactor BlueFactor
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

		// Token: 0x060003C5 RID: 965 RVA: 0x00005A58 File Offset: 0x00004E58
		public BalanceColorsCommand(BalanceColorCommandFactor redFactor, BalanceColorCommandFactor greenFactor, BalanceColorCommandFactor blueFactor)
		{
			this._redFactor = redFactor;
			this._greenFactor = greenFactor;
			this._blueFactor = blueFactor;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000059D0 File Offset: 0x00004DD0
		public BalanceColorsCommand()
		{
			this._redFactor = new BalanceColorCommandFactor(1.0, 0.0, 0.0);
			this._greenFactor = new BalanceColorCommandFactor(0.0, 1.0, 0.0);
			this._blueFactor = new BalanceColorCommandFactor(0.0, 0.0, 1.0);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00005AF8 File Offset: 0x00004EF8
		public override string ToString()
		{
			return "Balance Colors";
		}

		// Token: 0x0400052B RID: 1323
		private BalanceColorCommandFactor _redFactor;

		// Token: 0x0400052C RID: 1324
		private BalanceColorCommandFactor _greenFactor;

		// Token: 0x0400052D RID: 1325
		private BalanceColorCommandFactor _blueFactor;
	}
}
