using System;
using System.Runtime.InteropServices;
using CrystalDecisions.ReportAppServer.DataSetConversion;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005D RID: 93
	internal class DataSourceCacheItem : IDisposable
	{
		// Token: 0x06000356 RID: 854 RVA: 0x0000F7CD File Offset: 0x0000E7CD
		internal DataSourceCacheItem()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000F808 File Offset: 0x0000E808
		public virtual void Dispose()
		{
			if (this.m_IsDisposable && this.m_DataSet != null && this.m_DataSet is IDisposable)
			{
				((IDisposable)this.m_DataSet).Dispose();
			}
			if (this.m_PUnknown != IntPtr.Zero)
			{
				Marshal.Release(this.m_PUnknown);
			}
			this.m_DataSet = null;
			this.m_AdoPlusDelegate = null;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000F880 File Offset: 0x0000E880
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000F898 File Offset: 0x0000E898
		internal object DataSet
		{
			get
			{
				return this.m_DataSet;
			}
			set
			{
				this.m_DataSet = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000F8A4 File Offset: 0x0000E8A4
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000F8BC File Offset: 0x0000E8BC
		internal DataSetConverter.CrdbAdoPlusDelegate AdoPlusDelegate
		{
			get
			{
				return this.m_AdoPlusDelegate;
			}
			set
			{
				this.m_AdoPlusDelegate = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000F8C8 File Offset: 0x0000E8C8
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000F8E0 File Offset: 0x0000E8E0
		internal IntPtr PUnknown
		{
			get
			{
				return this.m_PUnknown;
			}
			set
			{
				this.m_PUnknown = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000F8EC File Offset: 0x0000E8EC
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000F904 File Offset: 0x0000E904
		internal ConnectionInfo CachedConnection
		{
			get
			{
				return this.m_cachedConnection;
			}
			set
			{
				this.m_cachedConnection = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000F910 File Offset: 0x0000E910
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000F928 File Offset: 0x0000E928
		internal COMException CachedException
		{
			get
			{
				return this.m_cachedException;
			}
			set
			{
				this.m_cachedException = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000362 RID: 866 RVA: 0x0000F934 File Offset: 0x0000E934
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0000F94C File Offset: 0x0000E94C
		internal bool IsDisposable
		{
			get
			{
				return this.m_IsDisposable;
			}
			set
			{
				this.m_IsDisposable = value;
			}
		}

		// Token: 0x040000E4 RID: 228
		private object m_DataSet = null;

		// Token: 0x040000E5 RID: 229
		private bool m_IsDisposable = false;

		// Token: 0x040000E6 RID: 230
		private DataSetConverter.CrdbAdoPlusDelegate m_AdoPlusDelegate = null;

		// Token: 0x040000E7 RID: 231
		private IntPtr m_PUnknown = IntPtr.Zero;

		// Token: 0x040000E8 RID: 232
		private ConnectionInfo m_cachedConnection = null;

		// Token: 0x040000E9 RID: 233
		private COMException m_cachedException = null;
	}
}
