using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000233 RID: 563
	public class IntelligentUpScaleCommand : RasterCommand
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00008D8C File Offset: 0x0000818C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterImage maskImage = this.MaskImage;
			if (maskImage != null)
			{
				maskImage.DisableEvents();
			}
			int result;
			try
			{
				_BITMAPHANDLE* ptr = null;
				RasterColor removeObjectColor = this.RemoveObjectColor;
				RasterColor removeObjectColor2 = this.RemoveObjectColor;
				RasterColor removeObjectColor3 = this.RemoveObjectColor;
				uint num = (uint)((uint)removeObjectColor2.G << 8);
				uint num2 = (uint)((int)removeObjectColor3.B << 16 | (int)num);
				uint num3 = (uint)removeObjectColor.R | num2;
				RasterColor preserveObjectColor = this.PreserveObjectColor;
				RasterColor preserveObjectColor2 = this.PreserveObjectColor;
				RasterColor preserveObjectColor3 = this.PreserveObjectColor;
				uint num4 = (uint)((uint)preserveObjectColor2.G << 8);
				uint num5 = (uint)((int)preserveObjectColor3.B << 16 | (int)num4);
				uint num6 = (uint)preserveObjectColor.R | num5;
				num3 = ((!this.UseRemoveObjectColor) ? -1 : num3);
				num6 = ((!this.UsePreserveObjectColor) ? -1 : num6);
				if (maskImage != null)
				{
					ptr = (_BITMAPHANDLE*)this.MaskImage.CurrentBitmapHandle.ToPointer();
				}
				result = <Module>.L_IntelligentUpScaleBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, num3, num6, this.NewWidth, this.WidthUpScalingFactor, this.NewHeight, this.HeightUpScalingFactor, this.UpScalingOrder, 0U);
			}
			finally
			{
				if (maskImage != null)
				{
					maskImage.UpdateCurrentBitmapHandle();
					maskImage.EnableEvents();
					maskImage.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
				}
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00008B80 File Offset: 0x00007F80
		public IntelligentUpScaleCommand(RasterImage maskImage, RasterColor removeObjectColor, RasterColor preserveObjectColor, [MarshalAs(UnmanagedType.U1)] bool useRemoveObjectColor, [MarshalAs(UnmanagedType.U1)] bool usePreserveObjectColor, int newWidth, int widthUpScalingFactor, int newHeight, int heightUpScalingFactor, int upScalingOrder)
		{
			this._maskImage = maskImage;
			this._removeObjectColor = removeObjectColor;
			this._preserveObjectColor = preserveObjectColor;
			this._useRemoveObjectColor = useRemoveObjectColor;
			this._usePreserveObjectColor = usePreserveObjectColor;
			this._newWidth = newWidth;
			this._widthUpScalingFactor = widthUpScalingFactor;
			this._newHeight = newHeight;
			this._heightUpScalingFactor = heightUpScalingFactor;
			this._upScalingOrder = upScalingOrder;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00008B10 File Offset: 0x00007F10
		public IntelligentUpScaleCommand()
		{
			this._maskImage = null;
			RasterColor removeObjectColor = new RasterColor(0, 0, 0);
			this._removeObjectColor = removeObjectColor;
			this._useRemoveObjectColor = false;
			RasterColor preserveObjectColor = new RasterColor(0, 0, 0);
			this._preserveObjectColor = preserveObjectColor;
			this._usePreserveObjectColor = false;
			this._newWidth = 0;
			this._widthUpScalingFactor = 1;
			this._newHeight = 0;
			this._heightUpScalingFactor = 1;
			this._upScalingOrder = 0;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00008BE0 File Offset: 0x00007FE0
		public override string ToString()
		{
			return "Intelligent UpScale";
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00008BF4 File Offset: 0x00007FF4
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00008C08 File Offset: 0x00008008
		public RasterImage MaskImage
		{
			get
			{
				return this._maskImage;
			}
			set
			{
				this._maskImage = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00008C1C File Offset: 0x0000801C
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00008C34 File Offset: 0x00008034
		public RasterColor RemoveObjectColor
		{
			get
			{
				return this._removeObjectColor;
			}
			set
			{
				this._removeObjectColor = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00008C48 File Offset: 0x00008048
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00008C60 File Offset: 0x00008060
		public RasterColor PreserveObjectColor
		{
			get
			{
				return this._preserveObjectColor;
			}
			set
			{
				this._preserveObjectColor = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00008C74 File Offset: 0x00008074
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00008C88 File Offset: 0x00008088
		public int NewWidth
		{
			get
			{
				return this._newWidth;
			}
			set
			{
				this._newWidth = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00008C9C File Offset: 0x0000809C
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00008CB0 File Offset: 0x000080B0
		public int WidthUpScalingFactor
		{
			get
			{
				return this._widthUpScalingFactor;
			}
			set
			{
				this._widthUpScalingFactor = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00008CC4 File Offset: 0x000080C4
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00008CD8 File Offset: 0x000080D8
		public int NewHeight
		{
			get
			{
				return this._newHeight;
			}
			set
			{
				this._newHeight = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00008CEC File Offset: 0x000080EC
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00008D00 File Offset: 0x00008100
		public int HeightUpScalingFactor
		{
			get
			{
				return this._heightUpScalingFactor;
			}
			set
			{
				this._heightUpScalingFactor = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00008D14 File Offset: 0x00008114
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00008D28 File Offset: 0x00008128
		public int UpScalingOrder
		{
			get
			{
				return this._upScalingOrder;
			}
			set
			{
				this._upScalingOrder = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00008D3C File Offset: 0x0000813C
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00008D50 File Offset: 0x00008150
		public bool UseRemoveObjectColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._useRemoveObjectColor;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._useRemoveObjectColor = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00008D64 File Offset: 0x00008164
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00008D78 File Offset: 0x00008178
		public bool UsePreserveObjectColor
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._usePreserveObjectColor;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._usePreserveObjectColor = value;
			}
		}

		// Token: 0x040005E6 RID: 1510
		private RasterImage _maskImage;

		// Token: 0x040005E7 RID: 1511
		private RasterColor _removeObjectColor;

		// Token: 0x040005E8 RID: 1512
		private RasterColor _preserveObjectColor;

		// Token: 0x040005E9 RID: 1513
		private bool _useRemoveObjectColor;

		// Token: 0x040005EA RID: 1514
		private bool _usePreserveObjectColor;

		// Token: 0x040005EB RID: 1515
		private int _newWidth;

		// Token: 0x040005EC RID: 1516
		private int _widthUpScalingFactor;

		// Token: 0x040005ED RID: 1517
		private int _newHeight;

		// Token: 0x040005EE RID: 1518
		private int _heightUpScalingFactor;

		// Token: 0x040005EF RID: 1519
		private int _upScalingOrder;
	}
}
