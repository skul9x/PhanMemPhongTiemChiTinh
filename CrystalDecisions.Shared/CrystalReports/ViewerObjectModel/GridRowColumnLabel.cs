using System;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018B RID: 395
	public class GridRowColumnLabel : GridRowColumnArea
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0001C344 File Offset: 0x0001B344
		// (set) Token: 0x06000777 RID: 1911 RVA: 0x0001C35C File Offset: 0x0001B35C
		public short StartRowN
		{
			get
			{
				return this.m_StartRowN;
			}
			set
			{
				this.m_StartRowN = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0001C368 File Offset: 0x0001B368
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0001C380 File Offset: 0x0001B380
		public short EndRowN
		{
			get
			{
				return this.m_EndRowN;
			}
			set
			{
				this.m_EndRowN = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0001C38C File Offset: 0x0001B38C
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0001C3A4 File Offset: 0x0001B3A4
		public short StartColumnN
		{
			get
			{
				return this.m_StartColumnN;
			}
			set
			{
				this.m_StartColumnN = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0001C3B0 File Offset: 0x0001B3B0
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0001C3C8 File Offset: 0x0001B3C8
		public short EndColumnN
		{
			get
			{
				return this.m_EndColumnN;
			}
			set
			{
				this.m_EndColumnN = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0001C3D4 File Offset: 0x0001B3D4
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0001C3EC File Offset: 0x0001B3EC
		public bool EmptyText
		{
			get
			{
				return this.m_EmptyText;
			}
			set
			{
				this.m_EmptyText = value;
			}
		}

		// Token: 0x04000FCD RID: 4045
		private short m_StartRowN = 0;

		// Token: 0x04000FCE RID: 4046
		private short m_EndRowN = 0;

		// Token: 0x04000FCF RID: 4047
		private short m_StartColumnN = 0;

		// Token: 0x04000FD0 RID: 4048
		private short m_EndColumnN = 0;

		// Token: 0x04000FD1 RID: 4049
		private bool m_EmptyText = false;
	}
}
