using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000214 RID: 532
	public class ColoredBallsCommand : RasterCommand
	{
		// Token: 0x060003E4 RID: 996 RVA: 0x000066C4 File Offset: 0x00005AC4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			uint* ptr = null;
			int result;
			try
			{
				RasterColor highLightColor = this.HighLightColor;
				RasterColor highLightColor2 = this.HighLightColor;
				RasterColor highLightColor3 = this.HighLightColor;
				uint num = (uint)((uint)highLightColor2.G << 8);
				uint num2 = (uint)((int)highLightColor3.B << 16 | (int)num);
				uint num3 = (uint)highLightColor.R | num2;
				RasterColor backGroundColor = this.BackGroundColor;
				RasterColor backGroundColor2 = this.BackGroundColor;
				RasterColor backGroundColor3 = this.BackGroundColor;
				uint num4 = (uint)((uint)backGroundColor2.G << 8);
				uint num5 = (uint)((int)backGroundColor3.B << 16 | (int)num4);
				uint num6 = (uint)backGroundColor.R | num5;
				RasterColor shadingColor = this.ShadingColor;
				RasterColor shadingColor2 = this.ShadingColor;
				RasterColor shadingColor3 = this.ShadingColor;
				uint num7 = (uint)((uint)shadingColor2.G << 8);
				uint num8 = (uint)((int)shadingColor3.B << 16 | (int)num7);
				uint num9 = (uint)shadingColor.R | num8;
				RasterColor[] ballColors = this._ballColors;
				int num10;
				if (ballColors == null)
				{
					num10 = 0;
				}
				else
				{
					num10 = ballColors.Length;
				}
				int num11 = num10;
				if (num10 > 0)
				{
					ulong num12 = (ulong)((long)num10);
					uint* p = <Module>.new[]((num12 > 4611686018427387903UL) ? ulong.MaxValue : (num12 * 4UL), ref <Module>.std.nothrow);
					ptr = <Module>.LT_Namespace.NewArray<unsigned\u0020long>(178, (char*)(&<Module>.??_C@_1EC@DNPODPOF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAe?$AAd?$AAB?$AAa?$AAl?$AAl?$AAs?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@), p);
				}
				else
				{
					ptr = null;
				}
				for (int i = 0; i < num11; i++)
				{
					uint num13 = (uint)((uint)this._ballColors[i].G << 8);
					uint num14 = (uint)((int)this._ballColors[i].B << 16 | (int)num13);
					*(int*)((long)i * 4L + ptr / 4) = (int)((uint)this._ballColors[i].R | num14);
				}
				result = <Module>.L_ColoredBallsBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.NumberOfBalls, (uint)this.Size, (uint)this.SizeVariation, this.HighLightAngle, num3, num6, num9, ptr, (uint)num11, (uint)this.BallColorOpacity, (uint)this.BallColorOpacityVariation, (uint)this.Ripple, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
				if (ptr != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 191, (char*)(&<Module>.??_C@_1EC@DNPODPOF@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAe?$AAd?$AAB?$AAa?$AAl?$AAl?$AAs?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp@));
				}
				<Module>.delete[]((void*)ptr);
			}
			return result;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00006454 File Offset: 0x00005854
		public ColoredBallsCommand(int numberOfBalls, int size, int sizeVariation, int highLightAngle, RasterColor highLightColor, RasterColor backGroundColor, RasterColor shadingColor, int ripple, RasterColor[] ballColors, int ballColorOpacity, int ballColorOpacityVariation, ColoredBallsCommandFlags flags)
		{
			this._numberOfBalls = numberOfBalls;
			this._size = size;
			this._sizeVariation = sizeVariation;
			this._highLightAngle = highLightAngle;
			this._highLightColor = highLightColor;
			this._backGroundColor = backGroundColor;
			this._shadingColor = shadingColor;
			this._ripple = ripple;
			this._flags = flags;
			this._ballColorOpacity = ballColorOpacity;
			this._ballColors = ballColors;
			this._ballColorOpacityVariation = ballColorOpacityVariation;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x000063A4 File Offset: 0x000057A4
		public ColoredBallsCommand()
		{
			this._numberOfBalls = 50;
			this._size = 10;
			this._sizeVariation = 50;
			this._highLightAngle = 225;
			RasterColor highLightColor = new RasterColor(255, 255, 255);
			this._highLightColor = highLightColor;
			RasterColor backGroundColor = new RasterColor(255, 255, 255);
			this._backGroundColor = backGroundColor;
			RasterColor shadingColor = new RasterColor(255, 0, 0);
			this._shadingColor = shadingColor;
			this._ripple = 0;
			this._ballColorOpacity = 64;
			this._ballColorOpacityVariation = 5;
			this._ballColors = null;
			this._flags = (ColoredBallsCommandFlags.BallsColorOpacity | ColoredBallsCommandFlags.BackGroundImage | ColoredBallsCommandFlags.Sticker | ColoredBallsCommandFlags.ShadingCircular);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000064C4 File Offset: 0x000058C4
		public override string ToString()
		{
			return "Colored Balls";
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000064D8 File Offset: 0x000058D8
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000064EC File Offset: 0x000058EC
		public int NumberOfBalls
		{
			get
			{
				return this._numberOfBalls;
			}
			set
			{
				this._numberOfBalls = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00006500 File Offset: 0x00005900
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00006514 File Offset: 0x00005914
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00006528 File Offset: 0x00005928
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000653C File Offset: 0x0000593C
		public int SizeVariation
		{
			get
			{
				return this._sizeVariation;
			}
			set
			{
				this._sizeVariation = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00006550 File Offset: 0x00005950
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00006564 File Offset: 0x00005964
		public int HighLightAngle
		{
			get
			{
				return this._highLightAngle;
			}
			set
			{
				this._highLightAngle = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00006578 File Offset: 0x00005978
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00006590 File Offset: 0x00005990
		public RasterColor HighLightColor
		{
			get
			{
				return this._highLightColor;
			}
			set
			{
				this._highLightColor = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000065A4 File Offset: 0x000059A4
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x000065BC File Offset: 0x000059BC
		public RasterColor BackGroundColor
		{
			get
			{
				return this._backGroundColor;
			}
			set
			{
				this._backGroundColor = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000065D0 File Offset: 0x000059D0
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x000065E8 File Offset: 0x000059E8
		public RasterColor ShadingColor
		{
			get
			{
				return this._shadingColor;
			}
			set
			{
				this._shadingColor = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000065FC File Offset: 0x000059FC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00006610 File Offset: 0x00005A10
		public int Ripple
		{
			get
			{
				return this._ripple;
			}
			set
			{
				this._ripple = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00006624 File Offset: 0x00005A24
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00006638 File Offset: 0x00005A38
		public ColoredBallsCommandFlags Flags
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x0000664C File Offset: 0x00005A4C
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00006660 File Offset: 0x00005A60
		public int BallColorOpacity
		{
			get
			{
				return this._ballColorOpacity;
			}
			set
			{
				this._ballColorOpacity = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00006674 File Offset: 0x00005A74
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00006688 File Offset: 0x00005A88
		public int BallColorOpacityVariation
		{
			get
			{
				return this._ballColorOpacityVariation;
			}
			set
			{
				this._ballColorOpacityVariation = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000669C File Offset: 0x00005A9C
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x000066B0 File Offset: 0x00005AB0
		public RasterColor[] BallColors
		{
			get
			{
				return this._ballColors;
			}
			set
			{
				this._ballColors = value;
			}
		}

		// Token: 0x0400053C RID: 1340
		private int _numberOfBalls;

		// Token: 0x0400053D RID: 1341
		private int _size;

		// Token: 0x0400053E RID: 1342
		private int _sizeVariation;

		// Token: 0x0400053F RID: 1343
		private int _highLightAngle;

		// Token: 0x04000540 RID: 1344
		private RasterColor _highLightColor;

		// Token: 0x04000541 RID: 1345
		private RasterColor _backGroundColor;

		// Token: 0x04000542 RID: 1346
		private RasterColor _shadingColor;

		// Token: 0x04000543 RID: 1347
		private int _ripple;

		// Token: 0x04000544 RID: 1348
		private ColoredBallsCommandFlags _flags;

		// Token: 0x04000545 RID: 1349
		private int _ballColorOpacity;

		// Token: 0x04000546 RID: 1350
		private int _ballColorOpacityVariation;

		// Token: 0x04000547 RID: 1351
		private RasterColor[] _ballColors;
	}
}
