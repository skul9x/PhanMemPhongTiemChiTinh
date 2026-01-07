using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Security.Permissions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000003 RID: 3
	public class ReportDocumentBase
	{
		// Token: 0x0600000F RID: 15 RVA: 0x000024E0 File Offset: 0x000014E0
		public virtual void Reset()
		{
			for (int i = this.pages.Count - 1; i >= 0; i--)
			{
				this.pages.Remove(i);
			}
			this.curPageN = 0;
			this.pageCount = 0;
			this.lastPageKnown = false;
			this.nLevelsOfGrouping = 0;
			this.nLevelsOfLoadedGrouping = 0;
			this.tree = null;
			this.totallerFinished = false;
			this.newQueryNeededForChildren = false;
			this.levelIsHierarchical = false;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000255C File Offset: 0x0000155C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002574 File Offset: 0x00001574
		public int DocumentNameCount
		{
			get
			{
				return this.docNameCount;
			}
			set
			{
				this.docNameCount = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002580 File Offset: 0x00001580
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002598 File Offset: 0x00001598
		public int CurrentPageNumber
		{
			get
			{
				return this.curPageN;
			}
			set
			{
				this.curPageN = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000025A4 File Offset: 0x000015A4
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000025BC File Offset: 0x000015BC
		public int PageCount
		{
			get
			{
				return this.pageCount;
			}
			set
			{
				this.pageCount = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000025C8 File Offset: 0x000015C8
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000025E0 File Offset: 0x000015E0
		public bool LastPageKnown
		{
			get
			{
				return this.lastPageKnown;
			}
			set
			{
				this.lastPageKnown = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000025EC File Offset: 0x000015EC
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002604 File Offset: 0x00001604
		public virtual string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002610 File Offset: 0x00001610
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002628 File Offset: 0x00001628
		public virtual ViewerDocument Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (this.parent != value)
				{
					this.parent = value;
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000264C File Offset: 0x0000164C
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002664 File Offset: 0x00001664
		public string DocumentURI
		{
			get
			{
				return this.docURI;
			}
			set
			{
				this.docURI = value;
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002670 File Offset: 0x00001670
		private int GetLastPageNumber()
		{
			if (!this.LastPageKnown)
			{
				MainReportDocument mainDocument = this.GetMainDocument();
				if (mainDocument == null)
				{
					return -1;
				}
				ReportPageRequestContext context = new ReportPageRequestContext();
				try
				{
					if (!this.GetRequestContext(context))
					{
						return -1;
					}
					this.pageCount = mainDocument.GetLastPageNumberFromEngine(context);
					if (this.pageCount > 0)
					{
						this.lastPageKnown = true;
					}
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
				}
				catch
				{
					CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e2);
					}
				}
			}
			return this.pageCount;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000276C File Offset: 0x0000176C
		public PageObject GetLastPage()
		{
			int lastPageNumber = this.GetLastPageNumber();
			PageObject result;
			if (lastPageNumber < 1)
			{
				result = null;
			}
			else
			{
				PageObject pageObject = null;
				try
				{
					pageObject = this.GetPage(lastPageNumber);
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
					return null;
				}
				catch
				{
					CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e2);
					}
					return null;
				}
				result = pageObject;
			}
			return result;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000281C File Offset: 0x0000181C
		public PageObject GetPage(int pageN)
		{
			PageObject result;
			if (pageN < 1)
			{
				result = null;
			}
			else
			{
				for (int i = this.pages.Count - 1; i >= 0; i--)
				{
					PageObject pageObject = this.pages[i];
					if (pageObject != null && pageObject.PageNumber == pageN)
					{
						this.curPageN = pageN;
						return pageObject;
					}
				}
				MainReportDocument mainDocument = this.GetMainDocument();
				if (mainDocument == null)
				{
					result = null;
				}
				else
				{
					PageRequestContext pageRequestContext = new PageRequestContext();
					pageRequestContext.PageNumber = pageN;
					if (!this.GetRequestContext(pageRequestContext))
					{
						result = null;
					}
					else
					{
						mainDocument.ResetPrompting();
						PageObject pageObject = mainDocument.GetPage(pageRequestContext);
						if (pageObject != null)
						{
							this.setPageInfo(pageObject);
							this.AddPage(pageObject);
							this.curPageN = pageObject.PageNumber;
						}
						result = pageObject;
					}
				}
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002910 File Offset: 0x00001910
		private void setPageInfo(PageObject page)
		{
			if (page != null)
			{
				PageInfo pageInfo = new PageInfo();
				MainReportDocument mainDocument = this.GetMainDocument();
				if (mainDocument != null)
				{
					ReportInfo reportInfo = mainDocument.ReportInfo;
					if (reportInfo != null)
					{
						pageInfo.ReportName = reportInfo.ReportFileName;
					}
					if (this is ViewerDocument)
					{
						pageInfo.SubreportContext = ((ViewerDocument)this).SubreportContext;
					}
					if (this is DrillDownDocument)
					{
						pageInfo.DrillDownInfo = ((DrillDownDocument)this).GroupInfo;
					}
					page.PageInfo = pageInfo;
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000029B0 File Offset: 0x000019B0
		public DrillDownDocument DrillDownOnGroup(TotallerNodeID groupInfo)
		{
			ViewerDocument reportDocument = this.GetReportDocument();
			return reportDocument.GetDrillDownDocument(groupInfo);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000029D0 File Offset: 0x000019D0
		public TotallerNodeID DrillDownOnGraph(DrillDownRequestContext context)
		{
			context.PageNumber = this.CurrentPageNumber;
			MainReportDocument mainDocument = this.GetMainDocument();
			try
			{
				if (!this.GetRequestContext(context))
				{
					return null;
				}
				return mainDocument.GetGroupInfoForDrillOnGraph(context);
			}
			catch (Exception e)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e, true);
				}
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e2, true);
				}
			}
			return null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002A84 File Offset: 0x00001A84
		public void GetSubreportContextInfo(SubreportContext context)
		{
			context.PageNumber = this.CurrentPageNumber;
			if (this.tree.TreeRoot == null)
			{
				context.ContainingGroupInfo = null;
			}
			else if (this.IsDrilldownDocument())
			{
				context.ContainingGroupInfo = ((DrillDownDocument)this).GroupInfo;
			}
			else
			{
				context.ContainingGroupInfo = this.tree.TreeRoot.GetGroupInfo();
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002AFC File Offset: 0x00001AFC
		public ViewerDocument DrillDownOnSubreport(SubreportContext context)
		{
			ViewerDocument reportDocument = this.GetReportDocument();
			return reportDocument.GetDrillDownDocument(context);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002B1C File Offset: 0x00001B1C
		private bool AddPage(PageObject page)
		{
			bool result;
			if (page == null)
			{
				result = false;
			}
			else
			{
				MainReportDocument mainDocument = this.GetMainDocument();
				if (mainDocument == null)
				{
					result = false;
				}
				else
				{
					if (mainDocument.CachedPageNumberPerDoc == this.pages.Count)
					{
						int index = (this.pages[0].PageNumber == this.curPageN) ? 1 : 0;
						this.pages.Remove(index);
						this.pages.Add(page);
					}
					else
					{
						this.pages.Add(page);
					}
					if (page.LastPageKnown && this.pageCount <= page.LastPageNumber)
					{
						this.pageCount = page.LastPageNumber;
						this.lastPageKnown = true;
					}
					else if (this.pageCount < page.PageNumber)
					{
						this.pageCount = page.PageNumber;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C14 File Offset: 0x00001C14
		private void setDrillDownFlag(TotallerTreeNode node, ViewerDocument doc)
		{
			if (node != null && doc != null)
			{
				if (doc.NeedDrillOnThisNode(node))
				{
					node.IsDrillDownNode = true;
				}
				int numberOfLoadedSubgroups = node.getNumberOfLoadedSubgroups();
				for (int i = 0; i < numberOfLoadedSubgroups; i++)
				{
					this.setDrillDownFlag(node.getNthSubgroup(i), doc);
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002C74 File Offset: 0x00001C74
		public TotallerTree GetGroupTree()
		{
			TotallerTree result;
			if (this.tree != null)
			{
				result = this.tree;
			}
			else
			{
				ViewerDocument reportDocument = this.GetReportDocument();
				if (reportDocument == null)
				{
					result = null;
				}
				else
				{
					TotallerRequestContext totallerRequestContext = new TotallerRequestContext();
					totallerRequestContext.StartingChildNumber = 0;
					totallerRequestContext.NumLevelsPastRoot = 0;
					try
					{
						if (!this.GetRequestContext(totallerRequestContext))
						{
							return null;
						}
						this.tree = reportDocument.GetGroupTree(totallerRequestContext);
						this.setDrillDownFlag(this.tree.TreeRoot, reportDocument);
					}
					catch (Exception e)
					{
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, e);
						}
					}
					catch
					{
						CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, e2);
						}
					}
					result = this.tree;
				}
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D80 File Offset: 0x00001D80
		public MainReportDocument GetMainDocument()
		{
			MainReportDocument result;
			if (this.parent != null)
			{
				result = this.parent.GetMainDocument();
			}
			else if (this is MainReportDocument)
			{
				result = (MainReportDocument)this;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002DC8 File Offset: 0x00001DC8
		public ViewerDocument GetReportDocument()
		{
			ViewerDocument result;
			if (this.parent != null && !this.IsReportDocument())
			{
				result = this.parent.GetReportDocument();
			}
			else
			{
				result = (ViewerDocument)this;
			}
			return result;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002E04 File Offset: 0x00001E04
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002E38 File Offset: 0x00001E38
		public string CurrentReportDocumentSelectionFormula
		{
			get
			{
				ViewerDocument reportDocument = this.GetReportDocument();
				string result;
				if (reportDocument == null)
				{
					result = "";
				}
				else
				{
					result = reportDocument.SelectionFormula;
				}
				return result;
			}
			set
			{
				ViewerDocument reportDocument = this.GetReportDocument();
				if (reportDocument != null)
				{
					reportDocument.SelectionFormula = value;
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002E64 File Offset: 0x00001E64
		public virtual ReportDocumentBase FindDocument(string docURI)
		{
			ReportDocumentBase result;
			if (this.docURI == docURI)
			{
				result = this;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002E90 File Offset: 0x00001E90
		public virtual bool GetRequestContext(ReportPageRequestContext context)
		{
			return true;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002EA4 File Offset: 0x00001EA4
		public virtual bool IsMainReportDocument()
		{
			return false;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002EB8 File Offset: 0x00001EB8
		public virtual bool IsReportDocument()
		{
			return false;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002ECC File Offset: 0x00001ECC
		public virtual bool IsDrilldownDocument()
		{
			return false;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002EE0 File Offset: 0x00001EE0
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002EF8 File Offset: 0x00001EF8
		public int LevelsOfGrouping
		{
			get
			{
				return this.nLevelsOfGrouping;
			}
			set
			{
				this.nLevelsOfGrouping = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F04 File Offset: 0x00001F04
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002F1C File Offset: 0x00001F1C
		public int LevelsOfLoadedGrouping
		{
			get
			{
				return this.nLevelsOfLoadedGrouping;
			}
			set
			{
				this.nLevelsOfLoadedGrouping = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002F28 File Offset: 0x00001F28
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002F40 File Offset: 0x00001F40
		public bool IsTotallerFinished
		{
			get
			{
				return this.totallerFinished;
			}
			set
			{
				this.totallerFinished = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002F4C File Offset: 0x00001F4C
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002F64 File Offset: 0x00001F64
		public bool IsNewQueryNeededForChildren
		{
			get
			{
				return this.newQueryNeededForChildren;
			}
			set
			{
				this.newQueryNeededForChildren = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002F70 File Offset: 0x00001F70
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002F88 File Offset: 0x00001F88
		public bool IsLevelIsHierarchical
		{
			get
			{
				return this.levelIsHierarchical;
			}
			set
			{
				this.levelIsHierarchical = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002F94 File Offset: 0x00001F94
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002FAC File Offset: 0x00001FAC
		public TotallerTree GroupTree
		{
			get
			{
				return this.tree;
			}
			set
			{
				this.tree = value;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002FB8 File Offset: 0x00001FB8
		public bool NeedDrillOnThisNode(TotallerTreeNode node)
		{
			bool flag = node.GroupLevel - this.nLevelsOfGrouping < 2 || node.Visible;
			return (this.IsReportDocument() || !flag) && (!this.IsReportDocument() || !node.Visible);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003010 File Offset: 0x00002010
		public int FindGroup(TotallerNodeID nodeID)
		{
			for (int i = 0; i < this.pages.Count; i++)
			{
				PageObject pageObject = this.pages[i];
				if (pageObject != null)
				{
					if (pageObject.findGroup(nodeID))
					{
						return pageObject.PageNumber;
					}
				}
			}
			MainReportDocument mainDocument = this.GetMainDocument();
			if (mainDocument == null)
			{
				return 0;
			}
			FindGroupContext findGroupContext = new FindGroupContext();
			findGroupContext.GroupPath = nodeID.GroupPath;
			int result = 0;
			try
			{
				if (!this.GetRequestContext(findGroupContext))
				{
					return -1;
				}
				result = mainDocument.FindGroupFromEngine(findGroupContext);
			}
			catch (Exception e)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e2);
				}
			}
			return result;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003140 File Offset: 0x00002140
		public int FindText(string text)
		{
			MainReportDocument mainDocument = this.GetMainDocument();
			int result;
			if (mainDocument == null)
			{
				result = 0;
			}
			else
			{
				FindTextRequestContext findTextRequestContext = new FindTextRequestContext();
				findTextRequestContext.Text = text;
				findTextRequestContext.PageNumber = this.curPageN + 1;
				int num = 0;
				try
				{
					if (!this.GetRequestContext(findTextRequestContext))
					{
						return 0;
					}
					num = mainDocument.FindText(findTextRequestContext);
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
				}
				catch
				{
					CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e2);
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003220 File Offset: 0x00002220
		private void PrintPageEventHander(object sender, PrintPageEventArgs e)
		{
			PageObject pageObject = null;
			try
			{
				pageObject = this.GetPage(this.CurPage);
			}
			catch (Exception e2)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e2);
				}
				return;
			}
			catch
			{
				CrystalReportsException e3 = new CrystalReportsException("Non-CLS Exception");
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e3);
				}
				return;
			}
			if (pageObject != null)
			{
				this.TotalHorizontalPage = pageObject.Size.Width / pageObject.PhysSize.Width;
				PageRender pageRender = new PageRender();
				pageRender.ExceptionWindowTitle = CRViewerSys.GetString("IDS_MSG_TITLE");
				if (this.Viewer != null)
				{
					pageRender.ExceptionEvent += this.Viewer.ExceptionEventAdapter;
				}
				e.Graphics.PageUnit = GraphicsUnit.Inch;
				e.Graphics.PageScale = 0.00069444446f;
				e.Graphics.TranslateTransform(-250f, -250f);
				if (this.CurHorizontalPage > 1)
				{
					e.Graphics.TranslateTransform((float)(-(float)pageObject.PhysSize.Width * (this.CurHorizontalPage - 1)), 0f);
				}
				pageRender.Render(pageObject, e.Graphics);
				if (this.CurHorizontalPage == this.TotalHorizontalPage)
				{
					this.CurPage++;
					this.CurHorizontalPage = 1;
				}
				else
				{
					this.CurHorizontalPage++;
				}
				e.HasMorePages = (this.CurPage <= this.ToPage);
			}
			else
			{
				e.Cancel = true;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000033FC File Offset: 0x000023FC
		private PaperKind getPaperKind()
		{
			CrystalDecisions.Shared.PaperSize paperSize = CrystalDecisions.Shared.PaperSize.DefaultPaperSize;
			for (int i = 0; i < this.pages.Count; i++)
			{
				PageObject pageObject = this.pages[i];
				if (pageObject != null)
				{
					paperSize = pageObject.PaperSize;
					break;
				}
			}
			PaperKind result;
			switch (paperSize)
			{
			case CrystalDecisions.Shared.PaperSize.DefaultPaperSize:
				result = PaperKind.Letter;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperLetter:
				result = PaperKind.Letter;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperLetterSmall:
				result = PaperKind.LetterSmall;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperTabloid:
				result = PaperKind.Tabloid;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperLedger:
				result = PaperKind.Ledger;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperLegal:
				result = PaperKind.Legal;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperStatement:
				result = PaperKind.Statement;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperExecutive:
				result = PaperKind.Executive;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperA3:
				result = PaperKind.A3;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperA4:
				result = PaperKind.A4;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperA4Small:
				result = PaperKind.A4Small;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperA5:
				result = PaperKind.A5;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperB4:
				result = PaperKind.B4;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperB5:
				result = PaperKind.B5;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperFolio:
				result = PaperKind.Folio;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperQuarto:
				result = PaperKind.Quarto;
				break;
			case CrystalDecisions.Shared.PaperSize.Paper10x14:
				result = PaperKind.Standard10x14;
				break;
			case CrystalDecisions.Shared.PaperSize.Paper11x17:
				result = PaperKind.Standard11x17;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperNote:
				result = PaperKind.Note;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelope9:
				result = PaperKind.Number9Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelope10:
				result = PaperKind.Number10Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelope11:
				result = PaperKind.Number11Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelope12:
				result = PaperKind.Number12Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelope14:
				result = PaperKind.Number14Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperCsheet:
				result = PaperKind.CSheet;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperDsheet:
				result = PaperKind.DSheet;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEsheet:
				result = PaperKind.ESheet;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeDL:
				result = PaperKind.DLEnvelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeC5:
				result = PaperKind.C5Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeC3:
				result = PaperKind.C3Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeC4:
				result = PaperKind.C4Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeC6:
				result = PaperKind.C6Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeC65:
				result = PaperKind.C65Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeB4:
				result = PaperKind.B4Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeB5:
				result = PaperKind.B5Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeB6:
				result = PaperKind.B6Envelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeItaly:
				result = PaperKind.ItalyEnvelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopeMonarch:
				result = PaperKind.MonarchEnvelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperEnvelopePersonal:
				result = PaperKind.PersonalEnvelope;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperFanfoldUS:
				result = PaperKind.USStandardFanfold;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperFanfoldStdGerman:
				result = PaperKind.GermanStandardFanfold;
				break;
			case CrystalDecisions.Shared.PaperSize.PaperFanfoldLegalGerman:
				result = PaperKind.GermanLegalFanfold;
				break;
			default:
				result = PaperKind.Letter;
				break;
			}
			return result;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003604 File Offset: 0x00002604
		private bool isPaperLandscape()
		{
			for (int i = 0; i < this.pages.Count; i++)
			{
				PageObject pageObject = this.pages[i];
				if (pageObject != null)
				{
					return pageObject.PaperOrientation == PaperOrientation.Landscape;
				}
			}
			return false;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003664 File Offset: 0x00002664
		[DummyPermission(SecurityAction.Demand)]
		public void Print()
		{
			PrintDialog printDialog = new PrintDialog();
			printDialog.UseEXDialog = true;
			printDialog.AllowSomePages = true;
			PrinterSettings printerSettings = new PrinterSettings();
			printerSettings.MinimumPage = 1;
			printerSettings.FromPage = 1;
			printerSettings.MaximumPage = this.GetLastPageNumber();
			printerSettings.ToPage = printerSettings.MaximumPage;
			if (printerSettings.MinimumPage <= printerSettings.MaximumPage)
			{
				PrintDocument printDocument = new PrintDocument();
				printDocument.PrinterSettings = printerSettings;
				printDocument.DefaultPageSettings.Landscape = this.isPaperLandscape();
				PaperKind paperKind = this.getPaperKind();
				foreach (object obj in printerSettings.PaperSizes)
				{
					System.Drawing.Printing.PaperSize paperSize = (System.Drawing.Printing.PaperSize)obj;
					if (paperSize.Kind == paperKind)
					{
						printDocument.DefaultPageSettings.PaperSize = paperSize;
						break;
					}
				}
				printDialog.Document = printDocument;
				DialogResult dialogResult = DialogResult.OK;
				PrintingPermission printingPermission = new PrintingPermission(PrintingPermissionLevel.AllPrinting);
				printingPermission.Assert();
				try
				{
					dialogResult = printDialog.ShowDialog();
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
				}
				catch
				{
					CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e2);
					}
				}
				if (dialogResult != DialogResult.OK)
				{
					printerSettings = null;
				}
				else
				{
					printDialog.Document.PrintPage += this.PrintPageEventHander;
					this.CurHorizontalPage = 1;
					if (printerSettings.PrintRange == PrintRange.AllPages)
					{
						this.FromPage = 1;
						this.CurPage = 1;
						this.ToPage = printerSettings.MaximumPage;
						this.TotalHorizontalPage = 1;
					}
					else
					{
						this.FromPage = printerSettings.FromPage;
						this.CurPage = this.FromPage;
						this.ToPage = printerSettings.ToPage;
					}
					this.PrintCopies = (int)printerSettings.Copies;
					try
					{
						printDocument.Print();
					}
					catch (Exception e)
					{
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, e);
						}
					}
					catch
					{
						CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, e2);
						}
					}
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003924 File Offset: 0x00002924
		[DummyPermission(SecurityAction.Demand)]
		public void Export()
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Reset();
			string[] array = new string[12];
			for (int i = 0; i < 12; i++)
			{
				array[i] = string.Empty;
			}
			int num = 0;
			saveFileDialog.Title = CRViewerSys.GetString("ID_EXPORT");
			char c = '|';
			string text = string.Empty;
			text = CRViewerSys.GetString("IDS_FILEFILTER_RPT");
			text += c;
			if (num < 12)
			{
				array[num] = "RPT";
				num++;
			}
			text += CRViewerSys.GetString("IDS_FILEFILTER_PDF");
			text += c;
			if (num < 12)
			{
				array[num] = "PDF";
				num++;
			}
			text += CRViewerSys.GetString("IDS_FILEFILTER_XLS");
			text += c;
			if (num < 12)
			{
				array[num] = "Excel";
				num++;
			}
			text += CRViewerSys.GetString("IDS_FILEFILTER_RECORD_XLS");
			text += c;
			if (num < 12)
			{
				array[num] = "ExcelRecord";
				num++;
			}
			text += CRViewerSys.GetString("IDS_FILEFILTER_DOC");
			text += c;
			if (num < 12)
			{
				array[num] = "Word";
				num++;
			}
			text += CRViewerSys.GetString("IDS_FILEFILTER_RTF");
			if (num < 12)
			{
				array[num] = "RTF";
				num++;
			}
			saveFileDialog.Filter = text;
			saveFileDialog.FilterIndex = 1;
			DialogResult dialogResult = saveFileDialog.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				ExportOptions exportOptions = new ExportOptions();
				exportOptions.ExportFormatType = ExportFormatType.CrystalReport;
				int num2 = saveFileDialog.FilterIndex - 1;
				string text2 = string.Empty;
				if (num2 < num)
				{
					text2 = array[num2];
				}
				string text3 = text2;
				if (text3 != null)
				{
					if (<PrivateImplementationDetails>{F6E9F6A3-BD74-4A84-9839-B775A88612B7}.$$method0x6000045-1 == null)
					{
						<PrivateImplementationDetails>{F6E9F6A3-BD74-4A84-9839-B775A88612B7}.$$method0x6000045-1 = new Dictionary<string, int>(6)
						{
							{
								"PDF",
								0
							},
							{
								"Excel",
								1
							},
							{
								"ExcelRecord",
								2
							},
							{
								"Word",
								3
							},
							{
								"RTF",
								4
							},
							{
								"RPT",
								5
							}
						};
					}
					int num3;
					if (<PrivateImplementationDetails>{F6E9F6A3-BD74-4A84-9839-B775A88612B7}.$$method0x6000045-1.TryGetValue(text3, out num3))
					{
						string text4;
						switch (num3)
						{
						case 0:
							exportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
							text4 = ".pdf";
							break;
						case 1:
							exportOptions.ExportFormatType = ExportFormatType.Excel;
							exportOptions.FormatOptions = this.CreateDefaultExcelExportOptions();
							text4 = ".xls";
							break;
						case 2:
							exportOptions.ExportFormatType = ExportFormatType.ExcelRecord;
							text4 = ".xls";
							break;
						case 3:
							exportOptions.ExportFormatType = ExportFormatType.WordForWindows;
							text4 = ".doc";
							break;
						case 4:
							exportOptions.ExportFormatType = ExportFormatType.RichText;
							text4 = ".rtf";
							break;
						case 5:
							exportOptions.ExportFormatType = ExportFormatType.CrystalReport;
							text4 = ".rpt";
							break;
						default:
							goto IL_35C;
						}
						ExportRequestContext exportRequestContext = new ExportRequestContext();
						exportRequestContext.ExportInfo = exportOptions;
						if (this.GetRequestContext(exportRequestContext))
						{
							string text5 = saveFileDialog.FileName;
							if (text5 != null && !text5.EndsWith(text4))
							{
								text5 = text5.Substring(0, text5.Length - text4.Length + 1);
								text5 += text4;
							}
							MainReportDocument mainDocument = this.GetMainDocument();
							if (mainDocument != null)
							{
								if (mainDocument.Export(exportRequestContext, text5))
								{
									MessageBox.Show(CRViewerSys.GetString("IDS_EXPORT_COMPLETED"), CRViewerSys.GetString("ID_EXPORT"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								}
								else
								{
									MessageBox.Show(CRViewerSys.GetString("IDS_ERR_EXPORT_FAILED"), CRViewerSys.GetString("ID_EXPORT"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
								}
							}
						}
					}
				}
				IL_35C:;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003D64 File Offset: 0x00002D64
		private ExportFormatOptions CreateDefaultExcelExportOptions()
		{
			return new ExcelFormatOptions
			{
				ExcelUseConstantColumnWidth = false,
				ExcelAreaType = AreaSectionKind.WholeReport
			};
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003D94 File Offset: 0x00002D94
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00003DAC File Offset: 0x00002DAC
		internal CrystalReportViewer Viewer
		{
			get
			{
				return this.viewer;
			}
			set
			{
				this.viewer = value;
			}
		}

		// Token: 0x04000005 RID: 5
		protected string docURI = null;

		// Token: 0x04000006 RID: 6
		protected string name = null;

		// Token: 0x04000007 RID: 7
		protected ViewerDocument parent = null;

		// Token: 0x04000008 RID: 8
		protected int docNameCount = 0;

		// Token: 0x04000009 RID: 9
		protected PageObjects pages = new PageObjects();

		// Token: 0x0400000A RID: 10
		protected int curPageN = 0;

		// Token: 0x0400000B RID: 11
		protected int pageCount = 0;

		// Token: 0x0400000C RID: 12
		protected bool lastPageKnown = false;

		// Token: 0x0400000D RID: 13
		private int nLevelsOfGrouping = 0;

		// Token: 0x0400000E RID: 14
		private int nLevelsOfLoadedGrouping = 0;

		// Token: 0x0400000F RID: 15
		private TotallerTree tree = null;

		// Token: 0x04000010 RID: 16
		private bool totallerFinished = false;

		// Token: 0x04000011 RID: 17
		private bool newQueryNeededForChildren = false;

		// Token: 0x04000012 RID: 18
		private bool levelIsHierarchical = false;

		// Token: 0x04000013 RID: 19
		private CrystalReportViewer viewer = null;

		// Token: 0x04000014 RID: 20
		private int FromPage = 0;

		// Token: 0x04000015 RID: 21
		private int CurPage = 0;

		// Token: 0x04000016 RID: 22
		private int ToPage = 0;

		// Token: 0x04000017 RID: 23
		private int PrintCopies = 0;

		// Token: 0x04000018 RID: 24
		private int TotalHorizontalPage = 0;

		// Token: 0x04000019 RID: 25
		private int CurHorizontalPage = 0;
	}
}
