using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x02000203 RID: 515
	public class BarcodeWriteQr
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00006BF0 File Offset: 0x00005FF0
		internal BarcodeWriteQr(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00006BB8 File Offset: 0x00005FB8
		public BarcodeWriteQr()
		{
			this._ulFlags = 0U;
			this._nGroupNumber = 0;
			this._nGroupTotal = 0;
			this._nEccLevel = 0;
			this._nXModule = 0;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00006C0C File Offset: 0x0000600C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBARCODEWRITEQR* ptr = (_tagBARCODEWRITEQR*)value.ToPointer();
			this._ulFlags = (uint)(*(int*)(ptr + 4L / (long)sizeof(_tagBARCODEWRITEQR)));
			this._nGroupNumber = *(int*)(ptr + 8L / (long)sizeof(_tagBARCODEWRITEQR));
			this._nGroupTotal = *(int*)(ptr + 12L / (long)sizeof(_tagBARCODEWRITEQR));
			this._nEccLevel = *(int*)(ptr + 16L / (long)sizeof(_tagBARCODEWRITEQR));
			this._nXModule = *(int*)(ptr + 20L / (long)sizeof(_tagBARCODEWRITEQR));
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00006C6C File Offset: 0x0000606C
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBARCODEWRITEQR* ptr = (_tagBARCODEWRITEQR*)value.ToPointer();
			*(int*)ptr = 24;
			*(int*)(ptr + 4L / (long)sizeof(_tagBARCODEWRITEQR)) = (int)this._ulFlags;
			*(int*)(ptr + 8L / (long)sizeof(_tagBARCODEWRITEQR)) = this._nGroupNumber;
			*(int*)(ptr + 12L / (long)sizeof(_tagBARCODEWRITEQR)) = this._nGroupTotal;
			*(int*)(ptr + 16L / (long)sizeof(_tagBARCODEWRITEQR)) = this._nEccLevel;
			*(int*)(ptr + 20L / (long)sizeof(_tagBARCODEWRITEQR)) = this._nXModule;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00005FD0 File Offset: 0x000053D0
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00005FE4 File Offset: 0x000053E4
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00005FF8 File Offset: 0x000053F8
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000600C File Offset: 0x0000540C
		public int GroupNumber
		{
			get
			{
				return this._nGroupNumber;
			}
			set
			{
				this._nGroupNumber = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00006020 File Offset: 0x00005420
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00006034 File Offset: 0x00005434
		public int GroupTotal
		{
			get
			{
				return this._nGroupTotal;
			}
			set
			{
				this._nGroupTotal = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00006048 File Offset: 0x00005448
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000605C File Offset: 0x0000545C
		public BarcodeQrEccLevel EccLevel
		{
			get
			{
				return (BarcodeQrEccLevel)this._nEccLevel;
			}
			set
			{
				this._nEccLevel = (int)value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00006070 File Offset: 0x00005470
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00006084 File Offset: 0x00005484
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

		// Token: 0x0400060F RID: 1551
		private uint _ulFlags;

		// Token: 0x04000610 RID: 1552
		private int _nGroupNumber;

		// Token: 0x04000611 RID: 1553
		private int _nGroupTotal;

		// Token: 0x04000612 RID: 1554
		private int _nEccLevel;

		// Token: 0x04000613 RID: 1555
		private int _nXModule;
	}
}
