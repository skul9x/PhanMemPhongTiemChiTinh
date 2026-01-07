using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200023E RID: 574
	public class PerlinCommand : RasterCommand
	{
		// Token: 0x06000559 RID: 1369 RVA: 0x0000A230 File Offset: 0x00009630
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor backcolor = this.Backcolor;
				RasterColor backcolor2 = this.Backcolor;
				RasterColor backcolor3 = this.Backcolor;
				uint num = (uint)((uint)backcolor2.G << 8);
				uint num2 = (uint)((int)backcolor3.B << 16 | (int)num);
				uint num3 = (uint)backcolor.R | num2;
				RasterColor perlinColor = this.PerlinColor;
				RasterColor perlinColor2 = this.PerlinColor;
				RasterColor perlinColor3 = this.PerlinColor;
				uint num4 = (uint)((uint)perlinColor2.G << 8);
				uint num5 = (uint)((int)perlinColor3.B << 16 | (int)num4);
				uint num6 = (uint)perlinColor.R | num5;
				result = <Module>.L_PerlinBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.Seed, (uint)this.Frequency, (uint)this.Iteration, (uint)this.Opacity, num3, num6, this.XCircle, this.YCircle, this.FreqLayout, this.DenLayout, (uint)this.PerlinFlags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00009FF4 File Offset: 0x000093F4
		public PerlinCommand(int seed, int frequency, int iteration, int opacity, RasterColor backColor, RasterColor perlinColor, int xCircle, int yCircle, int freqLayout, int denLayout, NoiseLayoutType perlinFlags)
		{
			this._seed = seed;
			this._frequency = frequency;
			this._iteration = iteration;
			this._opacity = opacity;
			this._backcolor = backColor;
			this._perlincolor = perlinColor;
			this._xcircle = xCircle;
			this._ycircle = yCircle;
			this._freqlayout = freqLayout;
			this._denlayout = denLayout;
			this._perlinflags = perlinFlags;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00009F78 File Offset: 0x00009378
		public PerlinCommand()
		{
			this._seed = 0;
			this._frequency = 16;
			this._iteration = 8;
			this._opacity = 50;
			RasterColor backcolor = new RasterColor(0, 0, 0);
			this._backcolor = backcolor;
			RasterColor perlincolor = new RasterColor(255, 0, 0);
			this._perlincolor = perlincolor;
			this._xcircle = 0;
			this._ycircle = 0;
			this._freqlayout = 5;
			this._denlayout = 10;
			this._perlinflags = NoiseLayoutType.PF_Combine;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0000A05C File Offset: 0x0000945C
		public override string ToString()
		{
			return "Perlin";
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000A070 File Offset: 0x00009470
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0000A084 File Offset: 0x00009484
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000A098 File Offset: 0x00009498
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0000A0AC File Offset: 0x000094AC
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

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000A0C0 File Offset: 0x000094C0
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0000A0D4 File Offset: 0x000094D4
		public int Iteration
		{
			get
			{
				return this._iteration;
			}
			set
			{
				this._iteration = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000A0E8 File Offset: 0x000094E8
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x0000A0FC File Offset: 0x000094FC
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000A110 File Offset: 0x00009510
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x0000A128 File Offset: 0x00009528
		public RasterColor Backcolor
		{
			get
			{
				return this._backcolor;
			}
			set
			{
				this._backcolor = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000A13C File Offset: 0x0000953C
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x0000A154 File Offset: 0x00009554
		public RasterColor PerlinColor
		{
			get
			{
				return this._perlincolor;
			}
			set
			{
				this._perlincolor = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0000A168 File Offset: 0x00009568
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x0000A17C File Offset: 0x0000957C
		public int XCircle
		{
			get
			{
				return this._xcircle;
			}
			set
			{
				this._xcircle = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0000A190 File Offset: 0x00009590
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x0000A1A4 File Offset: 0x000095A4
		public int YCircle
		{
			get
			{
				return this._ycircle;
			}
			set
			{
				this._ycircle = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0000A1B8 File Offset: 0x000095B8
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x0000A1CC File Offset: 0x000095CC
		public int FreqLayout
		{
			get
			{
				return this._freqlayout;
			}
			set
			{
				this._freqlayout = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0000A1E0 File Offset: 0x000095E0
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0000A1F4 File Offset: 0x000095F4
		public int DenLayout
		{
			get
			{
				return this._denlayout;
			}
			set
			{
				this._denlayout = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0000A208 File Offset: 0x00009608
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0000A21C File Offset: 0x0000961C
		public NoiseLayoutType PerlinFlags
		{
			get
			{
				return this._perlinflags;
			}
			set
			{
				this._perlinflags = value;
			}
		}

		// Token: 0x04000624 RID: 1572
		private int _seed;

		// Token: 0x04000625 RID: 1573
		private int _frequency;

		// Token: 0x04000626 RID: 1574
		private int _iteration;

		// Token: 0x04000627 RID: 1575
		private int _opacity;

		// Token: 0x04000628 RID: 1576
		private RasterColor _backcolor;

		// Token: 0x04000629 RID: 1577
		private RasterColor _perlincolor;

		// Token: 0x0400062A RID: 1578
		private int _xcircle;

		// Token: 0x0400062B RID: 1579
		private int _ycircle;

		// Token: 0x0400062C RID: 1580
		private int _freqlayout;

		// Token: 0x0400062D RID: 1581
		private int _denlayout;

		// Token: 0x0400062E RID: 1582
		private NoiseLayoutType _perlinflags;
	}
}
