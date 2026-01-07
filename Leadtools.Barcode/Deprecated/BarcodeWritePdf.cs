using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x02000201 RID: 513
	public class BarcodeWritePdf
	{
		// Token: 0x0600034A RID: 842 RVA: 0x00006A60 File Offset: 0x00005E60
		internal BarcodeWritePdf(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00006A0C File Offset: 0x00005E0C
		public BarcodeWritePdf()
		{
			this._wEccPerc = 0;
			this._wEccLevel = 0;
			this._wAspectHeight = 0;
			this._wAspectWidth = 0;
			this._wModAspectRatio = 0;
			this._wColumns = 0;
			this._wRows = 0;
			this._wModule = 0;
			this._nJustify = 0;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00006A7C File Offset: 0x00005E7C
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBarCodeWritePDF* ptr = (_tagBarCodeWritePDF*)value.ToPointer();
			this._wEccPerc = *(ushort*)(ptr + 4L / (long)sizeof(_tagBarCodeWritePDF));
			this._wEccLevel = *(ushort*)(ptr + 6L / (long)sizeof(_tagBarCodeWritePDF));
			this._wAspectHeight = *(ushort*)(ptr + 8L / (long)sizeof(_tagBarCodeWritePDF));
			this._wAspectWidth = *(ushort*)(ptr + 10L / (long)sizeof(_tagBarCodeWritePDF));
			this._wModAspectRatio = *(ushort*)(ptr + 12L / (long)sizeof(_tagBarCodeWritePDF));
			this._wColumns = *(ushort*)(ptr + 14L / (long)sizeof(_tagBarCodeWritePDF));
			this._wRows = *(ushort*)(ptr + 16L / (long)sizeof(_tagBarCodeWritePDF));
			this._wModule = *(ushort*)(ptr + 18L / (long)sizeof(_tagBarCodeWritePDF));
			this._nJustify = *(int*)(ptr + 20L / (long)sizeof(_tagBarCodeWritePDF));
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00006B18 File Offset: 0x00005F18
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBarCodeWritePDF* ptr = (_tagBarCodeWritePDF*)value.ToPointer();
			*(int*)ptr = 24;
			*(short*)(ptr + 4L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wEccPerc;
			*(short*)(ptr + 6L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wEccLevel;
			*(short*)(ptr + 8L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wAspectHeight;
			*(short*)(ptr + 10L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wAspectWidth;
			*(short*)(ptr + 12L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wModAspectRatio;
			*(short*)(ptr + 14L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wColumns;
			*(short*)(ptr + 16L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wRows;
			*(short*)(ptr + 18L / (long)sizeof(_tagBarCodeWritePDF)) = (short)this._wModule;
			*(int*)(ptr + 20L / (long)sizeof(_tagBarCodeWritePDF)) = this._nJustify;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00005D78 File Offset: 0x00005178
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00005D8C File Offset: 0x0000518C
		public int EccPercentage
		{
			get
			{
				return (int)this._wEccPerc;
			}
			set
			{
				this._wEccPerc = (ushort)value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00005DA0 File Offset: 0x000051A0
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00005DB4 File Offset: 0x000051B4
		public BarcodePdf417EccLevelFlags EccLevel
		{
			get
			{
				return (BarcodePdf417EccLevelFlags)this._wEccLevel;
			}
			set
			{
				this._wEccLevel = (ushort)value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00005DC8 File Offset: 0x000051C8
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00005DDC File Offset: 0x000051DC
		public int AspectHeight
		{
			get
			{
				return (int)this._wAspectHeight;
			}
			set
			{
				this._wAspectHeight = (ushort)value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00005DF0 File Offset: 0x000051F0
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00005E04 File Offset: 0x00005204
		public int AspectWidth
		{
			get
			{
				return (int)this._wAspectWidth;
			}
			set
			{
				this._wAspectWidth = (ushort)value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00005E18 File Offset: 0x00005218
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00005E2C File Offset: 0x0000522C
		public int ModAspectRatio
		{
			get
			{
				return (int)this._wModAspectRatio;
			}
			set
			{
				this._wModAspectRatio = (ushort)value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00005E40 File Offset: 0x00005240
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00005E54 File Offset: 0x00005254
		public int Columns
		{
			get
			{
				return (int)this._wColumns;
			}
			set
			{
				this._wColumns = (ushort)value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00005E68 File Offset: 0x00005268
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00005E7C File Offset: 0x0000527C
		public int Rows
		{
			get
			{
				return (int)this._wRows;
			}
			set
			{
				this._wRows = (ushort)value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00005E90 File Offset: 0x00005290
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00005EA4 File Offset: 0x000052A4
		public int Module
		{
			get
			{
				return (int)this._wModule;
			}
			set
			{
				this._wModule = (ushort)value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00005EB8 File Offset: 0x000052B8
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00005ECC File Offset: 0x000052CC
		public BarcodeJustifyFlags Justify
		{
			get
			{
				return (BarcodeJustifyFlags)this._nJustify;
			}
			set
			{
				this._nJustify = (int)value;
			}
		}

		// Token: 0x04000600 RID: 1536
		private ushort _wEccPerc;

		// Token: 0x04000601 RID: 1537
		private ushort _wEccLevel;

		// Token: 0x04000602 RID: 1538
		private ushort _wAspectHeight;

		// Token: 0x04000603 RID: 1539
		private ushort _wAspectWidth;

		// Token: 0x04000604 RID: 1540
		private ushort _wModAspectRatio;

		// Token: 0x04000605 RID: 1541
		private ushort _wColumns;

		// Token: 0x04000606 RID: 1542
		private ushort _wRows;

		// Token: 0x04000607 RID: 1543
		private ushort _wModule;

		// Token: 0x04000608 RID: 1544
		private int _nJustify;
	}
}
