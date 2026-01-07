using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020D RID: 525
	public class BricksTextureCommand : RasterCommand
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00005A04 File Offset: 0x00004E04
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor mortarColor = this.MortarColor;
				result = <Module>.L_BricksTextureBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), (uint)this.BricksWidth, (uint)this.BricksHeight, (uint)this.OffsetX, (uint)this.OffsetY, (uint)this.EdgeWidth, (uint)this.MortarWidth, (uint)this.ShadeAngle, (uint)this.RowDifference, (uint)this.MortarRoughness, (uint)this.MortarRoughnessEvenness, (uint)this.BricksRoughness, (uint)this.BricksRoughnessEvenness, mortarColor.ToRgb(), (uint)this.Flags);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000573C File Offset: 0x00004B3C
		public BricksTextureCommand(int bricksWidth, int bricksHeight, int edgeWidth, int mortarWidth, int mortarRoughness, int mortarRoughnessEvenness, int bricksRoughness, int bricksRoughnessEvenness, int shadeAngle, RasterColor mortarColor, BricksTextureCommandFlags flags, int offsetX, int offsetY, int rowDifference)
		{
			this._bricksWidth = bricksWidth;
			this._bricksHeight = bricksHeight;
			this._edgeWidth = edgeWidth;
			this._mortarWidth = mortarWidth;
			this._mortarRoughness = mortarRoughness;
			this._mortarRoughnessEvenness = mortarRoughnessEvenness;
			this._bricksRoughness = bricksRoughness;
			this._bricksRoughnessEvenness = bricksRoughnessEvenness;
			this._shadeAngle = shadeAngle;
			this._mortarColor = mortarColor;
			this._flags = flags;
			this._offsetX = offsetX;
			this._offsetY = offsetY;
			this._rowDifference = rowDifference;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000056AC File Offset: 0x00004AAC
		public BricksTextureCommand(int bricksWidth, int bricksHeight, int edgeWidth, int mortarWidth, int mortarRoughness, int mortarRoughnessEvenness, int bricksRoughness, int bricksRoughnessEvenness, int shadeAngle, RasterColor mortarColor, BricksTextureCommandFlags flags)
		{
			this._bricksWidth = bricksWidth;
			this._bricksHeight = bricksHeight;
			this._edgeWidth = edgeWidth;
			this._mortarWidth = mortarWidth;
			this._mortarRoughness = mortarRoughness;
			this._mortarRoughnessEvenness = mortarRoughnessEvenness;
			this._bricksRoughness = bricksRoughness;
			this._bricksRoughnessEvenness = bricksRoughnessEvenness;
			this._shadeAngle = shadeAngle;
			this._mortarColor = mortarColor;
			this._flags = flags;
			this._offsetX = 0;
			this._offsetY = 0;
			this._rowDifference = (this._mortarWidth * 2 + this._bricksWidth) / 2;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00005614 File Offset: 0x00004A14
		public BricksTextureCommand(int bricksWidth, int bricksHeight, int edgeWidth, int mortarWidth)
		{
			this._bricksWidth = bricksWidth;
			this._bricksHeight = bricksHeight;
			this._edgeWidth = edgeWidth;
			this._mortarWidth = mortarWidth;
			this._mortarRoughness = 10;
			this._mortarRoughnessEvenness = 0;
			this._bricksRoughness = 50;
			this._bricksRoughnessEvenness = 0;
			this._shadeAngle = 315;
			RasterColor mortarColor = new RasterColor(0, 0, 0);
			this._mortarColor = mortarColor;
			this._flags = BricksTextureCommandFlags.SmoothedInEdges;
			this._offsetX = 0;
			this._offsetY = 0;
			this._rowDifference = (this._mortarWidth * 2 + this._bricksWidth) / 2;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000557C File Offset: 0x0000497C
		public BricksTextureCommand()
		{
			this._bricksWidth = 60;
			this._bricksHeight = 20;
			this._edgeWidth = 3;
			this._mortarWidth = 3;
			this._mortarRoughness = 10;
			this._mortarRoughnessEvenness = 0;
			this._bricksRoughness = 50;
			this._bricksRoughnessEvenness = 0;
			this._shadeAngle = 315;
			RasterColor mortarColor = new RasterColor(0, 0, 0);
			this._mortarColor = mortarColor;
			this._flags = BricksTextureCommandFlags.SmoothedInEdges;
			this._offsetX = 0;
			this._offsetY = 0;
			this._rowDifference = (this._mortarWidth * 2 + this._bricksWidth) / 2;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x000057BC File Offset: 0x00004BBC
		public override string ToString()
		{
			return "Bricks Texture";
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600038B RID: 907 RVA: 0x000057D0 File Offset: 0x00004BD0
		// (set) Token: 0x0600038C RID: 908 RVA: 0x000058EC File Offset: 0x00004CEC
		public int BricksWidth
		{
			get
			{
				return this._bricksWidth;
			}
			set
			{
				this._bricksWidth = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600038D RID: 909 RVA: 0x000057E4 File Offset: 0x00004BE4
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00005900 File Offset: 0x00004D00
		public int BricksHeight
		{
			get
			{
				return this._bricksHeight;
			}
			set
			{
				this._bricksHeight = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000057F8 File Offset: 0x00004BF8
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00005914 File Offset: 0x00004D14
		public int OffsetX
		{
			get
			{
				return this._offsetX;
			}
			set
			{
				this._offsetX = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0000580C File Offset: 0x00004C0C
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00005928 File Offset: 0x00004D28
		public int OffsetY
		{
			get
			{
				return this._offsetY;
			}
			set
			{
				this._offsetY = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00005820 File Offset: 0x00004C20
		// (set) Token: 0x06000394 RID: 916 RVA: 0x0000593C File Offset: 0x00004D3C
		public int EdgeWidth
		{
			get
			{
				return this._edgeWidth;
			}
			set
			{
				this._edgeWidth = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00005834 File Offset: 0x00004C34
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00005950 File Offset: 0x00004D50
		public int MortarWidth
		{
			get
			{
				return this._mortarWidth;
			}
			set
			{
				this._mortarWidth = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00005848 File Offset: 0x00004C48
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00005964 File Offset: 0x00004D64
		public int ShadeAngle
		{
			get
			{
				return this._shadeAngle;
			}
			set
			{
				this._shadeAngle = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000585C File Offset: 0x00004C5C
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00005978 File Offset: 0x00004D78
		public int RowDifference
		{
			get
			{
				return this._rowDifference;
			}
			set
			{
				this._rowDifference = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00005870 File Offset: 0x00004C70
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0000598C File Offset: 0x00004D8C
		public int MortarRoughness
		{
			get
			{
				return this._mortarRoughness;
			}
			set
			{
				this._mortarRoughness = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00005884 File Offset: 0x00004C84
		// (set) Token: 0x0600039E RID: 926 RVA: 0x000059A0 File Offset: 0x00004DA0
		public int MortarRoughnessEvenness
		{
			get
			{
				return this._mortarRoughnessEvenness;
			}
			set
			{
				this._mortarRoughnessEvenness = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00005898 File Offset: 0x00004C98
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x000059B4 File Offset: 0x00004DB4
		public int BricksRoughness
		{
			get
			{
				return this._bricksRoughness;
			}
			set
			{
				this._bricksRoughness = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x000058AC File Offset: 0x00004CAC
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x000059C8 File Offset: 0x00004DC8
		public int BricksRoughnessEvenness
		{
			get
			{
				return this._bricksRoughnessEvenness;
			}
			set
			{
				this._bricksRoughnessEvenness = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x000058C0 File Offset: 0x00004CC0
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x000059DC File Offset: 0x00004DDC
		public RasterColor MortarColor
		{
			get
			{
				return this._mortarColor;
			}
			set
			{
				this._mortarColor = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x000058D8 File Offset: 0x00004CD8
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x000059F0 File Offset: 0x00004DF0
		public BricksTextureCommandFlags Flags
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

		// Token: 0x04000505 RID: 1285
		private int _bricksWidth;

		// Token: 0x04000506 RID: 1286
		private int _bricksHeight;

		// Token: 0x04000507 RID: 1287
		private int _offsetX;

		// Token: 0x04000508 RID: 1288
		private int _offsetY;

		// Token: 0x04000509 RID: 1289
		private int _edgeWidth;

		// Token: 0x0400050A RID: 1290
		private int _mortarWidth;

		// Token: 0x0400050B RID: 1291
		private int _shadeAngle;

		// Token: 0x0400050C RID: 1292
		private int _rowDifference;

		// Token: 0x0400050D RID: 1293
		private int _mortarRoughness;

		// Token: 0x0400050E RID: 1294
		private int _mortarRoughnessEvenness;

		// Token: 0x0400050F RID: 1295
		private int _bricksRoughness;

		// Token: 0x04000510 RID: 1296
		private int _bricksRoughnessEvenness;

		// Token: 0x04000511 RID: 1297
		private RasterColor _mortarColor;

		// Token: 0x04000512 RID: 1298
		private BricksTextureCommandFlags _flags;
	}
}
