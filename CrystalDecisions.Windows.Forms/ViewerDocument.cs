using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000005 RID: 5
	public class ViewerDocument : ReportDocumentBase
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00003E61 File Offset: 0x00002E61
		public ViewerDocument()
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003E97 File Offset: 0x00002E97
		public ViewerDocument(SubreportContext context)
		{
			this.subreportContext = context;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003ED4 File Offset: 0x00002ED4
		internal SubreportContext SubreportContext
		{
			get
			{
				return this.subreportContext;
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003EEC File Offset: 0x00002EEC
		public override void Reset()
		{
			base.Reset();
			for (int i = 0; i < this.subDocuments.Count - 1; i++)
			{
				this.subDocuments[i].Reset();
			}
			this.subDocuments.RemoveAll();
			for (int i = 0; i < this.drillDownDocuments.Count - 1; i++)
			{
				this.drillDownDocuments[i].Reset();
			}
			this.drillDownDocuments.RemoveAll();
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003F78 File Offset: 0x00002F78
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003F90 File Offset: 0x00002F90
		public virtual string SelectionFormula
		{
			get
			{
				return this.selectionFormula;
			}
			set
			{
				this.selectionFormula = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003F9C File Offset: 0x00002F9C
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003FB4 File Offset: 0x00002FB4
		public virtual string ViewTimeSelectionFormula
		{
			get
			{
				return this.viewTimeSelectionFormula;
			}
			set
			{
				this.viewTimeSelectionFormula = value;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003FC0 File Offset: 0x00002FC0
		public override bool IsReportDocument()
		{
			return true;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003FD4 File Offset: 0x00002FD4
		public DrillDownDocument GetDrillDownDocument(TotallerNodeID groupInfo)
		{
			DrillDownDocument drillDownDocument = null;
			for (int i = this.drillDownDocuments.Count - 1; i >= 0; i--)
			{
				drillDownDocument = (DrillDownDocument)this.drillDownDocuments[i];
				if (drillDownDocument.MatchGroup(groupInfo))
				{
					return drillDownDocument;
				}
			}
			try
			{
				if (groupInfo.GroupLevel == 0 && groupInfo.GroupName.Equals(string.Empty) && groupInfo.GroupPath.Length == 0)
				{
					return null;
				}
				drillDownDocument = new DrillDownDocument(groupInfo);
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e2);
				}
			}
			if (drillDownDocument != null)
			{
				drillDownDocument.DocumentURI = this.docURI + groupInfo.GroupName;
				drillDownDocument.Parent = this;
				this.drillDownDocuments.Add(drillDownDocument);
			}
			return drillDownDocument;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004124 File Offset: 0x00003124
		public ViewerDocument GetDrillDownDocument(SubreportContext context)
		{
			ViewerDocument viewerDocument = null;
			for (int i = this.subDocuments.Count - 1; i >= 0; i--)
			{
				viewerDocument = (ViewerDocument)this.subDocuments[i];
				if (viewerDocument.MatchSubreport(context))
				{
					return viewerDocument;
				}
			}
			try
			{
				viewerDocument = new ViewerDocument(context);
				viewerDocument.SelectionFormula = this.selectionFormula;
				viewerDocument.ViewTimeSelectionFormula = this.viewTimeSelectionFormula;
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e2);
				}
			}
			if (viewerDocument != null)
			{
				viewerDocument.Parent = this;
				viewerDocument.Name = context.SubreportName;
				this.subDocuments.Add(viewerDocument);
			}
			return viewerDocument;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004248 File Offset: 0x00003248
		public override ReportDocumentBase FindDocument(string docURI)
		{
			ReportDocumentBase result;
			if (this.docURI == docURI)
			{
				result = this;
			}
			else
			{
				for (int i = 0; i < this.drillDownDocuments.Count; i++)
				{
					ReportDocumentBase reportDocumentBase = this.drillDownDocuments[i].FindDocument(docURI);
					if (reportDocumentBase != null)
					{
						return reportDocumentBase;
					}
				}
				for (int i = 0; i < this.subDocuments.Count; i++)
				{
					ReportDocumentBase reportDocumentBase = this.subDocuments[i].FindDocument(docURI);
					if (reportDocumentBase != null)
					{
						return reportDocumentBase;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000042EC File Offset: 0x000032EC
		public override bool GetRequestContext(ReportPageRequestContext context)
		{
			bool result;
			if (context == null)
			{
				result = false;
			}
			else
			{
				context.SubreportContext = this.subreportContext;
				context.ReportState.RecordSelectionFormula = this.selectionFormula;
				context.ReportState.ViewTimeSelectionFormula = this.viewTimeSelectionFormula;
				MainReportDocument mainDocument = base.GetMainDocument();
				if (mainDocument == null)
				{
					result = false;
				}
				else
				{
					if (mainDocument.IsParameterFieldInfoModified)
					{
						context.ReportState.ParameterFieldInfo = mainDocument.ParameterFieldInfo;
					}
					if (mainDocument.IsLogOnInfoModified || mainDocument.IsLogOnInfoUsingIntegratedSecurity)
					{
						context.ReportState.LogOnInfo = mainDocument.LogOnInfo;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000043A8 File Offset: 0x000033A8
		public TotallerTree GetGroupTree(TotallerRequestContext context)
		{
			TotallerTree result;
			if (base.GroupTree == null)
			{
				MainReportDocument mainDocument = base.GetMainDocument();
				if (mainDocument == null)
				{
					result = null;
				}
				else
				{
					result = mainDocument.GetGroupTreeFromEngine(context);
				}
			}
			else
			{
				TotallerTree totallerTree = base.GroupTree.findSubtree(context.ViewContext);
				if (totallerTree != null)
				{
					result = totallerTree;
				}
				else
				{
					MainReportDocument mainDocument = base.GetMainDocument();
					if (mainDocument == null)
					{
						result = null;
					}
					else
					{
						result = mainDocument.GetGroupTreeFromEngine(context);
					}
				}
			}
			return result;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004428 File Offset: 0x00003428
		public bool MatchSubreport(SubreportContext context)
		{
			return this.subreportContext != null && context != null && this.subreportContext.MatchSubreport(context);
		}

		// Token: 0x0400001B RID: 27
		protected ReportDocuments drillDownDocuments = new ReportDocuments();

		// Token: 0x0400001C RID: 28
		protected ReportDocuments subDocuments = new ReportDocuments();

		// Token: 0x0400001D RID: 29
		protected string selectionFormula = null;

		// Token: 0x0400001E RID: 30
		protected string viewTimeSelectionFormula = null;

		// Token: 0x0400001F RID: 31
		protected SubreportContext subreportContext = null;
	}
}
