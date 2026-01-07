using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x02000202 RID: 514
	public class BarcodeWriteDatamatrix
	{
		// Token: 0x06000360 RID: 864 RVA: 0x00006924 File Offset: 0x00005D24
		internal BarcodeWriteDatamatrix(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000068E4 File Offset: 0x00005CE4
		public BarcodeWriteDatamatrix()
		{
			this._ulFlags = 0U;
			this._cGroupNumber = 0;
			this._cGroupTotal = 0;
			this._cFileIDLo = 0;
			this._cFileIDHi = 0;
			this._nXModule = 0;
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00006940 File Offset: 0x00005D40
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBARCODEWRITEDM* ptr = (_tagBARCODEWRITEDM*)value.ToPointer();
			this._ulFlags = (uint)(*(int*)(ptr + 4L / (long)sizeof(_tagBARCODEWRITEDM)));
			this._cGroupNumber = *(sbyte*)(ptr + 8L / (long)sizeof(_tagBARCODEWRITEDM));
			this._cGroupTotal = *(sbyte*)(ptr + 9L / (long)sizeof(_tagBARCODEWRITEDM));
			this._cFileIDLo = *(byte*)(ptr + 10L / (long)sizeof(_tagBARCODEWRITEDM));
			this._cFileIDHi = *(byte*)(ptr + 11L / (long)sizeof(_tagBARCODEWRITEDM));
			this._nXModule = *(int*)(ptr + 12L / (long)sizeof(_tagBARCODEWRITEDM));
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000069A4 File Offset: 0x00005DA4
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBARCODEWRITEDM* ptr = (_tagBARCODEWRITEDM*)value.ToPointer();
			*(int*)ptr = 16;
			*(int*)(ptr + 4L / (long)sizeof(_tagBARCODEWRITEDM)) = (int)this._ulFlags;
			*(byte*)(ptr + 8L / (long)sizeof(_tagBARCODEWRITEDM)) = (byte)this._cGroupNumber;
			*(byte*)(ptr + 9L / (long)sizeof(_tagBARCODEWRITEDM)) = (byte)this._cGroupTotal;
			*(byte*)(ptr + 10L / (long)sizeof(_tagBARCODEWRITEDM)) = this._cFileIDLo;
			*(byte*)(ptr + 11L / (long)sizeof(_tagBARCODEWRITEDM)) = this._cFileIDHi;
			*(int*)(ptr + 12L / (long)sizeof(_tagBARCODEWRITEDM)) = this._nXModule;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00005EE0 File Offset: 0x000052E0
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00005EF4 File Offset: 0x000052F4
		public BarcodeJustifyFlags Justify
		{
			get
			{
				return (BarcodeJustifyFlags)this._ulFlags;
			}
			set
			{
				this._ulFlags = (uint)value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00005F08 File Offset: 0x00005308
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00005F1C File Offset: 0x0000531C
		public int GroupNumber
		{
			get
			{
				return (int)this._cGroupNumber;
			}
			set
			{
				this._cGroupNumber = (sbyte)value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00005F30 File Offset: 0x00005330
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00005F44 File Offset: 0x00005344
		public int GroupTotal
		{
			get
			{
				return (int)this._cGroupTotal;
			}
			set
			{
				this._cGroupTotal = (sbyte)value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00005F58 File Offset: 0x00005358
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00005F6C File Offset: 0x0000536C
		public int FileIdLow
		{
			get
			{
				return (int)this._cFileIDLo;
			}
			set
			{
				this._cFileIDLo = (byte)value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00005F80 File Offset: 0x00005380
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00005F94 File Offset: 0x00005394
		public int FileIdHigh
		{
			get
			{
				return (int)this._cFileIDHi;
			}
			set
			{
				this._cFileIDHi = (byte)value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00005FA8 File Offset: 0x000053A8
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00005FBC File Offset: 0x000053BC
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

		// Token: 0x04000609 RID: 1545
		private uint _ulFlags;

		// Token: 0x0400060A RID: 1546
		private sbyte _cGroupNumber;

		// Token: 0x0400060B RID: 1547
		private sbyte _cGroupTotal;

		// Token: 0x0400060C RID: 1548
		private byte _cFileIDLo;

		// Token: 0x0400060D RID: 1549
		private byte _cFileIDHi;

		// Token: 0x0400060E RID: 1550
		private int _nXModule;
	}
}
