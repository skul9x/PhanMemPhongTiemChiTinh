using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000242 RID: 578
	public class GrayScaleToMultitoneCommand : RasterCommand
	{
		// Token: 0x060004AE RID: 1198 RVA: 0x000088E4 File Offset: 0x00007CE4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			tagRGBQUAD** ptr = null;
			uint* ptr2 = null;
			int num = (this.Gradient == null) ? 0 : this.Gradient.GetLength(0);
			int result;
			try
			{
				int num2;
				if (this.Colors != null)
				{
					num2 = this.Colors.Length;
				}
				else
				{
					num2 = 0;
				}
				int num3 = num2;
				if (num2 > 0)
				{
					ulong num4 = (ulong)((long)num2);
					uint* p = <Module>.new[]((num4 > 4611686018427387903UL) ? ulong.MaxValue : (num4 * 4UL), ref <Module>.std.nothrow);
					ptr2 = <Module>.LT_Namespace.NewArray<unsigned\u0020long>(85, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), p);
					if (ptr2 == null)
					{
						return -1;
					}
					for (int i = 0; i < num3; i++)
					{
						uint num5 = (uint)((uint)this.Colors[i].G << 8);
						uint num6 = (uint)((int)this.Colors[i].B << 16 | (int)num5);
						*(int*)((long)i * 4L + ptr2 / 4) = (int)((uint)this.Colors[i].R | num6);
					}
				}
				if (num > 0)
				{
					ulong num7 = (ulong)((long)num);
					tagRGBQUAD** p2 = <Module>.new[]((num7 > 2305843009213693951UL) ? ulong.MaxValue : (num7 * 8UL), ref <Module>.std.nothrow);
					ptr = <Module>.LT_Namespace.NewArray<struct\u0020tagRGBQUAD\u0020*>(97, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), p2);
					if (ptr == null)
					{
						if (ptr2 != null)
						{
							<Module>.LT_Namespace.DeleteArray<unsigned\u0020long>(101, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), ptr2);
						}
						return -1;
					}
					for (int j = 0; j < num; j++)
					{
						ulong num8 = (ulong)((long)this.Gradient.GetLength(1));
						tagRGBQUAD* p3 = <Module>.new[]((num8 > 4611686018427387903UL) ? ulong.MaxValue : (num8 * 4UL), ref <Module>.std.nothrow);
						tagRGBQUAD* ptr3 = <Module>.LT_Namespace.NewArray<struct\u0020tagRGBQUAD>(107, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), p3);
						*(long*)((long)j * 8L + ptr / 8) = ptr3;
						if (ptr3 == null)
						{
							if (ptr2 != null)
							{
								<Module>.LT_Namespace.DeleteArray<unsigned\u0020long>(111, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), ptr2);
							}
							for (int k = 0; k < j; k++)
							{
								<Module>.LT_Namespace.DeleteArray<struct\u0020tagRGBQUAD>(114, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), *(long*)((long)k * 8L + ptr / 8));
							}
							<Module>.LT_Namespace.DeleteArray<struct\u0020tagRGBQUAD\u0020*>(115, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@), ptr);
							return -1;
						}
					}
					for (int l = 0; l < num; l++)
					{
						for (int m = 0; m < this.Gradient.GetLength(1); m++)
						{
							tagRGBQUAD** ptr4 = (long)l * 8L + ptr / sizeof(tagRGBQUAD*);
							long num9 = (long)m * 4L;
							*(*(long*)ptr4 + num9 + 2L) = this.Gradient[l, m].R;
							*(*(long*)ptr4 + num9 + 1L) = this.Gradient[l, m].G;
							*(num9 + *(long*)ptr4) = this.Gradient[l, m].B;
						}
					}
				}
				result = <Module>.L_GrayScaleToMultitone((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Tone, (uint)this.Distribution, ptr2, ptr, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (ptr != null)
				{
					long num10 = 0L;
					long num11 = (long)num;
					if (0L < num11)
					{
						do
						{
							tagRGBQUAD* ptr5 = *(long*)(num10 * 8L / (long)sizeof(tagRGBQUAD*) + ptr);
							if (ptr5 != null)
							{
								LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr5, 150, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@));
							}
							<Module>.delete[]((void*)ptr5);
							num10 += 1L;
						}
						while (num10 < num11);
					}
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 152, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@));
					<Module>.delete[]((void*)ptr);
				}
				if (ptr2 != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 156, (char*)(&<Module>.??_C@_1FC@KADFFFKC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAr?$AAa?$AAy?$AAs?$AAc?$AAa?$AAl?$AAe?$AAT?$AAo?$AAM?$AAu?$AAl?$AAt?$AAi?$AAt?$AAo?$AAn?$AAe?$AAC?$AAo?$AAm@));
					<Module>.delete[]((void*)ptr2);
				}
			}
			return result;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000087C8 File Offset: 0x00007BC8
		public GrayScaleToMultitoneCommand()
		{
			this._tone = GrayScaleToMultitoneCommandToneType.Monotone;
			this._distribution = GrayScaleToMultitoneCommandDistributionType.Linear;
			this._colors = null;
			this._gradient = new RasterColor[4, 256];
			this._type = GrayScaleToDuotoneCommandMixingType.ReplaceOldWithNew;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00008808 File Offset: 0x00007C08
		public override string ToString()
		{
			return "Grayscale To Multitone";
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000881C File Offset: 0x00007C1C
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00008880 File Offset: 0x00007C80
		public GrayScaleToMultitoneCommandToneType Tone
		{
			get
			{
				return this._tone;
			}
			set
			{
				this._tone = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00008830 File Offset: 0x00007C30
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x00008894 File Offset: 0x00007C94
		public GrayScaleToMultitoneCommandDistributionType Distribution
		{
			get
			{
				return this._distribution;
			}
			set
			{
				this._distribution = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x00008844 File Offset: 0x00007C44
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x000088A8 File Offset: 0x00007CA8
		public RasterColor[] Colors
		{
			get
			{
				return this._colors;
			}
			set
			{
				this._colors = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00008858 File Offset: 0x00007C58
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x000088BC File Offset: 0x00007CBC
		public RasterColor[,] Gradient
		{
			get
			{
				return this._gradient;
			}
			set
			{
				this._gradient = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000886C File Offset: 0x00007C6C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x000088D0 File Offset: 0x00007CD0
		public GrayScaleToDuotoneCommandMixingType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x04000599 RID: 1433
		private GrayScaleToMultitoneCommandToneType _tone;

		// Token: 0x0400059A RID: 1434
		private GrayScaleToMultitoneCommandDistributionType _distribution;

		// Token: 0x0400059B RID: 1435
		private RasterColor[] _colors;

		// Token: 0x0400059C RID: 1436
		private RasterColor[,] _gradient;

		// Token: 0x0400059D RID: 1437
		private GrayScaleToDuotoneCommandMixingType _type;
	}
}
