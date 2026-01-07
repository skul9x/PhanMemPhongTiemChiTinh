using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000025 RID: 37
	[ToolboxItem(false)]
	public class PageView : UserControl, ICrystalReportViewer
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B814 File Offset: 0x0000A814
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000B82C File Offset: 0x0000A82C
		internal CrystalReportViewer Viewer
		{
			get
			{
				return this.crViewer;
			}
			set
			{
				this.crViewer = value;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000B838 File Offset: 0x0000A838
		public PageView()
		{
			this.InitPageView();
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B988 File Offset: 0x0000A988
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000B9A0 File Offset: 0x0000A9A0
		[Browsable(false)]
		public ReportDocumentManager ReportDocumentManager
		{
			get
			{
				return this.docManager;
			}
			set
			{
				if (this.docManager != value)
				{
					this.docManager = value;
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000B9C4 File Offset: 0x0000A9C4
		public virtual void InitPageView()
		{
			this.tabControl = new TabControl();
			if (this.m_fontMessage == null)
			{
				this.m_fontMessage = SharedUtils.GetSystemStatusFont(SharedUtils.NonClientMetricsFontType.MessageFont);
			}
			this.tabControl.Font = this.m_fontMessage;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000BA10 File Offset: 0x0000AA10
		protected void InitTabControl()
		{
			if (this.tabControl.Parent == null)
			{
				this.tabControl.Size = new Size(429, 357);
				this.tabControl.Dock = DockStyle.Fill;
				this.tabControl.TabIndex = 0;
				this.tabControl.SelectedTab = null;
				this.tabControl.Location = new Point(0, 0);
				this.tabControl.SelectedIndexChanged += this.tabControl_SelectedIndexChanged;
				this.tabControl.Appearance = TabAppearance.FlatButtons;
				base.Controls.Add(this.tabControl);
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000BAC4 File Offset: 0x0000AAC4
		protected override void Dispose(bool disposeManaged)
		{
			if (this.tabControl != null)
			{
				this.tabControl.SelectedIndexChanged -= this.tabControl_SelectedIndexChanged;
				for (int i = 0; i < this.tabControl.Controls.Count; i++)
				{
					if (this.tabControl.Controls[i] != null && this.tabControl.Controls[i] is DocumentControl)
					{
						((DocumentControl)this.tabControl.Controls[i]).Click -= this.FireClick;
						((DocumentControl)this.tabControl.Controls[i]).DoubleClick -= this.FireDoubleClick;
					}
				}
			}
			if (disposeManaged)
			{
				if (this.m_fontMessage != null)
				{
					this.m_fontMessage.Dispose();
					this.m_fontMessage = null;
				}
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000BBE0 File Offset: 0x0000ABE0
		public virtual DocumentControl CreateNewReportDocument(string pageName)
		{
			return this.CreateReportDocument(pageName);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000BBFB File Offset: 0x0000ABFB
		private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.updateCloseButton();
			this.fireDocumentChanged();
			this.ZoomingFactorChanged();
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000BC14 File Offset: 0x0000AC14
		public bool RunningCursor
		{
			get
			{
				return this.m_bRunningCursor;
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000BC2C File Offset: 0x0000AC2C
		public virtual void ShowFirstPage()
		{
			this.ShowFirstPageEx();
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000BC38 File Offset: 0x0000AC38
		internal void InitializeDocument()
		{
			if (this.docManager != null)
			{
				MainReportDocument activeMainDocument = this.docManager.GetActiveMainDocument();
				if (activeMainDocument != null)
				{
					activeMainDocument.InitReportInfo();
				}
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000BC70 File Offset: 0x0000AC70
		internal bool ShowFirstPageEx()
		{
			if (this.pageNavigateEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, 1);
				this.pageNavigateEventHandler(this, navigateEventArgs);
				if (navigateEventArgs.Handled)
				{
					return false;
				}
			}
			bool result;
			if (this.tabControl.SelectedIndex < 0 || this.tabControl.SelectedIndex >= this.tabControl.TabCount)
			{
				result = false;
			}
			else
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				try
				{
					if (!documentControl.ShowFirstPage())
					{
						result = false;
					}
					else
					{
						this.PageNumberChanged();
						result = true;
					}
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
					result = false;
				}
				catch
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000BDA4 File Offset: 0x0000ADA4
		public virtual void ShowNextPage()
		{
			if (this.pageNavigateEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, currentPageNumber + 1);
				this.pageNavigateEventHandler(this, navigateEventArgs);
				if (navigateEventArgs.Handled)
				{
					return;
				}
			}
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				try
				{
					if (documentControl.ShowNextPage())
					{
						this.PageNumberChanged();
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
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
					}
				}
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000BECC File Offset: 0x0000AECC
		public virtual void ShowPreviousPage()
		{
			if (this.pageNavigateEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, currentPageNumber - 1);
				this.pageNavigateEventHandler(this, navigateEventArgs);
				if (navigateEventArgs.Handled)
				{
					return;
				}
			}
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				try
				{
					if (documentControl.ShowPreviousPage())
					{
						this.PageNumberChanged();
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
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
					}
				}
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000BFF4 File Offset: 0x0000AFF4
		public virtual void ShowLastPage()
		{
			if (this.pageNavigateEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				int lastPageNumber = this.GetLastPageNumber();
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, lastPageNumber);
				this.pageNavigateEventHandler(this, navigateEventArgs);
				if (navigateEventArgs.Handled)
				{
					return;
				}
			}
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				if (documentControl.ShowLastPage())
				{
					this.PageNumberChanged();
				}
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000C0AC File Offset: 0x0000B0AC
		public virtual void ShowNthPage(int PageNumber)
		{
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				try
				{
					if (documentControl.ShowNthPage(PageNumber))
					{
						this.PageNumberChanged();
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
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
					}
				}
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000C184 File Offset: 0x0000B184
		public void RemoveExistingReport()
		{
			if (this.tabControl != null)
			{
				for (int i = this.tabControl.TabCount - 1; i >= 0; i--)
				{
					((DocumentControl)this.tabControl.Controls[i]).Click -= this.FireClick;
					((DocumentControl)this.tabControl.Controls[i]).DoubleClick -= this.FireDoubleClick;
					this.tabControl.Controls.Remove(this.tabControl.GetControl(i));
				}
				this.updateCloseButton();
				this.updateForEmptyPage();
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000C244 File Offset: 0x0000B244
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000C25C File Offset: 0x0000B25C
		public bool DisplayBackgroundEdge
		{
			get
			{
				return this.m_bDisplayBackgroundEdge;
			}
			set
			{
				if (this.m_bDisplayBackgroundEdge != value)
				{
					this.m_bDisplayBackgroundEdge = value;
					for (int i = 0; i < this.tabControl.TabCount; i++)
					{
						if (this.tabControl.TabPages[i] is DocumentControl)
						{
							DocumentControl documentControl = (DocumentControl)this.tabControl.TabPages[i];
							documentControl.ShowBackgroundEdge = value;
						}
					}
				}
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000C2E0 File Offset: 0x0000B2E0
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000C324 File Offset: 0x0000B324
		public string ReportSourceClassFactoryName
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				string result;
				if (activeDocument == null)
				{
					result = null;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument == null)
					{
						result = null;
					}
					else
					{
						result = mainDocument.ReportSourceClassFactoryName;
					}
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument != null)
					{
						mainDocument.ReportSourceClassFactoryName = value;
					}
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000C364 File Offset: 0x0000B364
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000C3A8 File Offset: 0x0000B3A8
		public object EnterpriseLogon
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				object result;
				if (activeDocument == null)
				{
					result = null;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument == null)
					{
						result = null;
					}
					else
					{
						result = mainDocument.EnterpriseLogon;
					}
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument != null)
					{
						mainDocument.EnterpriseLogon = value;
					}
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000C3E8 File Offset: 0x0000B3E8
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000C42C File Offset: 0x0000B42C
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				ParameterFields result;
				if (activeDocument == null)
				{
					result = null;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument == null)
					{
						result = null;
					}
					else
					{
						result = mainDocument.ParameterFieldInfo;
					}
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument != null)
					{
						mainDocument.ParameterFieldInfo = value;
					}
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000C46C File Offset: 0x0000B46C
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000C4B0 File Offset: 0x0000B4B0
		public TableLogOnInfos LogOnInfo
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				TableLogOnInfos result;
				if (activeDocument == null)
				{
					result = null;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument == null)
					{
						result = null;
					}
					else
					{
						result = mainDocument.LogOnInfo;
					}
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					if (mainDocument != null)
					{
						mainDocument.LogOnInfo = value;
					}
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000C4F0 File Offset: 0x0000B4F0
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000C52C File Offset: 0x0000B52C
		[DefaultValue(null)]
		[ViewerSysDescription("IDS_SELECTION_FORMULA_DESCRIPTION")]
		public string SelectionFormula
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				string result;
				if (activeDocument == null)
				{
					result = this.m_sSelectionFormula;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					result = mainDocument.SelectionFormula;
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument == null)
				{
					this.m_sSelectionFormula = value;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					mainDocument.SelectionFormula = value;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000C568 File Offset: 0x0000B568
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000C5A4 File Offset: 0x0000B5A4
		[ViewerSysDescription("IDS_VIEWTIME_SELECTION_FORMULA_DESCRIPTION")]
		[DefaultValue(null)]
		public string ViewTimeSelectionFormula
		{
			get
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				string result;
				if (activeDocument == null)
				{
					result = this.m_sSelectionFormula;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					result = mainDocument.ViewTimeSelectionFormula;
				}
				return result;
			}
			set
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument == null)
				{
					this.m_sViewTimeSelectionFormula = value;
				}
				else
				{
					MainReportDocument mainDocument = activeDocument.GetMainDocument();
					mainDocument.ViewTimeSelectionFormula = value;
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000C5E0 File Offset: 0x0000B5E0
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000C600 File Offset: 0x0000B600
		public int ActiveViewIndex
		{
			get
			{
				return this.tabControl.SelectedIndex;
			}
			set
			{
				if (value >= 0 && this.tabControl.TabCount - 1 >= value)
				{
					this.tabControl.SelectedIndex = value;
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000C638 File Offset: 0x0000B638
		public int ViewCount
		{
			get
			{
				return this.tabControl.TabCount;
			}
		}

		// Token: 0x1700008F RID: 143
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000C658 File Offset: 0x0000B658
		public bool DisplayGroupTree
		{
			set
			{
				this.m_bDisplayGroupTree = value;
				if (this.groupTreeButton != null)
				{
					this.groupTreeButton.Checked = value;
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000C68C File Offset: 0x0000B68C
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000C6A4 File Offset: 0x0000B6A4
		internal bool EnableToolTips
		{
			get
			{
				return this.m_bEnableToolTips;
			}
			set
			{
				this.m_bEnableToolTips = value;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000C6B0 File Offset: 0x0000B6B0
		public bool TabExist(string fieldName)
		{
			return string.Equals(this.tabControl.TabPages[this.tabControl.SelectedIndex].Text, fieldName);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000C6F4 File Offset: 0x0000B6F4
		public virtual void CloseView(object viewURI)
		{
			if (viewURI == null)
			{
				if (this.tabControl.SelectedIndex > 0)
				{
					this.closeTabPage(this.tabControl.SelectedIndex);
				}
			}
			else if (viewURI is string)
			{
				string text = (string)viewURI;
				if (this.docManager != null)
				{
					MainReportDocument activeMainDocument = this.docManager.GetActiveMainDocument();
					if (activeMainDocument != null)
					{
						TotallerTree groupTree = activeMainDocument.GroupTree;
						if (groupTree != null)
						{
							TotallerTree totallerTree = groupTree.findSubtree(text);
							if (totallerTree == null)
							{
								if (text.Length == 0)
								{
									if (this.tabControl.SelectedIndex > 0)
									{
										this.closeTabPage(this.tabControl.SelectedIndex);
									}
								}
							}
							else
							{
								TotallerTreeNode nthSubgroup = totallerTree.TreeRoot.getNthSubgroup(0);
								int num = this.findPageTabIndex(nthSubgroup);
								if (num > 0)
								{
									this.closeTabPage(num);
								}
							}
						}
					}
				}
			}
			else
			{
				int[] array = new int[1];
				int[] array2 = array;
				if (array2.GetType().Equals(viewURI.GetType()))
				{
					int[] array3 = (int[])viewURI;
					if (array3.Length == 0)
					{
						if (this.tabControl.SelectedIndex > 0)
						{
							this.closeTabPage(this.tabControl.SelectedIndex);
						}
					}
					else if (this.docManager != null)
					{
						MainReportDocument activeMainDocument = this.docManager.GetActiveMainDocument();
						if (activeMainDocument != null)
						{
							TotallerTree groupTree = activeMainDocument.GroupTree;
							if (groupTree != null)
							{
								TotallerTree totallerTree = groupTree.findSubtree(array3);
								if (totallerTree != null)
								{
									TotallerTreeNode nthSubgroup = totallerTree.TreeRoot.getNthSubgroup(0);
									int num = this.findPageTabIndex(nthSubgroup);
									if (num >= 0)
									{
										this.closeTabPage(num);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000C934 File Offset: 0x0000B934
		private void closeTabPage(int index)
		{
			if (index > 0)
			{
				((DocumentControl)this.tabControl.Controls[index]).Click -= this.FireClick;
				((DocumentControl)this.tabControl.Controls[index]).DoubleClick -= this.FireDoubleClick;
				this.tabControl.Controls.Remove(this.tabControl.GetControl(index));
				this.tabControl.SelectedIndex = index - 1;
				this.tabControl.Refresh();
				this.updateCloseButton();
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000C9E4 File Offset: 0x0000B9E4
		private void updateCloseButton()
		{
			if (this.closeButton != null)
			{
				if (this.tabControl.SelectedIndex > 0)
				{
					this.closeButton.Enabled = true;
				}
				else
				{
					this.closeButton.Enabled = false;
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000CA34 File Offset: 0x0000BA34
		private int findPageTabIndex(TotallerTreeNode node)
		{
			int result;
			if (node == null)
			{
				result = -1;
			}
			else
			{
				TotallerNodeID groupInfo = node.GetGroupInfo();
				for (int i = 0; i < this.tabControl.TabCount; i++)
				{
					DocumentControl documentControl = (DocumentControl)this.tabControl.TabPages[i];
					ReportDocumentBase document = documentControl.Document;
					if (document is DrillDownDocument)
					{
						DrillDownDocument drillDownDocument = (DrillDownDocument)document;
						if (drillDownDocument.MatchGroup(groupInfo))
						{
							return i;
						}
					}
				}
				result = -1;
			}
			return result;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000CAD0 File Offset: 0x0000BAD0
		public virtual void PrintReport()
		{
			ReportDocumentBase activeDocument = this.GetActiveDocument();
			if (activeDocument != null)
			{
				activeDocument.Print();
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000CAFC File Offset: 0x0000BAFC
		public virtual void ExportReport()
		{
			ReportDocumentBase activeDocument = this.GetActiveDocument();
			if (activeDocument != null)
			{
				this.Cursor = Cursors.WaitCursor;
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				documentControl.Enabled = false;
				activeDocument.Export();
				documentControl.Enabled = true;
				this.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000CB6C File Offset: 0x0000BB6C
		public virtual void RefreshReport()
		{
			if (this.refreshEventHandler != null)
			{
				ViewerEventArgs viewerEventArgs = new ViewerEventArgs();
				this.refreshEventHandler(this, viewerEventArgs);
				if (viewerEventArgs.Handled)
				{
					return;
				}
			}
			bool flag = false;
			DocumentControl documentControl = null;
			this.Cursor = Cursors.WaitCursor;
			for (int i = 0; i < this.tabControl.TabCount; i++)
			{
				DocumentControl documentControl2 = (DocumentControl)this.tabControl.GetControl(i);
				documentControl2.Enabled = false;
				if (documentControl2.Document is MainReportDocument)
				{
					MainReportDocument mainReportDocument = (MainReportDocument)documentControl2.Document;
					if (base.TopLevelControl != null)
					{
						mainReportDocument.ReportOwner = ((Form)base.TopLevelControl).Handle;
					}
					else
					{
						mainReportDocument.ReportOwner = IntPtr.Zero;
					}
					flag = mainReportDocument.Refresh();
					documentControl = documentControl2;
					break;
				}
				documentControl2.Enabled = true;
			}
			if (flag)
			{
				this.noEvent = true;
				for (int i = this.tabControl.Controls.Count - 1; i >= 0; i--)
				{
					DocumentControl documentControl2 = (DocumentControl)this.tabControl.GetControl(i);
					if (!(documentControl2.Document is MainReportDocument))
					{
						documentControl2.Click -= this.FireClick;
						documentControl2.DoubleClick -= this.FireDoubleClick;
						this.tabControl.Controls.Remove(documentControl2);
					}
				}
				this.noEvent = false;
				if (this.ShowFirstPageEx())
				{
					this.fireDocumentChanged();
				}
				else
				{
					DocumentControl documentControl2 = (DocumentControl)this.tabControl.GetControl(0);
					if (documentControl2 != null)
					{
						documentControl2.DisplayEmptyPageControl();
					}
					ReportGroupTree viewerGroupTree = this.getViewerGroupTree();
					viewerGroupTree.Reset();
					this.updateForEmptyPage();
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						viewerToolBar.Enabled = false;
						for (int i = 0; i < viewerToolBar.Items.Count; i++)
						{
							viewerToolBar.Items[i].Enabled = false;
						}
					}
				}
				this.updateCloseButton();
			}
			if (documentControl != null)
			{
				documentControl.Enabled = true;
			}
			this.Cursor = Cursors.Arrow;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000CDF4 File Offset: 0x0000BDF4
		public virtual bool SearchForText(string text)
		{
			bool result;
			if (this.tabControl.SelectedIndex < 0 || this.tabControl.SelectedIndex >= this.tabControl.TabCount)
			{
				result = false;
			}
			else
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				if (documentControl != null)
				{
					bool flag = documentControl.FindTextInCurrentPage(text);
					if (flag)
					{
						result = true;
					}
					else
					{
						PageControl pageControl = documentControl.GetPageControl();
						if (pageControl != null && pageControl.PageObject != null && !pageControl.PageObject.LastPage)
						{
							flag = documentControl.FindTextInReport(text);
						}
						if (flag)
						{
							this.PageNumberChanged();
						}
						result = flag;
					}
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000CEC0 File Offset: 0x0000BEC0
		public virtual void GoToPage()
		{
			if (this.tabControl.SelectedIndex >= 0)
			{
				GoToPageDialog goToPageDialog = new GoToPageDialog();
				goToPageDialog.RightToLeft = this.Viewer.RightToLeft;
				GoToPageDialog.Event_OK okHandler = new GoToPageDialog.Event_OK(this.GoToPage_Ok);
				goToPageDialog.addEventOKHandler(okHandler);
				GoToPageDialog.Event_Cancel cancelHandler = new GoToPageDialog.Event_Cancel(this.GoToPage_Cancel);
				goToPageDialog.addEventCancelHandler(cancelHandler);
				if (base.TopLevelControl is Form)
				{
					goToPageDialog.Owner = (Form)base.TopLevelControl;
				}
				goToPageDialog.DoModal();
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000CF58 File Offset: 0x0000BF58
		public void GoToPage_Ok(string pageNumberText, GoToPageDialog dialog)
		{
			TypeConverter typeConverter = new Int32Converter();
			int num = 1;
			try
			{
				num = (int)typeConverter.ConvertFromString(pageNumberText);
			}
			catch (Exception e)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e);
				}
				return;
			}
			catch
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
				}
				return;
			}
			if (this.pageNavigateEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, num);
				this.pageNavigateEventHandler(this, navigateEventArgs);
				if (navigateEventArgs.Handled)
				{
					dialog.Close();
					return;
				}
			}
			this.ShowNthPage(num);
			dialog.Close();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000D044 File Offset: 0x0000C044
		public void GoToPage_Cancel()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000D048 File Offset: 0x0000C048
		public virtual void SearchText()
		{
			if (this.tabControl.SelectedIndex >= 0)
			{
				TextSearchDialog textSearchDialog = new TextSearchDialog();
				textSearchDialog.RightToLeft = this.Viewer.RightToLeft;
				TextSearchDialog.Event_OK okHandler = new TextSearchDialog.Event_OK(this.FindNext);
				textSearchDialog.addEventOKHandler(okHandler);
				TextSearchDialog.Event_Cancel cancelHandler = new TextSearchDialog.Event_Cancel(this.Cancel);
				textSearchDialog.addEventCancelHandler(cancelHandler);
				if (base.TopLevelControl is Form)
				{
					textSearchDialog.Owner = (Form)base.TopLevelControl;
				}
				textSearchDialog.DoModal();
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000D0E0 File Offset: 0x0000C0E0
		public void FindNext(string searchText)
		{
			if (this.searchEventHandler != null)
			{
				int currentPageNumber = this.GetCurrentPageNumber();
				SearchEventArgs searchEventArgs = new SearchEventArgs(searchText, currentPageNumber);
				this.searchEventHandler(this, searchEventArgs);
				if (searchEventArgs.Handled)
				{
					return;
				}
			}
			if (this.currentSearchFinished)
			{
				if (!(this.currentSearchText != searchText))
				{
					MessageBox.Show(CRViewerSys.GetString("IDS_FINISH_SEARCHING"), CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.currentSearchText = searchText;
				this.currentSearchFinished = false;
			}
			if (!this.SearchForText(searchText))
			{
				this.currentSearchFinished = true;
				MessageBox.Show(CRViewerSys.GetString("IDS_FINISH_SEARCHING"), CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000D1B3 File Offset: 0x0000C1B3
		public void Cancel()
		{
			this.currentSearchFinished = false;
			this.currentSearchText = string.Empty;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000D1C8 File Offset: 0x0000C1C8
		public virtual void Zoom(int ZoomLevel)
		{
			if (ZoomLevel != 1 && ZoomLevel != 2)
			{
				if (ZoomLevel > PageView.MAX_ZOOMING_FACTOR)
				{
					ZoomLevel = PageView.MAX_ZOOMING_FACTOR;
				}
				else if (ZoomLevel < PageView.MIN_ZOOMING_FACTOR)
				{
					ZoomLevel = PageView.MIN_ZOOMING_FACTOR;
				}
			}
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				if (this.zoomEventHandler != null)
				{
					ZoomEventArgs zoomEventArgs = new ZoomEventArgs(documentControl.ZoomLevel, ZoomLevel);
					this.zoomEventHandler(this, zoomEventArgs);
					if (zoomEventArgs.Handled)
					{
						return;
					}
				}
				documentControl.ZoomLevel = ZoomLevel;
				this.ZoomingFactorChanged();
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000D2A8 File Offset: 0x0000C2A8
		public void AddOnZoomEvent(ZoomEventHandler value)
		{
			if (this.zoomEventHandler == null)
			{
				this.zoomEventHandler = value;
			}
			else
			{
				this.zoomEventHandler = (ZoomEventHandler)Delegate.Combine(this.zoomEventHandler, value);
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D2E8 File Offset: 0x0000C2E8
		public void RemoveOnZoomEvent(ZoomEventHandler value)
		{
			if (this.zoomEventHandler != null)
			{
				this.zoomEventHandler = (ZoomEventHandler)Delegate.Remove(this.zoomEventHandler, value);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000D320 File Offset: 0x0000C320
		public void AddOnDrillEvent(DrillEventHandler value)
		{
			if (this.drillEventHandler == null)
			{
				this.drillEventHandler = value;
			}
			else
			{
				this.drillEventHandler = (DrillEventHandler)Delegate.Combine(this.drillEventHandler, value);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D360 File Offset: 0x0000C360
		public void RemoveOnDrillEvent(DrillEventHandler value)
		{
			if (this.drillEventHandler != null)
			{
				this.drillEventHandler = (DrillEventHandler)Delegate.Remove(this.drillEventHandler, value);
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D398 File Offset: 0x0000C398
		public void AddOnSubreportDrillDownEvent(DrillSubreportEventHandler value)
		{
			if (this.subreportDrillDownEventHandler == null)
			{
				this.subreportDrillDownEventHandler = value;
			}
			else
			{
				this.subreportDrillDownEventHandler = (DrillSubreportEventHandler)Delegate.Combine(this.subreportDrillDownEventHandler, value);
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D3D8 File Offset: 0x0000C3D8
		public void RemoveOnSubreportDrillDownEvent(DrillSubreportEventHandler value)
		{
			if (this.subreportDrillDownEventHandler != null)
			{
				this.subreportDrillDownEventHandler = (DrillSubreportEventHandler)Delegate.Remove(this.subreportDrillDownEventHandler, value);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000D410 File Offset: 0x0000C410
		public void AddOnSearchEvent(SearchEventHandler value)
		{
			if (this.searchEventHandler == null)
			{
				this.searchEventHandler = value;
			}
			else
			{
				this.searchEventHandler = (SearchEventHandler)Delegate.Combine(this.searchEventHandler, value);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000D450 File Offset: 0x0000C450
		public void RemoveOnSearchEvent(SearchEventHandler value)
		{
			if (this.searchEventHandler != null)
			{
				this.searchEventHandler = (SearchEventHandler)Delegate.Remove(this.searchEventHandler, value);
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D488 File Offset: 0x0000C488
		public void AddOnRefreshEvent(RefreshEventHandler value)
		{
			if (this.refreshEventHandler == null)
			{
				this.refreshEventHandler = value;
			}
			else
			{
				this.refreshEventHandler = (RefreshEventHandler)Delegate.Combine(this.refreshEventHandler, value);
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000D4C8 File Offset: 0x0000C4C8
		public void RemoveOnRefreshEvent(RefreshEventHandler value)
		{
			if (this.refreshEventHandler != null)
			{
				this.refreshEventHandler = (RefreshEventHandler)Delegate.Remove(this.refreshEventHandler, value);
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000D500 File Offset: 0x0000C500
		public void AddOnNavigateEvent(NavigateEventHandler value)
		{
			if (this.pageNavigateEventHandler == null)
			{
				this.pageNavigateEventHandler = value;
			}
			else
			{
				this.pageNavigateEventHandler = (NavigateEventHandler)Delegate.Combine(this.pageNavigateEventHandler, value);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000D540 File Offset: 0x0000C540
		public void RemoveOnNavigateEvent(NavigateEventHandler value)
		{
			if (this.pageNavigateEventHandler != null)
			{
				this.pageNavigateEventHandler = (NavigateEventHandler)Delegate.Remove(this.pageNavigateEventHandler, value);
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000D578 File Offset: 0x0000C578
		public virtual int GetCurrentPageNumber()
		{
			int result;
			if (this.tabControl.SelectedIndex < 0 || this.tabControl.SelectedIndex >= this.tabControl.TabCount)
			{
				result = 0;
			}
			else
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				result = documentControl.GetCurrentPageNumber();
			}
			return result;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000D5E0 File Offset: 0x0000C5E0
		public virtual int GetLastPageNumber()
		{
			int result;
			if (this.tabControl.SelectedIndex < 0 || this.tabControl.SelectedIndex >= this.tabControl.TabCount)
			{
				result = 0;
			}
			else
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				result = documentControl.GetLastPageNumber();
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D648 File Offset: 0x0000C648
		public void DrillDownOnGroup(TotallerNodeID groupInfo)
		{
			if (this.enableDrillDown && !this.isDesignMode())
			{
				if (this.drillEventHandler != null)
				{
					DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
					ReportDocumentBase document = documentControl.Document;
					ReportPageRequestContext reportPageRequestContext = new ReportPageRequestContext();
					document.GetRequestContext(reportPageRequestContext);
					DrillEventArgs drillEventArgs = new DrillEventArgs(reportPageRequestContext.ViewContext, groupInfo);
					this.drillEventHandler(this, drillEventArgs);
					if (drillEventArgs.Handled)
					{
						return;
					}
				}
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument.GroupTree.TreeRoot.SubGroupNodes.Count != 0)
				{
					ViewerDocument reportDocument = activeDocument.GetReportDocument();
					bool flag = false;
					int i;
					for (i = 0; i < this.tabControl.TabCount; i++)
					{
						DocumentControl documentControl = (DocumentControl)this.tabControl.TabPages[i];
						ReportDocumentBase document2 = documentControl.Document;
						if (document2 is DrillDownDocument)
						{
							DrillDownDocument drillDownDocument = (DrillDownDocument)document2;
							if (drillDownDocument.MatchGroup(groupInfo))
							{
								ViewerDocument reportDocument2 = drillDownDocument.GetReportDocument();
								if (reportDocument2 == reportDocument)
								{
									flag = true;
									break;
								}
							}
						}
					}
					if (flag)
					{
						this.tabControl.SelectedIndex = i;
					}
					else if (this.CreateDrillDownDocument(groupInfo) == null)
					{
					}
				}
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D7EC File Offset: 0x0000C7EC
		public void DrillDownOnGraph(DrillDownRequestContext context)
		{
			if (this.enableDrillDown && !this.isDesignMode())
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					TotallerNodeID totallerNodeID = activeDocument.DrillDownOnGraph(context);
					if (totallerNodeID != null)
					{
						this.DrillDownOnGroup(totallerNodeID);
					}
				}
			}
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000D844 File Offset: 0x0000C844
		protected virtual DocumentControl CreateDrillDownDocument(TotallerNodeID groupInfo)
		{
			this.InitTabControl();
			ReportDocumentBase reportDocumentBase = this.GetActiveDocument();
			DocumentControl result;
			if (reportDocumentBase == null)
			{
				result = null;
			}
			else
			{
				reportDocumentBase = reportDocumentBase.DrillDownOnGroup(groupInfo);
				if (reportDocumentBase == null)
				{
					result = null;
				}
				else
				{
					try
					{
						reportDocumentBase.GetPage(1);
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
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
						}
						return null;
					}
					DocumentControl documentControl = new DocumentControl(reportDocumentBase);
					documentControl.Viewer = this.Viewer;
					documentControl.Click += this.FireClick;
					documentControl.DoubleClick += this.FireDoubleClick;
					documentControl.Text = this.getUniqueTabName(reportDocumentBase);
					documentControl.ShowBackgroundEdge = this.m_bDisplayBackgroundEdge;
					this.tabControl.Controls.Add(documentControl);
					this.tabControl.SelectedTab = documentControl;
					try
					{
						if (documentControl.ShowFirstPage())
						{
							this.updateCloseButton();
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
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
						}
					}
					result = documentControl;
				}
			}
			return result;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000DA08 File Offset: 0x0000CA08
		private string getUniqueTabName(ReportDocumentBase newDoc)
		{
			int num = 0;
			for (int i = 0; i < this.tabControl.TabCount; i++)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.TabPages[i];
				ReportDocumentBase document = documentControl.Document;
				if (newDoc.Name == document.Name && num < document.DocumentNameCount)
				{
					num = document.DocumentNameCount;
				}
			}
			num = (newDoc.DocumentNameCount = num + 1);
			string text = newDoc.Name;
			if (text.Length == 0)
			{
				text = CRViewerSys.GetString("IDS_DRILL_DOWN");
			}
			string result;
			if (num == 1)
			{
				result = text;
			}
			else
			{
				result = text + " " + num.ToString();
			}
			return result;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000DAE4 File Offset: 0x0000CAE4
		protected virtual DocumentControl CreateDrillDownDocument(SubreportContext context)
		{
			this.InitTabControl();
			ReportDocumentBase reportDocumentBase = this.GetActiveDocument();
			DocumentControl result;
			if (reportDocumentBase == null)
			{
				result = null;
			}
			else
			{
				reportDocumentBase = reportDocumentBase.DrillDownOnSubreport(context);
				if (reportDocumentBase == null)
				{
					result = null;
				}
				else
				{
					DocumentControl documentControl = new DocumentControl(reportDocumentBase);
					documentControl.Click += this.FireClick;
					documentControl.DoubleClick += this.FireDoubleClick;
					documentControl.Text = this.getUniqueTabName(reportDocumentBase);
					documentControl.ShowBackgroundEdge = this.m_bDisplayBackgroundEdge;
					try
					{
						if (documentControl.ShowFirstPage())
						{
							this.tabControl.Controls.Add(documentControl);
							this.tabControl.SelectedTab = documentControl;
							this.updateCloseButton();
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
						if (this.Viewer != null)
						{
							this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
						}
					}
					result = documentControl;
				}
			}
			return result;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000DC24 File Offset: 0x0000CC24
		protected virtual DocumentControl CreateReportDocument(string rptURI)
		{
			this.InitTabControl();
			ReportDocumentBase mainReportDocument = this.docManager.GetMainReportDocument(rptURI);
			DocumentControl documentControl = new DocumentControl(mainReportDocument);
			if (documentControl != null)
			{
				documentControl.Click += this.FireClick;
				documentControl.DoubleClick += this.FireDoubleClick;
				documentControl.Text = rptURI;
				documentControl.ShowBackgroundEdge = this.m_bDisplayBackgroundEdge;
				this.tabControl.Controls.Add(documentControl);
				this.tabControl.SelectedTab = documentControl;
				this.updateCloseButton();
			}
			return documentControl;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000DCC0 File Offset: 0x0000CCC0
		public virtual ReportDocumentBase GetActiveDocument()
		{
			int selectedIndex = this.tabControl.SelectedIndex;
			ReportDocumentBase result;
			if (selectedIndex < 0)
			{
				result = null;
			}
			else
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				result = documentControl.Document;
			}
			return result;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000DD10 File Offset: 0x0000CD10
		public void DrillDownOnSubreport(SubreportContext context)
		{
			if (this.enableDrillDown && !this.isDesignMode())
			{
				if (this.subreportDrillDownAccessCount != 1)
				{
					Interlocked.Increment(ref this.subreportDrillDownAccessCount);
					if (this.subreportDrillDownEventHandler != null)
					{
						DrillSubreportEventArgs drillSubreportEventArgs = new DrillSubreportEventArgs(null, context);
						this.subreportDrillDownEventHandler(this, drillSubreportEventArgs);
						if (drillSubreportEventArgs.Handled)
						{
							Interlocked.Decrement(ref this.subreportDrillDownAccessCount);
							return;
						}
					}
					this.Cursor = Cursors.WaitCursor;
					ReportDocumentBase activeDocument = this.GetActiveDocument();
					if (activeDocument == null)
					{
						Interlocked.Decrement(ref this.subreportDrillDownAccessCount);
					}
					else
					{
						activeDocument.GetSubreportContextInfo(context);
						bool flag = false;
						int i;
						for (i = 0; i < this.tabControl.TabCount; i++)
						{
							DocumentControl documentControl = (DocumentControl)this.tabControl.TabPages[i];
							ReportDocumentBase document = documentControl.Document;
							if (document is ViewerDocument)
							{
								ViewerDocument viewerDocument = (ViewerDocument)document;
								if (viewerDocument.MatchSubreport(context))
								{
									flag = true;
									break;
								}
							}
						}
						if (flag)
						{
							this.tabControl.SelectedIndex = i;
						}
						else
						{
							this.CreateDrillDownDocument(context);
						}
						this.Cursor = Cursors.Arrow;
						Interlocked.Decrement(ref this.subreportDrillDownAccessCount);
					}
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000DE94 File Offset: 0x0000CE94
		internal void AddOnDocumentChange(DocumentChangeEventHandler value)
		{
			if (this.documentChangeHandler == null)
			{
				this.documentChangeHandler = value;
			}
			else
			{
				this.documentChangeHandler = (DocumentChangeEventHandler)Delegate.Combine(this.documentChangeHandler, value);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000DED4 File Offset: 0x0000CED4
		internal void RemoveOnDocumentChange(DocumentChangeEventHandler value)
		{
			if (this.documentChangeHandler != null)
			{
				this.documentChangeHandler = (DocumentChangeEventHandler)Delegate.Remove(this.documentChangeHandler, value);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000DF0C File Offset: 0x0000CF0C
		internal void OnGroupTreeNode_Clicked(object sender, GroupTreeEvent e)
		{
			ReportDocumentBase activeDocument = this.GetActiveDocument();
			if (activeDocument != null)
			{
				if (activeDocument.NeedDrillOnThisNode(e.GroupNode))
				{
					this.m_bRunningCursor = true;
					try
					{
						this.DrillDownOnGroup(e.GroupNode.GetGroupInfo());
					}
					catch
					{
						this.m_bRunningCursor = false;
						return;
					}
					this.m_bRunningCursor = false;
				}
				else
				{
					this.m_bRunningCursor = true;
					try
					{
						this.Navigate(e.GroupNode.GetGroupInfo());
					}
					catch
					{
						this.m_bRunningCursor = false;
						return;
					}
					this.m_bRunningCursor = false;
				}
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000DFC4 File Offset: 0x0000CFC4
		private void Navigate(TotallerNodeID nodeID)
		{
			DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
			if (documentControl != null)
			{
				if (this.pageNavigateEventHandler != null)
				{
					ReportDocumentBase document = documentControl.Document;
					ReportPageRequestContext context = new ReportPageRequestContext();
					document.GetRequestContext(context);
					int currentPageNumber = this.GetCurrentPageNumber();
					int newPageN = document.FindGroup(nodeID);
					NavigateEventArgs navigateEventArgs = new NavigateEventArgs(currentPageNumber, newPageN);
					this.pageNavigateEventHandler(this, navigateEventArgs);
					if (navigateEventArgs.Handled)
					{
						return;
					}
				}
				bool flag = documentControl.FindGroupInCurrentPage(nodeID);
				if (!flag)
				{
					if (documentControl.FindGroupInReport(nodeID))
					{
						this.PageNumberChanged();
					}
				}
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000E090 File Offset: 0x0000D090
		private void fireDocumentChanged()
		{
			if (!this.noEvent)
			{
				ReportDocumentBase activeDocument = this.GetActiveDocument();
				if (activeDocument != null)
				{
					DocumentChangeEvent e = new DocumentChangeEvent(activeDocument);
					if (this.documentChangeHandler != null)
					{
						this.documentChangeHandler(this, e);
					}
					this.PageNumberChanged();
				}
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000E0EC File Offset: 0x0000D0EC
		private ToolStrip getViewerToolBar()
		{
			ToolStrip result;
			if (base.Parent != null && base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				result = crystalReportViewer.ViewerToolBar;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000E138 File Offset: 0x0000D138
		private ReportGroupTree getViewerGroupTree()
		{
			ReportGroupTree result;
			if (base.Parent != null && base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				result = crystalReportViewer.ViewerGroupTree;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000E184 File Offset: 0x0000D184
		private bool isDesignMode()
		{
			bool result;
			if (base.Parent != null && base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				result = crystalReportViewer.IsDesignMode;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000E1D0 File Offset: 0x0000D1D0
		private void setFocus()
		{
			if (base.Parent != null && base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				crystalReportViewer.Focus();
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000E214 File Offset: 0x0000D214
		private StatusBar getStatusBar()
		{
			StatusBar result;
			if (base.Parent != null && base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				result = crystalReportViewer.ViewerStatusBar;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000E260 File Offset: 0x0000D260
		public void InitToolBar()
		{
			ToolStrip viewerToolBar = this.getViewerToolBar();
			viewerToolBar.Height = 28;
			if (viewerToolBar != null)
			{
				try
				{
					this.createFirstPageButton();
					this.createPrevPageButton();
					this.createNextPageButton();
					this.createLastPageButton();
					this.createGotoPageButton();
					this.createCloseButton();
					this.createPrintButton();
					this.createRefreshButton();
					this.createExportButton();
					this.createGroupTreeButton();
					this.createZoomDropDownButton();
					this.createTextSearchButton();
				}
				catch (Exception e)
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, e);
					}
					return;
				}
				catch
				{
					if (this.Viewer != null)
					{
						this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
					}
					return;
				}
				Bitmap bitmap = new Bitmap(base.GetType(), "FirstPage.bmp");
				bitmap.MakeTransparent();
				Bitmap bitmap2 = new Bitmap(base.GetType(), "PrevPage.bmp");
				bitmap2.MakeTransparent();
				Bitmap bitmap3 = new Bitmap(base.GetType(), "NextPage.bmp");
				bitmap3.MakeTransparent();
				Bitmap bitmap4 = new Bitmap(base.GetType(), "LastPage.bmp");
				bitmap4.MakeTransparent();
				Bitmap bitmap5 = new Bitmap(base.GetType(), "GoToPage.bmp");
				bitmap5.MakeTransparent();
				Bitmap bitmap6 = new Bitmap(base.GetType(), "Close.bmp");
				bitmap6.MakeTransparent();
				Bitmap bitmap7 = new Bitmap(base.GetType(), "Print.bmp");
				bitmap7.MakeTransparent();
				Bitmap bitmap8 = new Bitmap(base.GetType(), "Refresh.bmp");
				bitmap8.MakeTransparent();
				Bitmap bitmap9 = new Bitmap(base.GetType(), "Export.bmp");
				bitmap9.MakeTransparent();
				Bitmap bitmap10 = new Bitmap(base.GetType(), "GpTree.bmp");
				bitmap10.MakeTransparent();
				Bitmap bitmap11 = new Bitmap(base.GetType(), "Zoom.bmp");
				bitmap11.MakeTransparent();
				Bitmap bitmap12 = new Bitmap(base.GetType(), "Search.bmp");
				bitmap12.MakeTransparent();
				ImageList imageList = new ImageList();
				imageList.ImageSize = new Size(22, 22);
				imageList.ColorDepth = ColorDepth.Depth8Bit;
				Color transparentColor = Color.FromArgb(255, 0, 255);
				imageList.TransparentColor = transparentColor;
				imageList.Images.Add(bitmap);
				imageList.Images.Add(bitmap2);
				imageList.Images.Add(bitmap3);
				imageList.Images.Add(bitmap4);
				imageList.Images.Add(bitmap5);
				imageList.Images.Add(bitmap6);
				imageList.Images.Add(bitmap7);
				imageList.Images.Add(bitmap8);
				imageList.Images.Add(bitmap9);
				imageList.Images.Add(bitmap10);
				imageList.Images.Add(bitmap11);
				imageList.Images.Add(bitmap12);
				viewerToolBar.ImageList = imageList;
				if (this.showPageNavigateButtons && this.firstPageButton != null && this.prevPageButton != null && this.nextPageButton != null && this.lastPageButton != null)
				{
					if (this.showExportButton && this.exportButton != null)
					{
						viewerToolBar.Items.Add(this.exportButton);
					}
					if (this.showPrintButton && this.printButton != null)
					{
						viewerToolBar.Items.Add(this.printButton);
					}
					if (this.showRefreshButton && this.refreshButton != null)
					{
						viewerToolBar.Items.Add(this.refreshButton);
					}
					if (this.showGroupTreeButton && this.groupTreeButton != null)
					{
						viewerToolBar.Items.Add(this.groupTreeButton);
					}
					viewerToolBar.Items.Add(this.firstPageButton);
					viewerToolBar.Items.Add(this.prevPageButton);
					viewerToolBar.Items.Add(this.nextPageButton);
					viewerToolBar.Items.Add(this.lastPageButton);
					if (this.showGotoPageButton && this.gotoPageButton != null)
					{
						viewerToolBar.Items.Add(this.gotoPageButton);
					}
					if (this.showCloseButton && this.closeButton != null)
					{
						viewerToolBar.Items.Add(this.closeButton);
					}
					if (this.showTextSearchButton && this.textSearchButton != null)
					{
						viewerToolBar.Items.Add(this.textSearchButton);
					}
					if (this.showZoomButton && this.zoomButton != null)
					{
						viewerToolBar.Items.Add(this.zoomButton);
					}
				}
				this.firstPageButton.Click += this.firstPageButton_Clicked;
				this.prevPageButton.Click += this.prevPageButton_Clicked;
				this.nextPageButton.Click += this.nextPageButton_Clicked;
				this.lastPageButton.Click += this.lastPageButton_Clicked;
				if (this.gotoPageButton != null)
				{
					this.gotoPageButton.Click += this.gotoPageButton_Clicked;
				}
				if (this.closeButton != null)
				{
					this.closeButton.Click += this.closeButton_Clicked;
				}
				if (this.printButton != null)
				{
					this.printButton.Click += this.printButton_Clicked;
				}
				if (this.refreshButton != null)
				{
					this.refreshButton.Click += this.refreshButton_Clicked;
				}
				if (this.exportButton != null)
				{
					this.exportButton.Click += this.exportButton_Clicked;
				}
				if (this.groupTreeButton != null)
				{
					this.groupTreeButton.Click += this.groupTreeButton_Clicked;
				}
				if (this.textSearchButton != null)
				{
					this.textSearchButton.Click += this.textSearchButton_Clicked;
				}
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000E8D4 File Offset: 0x0000D8D4
		private void firstPageButton_Clicked(object sender, EventArgs e)
		{
			this.ShowFirstPage();
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000E8DE File Offset: 0x0000D8DE
		private void prevPageButton_Clicked(object sender, EventArgs e)
		{
			this.ShowPreviousPage();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000E8E8 File Offset: 0x0000D8E8
		private void nextPageButton_Clicked(object sender, EventArgs e)
		{
			ToolStrip viewerToolBar = this.getViewerToolBar();
			if (viewerToolBar != null)
			{
				viewerToolBar.Cursor = Cursors.WaitCursor;
			}
			this.ShowNextPage();
			if (viewerToolBar != null)
			{
				viewerToolBar.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000E92C File Offset: 0x0000D92C
		private void lastPageButton_Clicked(object sender, EventArgs e)
		{
			ToolStrip viewerToolBar = this.getViewerToolBar();
			if (viewerToolBar != null)
			{
				viewerToolBar.Cursor = Cursors.WaitCursor;
			}
			this.m_bRunningCursor = true;
			try
			{
				this.ShowLastPage();
			}
			catch
			{
				this.m_bRunningCursor = false;
				if (viewerToolBar != null)
				{
					viewerToolBar.Cursor = Cursors.Arrow;
				}
				return;
			}
			this.m_bRunningCursor = false;
			if (viewerToolBar != null)
			{
				viewerToolBar.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000E9B4 File Offset: 0x0000D9B4
		private void gotoPageButton_Clicked(object sender, EventArgs e)
		{
			this.GoToPage();
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000E9BE File Offset: 0x0000D9BE
		private void closeButton_Clicked(object sender, EventArgs e)
		{
			this.CloseView(null);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000E9CC File Offset: 0x0000D9CC
		private void printButton_Clicked(object sender, EventArgs e)
		{
			ToolStrip viewerToolBar = this.getViewerToolBar();
			if (viewerToolBar.Enabled)
			{
				viewerToolBar.Enabled = false;
				viewerToolBar.Enabled = true;
			}
			this.PrintReport();
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000EA07 File Offset: 0x0000DA07
		private void refreshButton_Clicked(object sender, EventArgs e)
		{
			this.RefreshReport();
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000EA11 File Offset: 0x0000DA11
		private void exportButton_Clicked(object sender, EventArgs e)
		{
			this.ExportReport();
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000EA1C File Offset: 0x0000DA1C
		private void groupTreeButton_Clicked(object sender, EventArgs e)
		{
			if (base.Parent is CrystalReportViewer)
			{
				CrystalReportViewer crystalReportViewer = (CrystalReportViewer)base.Parent;
				crystalReportViewer.DisplayGroupTree = this.groupTreeButton.Checked;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000EA5F File Offset: 0x0000DA5F
		private void textSearchButton_Clicked(object sender, EventArgs e)
		{
			this.SearchText();
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000EA6C File Offset: 0x0000DA6C
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000EA84 File Offset: 0x0000DA84
		public bool ShowPageNavigateButtons
		{
			get
			{
				return this.showPageNavigateButtons;
			}
			set
			{
				if (value != this.showPageNavigateButtons)
				{
					this.showPageNavigateButtons = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showPageNavigateButtons)
						{
							if (this.firstPageButton == null)
							{
								this.createFirstPageButton();
							}
							if (this.prevPageButton == null)
							{
								this.createPrevPageButton();
							}
							if (this.nextPageButton == null)
							{
								this.createNextPageButton();
							}
							if (this.lastPageButton == null)
							{
								this.createLastPageButton();
							}
							if (!viewerToolBar.Items.Contains(this.firstPageButton) && !viewerToolBar.Items.Contains(this.prevPageButton) && !viewerToolBar.Items.Contains(this.nextPageButton) && !viewerToolBar.Items.Contains(this.lastPageButton))
							{
								this.addToolbarButton(viewerToolBar, this.lastPageButton);
								this.addToolbarButton(viewerToolBar, this.nextPageButton);
								this.addToolbarButton(viewerToolBar, this.prevPageButton);
								this.addToolbarButton(viewerToolBar, this.firstPageButton);
								this.PageNumberChanged();
							}
						}
						else if (viewerToolBar.Items.Contains(this.firstPageButton) && viewerToolBar.Items.Contains(this.prevPageButton) && viewerToolBar.Items.Contains(this.nextPageButton) && viewerToolBar.Items.Contains(this.lastPageButton))
						{
							viewerToolBar.Items.Remove(this.firstPageButton);
							viewerToolBar.Items.Remove(this.prevPageButton);
							viewerToolBar.Items.Remove(this.nextPageButton);
							viewerToolBar.Items.Remove(this.lastPageButton);
						}
					}
				}
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000EC6C File Offset: 0x0000DC6C
		private void addToolbarButton(ToolStrip toolbar, ToolStripItem button)
		{
			for (int i = 0; i < toolbar.Items.Count; i++)
			{
				if ((int)toolbar.Items[i].Tag > (int)button.Tag)
				{
					toolbar.Items.Insert(i, button);
					return;
				}
			}
			toolbar.Items.Add(button);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000ECE0 File Offset: 0x0000DCE0
		private ToolStripButton createToolStripButton()
		{
			return new ToolStripButton
			{
				Height = 26,
				Width = 26,
				Margin = new Padding(1),
				DisplayStyle = ToolStripItemDisplayStyle.Image,
				ImageScaling = ToolStripItemImageScaling.None
			};
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000ED28 File Offset: 0x0000DD28
		private void createFirstPageButton()
		{
			this.firstPageButton = this.createToolStripButton();
			this.firstPageButton.RightToLeftAutoMirrorImage = true;
			this.firstPageButton.ImageIndex = 0;
			this.firstPageButton.Tag = 5;
			this.firstPageButton.ToolTipText = CRViewerSys.GetString("ID_FIRSTPAGE");
			this.firstPageButton.AccessibleName = this.firstPageButton.ToolTipText;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000ED9C File Offset: 0x0000DD9C
		private void createPrevPageButton()
		{
			this.prevPageButton = this.createToolStripButton();
			this.prevPageButton.RightToLeftAutoMirrorImage = true;
			this.prevPageButton.ImageIndex = 1;
			this.prevPageButton.Tag = 6;
			this.prevPageButton.ToolTipText = CRViewerSys.GetString("ID_PREVPAGE");
			this.prevPageButton.AccessibleName = this.prevPageButton.ToolTipText;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000EE10 File Offset: 0x0000DE10
		private void createNextPageButton()
		{
			this.nextPageButton = this.createToolStripButton();
			this.nextPageButton.RightToLeftAutoMirrorImage = true;
			this.nextPageButton.ImageIndex = 2;
			this.nextPageButton.Tag = 7;
			this.nextPageButton.ToolTipText = CRViewerSys.GetString("ID_NEXTPAGE");
			this.nextPageButton.AccessibleName = this.nextPageButton.ToolTipText;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000EE84 File Offset: 0x0000DE84
		private void createLastPageButton()
		{
			this.lastPageButton = this.createToolStripButton();
			this.lastPageButton.RightToLeftAutoMirrorImage = true;
			this.lastPageButton.ImageIndex = 3;
			this.lastPageButton.Tag = 8;
			this.lastPageButton.ToolTipText = CRViewerSys.GetString("ID_LASTPAGE");
			this.lastPageButton.AccessibleName = this.lastPageButton.ToolTipText;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000EEF8 File Offset: 0x0000DEF8
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000EF10 File Offset: 0x0000DF10
		public bool EnableDrillDown
		{
			get
			{
				return this.enableDrillDown;
			}
			set
			{
				this.enableDrillDown = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000EF1C File Offset: 0x0000DF1C
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000EF34 File Offset: 0x0000DF34
		public bool ShowGotoPageButton
		{
			get
			{
				return this.showGotoPageButton;
			}
			set
			{
				if (value != this.showGotoPageButton)
				{
					this.showGotoPageButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showGotoPageButton)
						{
							if (this.gotoPageButton == null)
							{
								this.createGotoPageButton();
							}
							if (!viewerToolBar.Items.Contains(this.gotoPageButton))
							{
								this.addToolbarButton(viewerToolBar, this.gotoPageButton);
								this.PageNumberChanged();
							}
						}
						else if (viewerToolBar.Items.Contains(this.gotoPageButton))
						{
							viewerToolBar.Items.Remove(this.gotoPageButton);
						}
					}
				}
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000EFF8 File Offset: 0x0000DFF8
		private void createGotoPageButton()
		{
			this.gotoPageButton = this.createToolStripButton();
			this.gotoPageButton.ImageIndex = 4;
			this.gotoPageButton.Tag = 9;
			this.gotoPageButton.ToolTipText = CRViewerSys.GetString("ID_GOTOPAGE");
			this.gotoPageButton.AccessibleName = this.gotoPageButton.ToolTipText;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000F060 File Offset: 0x0000E060
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000F078 File Offset: 0x0000E078
		public bool ShowCloseButton
		{
			get
			{
				return this.showCloseButton;
			}
			set
			{
				if (value != this.showCloseButton)
				{
					this.showCloseButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showCloseButton)
						{
							if (this.closeButton == null)
							{
								this.createCloseButton();
							}
							if (!viewerToolBar.Items.Contains(this.closeButton))
							{
								this.addToolbarButton(viewerToolBar, this.closeButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.closeButton))
						{
							viewerToolBar.Items.Remove(this.closeButton);
						}
					}
				}
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000F130 File Offset: 0x0000E130
		private void createCloseButton()
		{
			this.closeButton = this.createToolStripButton();
			this.closeButton.ImageIndex = 5;
			this.closeButton.Tag = 10;
			this.closeButton.ToolTipText = CRViewerSys.GetString("ID_CLOSE");
			this.closeButton.Enabled = false;
			this.closeButton.AccessibleName = this.closeButton.ToolTipText;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000F1A4 File Offset: 0x0000E1A4
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000F1BC File Offset: 0x0000E1BC
		public bool ShowPrintButton
		{
			get
			{
				return this.showPrintButton;
			}
			set
			{
				if (value != this.showPrintButton)
				{
					this.showPrintButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showPrintButton)
						{
							if (this.printButton == null)
							{
								this.createPrintButton();
							}
							if (!viewerToolBar.Items.Contains(this.printButton))
							{
								this.addToolbarButton(viewerToolBar, this.printButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.printButton))
						{
							viewerToolBar.Items.Remove(this.printButton);
						}
					}
				}
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000F274 File Offset: 0x0000E274
		private void createPrintButton()
		{
			this.printButton = this.createToolStripButton();
			this.printButton.ImageIndex = 6;
			this.printButton.Tag = 2;
			this.printButton.ToolTipText = CRViewerSys.GetString("ID_PRINT");
			this.printButton.AccessibleName = this.printButton.ToolTipText;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000F2DC File Offset: 0x0000E2DC
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000F2F4 File Offset: 0x0000E2F4
		public bool ShowRefreshButton
		{
			get
			{
				return this.showRefreshButton;
			}
			set
			{
				if (value != this.showRefreshButton)
				{
					this.showRefreshButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showRefreshButton)
						{
							if (this.refreshButton == null)
							{
								this.createRefreshButton();
							}
							if (!viewerToolBar.Items.Contains(this.refreshButton))
							{
								this.addToolbarButton(viewerToolBar, this.refreshButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.refreshButton))
						{
							viewerToolBar.Items.Remove(this.refreshButton);
						}
					}
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000F3AC File Offset: 0x0000E3AC
		private void createRefreshButton()
		{
			this.refreshButton = this.createToolStripButton();
			this.refreshButton.ImageIndex = 7;
			this.refreshButton.Tag = 3;
			this.refreshButton.ToolTipText = CRViewerSys.GetString("ID_REFRESH");
			this.refreshButton.AccessibleName = this.refreshButton.ToolTipText;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000F414 File Offset: 0x0000E414
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000F42C File Offset: 0x0000E42C
		public bool ShowExportButton
		{
			get
			{
				return this.showExportButton;
			}
			set
			{
				if (value != this.showExportButton)
				{
					this.showExportButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showExportButton)
						{
							if (this.exportButton == null)
							{
								this.createExportButton();
							}
							if (!viewerToolBar.Items.Contains(this.exportButton))
							{
								this.addToolbarButton(viewerToolBar, this.exportButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.exportButton))
						{
							viewerToolBar.Items.Remove(this.exportButton);
						}
					}
				}
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000F4E4 File Offset: 0x0000E4E4
		private void createExportButton()
		{
			this.exportButton = this.createToolStripButton();
			this.exportButton.ImageIndex = 8;
			this.exportButton.Tag = 1;
			this.exportButton.ToolTipText = CRViewerSys.GetString("ID_EXPORT");
			this.exportButton.AccessibleName = this.exportButton.ToolTipText;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000F54C File Offset: 0x0000E54C
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000F564 File Offset: 0x0000E564
		public bool ShowGroupTreeButton
		{
			get
			{
				return this.showGroupTreeButton;
			}
			set
			{
				if (value != this.showGroupTreeButton)
				{
					this.showGroupTreeButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showGroupTreeButton)
						{
							if (this.groupTreeButton == null)
							{
								this.createGroupTreeButton();
							}
							if (!viewerToolBar.Items.Contains(this.groupTreeButton))
							{
								this.addToolbarButton(viewerToolBar, this.groupTreeButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.groupTreeButton))
						{
							viewerToolBar.Items.Remove(this.groupTreeButton);
						}
					}
				}
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000F61C File Offset: 0x0000E61C
		private void createGroupTreeButton()
		{
			this.groupTreeButton = this.createToolStripButton();
			this.groupTreeButton.CheckOnClick = true;
			this.groupTreeButton.ImageIndex = 9;
			this.groupTreeButton.Tag = 4;
			this.groupTreeButton.ToolTipText = CRViewerSys.GetString("ID_VIEW_GROUPTREE");
			this.groupTreeButton.AccessibleName = this.groupTreeButton.ToolTipText;
			if (this.m_bDisplayGroupTree)
			{
				this.groupTreeButton.Checked = true;
			}
			else
			{
				this.groupTreeButton.Checked = false;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000F6BC File Offset: 0x0000E6BC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000F6D4 File Offset: 0x0000E6D4
		public bool ShowZoomButton
		{
			get
			{
				return this.showZoomButton;
			}
			set
			{
				if (value != this.showZoomButton)
				{
					this.showZoomButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showZoomButton)
						{
							if (this.zoomButton == null)
							{
								this.createZoomDropDownButton();
							}
							if (!viewerToolBar.Items.Contains(this.zoomButton))
							{
								this.addToolbarButton(viewerToolBar, this.zoomButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.zoomButton))
						{
							viewerToolBar.Items.Remove(this.zoomButton);
						}
					}
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000F78C File Offset: 0x0000E78C
		private void createZoomDropDownButton()
		{
			this.zoomButton = new ToolStripDropDownButton();
			this.zoomButton.Height = 26;
			this.zoomButton.Width = 26;
			this.zoomButton.Margin = new Padding(1);
			this.zoomButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.zoomButton.ImageScaling = ToolStripItemImageScaling.None;
			this.zoomButton.ImageIndex = 10;
			this.zoomButton.Tag = 12;
			this.zoomButton.ToolTipText = CRViewerSys.GetString("ID_ZOOM");
			this.zoomButton.AccessibleName = this.zoomButton.ToolTipText;
			string @string = CRViewerSys.GetString("IDS_PAGE_WIDTH");
			string string2 = CRViewerSys.GetString("IDS_WHOLE_PAGE");
			string string3 = CRViewerSys.GetString("IDS_CUSTOMIZE");
			ToolStripDropDownMenu toolStripDropDownMenu = new ToolStripDropDownMenu();
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuItem.Text = @string;
			toolStripMenuItem.Click += this.Zoom_PageWidth;
			ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem();
			toolStripMenuItem2.Text = string2;
			toolStripMenuItem2.Click += this.Zoom_WholePage;
			ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem();
			toolStripMenuItem3.Text = "400%";
			toolStripMenuItem3.Click += this.Zoom_400;
			ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem();
			toolStripMenuItem4.Text = "300%";
			toolStripMenuItem4.Click += this.Zoom_300;
			ToolStripMenuItem toolStripMenuItem5 = new ToolStripMenuItem();
			toolStripMenuItem5.Text = "200%";
			toolStripMenuItem5.Click += this.Zoom_200;
			ToolStripMenuItem toolStripMenuItem6 = new ToolStripMenuItem();
			toolStripMenuItem6.Text = "150%";
			toolStripMenuItem6.Click += this.Zoom_150;
			ToolStripMenuItem toolStripMenuItem7 = new ToolStripMenuItem();
			toolStripMenuItem7.Text = "100%";
			toolStripMenuItem7.Click += this.Zoom_100;
			ToolStripMenuItem toolStripMenuItem8 = new ToolStripMenuItem();
			toolStripMenuItem8.Text = "75%";
			toolStripMenuItem8.Click += this.Zoom_75;
			ToolStripMenuItem toolStripMenuItem9 = new ToolStripMenuItem();
			toolStripMenuItem9.Text = "50%";
			toolStripMenuItem9.Click += this.Zoom_50;
			ToolStripMenuItem toolStripMenuItem10 = new ToolStripMenuItem();
			toolStripMenuItem10.Text = "25%";
			toolStripMenuItem10.Click += this.Zoom_25;
			ToolStripMenuItem toolStripMenuItem11 = new ToolStripMenuItem();
			toolStripMenuItem11.Text = string3;
			toolStripMenuItem11.Click += this.Zoom_Customize;
			toolStripDropDownMenu.Items.Add(toolStripMenuItem);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem2);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem3);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem4);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem5);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem6);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem7);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem8);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem9);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem10);
			toolStripDropDownMenu.Items.Add(toolStripMenuItem11);
			this.zoomButton.DropDown = toolStripDropDownMenu;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000FAB5 File Offset: 0x0000EAB5
		private void Zoom_PageWidth(object sender, EventArgs e)
		{
			this.Zoom(1);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000FAC0 File Offset: 0x0000EAC0
		private void Zoom_WholePage(object sender, EventArgs e)
		{
			this.Zoom(2);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000FACB File Offset: 0x0000EACB
		private void Zoom_400(object sender, EventArgs e)
		{
			this.Zoom(400);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000FADA File Offset: 0x0000EADA
		private void Zoom_300(object sender, EventArgs e)
		{
			this.Zoom(300);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000FAE9 File Offset: 0x0000EAE9
		private void Zoom_200(object sender, EventArgs e)
		{
			this.Zoom(200);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000FAF8 File Offset: 0x0000EAF8
		private void Zoom_150(object sender, EventArgs e)
		{
			this.Zoom(150);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000FB07 File Offset: 0x0000EB07
		private void Zoom_100(object sender, EventArgs e)
		{
			this.Zoom(100);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000FB13 File Offset: 0x0000EB13
		private void Zoom_75(object sender, EventArgs e)
		{
			this.Zoom(75);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000FB1F File Offset: 0x0000EB1F
		private void Zoom_50(object sender, EventArgs e)
		{
			this.Zoom(50);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000FB2B File Offset: 0x0000EB2B
		private void Zoom_25(object sender, EventArgs e)
		{
			this.Zoom(25);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000FB38 File Offset: 0x0000EB38
		private void Zoom_Customize(object sender, EventArgs e)
		{
			if (this.tabControl.SelectedIndex >= 0)
			{
				ZoomDialog zoomDialog = new ZoomDialog();
				zoomDialog.RightToLeft = this.Viewer.RightToLeft;
				ZoomDialog.Event_OK okHandler = new ZoomDialog.Event_OK(this.Zoom_Ok);
				zoomDialog.addEventOKHandler(okHandler);
				ZoomDialog.Event_Cancel cancelHandler = new ZoomDialog.Event_Cancel(this.Zoom_Cancel);
				zoomDialog.addEventCancelHandler(cancelHandler);
				if (base.TopLevelControl is Form)
				{
					zoomDialog.Owner = (Form)base.TopLevelControl;
				}
				zoomDialog.DoModal();
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000FBD0 File Offset: 0x0000EBD0
		public void Zoom_Ok(string zoomFactorText, ZoomDialog dialog)
		{
			TypeConverter typeConverter = new Int32Converter();
			int zoomLevel = 100;
			try
			{
				zoomLevel = (int)typeConverter.ConvertFromString(zoomFactorText);
			}
			catch (Exception innerException)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, new Exception(CRViewerSys.GetString("IDS_ENTERZOOMFACTOR"), innerException));
				}
				return;
			}
			catch
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLR Exception"));
				}
				return;
			}
			this.Zoom(zoomLevel);
			dialog.Close();
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000FC80 File Offset: 0x0000EC80
		public void Zoom_Cancel()
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000FC84 File Offset: 0x0000EC84
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000FC9C File Offset: 0x0000EC9C
		public bool ShowTextSearchButton
		{
			get
			{
				return this.showTextSearchButton;
			}
			set
			{
				if (value != this.showTextSearchButton)
				{
					this.showTextSearchButton = value;
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (viewerToolBar != null)
					{
						if (this.showTextSearchButton)
						{
							if (this.textSearchButton == null)
							{
								this.createTextSearchButton();
							}
							if (!viewerToolBar.Items.Contains(this.textSearchButton))
							{
								this.addToolbarButton(viewerToolBar, this.textSearchButton);
							}
						}
						else if (viewerToolBar.Items.Contains(this.textSearchButton))
						{
							viewerToolBar.Items.Remove(this.textSearchButton);
						}
					}
				}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000FD54 File Offset: 0x0000ED54
		private void createTextSearchButton()
		{
			this.textSearchButton = this.createToolStripButton();
			this.textSearchButton.ImageIndex = 11;
			this.textSearchButton.Tag = 11;
			this.textSearchButton.ToolTipText = CRViewerSys.GetString("ID_SEARCH");
			this.textSearchButton.AccessibleName = this.textSearchButton.ToolTipText;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000FDBC File Offset: 0x0000EDBC
		internal void updateForEmptyPage()
		{
			this.firstPageButton.Enabled = false;
			this.prevPageButton.Enabled = false;
			this.nextPageButton.Enabled = false;
			this.lastPageButton.Enabled = false;
			this.gotoPageButton.Enabled = false;
			this.updateStatusBar(0, "1");
			this.updateStatusBar(1, "1+");
			this.updateStatusBar(2, "100%");
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000FE34 File Offset: 0x0000EE34
		public void PageNumberChanged()
		{
			if (this.tabControl.SelectedIndex >= 0)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				int currentPageNumber = documentControl.Document.CurrentPageNumber;
				int pageCount = documentControl.Document.PageCount;
				bool lastPageKnown = documentControl.Document.LastPageKnown;
				if (currentPageNumber != 0)
				{
					ToolStrip viewerToolBar = this.getViewerToolBar();
					if (!lastPageKnown)
					{
						if (currentPageNumber > 1)
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = true;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = true;
							}
						}
						else
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = false;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = false;
							}
						}
						if (this.nextPageButton != null)
						{
							this.nextPageButton.Enabled = true;
						}
						if (this.lastPageButton != null)
						{
							this.lastPageButton.Enabled = true;
						}
					}
					else if (currentPageNumber == pageCount)
					{
						if (pageCount > 1)
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = true;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = true;
							}
						}
						else
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = false;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = false;
							}
						}
						if (this.nextPageButton != null)
						{
							this.nextPageButton.Enabled = false;
						}
						if (this.lastPageButton != null)
						{
							this.lastPageButton.Enabled = false;
						}
					}
					else
					{
						if (currentPageNumber > 1)
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = true;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = true;
							}
						}
						else
						{
							if (this.firstPageButton != null)
							{
								this.firstPageButton.Enabled = false;
							}
							if (this.prevPageButton != null)
							{
								this.prevPageButton.Enabled = false;
							}
						}
						if (this.nextPageButton != null)
						{
							this.nextPageButton.Enabled = true;
						}
						if (this.lastPageButton != null)
						{
							this.lastPageButton.Enabled = true;
						}
					}
					if (!this.firstPageButton.Enabled && !this.prevPageButton.Enabled && !this.nextPageButton.Enabled && !this.lastPageButton.Enabled)
					{
						this.gotoPageButton.Enabled = false;
					}
					else
					{
						this.gotoPageButton.Enabled = true;
					}
					if (viewerToolBar != null)
					{
						viewerToolBar.Refresh();
					}
					this.updateStatusBar(0, currentPageNumber.ToString());
					string text = pageCount.ToString();
					if (!lastPageKnown)
					{
						text += "+";
					}
					this.updateStatusBar(1, text);
					this.updateCloseButton();
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000101C0 File Offset: 0x0000F1C0
		private void updateStatusBar(int panelIndex, string newText)
		{
			StatusBar statusBar = this.getStatusBar();
			if (statusBar != null)
			{
				StatusBarPanel statusBarPanel = statusBar.Panels[panelIndex];
				string @string;
				switch (panelIndex)
				{
				case 0:
					@string = CRViewerSys.GetString("IDS_CURRENT_PAGENUMBER");
					break;
				case 1:
					@string = CRViewerSys.GetString("IDS_TOTAL_PAGENUMBER");
					break;
				case 2:
					@string = CRViewerSys.GetString("IDS_ZOOM_FACTOR");
					break;
				default:
					return;
				}
				statusBarPanel.Text = @string + " " + newText;
				statusBar.Invalidate();
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0001024C File Offset: 0x0000F24C
		public void ZoomingFactorChanged()
		{
			if (this.tabControl.SelectedIndex >= 0 && this.tabControl.SelectedIndex < this.tabControl.TabCount)
			{
				DocumentControl documentControl = (DocumentControl)this.tabControl.GetControl(this.tabControl.SelectedIndex);
				int zoomLevel = documentControl.ZoomLevel;
				string newText = zoomLevel.ToString() + "%";
				if (zoomLevel == 1)
				{
					newText = CRViewerSys.GetString("IDS_PAGE_WIDTH");
				}
				if (zoomLevel == 2)
				{
					newText = CRViewerSys.GetString("IDS_WHOLE_PAGE");
				}
				this.updateStatusBar(2, newText);
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000102F3 File Offset: 0x0000F2F3
		private void FireClick(object sender, EventArgs e)
		{
			this.OnClick(e);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000102FE File Offset: 0x0000F2FE
		private void FireDoubleClick(object sender, EventArgs e)
		{
			this.OnDoubleClick(e);
		}

		// Token: 0x0400009E RID: 158
		private const int BOTTON_HEIGHT = 26;

		// Token: 0x0400009F RID: 159
		private const int BOTTON_WIDTH = 26;

		// Token: 0x040000A0 RID: 160
		private const int TOOLBAR_HEIGHT = 28;

		// Token: 0x040000A1 RID: 161
		protected string m_sSelectionFormula = null;

		// Token: 0x040000A2 RID: 162
		protected string m_sViewTimeSelectionFormula = null;

		// Token: 0x040000A3 RID: 163
		protected bool m_bDisplayBackgroundEdge = true;

		// Token: 0x040000A4 RID: 164
		private DocumentChangeEventHandler documentChangeHandler = null;

		// Token: 0x040000A5 RID: 165
		private SearchEventHandler searchEventHandler = null;

		// Token: 0x040000A6 RID: 166
		private RefreshEventHandler refreshEventHandler = null;

		// Token: 0x040000A7 RID: 167
		private NavigateEventHandler pageNavigateEventHandler = null;

		// Token: 0x040000A8 RID: 168
		private DrillEventHandler drillEventHandler = null;

		// Token: 0x040000A9 RID: 169
		private DrillSubreportEventHandler subreportDrillDownEventHandler = null;

		// Token: 0x040000AA RID: 170
		private ZoomEventHandler zoomEventHandler = null;

		// Token: 0x040000AB RID: 171
		private bool noEvent = false;

		// Token: 0x040000AC RID: 172
		private TabControl tabControl = null;

		// Token: 0x040000AD RID: 173
		private Font m_fontMessage = null;

		// Token: 0x040000AE RID: 174
		private ReportDocumentManager docManager = null;

		// Token: 0x040000AF RID: 175
		private static readonly int MAX_ZOOMING_FACTOR = 400;

		// Token: 0x040000B0 RID: 176
		private static readonly int MIN_ZOOMING_FACTOR = 25;

		// Token: 0x040000B1 RID: 177
		private bool currentSearchFinished = false;

		// Token: 0x040000B2 RID: 178
		private string currentSearchText = string.Empty;

		// Token: 0x040000B3 RID: 179
		private bool showPageNavigateButtons = true;

		// Token: 0x040000B4 RID: 180
		private bool showGotoPageButton = true;

		// Token: 0x040000B5 RID: 181
		private bool showCloseButton = true;

		// Token: 0x040000B6 RID: 182
		private bool showPrintButton = true;

		// Token: 0x040000B7 RID: 183
		private bool showRefreshButton = true;

		// Token: 0x040000B8 RID: 184
		private bool showExportButton = true;

		// Token: 0x040000B9 RID: 185
		private bool showGroupTreeButton = true;

		// Token: 0x040000BA RID: 186
		private bool showZoomButton = true;

		// Token: 0x040000BB RID: 187
		private bool showTextSearchButton = true;

		// Token: 0x040000BC RID: 188
		private bool enableDrillDown = true;

		// Token: 0x040000BD RID: 189
		private int subreportDrillDownAccessCount = 0;

		// Token: 0x040000BE RID: 190
		private bool m_bRunningCursor = false;

		// Token: 0x040000BF RID: 191
		private bool m_bEnableToolTips = true;

		// Token: 0x040000C0 RID: 192
		private CrystalReportViewer crViewer = null;

		// Token: 0x040000C1 RID: 193
		private ToolStripButton firstPageButton = null;

		// Token: 0x040000C2 RID: 194
		private ToolStripButton prevPageButton = null;

		// Token: 0x040000C3 RID: 195
		private ToolStripButton nextPageButton = null;

		// Token: 0x040000C4 RID: 196
		private ToolStripButton lastPageButton = null;

		// Token: 0x040000C5 RID: 197
		private ToolStripButton gotoPageButton = null;

		// Token: 0x040000C6 RID: 198
		private ToolStripButton closeButton = null;

		// Token: 0x040000C7 RID: 199
		private ToolStripButton printButton = null;

		// Token: 0x040000C8 RID: 200
		private ToolStripButton refreshButton = null;

		// Token: 0x040000C9 RID: 201
		private ToolStripButton exportButton = null;

		// Token: 0x040000CA RID: 202
		private ToolStripButton groupTreeButton = null;

		// Token: 0x040000CB RID: 203
		private ToolStripDropDownButton zoomButton = null;

		// Token: 0x040000CC RID: 204
		private ToolStripButton textSearchButton = null;

		// Token: 0x040000CD RID: 205
		private bool m_bDisplayGroupTree = true;
	}
}
