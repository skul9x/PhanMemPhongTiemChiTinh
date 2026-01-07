using System;
using System.ComponentModel;
using CrystalDecisions.ReportAppServer.ClientDoc;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000002 RID: 2
	[CLSCompliant(true)]
	public abstract class EngineObjectBase : IDisposable
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020DC File Offset: 0x000010DC
		~EngineObjectBase()
		{
			this.Dispose();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002110 File Offset: 0x00001110
		internal virtual void Init(EngineObjectFactory objectFactory, ISCDReportClientDocument doc, object rasObject)
		{
			this.m_EngineObjectFactory = objectFactory;
			this.m_rasRptClientDoc = doc;
			this.m_rasObject = rasObject;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002128 File Offset: 0x00001128
		public virtual void Dispose()
		{
			this.m_EngineObjectFactory.RemoveEngineObject(base.GetType(), this.m_rasObject);
			this.m_rasRptClientDoc = null;
			this.m_rasObject = null;
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002158 File Offset: 0x00001158
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002170 File Offset: 0x00001170
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		internal EngineObjectFactory EngineObjectFactory
		{
			get
			{
				return this.m_EngineObjectFactory;
			}
			set
			{
				this.m_EngineObjectFactory = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000217C File Offset: 0x0000117C
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002194 File Offset: 0x00001194
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[CLSCompliant(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected ISCDReportClientDocument RasDocument
		{
			get
			{
				return this.m_rasRptClientDoc;
			}
			set
			{
				this.m_rasRptClientDoc = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000021A0 File Offset: 0x000011A0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000021B8 File Offset: 0x000011B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		internal object RasObject
		{
			get
			{
				return this.m_rasObject;
			}
			set
			{
				this.m_rasObject = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private EngineObjectFactory m_EngineObjectFactory;

		// Token: 0x04000002 RID: 2
		private ISCDReportClientDocument m_rasRptClientDoc;

		// Token: 0x04000003 RID: 3
		private object m_rasObject;
	}
}
