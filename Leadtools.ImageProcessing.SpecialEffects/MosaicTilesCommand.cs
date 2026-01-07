using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200023A RID: 570
	public class MosaicTilesCommand : RasterCommand
	{
		// Token: 0x06000536 RID: 1334 RVA: 0x00009CFC File Offset: 0x000090FC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_tagMOSAICTILESINFO tagMOSAICTILESINFO = 48;
				*(ref tagMOSAICTILESINFO + 4) = this.Opacity;
				*(ref tagMOSAICTILESINFO + 8) = this.PenWidth;
				*(ref tagMOSAICTILESINFO + 12) = this.TileWidth;
				*(ref tagMOSAICTILESINFO + 16) = this.TileHeight;
				LeadPoint origin = this.Origin;
				*(ref tagMOSAICTILESINFO + 20) = origin.X;
				LeadPoint origin2 = this.Origin;
				*(ref tagMOSAICTILESINFO + 24) = origin2.Y;
				*(ref tagMOSAICTILESINFO + 28) = (int)this.Flags;
				*(ref tagMOSAICTILESINFO + 32) = (int)this.ShadowAngle;
				*(ref tagMOSAICTILESINFO + 36) = this.ShadowThreshold;
				RasterColor borderColor = this.BorderColor;
				RasterColor borderColor2 = this.BorderColor;
				RasterColor borderColor3 = this.BorderColor;
				uint num = (uint)((uint)borderColor2.G << 8);
				uint num2 = (uint)((int)borderColor3.B << 16 | (int)num);
				*(ref tagMOSAICTILESINFO + 40) = (int)((uint)borderColor.R | num2);
				RasterColor tilesColor = this.TilesColor;
				RasterColor tilesColor2 = this.TilesColor;
				RasterColor tilesColor3 = this.TilesColor;
				uint num3 = (uint)((uint)tilesColor2.G << 8);
				uint num4 = (uint)((int)tilesColor3.B << 16 | (int)num3);
				*(ref tagMOSAICTILESINFO + 44) = (int)((uint)tilesColor.R | num4);
				result = <Module>.L_MosaicTilesBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &tagMOSAICTILESINFO, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00009AEC File Offset: 0x00008EEC
		public MosaicTilesCommand(int opacity, int penWidth, LeadPoint origin, int tileWidth, int tileHeight, ShadowCommandAngle shadowAngle, int shadowThreshold, RasterColor borderColor, RasterColor tilesColor, MosaicTilesCommandFlags flags)
		{
			this._opacity = opacity;
			this._penWidth = penWidth;
			this._origin = origin;
			this._tileWidth = tileWidth;
			this._tileHeight = tileHeight;
			this._shadowAngle = shadowAngle;
			this._shadowThreshold = shadowThreshold;
			this._flags = flags;
			this._borderColor = borderColor;
			this._tilesColor = tilesColor;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00009A94 File Offset: 0x00008E94
		public MosaicTilesCommand(int opacity, int penWidth, int tileWidth, int tileHeight, ShadowCommandAngle shadowAngle, int shadowThreshold, RasterColor borderColor, RasterColor tilesColor, MosaicTilesCommandFlags flags)
		{
			this._opacity = opacity;
			this._penWidth = penWidth;
			this._tileWidth = tileWidth;
			this._tileHeight = tileHeight;
			this._shadowAngle = shadowAngle;
			this._shadowThreshold = shadowThreshold;
			this._flags = flags;
			this._borderColor = borderColor;
			this._tilesColor = tilesColor;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00009A14 File Offset: 0x00008E14
		public MosaicTilesCommand()
		{
			this._opacity = 0;
			this._penWidth = 1;
			this._tileWidth = 1;
			this._tileHeight = 1;
			this._shadowAngle = ShadowCommandAngle.East;
			this._shadowThreshold = 0;
			LeadPoint empty = LeadPoint.Empty;
			this._origin = empty;
			this._flags = MosaicTilesCommandFlags.ShadowFlat;
			RasterColor borderColor = new RasterColor(0, 0, 0);
			this._borderColor = borderColor;
			RasterColor tilesColor = new RasterColor(255, 255, 255);
			this._tilesColor = tilesColor;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00009B4C File Offset: 0x00008F4C
		public override string ToString()
		{
			return "Mosaic Tiles Effect";
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00009C28 File Offset: 0x00009028
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00009B60 File Offset: 0x00008F60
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00009C3C File Offset: 0x0000903C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00009B74 File Offset: 0x00008F74
		public int PenWidth
		{
			get
			{
				return this._penWidth;
			}
			set
			{
				this._penWidth = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00009C50 File Offset: 0x00009050
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00009B88 File Offset: 0x00008F88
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

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00009C64 File Offset: 0x00009064
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00009B9C File Offset: 0x00008F9C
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

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x00009C78 File Offset: 0x00009078
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x00009BB0 File Offset: 0x00008FB0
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00009C90 File Offset: 0x00009090
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x00009BC4 File Offset: 0x00008FC4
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

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00009CA4 File Offset: 0x000090A4
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00009BD8 File Offset: 0x00008FD8
		public int ShadowThreshold
		{
			get
			{
				return this._shadowThreshold;
			}
			set
			{
				this._shadowThreshold = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00009CB8 File Offset: 0x000090B8
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00009BEC File Offset: 0x00008FEC
		public RasterColor BorderColor
		{
			get
			{
				return this._borderColor;
			}
			set
			{
				this._borderColor = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00009CD0 File Offset: 0x000090D0
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x00009C00 File Offset: 0x00009000
		public RasterColor TilesColor
		{
			get
			{
				return this._tilesColor;
			}
			set
			{
				this._tilesColor = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00009CE8 File Offset: 0x000090E8
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00009C14 File Offset: 0x00009014
		public MosaicTilesCommandFlags Flags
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

		// Token: 0x04000608 RID: 1544
		private int _opacity;

		// Token: 0x04000609 RID: 1545
		private int _penWidth;

		// Token: 0x0400060A RID: 1546
		private int _tileWidth;

		// Token: 0x0400060B RID: 1547
		private int _tileHeight;

		// Token: 0x0400060C RID: 1548
		private LeadPoint _origin;

		// Token: 0x0400060D RID: 1549
		private ShadowCommandAngle _shadowAngle;

		// Token: 0x0400060E RID: 1550
		private int _shadowThreshold;

		// Token: 0x0400060F RID: 1551
		private RasterColor _borderColor;

		// Token: 0x04000610 RID: 1552
		private RasterColor _tilesColor;

		// Token: 0x04000611 RID: 1553
		private MosaicTilesCommandFlags _flags;
	}
}
