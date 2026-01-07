using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001F5 RID: 501
	public class BarcodeColor
	{
		// Token: 0x06000312 RID: 786 RVA: 0x00004D88 File Offset: 0x00004188
		internal unsafe BarcodeColor(IntPtr value)
		{
			IntPtr intPtr = value;
			_tagBarCodeColor* ptr = (_tagBarCodeColor*)intPtr.ToPointer();
			this._dwColorBar = (uint)(*(int*)(ptr + 4L / (long)sizeof(_tagBarCodeColor)));
			this._dwColorSpace = (uint)(*(int*)(ptr + 8L / (long)sizeof(_tagBarCodeColor)));
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00004D64 File Offset: 0x00004164
		public BarcodeColor()
		{
			this._dwColorBar = 0U;
			this._dwColorSpace = 0U;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00004DC4 File Offset: 0x000041C4
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBarCodeColor* ptr = (_tagBarCodeColor*)value.ToPointer();
			this._dwColorBar = (uint)(*(int*)(ptr + 4L / (long)sizeof(_tagBarCodeColor)));
			this._dwColorSpace = (uint)(*(int*)(ptr + 8L / (long)sizeof(_tagBarCodeColor)));
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00004DF8 File Offset: 0x000041F8
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBarCodeColor* ptr = (_tagBarCodeColor*)value.ToPointer();
			*(int*)ptr = 12;
			*(int*)(ptr + 4L / (long)sizeof(_tagBarCodeColor)) = (int)this._dwColorBar;
			*(int*)(ptr + 8L / (long)sizeof(_tagBarCodeColor)) = (int)this._dwColorSpace;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00004CFC File Offset: 0x000040FC
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00004D14 File Offset: 0x00004114
		public RasterColor BarColor
		{
			get
			{
				return RasterColor.FromColorRef(this._dwColorBar);
			}
			set
			{
				this._dwColorBar = value.ColorRef;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00004D30 File Offset: 0x00004130
		// (set) Token: 0x06000319 RID: 793 RVA: 0x00004D48 File Offset: 0x00004148
		public RasterColor SpaceColor
		{
			get
			{
				return RasterColor.FromColorRef(this._dwColorSpace);
			}
			set
			{
				this._dwColorSpace = value.ColorRef;
			}
		}

		// Token: 0x040005C8 RID: 1480
		private uint _dwColorBar;

		// Token: 0x040005C9 RID: 1481
		private uint _dwColorSpace;
	}
}
