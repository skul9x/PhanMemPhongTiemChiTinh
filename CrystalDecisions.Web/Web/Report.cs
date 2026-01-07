using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Web.UI;

namespace CrystalDecisions.Web
{
	// Token: 0x02000052 RID: 82
	public class Report
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0001DA20 File Offset: 0x0001CA20
		// (set) Token: 0x0600052D RID: 1325 RVA: 0x0001DA38 File Offset: 0x0001CA38
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[ViewerSysDescription("ID_FileNameDescr")]
		[DefaultValue("")]
		[Category("Data")]
		public virtual string FileName
		{
			get
			{
				return this.m_FileName;
			}
			set
			{
				this.m_FileName = value;
				this.OnFileNameChanged(EventArgs.Empty);
				this.OnReportChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0001DA5C File Offset: 0x0001CA5C
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("CrystalDecisions.Web.Design.Microsoft.DataSourcesEditor, CrystalDecisions.VSDesigner, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304", typeof(UITypeEditor))]
		[ViewerSysDescription("ID_DataSourcesDescr")]
		public virtual DataSources DataSources
		{
			get
			{
				if (this.m_DataSources == null)
				{
					this.m_DataSources = new DataSources();
					this.m_DataSources.DataSourceCollectionChanged += this.OnDataSourceCollectionChanged;
				}
				return this.m_DataSources;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001DAAC File Offset: 0x0001CAAC
		[ViewerSysDescription("ID_ParameterCollectionDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Editor("CrystalDecisions.Web.Design.Microsoft.ParametersEditor, CrystalDecisions.VSDesigner, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304", typeof(UITypeEditor))]
		public virtual ParameterCollection Parameters
		{
			get
			{
				if (this.m_Parameters == null)
				{
					this.m_Parameters = new ParameterCollection();
					this.m_Parameters.ParameterCollectionChanged += this.OnParameterCollectionChanged;
				}
				return this.m_Parameters;
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000530 RID: 1328 RVA: 0x0001DAFA File Offset: 0x0001CAFA
		// (remove) Token: 0x06000531 RID: 1329 RVA: 0x0001DB13 File Offset: 0x0001CB13
		[ViewerSysDescription("ID_OnFileNameChangedDescr")]
		public virtual event EventHandler FileNameChanged;

		// Token: 0x06000532 RID: 1330 RVA: 0x0001DB2C File Offset: 0x0001CB2C
		protected virtual void OnFileNameChanged(EventArgs e)
		{
			if (this.FileNameChanged != null)
			{
				this.FileNameChanged(this, e);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000533 RID: 1331 RVA: 0x0001DB57 File Offset: 0x0001CB57
		// (remove) Token: 0x06000534 RID: 1332 RVA: 0x0001DB70 File Offset: 0x0001CB70
		[ViewerSysDescription("ID_OnReportChangedDescr")]
		public event EventHandler ReportChanged;

		// Token: 0x06000535 RID: 1333 RVA: 0x0001DB8C File Offset: 0x0001CB8C
		protected virtual void OnReportChanged(EventArgs e)
		{
			if (this.ReportChanged != null)
			{
				this.ReportChanged(this, e);
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001DBB7 File Offset: 0x0001CBB7
		protected virtual void OnParameterCollectionChanged(object s, EventArgs ev)
		{
			this.OnReportChanged(EventArgs.Empty);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001DBC6 File Offset: 0x0001CBC6
		protected virtual void OnDataSourceCollectionChanged(object s, EventArgs ev)
		{
			this.OnReportChanged(EventArgs.Empty);
		}

		// Token: 0x040002AF RID: 687
		private string m_FileName = string.Empty;

		// Token: 0x040002B0 RID: 688
		private DataSources m_DataSources = null;

		// Token: 0x040002B1 RID: 689
		private ParameterCollection m_Parameters = null;
	}
}
