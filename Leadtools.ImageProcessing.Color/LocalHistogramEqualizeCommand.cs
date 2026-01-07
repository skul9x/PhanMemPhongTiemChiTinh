using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000250 RID: 592
	public class LocalHistogramEqualizeCommand : RasterCommand
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x000099C8 File Offset: 0x00008DC8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				result = <Module>.L_LocalHistoEqualizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), this.Width, this.Height, this.WidthExtension, this.HeightExtension, (uint)this.Type, (uint)this.Smooth, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00009884 File Offset: 0x00008C84
		public LocalHistogramEqualizeCommand(int width, int height, int widthExtension, int heightExtension, int smooth, HistogramEqualizeType type)
		{
			this._width = width;
			this._height = height;
			this._widthExtension = widthExtension;
			this._heightExtension = heightExtension;
			this._smooth = smooth;
			this._type = type;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00009844 File Offset: 0x00008C44
		public LocalHistogramEqualizeCommand()
		{
			this._width = 0;
			this._height = 0;
			this._widthExtension = 0;
			this._heightExtension = 0;
			this._smooth = 0;
			this._type = HistogramEqualizeType.Gray;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000098C4 File Offset: 0x00008CC4
		public override string ToString()
		{
			return "Local Histogram Equalize";
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00009950 File Offset: 0x00008D50
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x000098D8 File Offset: 0x00008CD8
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00009964 File Offset: 0x00008D64
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x000098EC File Offset: 0x00008CEC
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00009978 File Offset: 0x00008D78
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00009900 File Offset: 0x00008D00
		public int WidthExtension
		{
			get
			{
				return this._widthExtension;
			}
			set
			{
				this._widthExtension = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000998C File Offset: 0x00008D8C
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00009914 File Offset: 0x00008D14
		public int HeightExtension
		{
			get
			{
				return this._heightExtension;
			}
			set
			{
				this._heightExtension = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000099A0 File Offset: 0x00008DA0
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00009928 File Offset: 0x00008D28
		public int Smooth
		{
			get
			{
				return this._smooth;
			}
			set
			{
				this._smooth = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x000099B4 File Offset: 0x00008DB4
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0000993C File Offset: 0x00008D3C
		public HistogramEqualizeType Type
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

		// Token: 0x040005C9 RID: 1481
		private int _width;

		// Token: 0x040005CA RID: 1482
		private int _height;

		// Token: 0x040005CB RID: 1483
		private int _widthExtension;

		// Token: 0x040005CC RID: 1484
		private int _heightExtension;

		// Token: 0x040005CD RID: 1485
		private int _smooth;

		// Token: 0x040005CE RID: 1486
		private HistogramEqualizeType _type;
	}
}
