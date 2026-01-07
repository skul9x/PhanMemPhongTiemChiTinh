using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200022A RID: 554
	public class ColorIntensityBalanceCommand : RasterCommand
	{
		// Token: 0x06000425 RID: 1061 RVA: 0x00006BC4 File Offset: 0x00005FC4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BALANCEDATA balancedata = 16;
				*(ref balancedata + 4) = this.Shadows.Red;
				*(ref balancedata + 8) = this.Shadows.Green;
				*(ref balancedata + 12) = this.Shadows.Blue;
				_BALANCEDATA balancedata2 = 16;
				*(ref balancedata2 + 4) = this.MidTone.Red;
				*(ref balancedata2 + 8) = this.MidTone.Green;
				*(ref balancedata2 + 12) = this.MidTone.Blue;
				_BALANCEDATA balancedata3 = 16;
				*(ref balancedata3 + 4) = this.HighLight.Red;
				*(ref balancedata3 + 8) = this.HighLight.Green;
				*(ref balancedata3 + 12) = this.HighLight.Blue;
				result = <Module>.L_ColorIntensityBalance((_BITMAPHANDLE*)bitmap.ToPointer(), &balancedata, &balancedata2, &balancedata3, this.Luminance ? 1 : 0, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00006AE0 File Offset: 0x00005EE0
		public ColorIntensityBalanceCommand(ColorIntensityBalanceCommandData shadows, ColorIntensityBalanceCommandData midTone, ColorIntensityBalanceCommandData highLight, [MarshalAs(UnmanagedType.U1)] bool luminance)
		{
			this._shadows = shadows;
			this._midTone = midTone;
			this._highLight = highLight;
			this._luminance = luminance;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00006AA4 File Offset: 0x00005EA4
		public ColorIntensityBalanceCommand()
		{
			this._shadows = new ColorIntensityBalanceCommandData();
			this._midTone = new ColorIntensityBalanceCommandData();
			this._highLight = new ColorIntensityBalanceCommandData();
			this._luminance = false;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00006B10 File Offset: 0x00005F10
		public override string ToString()
		{
			return "Color Intensity Balance";
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00006B24 File Offset: 0x00005F24
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x00006B38 File Offset: 0x00005F38
		public ColorIntensityBalanceCommandData Shadows
		{
			get
			{
				return this._shadows;
			}
			set
			{
				this._shadows = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00006B4C File Offset: 0x00005F4C
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x00006B60 File Offset: 0x00005F60
		public ColorIntensityBalanceCommandData MidTone
		{
			get
			{
				return this._midTone;
			}
			set
			{
				this._midTone = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00006B74 File Offset: 0x00005F74
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x00006B88 File Offset: 0x00005F88
		public ColorIntensityBalanceCommandData HighLight
		{
			get
			{
				return this._highLight;
			}
			set
			{
				this._highLight = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00006B9C File Offset: 0x00005F9C
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00006BB0 File Offset: 0x00005FB0
		public bool Luminance
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._luminance;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._luminance = value;
			}
		}

		// Token: 0x04000548 RID: 1352
		private ColorIntensityBalanceCommandData _shadows;

		// Token: 0x04000549 RID: 1353
		private ColorIntensityBalanceCommandData _midTone;

		// Token: 0x0400054A RID: 1354
		private ColorIntensityBalanceCommandData _highLight;

		// Token: 0x0400054B RID: 1355
		private bool _luminance;
	}
}
