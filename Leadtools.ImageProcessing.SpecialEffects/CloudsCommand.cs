using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000212 RID: 530
	public class CloudsCommand : RasterCommand
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x000062C8 File Offset: 0x000056C8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterColor backColor = this.BackColor;
			RasterColor backColor2 = this.BackColor;
			RasterColor backColor3 = this.BackColor;
			uint num = (uint)((uint)backColor2.G << 8);
			uint num2 = (uint)((int)backColor3.B << 16 | (int)num);
			uint num3 = (uint)backColor.R | num2;
			RasterColor cloudsColor = this.CloudsColor;
			RasterColor cloudsColor2 = this.CloudsColor;
			RasterColor cloudsColor3 = this.CloudsColor;
			uint num4 = (uint)((uint)cloudsColor2.G << 8);
			uint num5 = (uint)((int)cloudsColor3.B << 16 | (int)num4);
			uint num6 = (uint)cloudsColor.R | num5;
			int result;
			try
			{
				result = <Module>.L_CloudsBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Seed, (uint)this.Frequency, (uint)this.Density, (uint)this.Opacity, num3, num6, (uint)this.Type);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000614C File Offset: 0x0000554C
		public CloudsCommand(int seed, int frequency, int density, int opacity, RasterColor backColor, RasterColor cloudsColor, CloudsCommandType type)
		{
			this._seed = seed;
			this._frequency = frequency;
			this._density = density;
			this._opacity = opacity;
			this._backColor = backColor;
			this._cloudsColor = cloudsColor;
			this._type = type;
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000060E8 File Offset: 0x000054E8
		public CloudsCommand()
		{
			this._seed = 0;
			this._frequency = 4;
			this._density = 4;
			this._opacity = 0;
			RasterColor backColor = new RasterColor(0, 0, 0);
			this._backColor = backColor;
			RasterColor cloudsColor = new RasterColor(255, 255, 255);
			this._cloudsColor = cloudsColor;
			this._type = CloudsCommandType.Difference;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00006194 File Offset: 0x00005594
		public override string ToString()
		{
			return "Clouds Effect";
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x000061A8 File Offset: 0x000055A8
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000623C File Offset: 0x0000563C
		public int Seed
		{
			get
			{
				return this._seed;
			}
			set
			{
				this._seed = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000061BC File Offset: 0x000055BC
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00006250 File Offset: 0x00005650
		public int Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000061D0 File Offset: 0x000055D0
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00006264 File Offset: 0x00005664
		public int Density
		{
			get
			{
				return this._density;
			}
			set
			{
				this._density = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000061E4 File Offset: 0x000055E4
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00006278 File Offset: 0x00005678
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060003DE RID: 990 RVA: 0x000061F8 File Offset: 0x000055F8
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000628C File Offset: 0x0000568C
		public RasterColor BackColor
		{
			get
			{
				return this._backColor;
			}
			set
			{
				this._backColor = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00006210 File Offset: 0x00005610
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x000062A0 File Offset: 0x000056A0
		public RasterColor CloudsColor
		{
			get
			{
				return this._cloudsColor;
			}
			set
			{
				this._cloudsColor = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00006228 File Offset: 0x00005628
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x000062B4 File Offset: 0x000056B4
		public CloudsCommandType Type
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

		// Token: 0x04000531 RID: 1329
		private CloudsCommandType _type;

		// Token: 0x04000532 RID: 1330
		private int _seed;

		// Token: 0x04000533 RID: 1331
		private int _frequency;

		// Token: 0x04000534 RID: 1332
		private int _density;

		// Token: 0x04000535 RID: 1333
		private int _opacity;

		// Token: 0x04000536 RID: 1334
		private RasterColor _backColor;

		// Token: 0x04000537 RID: 1335
		private RasterColor _cloudsColor;
	}
}
