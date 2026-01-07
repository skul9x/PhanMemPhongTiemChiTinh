using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000210 RID: 528
	public class CanvasCommand : RasterCommand
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00006058 File Offset: 0x00005458
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BITMAPHANDLE* ptr = null;
				RasterImage canvasImage = this._canvasImage;
				if (canvasImage != null)
				{
					ptr = (_BITMAPHANDLE*)canvasImage.CurrentBitmapHandle.ToPointer();
				}
				result = <Module>.L_CanvasBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, (uint)this.Transparency, (uint)this.Emboss, this.XOffset, this.YOffset, (uint)this.TileOffset, (uint)this.Flags);
			}
			finally
			{
				this._canvasImage.UpdateCurrentBitmapHandle();
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00005EE4 File Offset: 0x000052E4
		public CanvasCommand(RasterImage canvasImage, int transparency, int emboss, int xOffset, int yOffset, int tileOffset, CanvasCommandFlags flags)
		{
			this._canvasImage = canvasImage;
			this._transparency = transparency;
			this._emboss = emboss;
			this._xOffset = xOffset;
			this._yOffset = yOffset;
			this._tileOffset = tileOffset;
			this._flags = flags;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00005EA0 File Offset: 0x000052A0
		public CanvasCommand(RasterImage canvasImage, int transparency, int emboss)
		{
			this._canvasImage = canvasImage;
			this._transparency = transparency;
			this._emboss = emboss;
			this._xOffset = 0;
			this._yOffset = 0;
			this._tileOffset = 0;
			this._flags = CanvasCommandFlags.ResizeNormal;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00005E5C File Offset: 0x0000525C
		public CanvasCommand()
		{
			this._canvasImage = null;
			this._transparency = 0;
			this._emboss = 0;
			this._xOffset = 0;
			this._yOffset = 0;
			this._tileOffset = 0;
			this._flags = CanvasCommandFlags.ResizeNormal;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00005F2C File Offset: 0x0000532C
		public override string ToString()
		{
			return "Canvas";
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00005F40 File Offset: 0x00005340
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00005FCC File Offset: 0x000053CC
		public RasterImage CanvasImage
		{
			get
			{
				return this._canvasImage;
			}
			set
			{
				this._canvasImage = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00005F54 File Offset: 0x00005354
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00005FE0 File Offset: 0x000053E0
		public int Transparency
		{
			get
			{
				return this._transparency;
			}
			set
			{
				this._transparency = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00005F68 File Offset: 0x00005368
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00005FF4 File Offset: 0x000053F4
		public int Emboss
		{
			get
			{
				return this._emboss;
			}
			set
			{
				this._emboss = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00005F7C File Offset: 0x0000537C
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00006008 File Offset: 0x00005408
		public int XOffset
		{
			get
			{
				return this._xOffset;
			}
			set
			{
				this._xOffset = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00005F90 File Offset: 0x00005390
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000601C File Offset: 0x0000541C
		public int YOffset
		{
			get
			{
				return this._yOffset;
			}
			set
			{
				this._yOffset = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00005FA4 File Offset: 0x000053A4
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00006030 File Offset: 0x00005430
		public int TileOffset
		{
			get
			{
				return this._tileOffset;
			}
			set
			{
				this._tileOffset = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00005FB8 File Offset: 0x000053B8
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00006044 File Offset: 0x00005444
		public CanvasCommandFlags Flags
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

		// Token: 0x04000524 RID: 1316
		private RasterImage _canvasImage;

		// Token: 0x04000525 RID: 1317
		private int _transparency;

		// Token: 0x04000526 RID: 1318
		private int _emboss;

		// Token: 0x04000527 RID: 1319
		private int _xOffset;

		// Token: 0x04000528 RID: 1320
		private int _yOffset;

		// Token: 0x04000529 RID: 1321
		private int _tileOffset;

		// Token: 0x0400052A RID: 1322
		private CanvasCommandFlags _flags;
	}
}
