using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000263 RID: 611
	public class VignnetCommand : RasterCommand
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x0000D024 File Offset: 0x0000C424
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_tagVIGNETTEINFO tagVIGNETTEINFO = 36;
				RasterColor vignetteColor = this.VignetteColor;
				RasterColor vignetteColor2 = this.VignetteColor;
				RasterColor vignetteColor3 = this.VignetteColor;
				uint num = (uint)((uint)vignetteColor2.G << 8);
				uint num2 = (uint)((int)vignetteColor3.B << 16 | (int)num);
				*(ref tagVIGNETTEINFO + 28) = (int)((uint)vignetteColor.R | num2);
				*(ref tagVIGNETTEINFO + 12) = this.Fading;
				*(ref tagVIGNETTEINFO + 32) = (int)this.Flags;
				*(ref tagVIGNETTEINFO + 16) = this.FadingRate;
				*(ref tagVIGNETTEINFO + 24) = this.Height;
				*(ref tagVIGNETTEINFO + 20) = this.Width;
				LeadPoint origin = this.Origin;
				*(ref tagVIGNETTEINFO + 4) = origin.X;
				LeadPoint origin2 = this.Origin;
				*(ref tagVIGNETTEINFO + 8) = origin2.Y;
				result = <Module>.L_VignetteBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &tagVIGNETTEINFO, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0000CE68 File Offset: 0x0000C268
		public VignnetCommand(LeadPoint origin, int fading, int fadingRate, int width, RasterColor vignetteColor, VignnetCommandFlags flags)
		{
			this._origin = origin;
			this._fading = fading;
			this._fadingRate = fadingRate;
			this._width = width;
			this._vignetteColor = vignetteColor;
			this._flags = flags;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0000CEA8 File Offset: 0x0000C2A8
		public VignnetCommand(LeadPoint origin, int fading, int fadingRate, int width, int height, RasterColor vignetteColor, VignnetCommandFlags flags)
		{
			this._origin = origin;
			this._fading = fading;
			this._fadingRate = fadingRate;
			this._width = width;
			this._height = height;
			this._vignetteColor = vignetteColor;
			this._flags = flags;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0000CE04 File Offset: 0x0000C204
		public VignnetCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._origin = empty;
			this._fading = 0;
			this._fadingRate = 50;
			this._width = 1;
			this._height = 1;
			RasterColor vignetteColor = new RasterColor(255, 255, 255);
			this._vignetteColor = vignetteColor;
			this._flags = VignnetCommandFlags.Circle;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0000CEF0 File Offset: 0x0000C2F0
		public override string ToString()
		{
			return "Vignnet Effect";
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0000CF90 File Offset: 0x0000C390
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0000CF04 File Offset: 0x0000C304
		public LeadPoint Origin
		{
			get
			{
				return this._origin;
			}
			set
			{
				this._origin = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0000CFA8 File Offset: 0x0000C3A8
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0000CF18 File Offset: 0x0000C318
		public int Fading
		{
			get
			{
				return this._fading;
			}
			set
			{
				this._fading = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0000CFBC File Offset: 0x0000C3BC
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0000CF2C File Offset: 0x0000C32C
		public int FadingRate
		{
			get
			{
				return this._fadingRate;
			}
			set
			{
				this._fadingRate = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0000CFD0 File Offset: 0x0000C3D0
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0000CF40 File Offset: 0x0000C340
		public int Width
		{
			get
			{
				return this._width;
			}
			set
			{
				this._width = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0000CFE4 File Offset: 0x0000C3E4
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0000CF54 File Offset: 0x0000C354
		public int Height
		{
			get
			{
				return this._height;
			}
			set
			{
				this._height = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0000CFF8 File Offset: 0x0000C3F8
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0000CF68 File Offset: 0x0000C368
		public RasterColor VignetteColor
		{
			get
			{
				return this._vignetteColor;
			}
			set
			{
				this._vignetteColor = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0000D010 File Offset: 0x0000C410
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0000CF7C File Offset: 0x0000C37C
		public VignnetCommandFlags Flags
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

		// Token: 0x04000706 RID: 1798
		private LeadPoint _origin;

		// Token: 0x04000707 RID: 1799
		private int _fading;

		// Token: 0x04000708 RID: 1800
		private int _fadingRate;

		// Token: 0x04000709 RID: 1801
		private int _width;

		// Token: 0x0400070A RID: 1802
		private int _height;

		// Token: 0x0400070B RID: 1803
		private RasterColor _vignetteColor;

		// Token: 0x0400070C RID: 1804
		private VignnetCommandFlags _flags;
	}
}
