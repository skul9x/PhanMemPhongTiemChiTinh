using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000221 RID: 545
	public class ChangeHueSaturationIntensityCommand : RasterCommand
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0000618C File Offset: 0x0000558C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			_HSIDATA* ptr = null;
			int num;
			if (this.Data != null)
			{
				num = this.Data.Length;
			}
			else
			{
				num = 0;
			}
			int num2 = num;
			int result;
			try
			{
				if (num > 0)
				{
					ulong num3 = (ulong)((long)this.Data.Length);
					_HSIDATA* p = <Module>.new[]((num3 > 576460752303423487UL) ? ulong.MaxValue : (num3 * 32UL), ref <Module>.std.nothrow);
					ptr = <Module>.LT_Namespace.NewArray<struct\u0020_HSIDATA>(199, (char*)(&<Module>.??_C@_1GC@PBDHJJCF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAh?$AAa?$AAn?$AAg?$AAe?$AAH?$AAu?$AAe?$AAS?$AAa?$AAt?$AAu?$AAr?$AAa?$AAt?$AAi?$AAo?$AAn?$AAI?$AAn?$AAt?$AAe@), p);
					for (int i = 0; i < num2; i++)
					{
						_HSIDATA* ptr2 = (long)i * 32L + ptr / sizeof(_HSIDATA);
						*(int*)ptr2 = 32;
						*(int*)(ptr2 + 4L / (long)sizeof(_HSIDATA)) = this.Data[i].Hue;
						*(int*)(ptr2 + 8L / (long)sizeof(_HSIDATA)) = this.Data[i].Saturation;
						*(int*)(ptr2 + 12L / (long)sizeof(_HSIDATA)) = this.Data[i].Intensity;
						*(int*)(ptr2 + 16L / (long)sizeof(_HSIDATA)) = this.Data[i].OuterLow;
						*(int*)(ptr2 + 20L / (long)sizeof(_HSIDATA)) = this.Data[i].OuterHigh;
						*(int*)(ptr2 + 24L / (long)sizeof(_HSIDATA)) = this.Data[i].InnerLow;
						*(int*)(ptr2 + 28L / (long)sizeof(_HSIDATA)) = this.Data[i].InnerHigh;
					}
				}
				result = <Module>.L_ChangeHueSatIntBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Hue, this.Saturation, this.Intensity, ptr, (uint)num2, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (num2 > 0)
				{
					if (ptr != null)
					{
						LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 234, (char*)(&<Module>.??_C@_1GC@PBDHJJCF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAh?$AAa?$AAn?$AAg?$AAe?$AAH?$AAu?$AAe?$AAS?$AAa?$AAt?$AAu?$AAr?$AAa?$AAt?$AAi?$AAo?$AAn?$AAI?$AAn?$AAt?$AAe@));
					}
					<Module>.delete[]((void*)ptr);
				}
			}
			return result;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x000060A8 File Offset: 0x000054A8
		public ChangeHueSaturationIntensityCommand(int hue, int saturation, int intensity, ChangeHueSaturationIntensityCommandData[] data)
		{
			this._hue = hue;
			this._saturation = saturation;
			this._intensity = intensity;
			this._data = data;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00006064 File Offset: 0x00005464
		public ChangeHueSaturationIntensityCommand()
		{
			this._hue = 0;
			this._saturation = 0;
			this._intensity = 0;
			this._data = new ChangeHueSaturationIntensityCommandData[1];
			this._data[0] = new ChangeHueSaturationIntensityCommandData();
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000060D8 File Offset: 0x000054D8
		public override string ToString()
		{
			return "Change Hue Saturation Intensity";
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000060EC File Offset: 0x000054EC
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00006100 File Offset: 0x00005500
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00006114 File Offset: 0x00005514
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x00006128 File Offset: 0x00005528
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x0000613C File Offset: 0x0000553C
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00006150 File Offset: 0x00005550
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00006164 File Offset: 0x00005564
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00006178 File Offset: 0x00005578
		public ChangeHueSaturationIntensityCommandData[] Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		// Token: 0x04000537 RID: 1335
		private int _hue;

		// Token: 0x04000538 RID: 1336
		private int _saturation;

		// Token: 0x04000539 RID: 1337
		private int _intensity;

		// Token: 0x0400053A RID: 1338
		private ChangeHueSaturationIntensityCommandData[] _data;
	}
}
