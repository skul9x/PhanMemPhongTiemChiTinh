using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000234 RID: 564
	public class LensFlareCommand : RasterCommand
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x00008FFC File Offset: 0x000083FC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				tagPOINT x = this.CenterPoint.X;
				LeadPoint centerPoint = this.CenterPoint;
				*(ref x + 4) = centerPoint.Y;
				RasterColor color = this.Color;
				RasterColor color2 = this.Color;
				RasterColor color3 = this.Color;
				uint num = (uint)((uint)color2.G << 8);
				uint num2 = (uint)((int)color3.B << 16 | (int)num);
				uint num3 = (uint)color.R | num2;
				result = <Module>.L_LensFlareBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), x, (uint)this.Brightness, (uint)this.Type, num3);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00008F10 File Offset: 0x00008310
		public LensFlareCommand(LeadPoint centerPoint, int brightness, LensFlareCommandType type, RasterColor color)
		{
			this._centerPoint = centerPoint;
			this._brightness = brightness;
			this._type = type;
			this._color = color;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00008ED0 File Offset: 0x000082D0
		public LensFlareCommand()
		{
			LeadPoint empty = LeadPoint.Empty;
			this._centerPoint = empty;
			this._brightness = 100;
			this._type = LensFlareCommandType.Type1;
			RasterColor color = new RasterColor(0, 0, 0);
			this._color = color;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00008F40 File Offset: 0x00008340
		public override string ToString()
		{
			return "Lens Flare";
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00008F54 File Offset: 0x00008354
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00008F6C File Offset: 0x0000836C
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00008F80 File Offset: 0x00008380
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00008F94 File Offset: 0x00008394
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00008FA8 File Offset: 0x000083A8
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x00008FBC File Offset: 0x000083BC
		public LensFlareCommandType Type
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x00008FD0 File Offset: 0x000083D0
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x00008FE8 File Offset: 0x000083E8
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

		// Token: 0x040005F0 RID: 1520
		private LeadPoint _centerPoint;

		// Token: 0x040005F1 RID: 1521
		private int _brightness;

		// Token: 0x040005F2 RID: 1522
		private LensFlareCommandType _type;

		// Token: 0x040005F3 RID: 1523
		private RasterColor _color;
	}
}
