using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000220 RID: 544
	public class ChangeHueSaturationIntensityCommandData
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x00005E30 File Offset: 0x00005230
		internal ChangeHueSaturationIntensityCommandData(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00005DE8 File Offset: 0x000051E8
		public ChangeHueSaturationIntensityCommandData(int hue, int saturation, int intensity, int outerLow, int outerHigh, int innerLow, int innerHigh)
		{
			this._hue = hue;
			this._saturation = saturation;
			this._intensity = intensity;
			this._outerLow = outerLow;
			this._outerHigh = outerHigh;
			this._innerLow = innerLow;
			this._innerHigh = innerHigh;
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00005D98 File Offset: 0x00005198
		public ChangeHueSaturationIntensityCommandData()
		{
			this._hue = 0;
			this._saturation = 0;
			this._intensity = 0;
			this._outerLow = 0;
			this._outerHigh = 359;
			this._innerLow = 90;
			this._innerHigh = 180;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00005E4C File Offset: 0x0000524C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_HSIDATA* ptr = (_HSIDATA*)value.ToPointer();
			this._hue = *(int*)(ptr + 4L / (long)sizeof(_HSIDATA));
			this._saturation = *(int*)(ptr + 8L / (long)sizeof(_HSIDATA));
			this._intensity = *(int*)(ptr + 12L / (long)sizeof(_HSIDATA));
			this._outerLow = *(int*)(ptr + 16L / (long)sizeof(_HSIDATA));
			this._outerHigh = *(int*)(ptr + 20L / (long)sizeof(_HSIDATA));
			this._innerLow = *(int*)(ptr + 24L / (long)sizeof(_HSIDATA));
			this._innerHigh = *(int*)(ptr + 28L / (long)sizeof(_HSIDATA));
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00005EC8 File Offset: 0x000052C8
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_HSIDATA* ptr = (_HSIDATA*)value.ToPointer();
			*(int*)ptr = 32;
			*(int*)(ptr + 4L / (long)sizeof(_HSIDATA)) = this._hue;
			*(int*)(ptr + 8L / (long)sizeof(_HSIDATA)) = this._saturation;
			*(int*)(ptr + 12L / (long)sizeof(_HSIDATA)) = this._intensity;
			*(int*)(ptr + 16L / (long)sizeof(_HSIDATA)) = this._outerLow;
			*(int*)(ptr + 20L / (long)sizeof(_HSIDATA)) = this._outerHigh;
			*(int*)(ptr + 24L / (long)sizeof(_HSIDATA)) = this._innerLow;
			*(int*)(ptr + 28L / (long)sizeof(_HSIDATA)) = this._innerHigh;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00005F4C File Offset: 0x0000534C
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00005F60 File Offset: 0x00005360
		public int Hue
		{
			get
			{
				return this._hue;
			}
			set
			{
				this._hue = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00005F74 File Offset: 0x00005374
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00005F88 File Offset: 0x00005388
		public int Saturation
		{
			get
			{
				return this._saturation;
			}
			set
			{
				this._saturation = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00005F9C File Offset: 0x0000539C
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00005FB0 File Offset: 0x000053B0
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00005FC4 File Offset: 0x000053C4
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00005FD8 File Offset: 0x000053D8
		public int OuterLow
		{
			get
			{
				return this._outerLow;
			}
			set
			{
				this._outerLow = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00005FEC File Offset: 0x000053EC
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00006000 File Offset: 0x00005400
		public int OuterHigh
		{
			get
			{
				return this._outerHigh;
			}
			set
			{
				this._outerHigh = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00006014 File Offset: 0x00005414
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00006028 File Offset: 0x00005428
		public int InnerLow
		{
			get
			{
				return this._innerLow;
			}
			set
			{
				this._innerLow = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000603C File Offset: 0x0000543C
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x00006050 File Offset: 0x00005450
		public int InnerHigh
		{
			get
			{
				return this._innerHigh;
			}
			set
			{
				this._innerHigh = value;
			}
		}

		// Token: 0x04000530 RID: 1328
		private int _hue;

		// Token: 0x04000531 RID: 1329
		private int _saturation;

		// Token: 0x04000532 RID: 1330
		private int _intensity;

		// Token: 0x04000533 RID: 1331
		private int _outerLow;

		// Token: 0x04000534 RID: 1332
		private int _outerHigh;

		// Token: 0x04000535 RID: 1333
		private int _innerLow;

		// Token: 0x04000536 RID: 1334
		private int _innerHigh;
	}
}
