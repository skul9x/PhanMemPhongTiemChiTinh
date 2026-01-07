using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x0200003E RID: 62
	public class ViewInfo
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x000191B0 File Offset: 0x000181B0
		public SubreportContext SubreportContext
		{
			get
			{
				SubreportContext result;
				if (this.m_context != null)
				{
					result = this.m_context.SubreportContext;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x000191E0 File Offset: 0x000181E0
		public TotallerNodeID ViewContext
		{
			get
			{
				TotallerNodeID result;
				if (this.m_context != null)
				{
					result = this.m_context.ViewContext;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00019210 File Offset: 0x00018210
		public bool IsSubreportView
		{
			get
			{
				return this.SubreportContext != null && this.ViewContext == null;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00019238 File Offset: 0x00018238
		public bool IsMainReportDrillDownView
		{
			get
			{
				return this.SubreportContext == null && this.ViewContext != null;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00019264 File Offset: 0x00018264
		public bool IsMainReportView
		{
			get
			{
				return this.SubreportContext == null && this.ViewContext == null;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0001928C File Offset: 0x0001828C
		public bool IsSubreportDrillDownView
		{
			get
			{
				return this.SubreportContext != null && this.ViewContext != null;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x000192B8 File Offset: 0x000182B8
		public int PageNumber
		{
			get
			{
				int result;
				if (this.m_context != null)
				{
					result = this.m_context.PageNumber;
				}
				else
				{
					result = 0;
				}
				return result;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x000192E8 File Offset: 0x000182E8
		public int LastPageNumber
		{
			get
			{
				int result;
				if (this.m_bIsLastPageNumberKnown)
				{
					result = this.m_lastPageNumber;
				}
				else
				{
					result = this.PageNumber;
				}
				return result;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00019318 File Offset: 0x00018318
		public bool IsLastPageNumberKnown
		{
			get
			{
				return this.m_bIsLastPageNumberKnown;
			}
		}

		// Token: 0x17000113 RID: 275
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00019330 File Offset: 0x00018330
		internal PageRequestContext Context
		{
			set
			{
				this.m_context = value;
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001933A File Offset: 0x0001833A
		internal void setIsLastPageNumberKnown(bool bKnown)
		{
			this.m_bIsLastPageNumberKnown = bKnown;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00019344 File Offset: 0x00018344
		internal void setLastPageNumber(int n)
		{
			this.m_lastPageNumber = n;
		}

		// Token: 0x0400026F RID: 623
		private PageRequestContext m_context = null;

		// Token: 0x04000270 RID: 624
		private bool m_bIsLastPageNumberKnown = false;

		// Token: 0x04000271 RID: 625
		private int m_lastPageNumber = 0;
	}
}
