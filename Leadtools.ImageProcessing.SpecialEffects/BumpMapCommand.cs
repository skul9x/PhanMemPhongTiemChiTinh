using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200020F RID: 527
	public class BumpMapCommand : RasterCommand
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x00005D2C File Offset: 0x0000512C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			ref int int32& = (this.LookupTable == null) ? 0L : ref this.LookupTable[0];
			int result;
			try
			{
				_BITMAPHANDLE* ptr = null;
				RasterImage bumpImage = this._bumpImage;
				if (bumpImage != null)
				{
					ptr = (_BITMAPHANDLE*)bumpImage.CurrentBitmapHandle.ToPointer();
				}
				_BUMPDATA bumpdata = 52;
				*(ref bumpdata + 32) = (this.Tile ? 1 : 0);
				*(ref bumpdata + 4) = this.Azimuth;
				*(ref bumpdata + 36) = this.Brightness;
				*(ref bumpdata + 40) = this.Intensity;
				LeadPoint destinationPoint = this.DestinationPoint;
				*(ref bumpdata + 24) = destinationPoint.X;
				LeadPoint bumpPoint = this.BumpPoint;
				*(ref bumpdata + 16) = bumpPoint.X;
				LeadPoint destinationPoint2 = this.DestinationPoint;
				*(ref bumpdata + 28) = destinationPoint2.Y;
				LeadPoint bumpPoint2 = this.BumpPoint;
				*(ref bumpdata + 20) = bumpPoint2.Y;
				*(ref bumpdata + 44) = ref int32&;
				*(ref bumpdata + 12) = this.Depth;
				*(ref bumpdata + 8) = this.Elevation;
				result = <Module>.L_BumpMapBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, &bumpdata, 0U);
			}
			finally
			{
				this._bumpImage.UpdateCurrentBitmapHandle();
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00005B20 File Offset: 0x00004F20
		public BumpMapCommand(RasterImage bumpImage, int azimuth, int elevation, int depth, LeadPoint bumpPoint, LeadPoint destinationPoint, [MarshalAs(UnmanagedType.U1)] bool tile, int brightness, int intensity, int[] lookupTable)
		{
			this._bumpImage = bumpImage;
			this._azimuth = azimuth;
			this._elevation = elevation;
			this._depth = depth;
			this._bumpPoint = bumpPoint;
			this._destinationPoint = destinationPoint;
			this._tile = tile;
			this._brightness = brightness;
			this._intensity = intensity;
			this._lookupTable = lookupTable;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00005AA4 File Offset: 0x00004EA4
		public BumpMapCommand()
		{
			this._bumpImage = null;
			this._azimuth = 0;
			this._elevation = 10;
			this._depth = 1;
			this._bumpPoint.X = 0;
			this._bumpPoint.Y = 0;
			this._destinationPoint.X = 0;
			this._destinationPoint.Y = 0;
			this._tile = false;
			this._brightness = 0;
			this._intensity = 0;
			this._lookupTable = null;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00005D18 File Offset: 0x00005118
		public override string ToString()
		{
			return "Bump Map";
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00005B80 File Offset: 0x00004F80
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00005B94 File Offset: 0x00004F94
		public int Azimuth
		{
			get
			{
				return this._azimuth;
			}
			set
			{
				this._azimuth = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00005BA8 File Offset: 0x00004FA8
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00005BBC File Offset: 0x00004FBC
		public int Elevation
		{
			get
			{
				return this._elevation;
			}
			set
			{
				this._elevation = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00005BD0 File Offset: 0x00004FD0
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00005BE4 File Offset: 0x00004FE4
		public int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00005BF8 File Offset: 0x00004FF8
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00005C10 File Offset: 0x00005010
		public LeadPoint BumpPoint
		{
			get
			{
				return this._bumpPoint;
			}
			set
			{
				this._bumpPoint = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00005C24 File Offset: 0x00005024
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00005C3C File Offset: 0x0000503C
		public LeadPoint DestinationPoint
		{
			get
			{
				return this._destinationPoint;
			}
			set
			{
				this._destinationPoint = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00005C50 File Offset: 0x00005050
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00005C64 File Offset: 0x00005064
		public bool Tile
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._tile;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._tile = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00005C78 File Offset: 0x00005078
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00005C8C File Offset: 0x0000508C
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00005CA0 File Offset: 0x000050A0
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00005CB4 File Offset: 0x000050B4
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00005CC8 File Offset: 0x000050C8
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00005CDC File Offset: 0x000050DC
		public int[] LookupTable
		{
			get
			{
				return this._lookupTable;
			}
			set
			{
				this._lookupTable = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00005CF0 File Offset: 0x000050F0
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00005D04 File Offset: 0x00005104
		public RasterImage BumpImage
		{
			get
			{
				return this._bumpImage;
			}
			set
			{
				this._bumpImage = value;
			}
		}

		// Token: 0x0400051A RID: 1306
		private RasterImage _bumpImage;

		// Token: 0x0400051B RID: 1307
		private int _azimuth;

		// Token: 0x0400051C RID: 1308
		private int _elevation;

		// Token: 0x0400051D RID: 1309
		private int _depth;

		// Token: 0x0400051E RID: 1310
		private LeadPoint _bumpPoint;

		// Token: 0x0400051F RID: 1311
		private LeadPoint _destinationPoint;

		// Token: 0x04000520 RID: 1312
		private bool _tile;

		// Token: 0x04000521 RID: 1313
		private int _brightness;

		// Token: 0x04000522 RID: 1314
		private int _intensity;

		// Token: 0x04000523 RID: 1315
		private int[] _lookupTable;
	}
}
