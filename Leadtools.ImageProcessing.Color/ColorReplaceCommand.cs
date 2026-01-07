using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200022F RID: 559
	public class ColorReplaceCommand : RasterCommand
	{
		// Token: 0x06000441 RID: 1089 RVA: 0x00007740 File Offset: 0x00006B40
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			_COLORREPLACE* ptr = null;
			int result;
			try
			{
				int num;
				if (this.Colors != null)
				{
					num = this.Colors.Length;
				}
				else
				{
					num = 0;
				}
				int num2 = num;
				if (num > 0)
				{
					ulong num3 = (ulong)((long)num);
					_COLORREPLACE* p = <Module>.new[]((num3 > 1537228672809129301UL) ? ulong.MaxValue : (num3 * 12UL), ref <Module>.std.nothrow);
					ptr = <Module>.LT_Namespace.NewArray<struct\u0020_COLORREPLACE>(135, (char*)(&<Module>.??_C@_1EC@JGFFEKKM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAp?$AAl?$AAa?$AAc?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@), p);
					for (int i = 0; i < num2; i++)
					{
						_COLORREPLACE* ptr2 = (long)i * 12L + ptr / sizeof(_COLORREPLACE);
						*(int*)ptr2 = 0;
						*(int*)(ptr2 + 8L / (long)sizeof(_COLORREPLACE)) = this.Colors[i].Fuzziness;
						RasterColor color = this.Colors[i].Color;
						RasterColor color2 = this.Colors[i].Color;
						RasterColor color3 = this.Colors[i].Color;
						uint num4 = (uint)((uint)color2.G << 8);
						uint num5 = (uint)((int)color3.B << 16 | (int)num4);
						*(int*)(ptr2 + 4L / (long)sizeof(_COLORREPLACE)) = (int)((uint)color.R | num5);
						*(int*)ptr2 = 12;
					}
				}
				result = <Module>.L_ColorReplaceBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, (uint)num2, this.Hue, this.Saturation, this.Brightness, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 158, (char*)(&<Module>.??_C@_1EC@JGFFEKKM@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAp?$AAl?$AAa?$AAc?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@));
				}
				<Module>.delete[]((void*)ptr);
			}
			return result;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0000765C File Offset: 0x00006A5C
		public ColorReplaceCommand(ColorReplaceCommandColor[] colors, int hue, int saturation, int brightness)
		{
			this._colors = colors;
			this._hue = hue;
			this._saturation = saturation;
			this._brightness = brightness;
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00007618 File Offset: 0x00006A18
		public ColorReplaceCommand()
		{
			this._colors = new ColorReplaceCommandColor[1];
			this._colors[0] = new ColorReplaceCommandColor();
			this._hue = 0;
			this._saturation = 0;
			this._brightness = 0;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0000768C File Offset: 0x00006A8C
		public override string ToString()
		{
			return "Color Replace";
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000076A0 File Offset: 0x00006AA0
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000076B4 File Offset: 0x00006AB4
		public ColorReplaceCommandColor[] Colors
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x000076C8 File Offset: 0x00006AC8
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x000076DC File Offset: 0x00006ADC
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000076F0 File Offset: 0x00006AF0
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00007704 File Offset: 0x00006B04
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00007718 File Offset: 0x00006B18
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0000772C File Offset: 0x00006B2C
		public int Brightness
		{
			get
			{
				return this._brightness;
			}
			set
			{
				this._brightness = value;
			}
		}

		// Token: 0x0400055B RID: 1371
		private ColorReplaceCommandColor[] _colors;

		// Token: 0x0400055C RID: 1372
		private int _hue;

		// Token: 0x0400055D RID: 1373
		private int _saturation;

		// Token: 0x0400055E RID: 1374
		private int _brightness;
	}
}
