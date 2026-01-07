using System;
using System.Runtime.InteropServices;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001E7 RID: 487
	public class Barcode1d
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00004B84 File Offset: 0x00003F84
		internal Barcode1d(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00004B28 File Offset: 0x00003F28
		public Barcode1d()
		{
			this._bOutShowText = 0;
			this._nDirection = 0;
			this._bErrorCheck = 0;
			this._nGranularity = 0;
			this._nMinLength = 0;
			this._nMaxLength = 0;
			this._nWhiteLines = 0;
			this._uStd1DFlags = 0U;
			this._uAdvancedFlags = 0U;
			this._nXModule = 0;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00004BA0 File Offset: 0x00003FA0
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBarCode1D* ptr = (_tagBarCode1D*)value.ToPointer();
			this._bOutShowText = *(int*)(ptr + 4L / (long)sizeof(_tagBarCode1D));
			this._nDirection = *(int*)(ptr + 8L / (long)sizeof(_tagBarCode1D));
			this._bErrorCheck = *(int*)(ptr + 12L / (long)sizeof(_tagBarCode1D));
			this._nGranularity = *(int*)(ptr + 16L / (long)sizeof(_tagBarCode1D));
			this._nMinLength = *(int*)(ptr + 20L / (long)sizeof(_tagBarCode1D));
			this._nMaxLength = *(int*)(ptr + 24L / (long)sizeof(_tagBarCode1D));
			this._nWhiteLines = *(int*)(ptr + 28L / (long)sizeof(_tagBarCode1D));
			this._uStd1DFlags = (uint)(*(int*)(ptr + 32L / (long)sizeof(_tagBarCode1D)));
			this._uAdvancedFlags = (uint)(*(int*)(ptr + 36L / (long)sizeof(_tagBarCode1D)));
			this._nXModule = *(int*)(ptr + 40L / (long)sizeof(_tagBarCode1D));
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00004C4C File Offset: 0x0000404C
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBarCode1D* ptr = (_tagBarCode1D*)value.ToPointer();
			*(int*)ptr = 44;
			*(int*)(ptr + 4L / (long)sizeof(_tagBarCode1D)) = this._bOutShowText;
			*(int*)(ptr + 8L / (long)sizeof(_tagBarCode1D)) = this._nDirection;
			*(int*)(ptr + 12L / (long)sizeof(_tagBarCode1D)) = this._bErrorCheck;
			*(int*)(ptr + 16L / (long)sizeof(_tagBarCode1D)) = this._nGranularity;
			*(int*)(ptr + 20L / (long)sizeof(_tagBarCode1D)) = this._nMinLength;
			*(int*)(ptr + 24L / (long)sizeof(_tagBarCode1D)) = this._nMaxLength;
			*(int*)(ptr + 28L / (long)sizeof(_tagBarCode1D)) = this._nWhiteLines;
			*(int*)(ptr + 32L / (long)sizeof(_tagBarCode1D)) = (int)this._uStd1DFlags;
			*(int*)(ptr + 36L / (long)sizeof(_tagBarCode1D)) = (int)this._uAdvancedFlags;
			*(int*)(ptr + 40L / (long)sizeof(_tagBarCode1D)) = this._nXModule;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00004968 File Offset: 0x00003D68
		// (set) Token: 0x060002FF RID: 767 RVA: 0x00004984 File Offset: 0x00003D84
		public bool OutShowText
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bOutShowText != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bOutShowText = value ? 1 : 0;
				this._bOutShowText = bOutShowText;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000300 RID: 768 RVA: 0x000049A4 File Offset: 0x00003DA4
		// (set) Token: 0x06000301 RID: 769 RVA: 0x000049B8 File Offset: 0x00003DB8
		public BarcodeDirectionFlags Direction
		{
			get
			{
				return (BarcodeDirectionFlags)this._nDirection;
			}
			set
			{
				this._nDirection = (int)value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000049CC File Offset: 0x00003DCC
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000049E8 File Offset: 0x00003DE8
		public bool ErrorCheck
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._bErrorCheck != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int bErrorCheck = value ? 1 : 0;
				this._bErrorCheck = bErrorCheck;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00004A08 File Offset: 0x00003E08
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00004A1C File Offset: 0x00003E1C
		public int Granularity
		{
			get
			{
				return this._nGranularity;
			}
			set
			{
				this._nGranularity = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00004A30 File Offset: 0x00003E30
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00004A44 File Offset: 0x00003E44
		public int MinimumLength
		{
			get
			{
				return this._nMinLength;
			}
			set
			{
				this._nMinLength = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00004A58 File Offset: 0x00003E58
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00004A6C File Offset: 0x00003E6C
		public int MaximumLength
		{
			get
			{
				return this._nMaxLength;
			}
			set
			{
				this._nMaxLength = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00004A80 File Offset: 0x00003E80
		// (set) Token: 0x0600030B RID: 779 RVA: 0x00004A94 File Offset: 0x00003E94
		public int WhiteLines
		{
			get
			{
				return this._nWhiteLines;
			}
			set
			{
				this._nWhiteLines = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00004AA8 File Offset: 0x00003EA8
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00004ABC File Offset: 0x00003EBC
		public Barcode1dStandardFlags StandardFlags
		{
			get
			{
				return (Barcode1dStandardFlags)((ulong)this._uStd1DFlags);
			}
			set
			{
				this._uStd1DFlags = (uint)((int)value);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00004AD4 File Offset: 0x00003ED4
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00004AE8 File Offset: 0x00003EE8
		public Barcode1dAdvancedFlags AdvancedFlags
		{
			get
			{
				return (Barcode1dAdvancedFlags)((ulong)this._uAdvancedFlags);
			}
			set
			{
				this._uAdvancedFlags = (uint)((int)value);
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00004B00 File Offset: 0x00003F00
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00004B14 File Offset: 0x00003F14
		public int XModule
		{
			get
			{
				return this._nXModule;
			}
			set
			{
				this._nXModule = value;
			}
		}

		// Token: 0x040004AE RID: 1198
		private int _bOutShowText;

		// Token: 0x040004AF RID: 1199
		private int _nDirection;

		// Token: 0x040004B0 RID: 1200
		private int _bErrorCheck;

		// Token: 0x040004B1 RID: 1201
		private int _nGranularity;

		// Token: 0x040004B2 RID: 1202
		private int _nMinLength;

		// Token: 0x040004B3 RID: 1203
		private int _nMaxLength;

		// Token: 0x040004B4 RID: 1204
		private int _nWhiteLines;

		// Token: 0x040004B5 RID: 1205
		private uint _uStd1DFlags;

		// Token: 0x040004B6 RID: 1206
		private uint _uAdvancedFlags;

		// Token: 0x040004B7 RID: 1207
		private int _nXModule;
	}
}
