using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000236 RID: 566
	public struct LightCommandData
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x00009170 File Offset: 0x00008570
		internal LightCommandData(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000911C File Offset: 0x0000851C
		public LightCommandData(LeadPoint centerPoint, int width, int height, int angle, int brightness, int edge, RasterColor fillColor, int opacity, LightCommandType type)
		{
			this._centerPoint = centerPoint;
			this._width = width;
			this._height = height;
			this._angle = angle;
			this._brightness = brightness;
			this._edge = edge;
			this._fillColor = fillColor;
			this._opacity = opacity;
			this._type = type;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000090AC File Offset: 0x000084AC
		private LightCommandData(int dummy)
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._width = 100;
			this._height = 50;
			this._angle = 0;
			this._brightness = 100;
			this._edge = 100;
			RasterColor fillColor = new RasterColor(255, 255, 255);
			this._fillColor = fillColor;
			this._opacity = 100;
			this._type = LightCommandType.Spot;
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00009184 File Offset: 0x00008584
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_LIGHTINFO* ptr = (_LIGHTINFO*)value.ToPointer();
			this._centerPoint.X = *(int*)(ptr + 4L / (long)sizeof(_LIGHTINFO));
			this._centerPoint.Y = *(int*)(ptr + 8L / (long)sizeof(_LIGHTINFO));
			this._width = *(int*)(ptr + 12L / (long)sizeof(_LIGHTINFO));
			this._height = *(int*)(ptr + 16L / (long)sizeof(_LIGHTINFO));
			this._angle = *(int*)(ptr + 20L / (long)sizeof(_LIGHTINFO));
			this._brightness = *(int*)(ptr + 24L / (long)sizeof(_LIGHTINFO));
			this._edge = *(int*)(ptr + 28L / (long)sizeof(_LIGHTINFO));
			RasterColor fillColor = RasterColor.FromColorRef((uint)(*(int*)(ptr + 32L / (long)sizeof(_LIGHTINFO))));
			this._fillColor = fillColor;
			this._opacity = *(int*)(ptr + 36L / (long)sizeof(_LIGHTINFO));
			this._type = (LightCommandType)(*(int*)(ptr + 40L / (long)sizeof(_LIGHTINFO)));
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00009240 File Offset: 0x00008640
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_LIGHTINFO* ptr = (_LIGHTINFO*)value.ToPointer();
			*(int*)ptr = 44;
			*(int*)(ptr + 4L / (long)sizeof(_LIGHTINFO)) = this._centerPoint.X;
			*(int*)(ptr + 8L / (long)sizeof(_LIGHTINFO)) = this._centerPoint.Y;
			*(int*)(ptr + 12L / (long)sizeof(_LIGHTINFO)) = this._width;
			*(int*)(ptr + 16L / (long)sizeof(_LIGHTINFO)) = this._height;
			*(int*)(ptr + 20L / (long)sizeof(_LIGHTINFO)) = this._angle;
			*(int*)(ptr + 24L / (long)sizeof(_LIGHTINFO)) = this._brightness;
			*(int*)(ptr + 28L / (long)sizeof(_LIGHTINFO)) = this._edge;
			uint num = (uint)((uint)this._fillColor.G << 8);
			uint num2 = (uint)((int)this._fillColor.B << 16 | (int)num);
			*(int*)(ptr + 32L / (long)sizeof(_LIGHTINFO)) = (int)((uint)this._fillColor.R | num2);
			*(int*)(ptr + 36L / (long)sizeof(_LIGHTINFO)) = this._opacity;
			*(int*)(ptr + 40L / (long)sizeof(_LIGHTINFO)) = (int)this._type;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00009320 File Offset: 0x00008720
		public static LightCommandData Empty
		{
			get
			{
				LightCommandData result = new LightCommandData(0);
				return result;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00009338 File Offset: 0x00008738
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00009350 File Offset: 0x00008750
		public LeadPoint CenterPoint
		{
			get
			{
				return this._centerPoint;
			}
			set
			{
				this._centerPoint = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00009364 File Offset: 0x00008764
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00009378 File Offset: 0x00008778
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

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0000938C File Offset: 0x0000878C
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x000093A0 File Offset: 0x000087A0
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x000093B4 File Offset: 0x000087B4
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x000093C8 File Offset: 0x000087C8
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x000093DC File Offset: 0x000087DC
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x000093F0 File Offset: 0x000087F0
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00009404 File Offset: 0x00008804
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00009418 File Offset: 0x00008818
		public int Edge
		{
			get
			{
				return this._edge;
			}
			set
			{
				this._edge = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000942C File Offset: 0x0000882C
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00009444 File Offset: 0x00008844
		public RasterColor FillColor
		{
			get
			{
				return this._fillColor;
			}
			set
			{
				this._fillColor = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00009458 File Offset: 0x00008858
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0000946C File Offset: 0x0000886C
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00009480 File Offset: 0x00008880
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x00009494 File Offset: 0x00008894
		public LightCommandType Type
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

		// Token: 0x040005F8 RID: 1528
		private LeadPoint _centerPoint;

		// Token: 0x040005F9 RID: 1529
		private int _width;

		// Token: 0x040005FA RID: 1530
		private int _height;

		// Token: 0x040005FB RID: 1531
		private int _angle;

		// Token: 0x040005FC RID: 1532
		private int _brightness;

		// Token: 0x040005FD RID: 1533
		private int _edge;

		// Token: 0x040005FE RID: 1534
		private RasterColor _fillColor;

		// Token: 0x040005FF RID: 1535
		private int _opacity;

		// Token: 0x04000600 RID: 1536
		private LightCommandType _type;
	}
}
