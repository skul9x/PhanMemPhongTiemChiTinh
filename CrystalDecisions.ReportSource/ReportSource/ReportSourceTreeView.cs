using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200001B RID: 27
	public class ReportSourceTreeView : TreeView
	{
		// Token: 0x06000185 RID: 389 RVA: 0x000078FC File Offset: 0x000068FC
		public ReportSourceTreeView(ITypeDescriptorContext context)
		{
			base.BorderStyle = BorderStyle.None;
			IEnumerable standardValues = context.PropertyDescriptor.Converter.GetStandardValues(context);
			ReportSourceTreeViewNode reportSourceTreeViewNode = new ReportSourceTreeViewNode(ReportSourceSys.GetString("ID_CREATE_NEW_REPORT_INSTANCE"));
			ReportSourceTreeViewNode reportSourceTreeViewNode2 = new ReportSourceTreeViewNode(ReportSourceSys.GetString("ID_USE_EXISTING_INSTANCE"));
			ReportSourceTreeViewNode reportSourceTreeViewNode3;
			foreach (object obj in standardValues)
			{
				reportSourceTreeViewNode3 = new ReportSourceTreeViewNode(obj.ToString());
				reportSourceTreeViewNode3.Tag = obj;
				reportSourceTreeViewNode3.Selectable = true;
				if (obj is string)
				{
					reportSourceTreeViewNode.Nodes.Add(reportSourceTreeViewNode3);
				}
				else
				{
					reportSourceTreeViewNode2.Nodes.Add(reportSourceTreeViewNode3);
				}
			}
			if (reportSourceTreeViewNode.Nodes != null && reportSourceTreeViewNode.Nodes.Count > 0)
			{
				base.Nodes.Add(reportSourceTreeViewNode);
			}
			if (reportSourceTreeViewNode2.Nodes != null && reportSourceTreeViewNode2.Nodes.Count > 0)
			{
				base.Nodes.Add(reportSourceTreeViewNode2);
			}
			this.m_browseNode = new ReportSourceTreeViewNode(ReportSourceSys.GetString("ID_BROWSE"));
			this.m_browseNode.Selectable = true;
			base.Nodes.Add(this.m_browseNode);
			reportSourceTreeViewNode3 = new ReportSourceTreeViewNode(ReportSourceSys.GetString("ID_NONE"));
			reportSourceTreeViewNode3.Selectable = true;
			reportSourceTreeViewNode3.Tag = null;
			base.Nodes.Add(reportSourceTreeViewNode3);
			base.ExpandAll();
			base.SelectedNode = null;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00007ACC File Offset: 0x00006ACC
		public void AdjustSizeToFitNodes()
		{
			base.Width = this.FindMaxNodeWidth(base.Nodes);
			base.Height = base.ItemHeight * 8;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007AF4 File Offset: 0x00006AF4
		private int FindMaxNodeWidth(TreeNodeCollection nodes)
		{
			int num = 0;
			int result;
			if (nodes == null || nodes.Count == 0)
			{
				result = 0;
			}
			else
			{
				foreach (object obj in nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					int val = this.FindMaxNodeWidth(treeNode.Nodes);
					num = Math.Max(num, val);
					num = Math.Max(num, treeNode.Bounds.X + treeNode.Bounds.Width);
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00007BBC File Offset: 0x00006BBC
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			base.SelectedNode = base.GetNodeAt(e.X, e.Y);
			this.HandleChoice();
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007BE8 File Offset: 0x00006BE8
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (e.KeyChar == '\r' || e.KeyChar == ' ')
			{
				this.HandleChoice();
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007C24 File Offset: 0x00006C24
		private void HandleChoice()
		{
			ReportSourceTreeViewNode reportSourceTreeViewNode = (ReportSourceTreeViewNode)base.SelectedNode;
			bool flag = reportSourceTreeViewNode == null || !reportSourceTreeViewNode.Selectable;
			if (this.m_browseNode.Equals(reportSourceTreeViewNode))
			{
				string empty = string.Empty;
				if (this.ShowBrowseDialog(out empty) != DialogResult.Cancel)
				{
					reportSourceTreeViewNode.Tag = empty;
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				this.OnReportSourceChanged(new EventArgs());
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007CA0 File Offset: 0x00006CA0
		private DialogResult ShowBrowseDialog(out string ReportPath)
		{
			ReportPath = string.Empty;
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.CheckFileExists = false;
			openFileDialog.Title = ReportSourceSys.GetString("ID_OPEN_REPORT_DIALOG_TITLE");
			openFileDialog.Filter = ReportSourceSys.GetString("ID_OPEN_REPORT_DIALOG_FILTER");
			DialogResult dialogResult = openFileDialog.ShowDialog();
			if (dialogResult != DialogResult.Cancel)
			{
				ReportPath = openFileDialog.FileName;
			}
			return dialogResult;
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600018C RID: 396 RVA: 0x00007D01 File Offset: 0x00006D01
		// (remove) Token: 0x0600018D RID: 397 RVA: 0x00007D1B File Offset: 0x00006D1B
		public event EventHandler ReportSourceChanged
		{
			add
			{
				this.m_onReportSourceChanged = (EventHandler)Delegate.Combine(this.m_onReportSourceChanged, value);
			}
			remove
			{
				this.m_onReportSourceChanged = (EventHandler)Delegate.Remove(this.m_onReportSourceChanged, value);
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00007D35 File Offset: 0x00006D35
		protected virtual void OnReportSourceChanged(EventArgs e)
		{
			this.m_onReportSourceChanged(this, e);
		}

		// Token: 0x0400006B RID: 107
		private EventHandler m_onReportSourceChanged = null;

		// Token: 0x0400006C RID: 108
		private ReportSourceTreeViewNode m_browseNode = null;
	}
}
