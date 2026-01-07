using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000232 RID: 562
	public class IntelligentDownScaleCommand : RasterCommand
	{
		// Token: 0x060004DA RID: 1242 RVA: 0x000089DC File Offset: 0x00007DDC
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
				result = <Module>.L_IntelligentDownScaleBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, num3, num6, this.NewWidth, this.NewHeight, this.DownScalingOrder, 0U);
			}
			finally
			{
				if (maskImage != null)
				{
					maskImage.EnableEvents();
					maskImage.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
				}
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00008830 File Offset: 0x00007C30
		public IntelligentDownScaleCommand(RasterImage maskImage, RasterColor removeObjectColor, RasterColor preserveObjectColor, [MarshalAs(UnmanagedType.U1)] bool useRemoveObjectColor, [MarshalAs(UnmanagedType.U1)] bool usePreserveObjectColor, int newWidth, int newHeight, int downScalingOrder)
		{
			this._maskImage = maskImage;
			this._removeObjectColor = removeObjectColor;
			this._preserveObjectColor = preserveObjectColor;
			this._useRemoveObjectColor = useRemoveObjectColor;
			this._usePreserveObjectColor = usePreserveObjectColor;
			this._newWidth = newWidth;
			this._newHeight = newHeight;
			this._downScalingOrder = downScalingOrder;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000087D0 File Offset: 0x00007BD0
		public IntelligentDownScaleCommand()
		{
			this._maskImage = null;
			RasterColor removeObjectColor = new RasterColor(0, 0, 0);
			this._removeObjectColor = removeObjectColor;
			this._useRemoveObjectColor = false;
			RasterColor preserveObjectColor = new RasterColor(0, 0, 0);
			this._preserveObjectColor = preserveObjectColor;
			this._usePreserveObjectColor = false;
			this._newWidth = 0;
			this._newHeight = 0;
			this._downScalingOrder = 0;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00008880 File Offset: 0x00007C80
		public override string ToString()
		{
			return "Intelligent DownScale";
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00008894 File Offset: 0x00007C94
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000088A8 File Offset: 0x00007CA8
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000088BC File Offset: 0x00007CBC
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x000088D4 File Offset: 0x00007CD4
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x000088E8 File Offset: 0x00007CE8
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00008900 File Offset: 0x00007D00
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

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00008914 File Offset: 0x00007D14
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00008928 File Offset: 0x00007D28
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0000893C File Offset: 0x00007D3C
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00008950 File Offset: 0x00007D50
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00008964 File Offset: 0x00007D64
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00008978 File Offset: 0x00007D78
		public int DownScalingOrder
		{
			get
			{
				return this._downScalingOrder;
			}
			set
			{
				this._downScalingOrder = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0000898C File Offset: 0x00007D8C
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x000089A0 File Offset: 0x00007DA0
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x000089B4 File Offset: 0x00007DB4
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x000089C8 File Offset: 0x00007DC8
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

		// Token: 0x040005DE RID: 1502
		private RasterImage _maskImage;

		// Token: 0x040005DF RID: 1503
		private RasterColor _removeObjectColor;

		// Token: 0x040005E0 RID: 1504
		private RasterColor _preserveObjectColor;

		// Token: 0x040005E1 RID: 1505
		private bool _useRemoveObjectColor;

		// Token: 0x040005E2 RID: 1506
		private bool _usePreserveObjectColor;

		// Token: 0x040005E3 RID: 1507
		private int _newWidth;

		// Token: 0x040005E4 RID: 1508
		private int _newHeight;

		// Token: 0x040005E5 RID: 1509
		private int _downScalingOrder;
	}
}
