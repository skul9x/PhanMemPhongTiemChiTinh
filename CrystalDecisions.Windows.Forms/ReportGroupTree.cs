using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000026 RID: 38
	[ToolboxItem(false)]
	public class ReportGroupTree : UserControl
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0001031C File Offset: 0x0000F31C
		// (set) Token: 0x06000281 RID: 641 RVA: 0x00010334 File Offset: 0x0000F334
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

		// Token: 0x06000282 RID: 642 RVA: 0x00010340 File Offset: 0x0000F340
		public ReportGroupTree()
		{
			this.InitReportGroupTree();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00010394 File Offset: 0x0000F394
		public void InitReportGroupTree()
		{
			try
			{
				this.treeView = new TotallerTreeView();
				this.treeView.Dock = DockStyle.Fill;
				this.treeView.Size = new Size(200, 500);
				this.treeView.DoubleClick += this.FireDoubleClick;
				this.treeView.AfterSelect += this.OnAfterSelectTreeNode;
				this.treeView.MouseDown += this.handleMouseDown;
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
			if (this.treeView != null)
			{
				base.Controls.Add(this.treeView);
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000104A8 File Offset: 0x0000F4A8
		protected override void Dispose(bool disposeManaged)
		{
			if (this.treeView != null)
			{
				this.treeView.DoubleClick -= this.FireDoubleClick;
				this.treeView.AfterSelect -= this.OnAfterSelectTreeNode;
				this.treeView.MouseDown -= this.handleMouseDown;
			}
			base.Dispose(disposeManaged);
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00010518 File Offset: 0x0000F518
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00010530 File Offset: 0x0000F530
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

		// Token: 0x06000287 RID: 647 RVA: 0x00010554 File Offset: 0x0000F554
		public void ShowGroupTree(string docURI)
		{
			if (docURI != null)
			{
				if (this.docManager != null)
				{
					ReportDocumentBase reportDocumentBase = this.docManager.FindDocument(docURI);
					if (reportDocumentBase != null)
					{
						TotallerTree groupTree = reportDocumentBase.GetGroupTree();
						this.treeView.Update(groupTree);
					}
				}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000105AD File Offset: 0x0000F5AD
		public void Reset()
		{
			this.treeView.Update(null);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000105C0 File Offset: 0x0000F5C0
		internal void OnDocumentChange(object sender, DocumentChangeEvent e)
		{
			ReportDocumentBase reportDocument = e.ReportDocument;
			if (reportDocument != null)
			{
				TotallerTree groupTree = reportDocument.GetGroupTree();
				if (groupTree != null)
				{
					this.treeView.Update(groupTree);
				}
			}
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000105FC File Offset: 0x0000F5FC
		private void handleMouseDown(object sender, MouseEventArgs e)
		{
			int num = Interlocked.Increment(ref this.m_nNumMouseEventsInMainThread);
			try
			{
				if (num >= 2)
				{
					this.PostPendingMessage(ReportGroupTree.EnumWindowsMessage.MouseDown, sender, e);
					return;
				}
				MouseButtons button = e.Button;
				if (button == MouseButtons.Left)
				{
					TreeNode nodeAt = this.treeView.GetNodeAt(e.X, e.Y);
					if (nodeAt != null)
					{
						int num2 = 19;
						Rectangle rectangle = new Rectangle(nodeAt.Bounds.Left - num2, nodeAt.Bounds.Top, nodeAt.Bounds.Width + num2, nodeAt.Bounds.Height);
						if (rectangle.Contains(e.X, e.Y))
						{
							GroupNodeControl groupNodeControl = (GroupNodeControl)nodeAt;
							TotallerTreeNode groupNode = groupNodeControl.GroupNode;
							if (sender is TotallerTreeView)
							{
								((TotallerTreeView)sender).Cursor = Cursors.WaitCursor;
							}
							this.FiredGroupTreeNodeClicked(groupNode);
							if (sender is TotallerTreeView)
							{
								((TotallerTreeView)sender).Cursor = Cursors.Arrow;
							}
						}
					}
				}
				EventArgs e2 = new EventArgs();
				this.OnClick(e2);
			}
			finally
			{
				Interlocked.Decrement(ref this.m_nNumMouseEventsInMainThread);
			}
			this.DoPendingMessages();
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00010788 File Offset: 0x0000F788
		private void PostPendingMessage(ReportGroupTree.EnumWindowsMessage msg, object source, EventArgs args)
		{
			ReportGroupTree.PendingMessage value = new ReportGroupTree.PendingMessage(msg, source, args);
			this.m_PendingMessages.Add(value);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x000107AC File Offset: 0x0000F7AC
		private void DoPendingMessages()
		{
			if (!this.m_bDoingPendingMessages)
			{
				this.m_bDoingPendingMessages = true;
				try
				{
					for (int i = 0; i < this.m_PendingMessages.Count; i++)
					{
						ReportGroupTree.PendingMessage pendingMessage = (ReportGroupTree.PendingMessage)this.m_PendingMessages[i];
						switch (pendingMessage.m_eWinMessage)
						{
						case ReportGroupTree.EnumWindowsMessage.DoubleClick:
							this.FireDoubleClick(pendingMessage.m_Source, pendingMessage.m_Args);
							break;
						case ReportGroupTree.EnumWindowsMessage.AfterSelect:
							this.OnAfterSelectTreeNode(pendingMessage.m_Source, (TreeViewEventArgs)pendingMessage.m_Args);
							break;
						case ReportGroupTree.EnumWindowsMessage.MouseDown:
							this.handleMouseDown(pendingMessage.m_Source, (MouseEventArgs)pendingMessage.m_Args);
							break;
						}
					}
					this.m_PendingMessages.Clear();
				}
				finally
				{
					this.m_bDoingPendingMessages = false;
				}
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001089C File Offset: 0x0000F89C
		private void OnAfterSelectTreeNode(object sender, TreeViewEventArgs e)
		{
			int num = Interlocked.Increment(ref this.m_nNumMouseEventsInMainThread);
			try
			{
				if (num >= 2)
				{
					this.PostPendingMessage(ReportGroupTree.EnumWindowsMessage.AfterSelect, sender, e);
					return;
				}
				if (e.Action == TreeViewAction.ByKeyboard)
				{
					GroupNodeControl groupNodeControl = (GroupNodeControl)e.Node;
					TotallerTreeNode groupNode = groupNodeControl.GroupNode;
					if (sender is TotallerTreeView)
					{
						((TotallerTreeView)sender).Cursor = Cursors.WaitCursor;
					}
					this.FiredGroupTreeNodeClicked(groupNode);
					if (sender is TotallerTreeView)
					{
						((TotallerTreeView)sender).Cursor = Cursors.Arrow;
					}
				}
			}
			finally
			{
				Interlocked.Decrement(ref this.m_nNumMouseEventsInMainThread);
			}
			this.DoPendingMessages();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001096C File Offset: 0x0000F96C
		internal void AddOnGroupTreeNode_Clicked(GroupTreeEventHandler value)
		{
			if (this.groupTreeEventHandler == null)
			{
				this.groupTreeEventHandler = value;
			}
			else
			{
				this.groupTreeEventHandler = (GroupTreeEventHandler)Delegate.Combine(this.groupTreeEventHandler, value);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000109AC File Offset: 0x0000F9AC
		internal void RemoveOnGroupTreeNode_Clicked(GroupTreeEventHandler value)
		{
			if (this.groupTreeEventHandler != null)
			{
				this.groupTreeEventHandler = (GroupTreeEventHandler)Delegate.Remove(this.groupTreeEventHandler, value);
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000109E4 File Offset: 0x0000F9E4
		private void FireDoubleClick(object sender, EventArgs e)
		{
			int num = Interlocked.Increment(ref this.m_nNumMouseEventsInMainThread);
			try
			{
				if (num >= 2)
				{
					this.PostPendingMessage(ReportGroupTree.EnumWindowsMessage.DoubleClick, sender, e);
					return;
				}
				this.OnDoubleClick(e);
			}
			finally
			{
				Interlocked.Decrement(ref this.m_nNumMouseEventsInMainThread);
			}
			this.DoPendingMessages();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00010A48 File Offset: 0x0000FA48
		private void FiredGroupTreeNodeClicked(TotallerTreeNode node)
		{
			GroupTreeEvent e = new GroupTreeEvent(node);
			if (this.groupTreeEventHandler != null)
			{
				this.groupTreeEventHandler(this, e);
			}
		}

		// Token: 0x040000CE RID: 206
		private TotallerTreeView treeView = null;

		// Token: 0x040000CF RID: 207
		private ReportDocumentManager docManager = null;

		// Token: 0x040000D0 RID: 208
		private GroupTreeEventHandler groupTreeEventHandler = null;

		// Token: 0x040000D1 RID: 209
		private int m_nNumMouseEventsInMainThread = 0;

		// Token: 0x040000D2 RID: 210
		private ArrayList m_PendingMessages = new ArrayList();

		// Token: 0x040000D3 RID: 211
		private bool m_bDoingPendingMessages = false;

		// Token: 0x040000D4 RID: 212
		private CrystalReportViewer viewer = null;

		// Token: 0x02000027 RID: 39
		internal enum EnumWindowsMessage
		{
			// Token: 0x040000D6 RID: 214
			DoubleClick,
			// Token: 0x040000D7 RID: 215
			AfterSelect,
			// Token: 0x040000D8 RID: 216
			MouseDown
		}

		// Token: 0x02000028 RID: 40
		internal class PendingMessage
		{
			// Token: 0x06000292 RID: 658 RVA: 0x00010A78 File Offset: 0x0000FA78
			internal PendingMessage(ReportGroupTree.EnumWindowsMessage msg, object source, EventArgs args)
			{
				this.m_eWinMessage = msg;
				this.m_Source = source;
				this.m_Args = args;
			}

			// Token: 0x040000D9 RID: 217
			internal ReportGroupTree.EnumWindowsMessage m_eWinMessage = ReportGroupTree.EnumWindowsMessage.DoubleClick;

			// Token: 0x040000DA RID: 218
			internal object m_Source = null;

			// Token: 0x040000DB RID: 219
			internal EventArgs m_Args = null;
		}
	}
}
