using System;
using System.Data;
using System.Data.Common;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200012D RID: 301
	public class ExtractDataDelegateEventArgs : EventArgs
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x00040628 File Offset: 0x0003F628
		internal ExtractDataDelegateEventArgs(ExtractDataError A_0, DataColumnMapping A_1, ExcelRow A_2, DataTable A_3, int A_4, object A_5, object A_6, ExtractDataEventAction A_7)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
			this.f = A_5;
			this.g = A_6;
			this.h = A_7;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x00040678 File Offset: 0x0003F678
		public object ExcelValue
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00040680 File Offset: 0x0003F680
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00040688 File Offset: 0x0003F688
		public object DataTableValue
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00040691 File Offset: 0x0003F691
		public ExtractDataError ErrorID
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00040699 File Offset: 0x0003F699
		public DataColumnMapping Mapping
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x000406A1 File Offset: 0x0003F6A1
		public ExcelRow WorksheetRow
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x000406A9 File Offset: 0x0003F6A9
		public DataTable DestinationTable
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x000406B1 File Offset: 0x0003F6B1
		public int DataTableRow
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x000406B9 File Offset: 0x0003F6B9
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x000406C1 File Offset: 0x0003F6C1
		public ExtractDataEventAction Action
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x04000695 RID: 1685
		private ExtractDataError a;

		// Token: 0x04000696 RID: 1686
		private DataColumnMapping b;

		// Token: 0x04000697 RID: 1687
		private ExcelRow c;

		// Token: 0x04000698 RID: 1688
		private DataTable d;

		// Token: 0x04000699 RID: 1689
		private int e;

		// Token: 0x0400069A RID: 1690
		private object f;

		// Token: 0x0400069B RID: 1691
		private object g;

		// Token: 0x0400069C RID: 1692
		private ExtractDataEventAction h;
	}
}
