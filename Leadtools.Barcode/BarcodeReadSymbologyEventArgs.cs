using System;

namespace Leadtools.Barcode
{
	// Token: 0x02000245 RID: 581
	public class BarcodeReadSymbologyEventArgs : EventArgs
	{
		// Token: 0x060005BE RID: 1470 RVA: 0x0000B584 File Offset: 0x0000A984
		internal BarcodeReadSymbologyEventArgs()
		{
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0000B598 File Offset: 0x0000A998
		internal void SetValues(BarcodeReadSymbologyOperation operation, BarcodeSymbology[] symbologies, BarcodeReadOptions options, BarcodeData data, Exception error)
		{
			this._operation = operation;
			this._symbologies = symbologies;
			this._options = options;
			this._data = data;
			this._error = error;
			this._status = BarcodeReadSymbologyStatus.Continue;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00009D84 File Offset: 0x00009184
		public BarcodeReadSymbologyOperation Operation
		{
			get
			{
				return this._operation;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00009D98 File Offset: 0x00009198
		public BarcodeSymbology[] GetSymbologies()
		{
			return this._symbologies;
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00009DAC File Offset: 0x000091AC
		public BarcodeReadOptions Options
		{
			get
			{
				return this._options;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00009DC0 File Offset: 0x000091C0
		public BarcodeData Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00009DD4 File Offset: 0x000091D4
		public Exception Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00009DE8 File Offset: 0x000091E8
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x00009DFC File Offset: 0x000091FC
		public BarcodeReadSymbologyStatus Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x040007C6 RID: 1990
		private BarcodeReadSymbologyOperation _operation;

		// Token: 0x040007C7 RID: 1991
		private BarcodeSymbology[] _symbologies;

		// Token: 0x040007C8 RID: 1992
		private BarcodeReadOptions _options;

		// Token: 0x040007C9 RID: 1993
		private BarcodeData _data;

		// Token: 0x040007CA RID: 1994
		private Exception _error;

		// Token: 0x040007CB RID: 1995
		private BarcodeReadSymbologyStatus _status;
	}
}
