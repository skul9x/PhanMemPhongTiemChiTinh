using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200025A RID: 602
	public class RomanMosaicCommand : RasterCommand
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x0000C4E0 File Offset: 0x0000B8E0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterColor color = this.Color;
			RasterColor color2 = this.Color;
			RasterColor color3 = this.Color;
			uint num = (uint)((uint)color2.G << 8);
			uint num2 = (uint)((int)color3.B << 16 | (int)num);
			uint num3 = (uint)color.R | num2;
			int result;
			try
			{
				result = <Module>.L_RomanMosaicBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.TileWidth, (uint)this.TileHeight, (uint)this.Border, (uint)this.ShadowAngle, (uint)this.ShadowThresh, num3, (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000C368 File Offset: 0x0000B768
		public RomanMosaicCommand(int tileWidth, int tileHeight, int border, ShadowCommandAngle shadowAngle, int shadowThresh, RasterColor color, RomanMosaicCommandFlags flags)
		{
			this._tileWidth = tileWidth;
			this._tileHeight = tileHeight;
			this._border = border;
			this._shadowAngle = shadowAngle;
			this._shadowThresh = shadowThresh;
			this._color = color;
			this._flags = flags;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0000C318 File Offset: 0x0000B718
		public RomanMosaicCommand()
		{
			this._tileWidth = 2;
			this._tileHeight = 2;
			this._border = 2;
			this._shadowAngle = ShadowCommandAngle.East;
			this._shadowThresh = 0;
			RasterColor color = new RasterColor(0, 0, 0);
			this._color = color;
			this._flags = RomanMosaicCommandFlags.Both;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0000C3B0 File Offset: 0x0000B7B0
		public override string ToString()
		{
			return "Roman Mosaic";
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0000C3C4 File Offset: 0x0000B7C4
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0000C454 File Offset: 0x0000B854
		public int TileWidth
		{
			get
			{
				return this._tileWidth;
			}
			set
			{
				this._tileWidth = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0000C3D8 File Offset: 0x0000B7D8
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0000C468 File Offset: 0x0000B868
		public int TileHeight
		{
			get
			{
				return this._tileHeight;
			}
			set
			{
				this._tileHeight = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0000C3EC File Offset: 0x0000B7EC
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0000C47C File Offset: 0x0000B87C
		public int Border
		{
			get
			{
				return this._border;
			}
			set
			{
				this._border = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0000C400 File Offset: 0x0000B800
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x0000C490 File Offset: 0x0000B890
		public ShadowCommandAngle ShadowAngle
		{
			get
			{
				return this._shadowAngle;
			}
			set
			{
				this._shadowAngle = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0000C414 File Offset: 0x0000B814
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0000C4A4 File Offset: 0x0000B8A4
		public int ShadowThresh
		{
			get
			{
				return this._shadowThresh;
			}
			set
			{
				this._shadowThresh = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000C428 File Offset: 0x0000B828
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0000C4B8 File Offset: 0x0000B8B8
		public RasterColor Color
		{
			get
			{
				return this._color;
			}
			set
			{
				this._color = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0000C440 File Offset: 0x0000B840
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x0000C4CC File Offset: 0x0000B8CC
		public RomanMosaicCommandFlags Flags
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

		// Token: 0x040006D3 RID: 1747
		private int _tileWidth;

		// Token: 0x040006D4 RID: 1748
		private int _tileHeight;

		// Token: 0x040006D5 RID: 1749
		private int _border;

		// Token: 0x040006D6 RID: 1750
		private ShadowCommandAngle _shadowAngle;

		// Token: 0x040006D7 RID: 1751
		private int _shadowThresh;

		// Token: 0x040006D8 RID: 1752
		private RasterColor _color;

		// Token: 0x040006D9 RID: 1753
		private RomanMosaicCommandFlags _flags;
	}
}
