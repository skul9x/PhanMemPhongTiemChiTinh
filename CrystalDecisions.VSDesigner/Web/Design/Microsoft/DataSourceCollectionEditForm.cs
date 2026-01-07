using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Web.UI;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000034 RID: 52
	internal partial class DataSourceCollectionEditForm : DesignTimeForm
	{
		// Token: 0x06000215 RID: 533 RVA: 0x00010588 File Offset: 0x0000F588
		internal DataSourceCollectionEditForm(IServiceProvider provider, string rptPath, DataSources datasources)
		{
			this.m_rptPath = rptPath;
			this.m_datasources = datasources;
			this.m_provider = provider;
			this.InitializeComponent();
			this.ReportDataSourceLabel.Text = VSShellSys.GetString("ID_REPORTDATASOURCE_LISTVIEW_LABEL");
			this.btnRemoveDataSource.Text = VSShellSys.GetString("ID_REMOVE_DATASOURCE");
			this.btnAddDataSource.Text = VSShellSys.GetString("ID_ADD_DATASOURCE");
			this.DataSourceIDLabel.Text = VSShellSys.GetString("ID_CHOOSE_DATA_SOURCE");
			this.btnCancel.Text = VSShellSys.GetString("ID_BUTTON_CANCEL");
			this.btnOK.Text = VSShellSys.GetString("ID_BUTTON_OK");
			this.radioButtonMainRpt.Text = VSShellSys.GetString("ID_MAIN_REPORT");
			this.radioButtonSubreport.Text = VSShellSys.GetString("ID_SUBREPORT");
			this.checkBoxTableName.Text = VSShellSys.GetString("ID_SPECIFY_TABLENAME");
			this.grpbxReport.Text = VSShellSys.GetString("ID_REPORT_PROPERTY_GROUP_NAME");
			this.Text = VSShellSys.GetString("ID_DATASOURCE_COLLECTION_EDITOR_TITLE");
			this.GetSubreportNames();
			this.GetDataSourceID();
			this.InitDataSourceListViewContent();
			this.GetTableName();
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000216 RID: 534 RVA: 0x000106E8 File Offset: 0x0000F6E8
		private ReportDocument Report
		{
			get
			{
				ReportDocument result;
				if (this.m_rpt != null)
				{
					result = this.m_rpt;
				}
				else if (this.m_rptPath == null || this.m_rptPath.Length == 0)
				{
					result = null;
				}
				else
				{
					this.m_rpt = new ReportDocument();
					try
					{
						this.m_rpt.Load(this.m_rptPath);
					}
					catch
					{
					}
					result = this.m_rpt;
				}
				return result;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00010774 File Offset: 0x0000F774
		private void InitDataSourceListViewContent()
		{
			this.DataSourceListView.View = View.Details;
			this.DataSourceListView.AllowColumnReorder = true;
			this.DataSourceListView.FullRowSelect = true;
			this.DataSourceListView.GridLines = true;
			this.DataSourceListView.MultiSelect = false;
			this.DataSourceListView.HideSelection = false;
			this.DataSourceListView.Columns.Add(DataSourceCollectionEditForm.SUBREPORT_NAME_COLUMN_NAME, -2, HorizontalAlignment.Left);
			this.DataSourceListView.Columns.Add(DataSourceCollectionEditForm.TABLE_NAME_COLUMN_NAME, -2, HorizontalAlignment.Left);
			this.DataSourceListView.Columns.Add(DataSourceCollectionEditForm.DATASOURCEID_COLUMN_NAME, -2, HorizontalAlignment.Left);
			if (this.m_datasources != null)
			{
				foreach (object obj in this.m_datasources)
				{
					DataSourceRef dataSourceRef = (DataSourceRef)obj;
					if (dataSourceRef != null)
					{
						ListViewItem listViewItem = new ListViewItem();
						if (dataSourceRef.ReportName == null || dataSourceRef.ReportName.Length == 0)
						{
							listViewItem.Text = DataSourceCollectionEditForm.MAIN_REPORT_NAME;
						}
						else
						{
							listViewItem.Text = dataSourceRef.ReportName;
						}
						listViewItem.SubItems.Add(dataSourceRef.TableName);
						listViewItem.SubItems.Add(dataSourceRef.DataSourceID);
						this.DataSourceListView.Items.Add(listViewItem);
					}
				}
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00010914 File Offset: 0x0000F914
		private void AddUniqueItemsToComboBox(ComboBox cmb, ArrayList array)
		{
			if (array != null)
			{
				foreach (object obj in array)
				{
					if (cmb.FindStringExact(obj.ToString()) == -1)
					{
						cmb.Items.Add(obj.ToString());
					}
				}
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000109A0 File Offset: 0x0000F9A0
		private void GetTableName()
		{
			if (this.Report != null)
			{
				ReportDocument reportDocument = this.Report;
				if (this.cmbSubreportName.Text != null && this.cmbSubreportName.Text.Length > 0)
				{
					reportDocument = this.Report.Subreports[this.cmbSubreportName.Text];
				}
				ArrayList arrayList = null;
				if (reportDocument != null)
				{
					if (reportDocument.Database.Tables.Count > 0)
					{
						arrayList = new ArrayList(reportDocument.Database.Tables.Count);
					}
					foreach (object obj in reportDocument.Database.Tables)
					{
						Table table = (Table)obj;
						arrayList.Add(table.Name);
					}
					this.AddUniqueItemsToComboBox(this.cmbTableName, arrayList);
				}
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00010AC8 File Offset: 0x0000FAC8
		private void GetDataSourceID()
		{
			ArrayList arrayList = new ArrayList(5);
			if (this.m_provider != null)
			{
				IDesignerHost designerHost = (IDesignerHost)this.m_provider.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					IContainer container = designerHost.Container;
					if (container != null)
					{
						foreach (object obj in container.Components)
						{
							IComponent component = (IComponent)obj;
							if (component is IDataSource)
							{
								ISite site = component.Site;
								if (site != null)
								{
									string name = site.Name;
									if (name != null)
									{
										arrayList.Add(name);
									}
								}
							}
						}
					}
				}
				this.AddUniqueItemsToComboBox(this.cmbDataSourceID, arrayList);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00010BE8 File Offset: 0x0000FBE8
		private void GetSubreportNames()
		{
			if (this.Report != null)
			{
				ArrayList arrayList = null;
				if (this.Report.Subreports.Count > 0)
				{
					arrayList = new ArrayList(this.Report.Subreports.Count);
				}
				foreach (object obj in this.Report.Subreports)
				{
					ReportDocument reportDocument = (ReportDocument)obj;
					arrayList.Add(reportDocument.Name);
				}
				this.AddUniqueItemsToComboBox(this.cmbSubreportName, arrayList);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00010CB0 File Offset: 0x0000FCB0
		private void DataSourceListView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.EnableItemDisplayControls(true);
				if (this.DataSourceListView.SelectedItems[0].SubItems[0].Text != null && this.DataSourceListView.SelectedItems[0].SubItems[0].Text.Equals(DataSourceCollectionEditForm.MAIN_REPORT_NAME))
				{
					this.cmbSubreportName.Text = "";
				}
				else
				{
					this.cmbSubreportName.Text = this.DataSourceListView.SelectedItems[0].SubItems[0].Text;
				}
				this.cmbTableName.Text = this.DataSourceListView.SelectedItems[0].SubItems[1].Text;
				this.cmbDataSourceID.Text = this.DataSourceListView.SelectedItems[0].SubItems[2].Text;
				this.radioButtonSubreport.Checked = (this.cmbSubreportName.Text != null && this.cmbSubreportName.Text.Length > 0);
				this.radioButtonMainRpt.Checked = !this.radioButtonSubreport.Checked;
				this.checkBoxTableName.Checked = (this.cmbTableName.Text != null && this.cmbTableName.Text.Length > 0);
			}
			else
			{
				this.EnableItemDisplayControls(false);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00010E60 File Offset: 0x0000FE60
		private void btnOK_Click(object sender, EventArgs e)
		{
			if (this.m_datasources != null)
			{
				this.m_datasources.Clear();
				foreach (object obj in this.DataSourceListView.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					DataSourceRef dataSourceRef = new DataSourceRef();
					if (listViewItem.SubItems[0].Text.Equals(DataSourceCollectionEditForm.MAIN_REPORT_NAME))
					{
						dataSourceRef.ReportName = "";
					}
					else
					{
						dataSourceRef.ReportName = listViewItem.SubItems[0].Text;
					}
					dataSourceRef.TableName = listViewItem.SubItems[1].Text;
					dataSourceRef.DataSourceID = listViewItem.SubItems[2].Text;
					this.m_datasources.Add(dataSourceRef);
				}
			}
			if (this.Report != null)
			{
				this.Report.Close();
			}
			base.Close();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00010F98 File Offset: 0x0000FF98
		private void btnCancel_Click(object sender, EventArgs e)
		{
			if (this.Report != null)
			{
				this.Report.Close();
			}
			base.Close();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00010FC8 File Offset: 0x0000FFC8
		private void btnAddDataSource_Click(object sender, EventArgs e)
		{
			this.EnableItemDisplayControls(true);
			this.btnRemoveDataSource.Enabled = true;
			ListViewItem listViewItem = new ListViewItem(DataSourceCollectionEditForm.MAIN_REPORT_NAME);
			listViewItem.SubItems.Add("");
			listViewItem.SubItems.Add("");
			listViewItem.Selected = true;
			this.DataSourceListView.Items.Add(listViewItem);
			this.cmbDataSourceID.Select();
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00011040 File Offset: 0x00010040
		private void btnRemoveDataSource_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				num = this.DataSourceListView.SelectedItems[0].Index;
			}
			foreach (object obj in this.DataSourceListView.SelectedItems)
			{
				ListViewItem item = (ListViewItem)obj;
				this.DataSourceListView.Items.Remove(item);
			}
			if (this.DataSourceListView.Items.Count > 0)
			{
				if (num > this.DataSourceListView.Items.Count - 1)
				{
					num = this.DataSourceListView.Items.Count - 1;
				}
				this.DataSourceListView.Items[num].Selected = true;
			}
			else
			{
				this.cmbSubreportName.Text = "";
				this.cmbTableName.Text = "";
				this.cmbDataSourceID.Text = "";
				this.EnableItemDisplayControls(false);
				this.btnRemoveDataSource.Enabled = false;
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0001119C File Offset: 0x0001019C
		private void UpdateItemDisplayControls(ListViewItem item)
		{
			if (item != null)
			{
				if (item.SubItems[0].Text != null && item.SubItems[0].Text.Equals(DataSourceCollectionEditForm.MAIN_REPORT_NAME))
				{
					this.radioButtonMainRpt.Checked = true;
				}
				else
				{
					this.radioButtonSubreport.Checked = true;
					this.cmbSubreportName.Text = item.SubItems[0].Text;
				}
				this.cmbTableName.Text = item.SubItems[1].Text;
				this.checkBoxTableName.Checked = (this.cmbTableName.Text != null && this.cmbTableName.Text.Length > 0);
				this.cmbDataSourceID.Text = item.SubItems[2].Text;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00011298 File Offset: 0x00010298
		private void EnableItemDisplayControls(bool enable)
		{
			this.grpbxReport.Enabled = enable;
			this.checkBoxTableName.Enabled = enable;
			this.DataSourceIDLabel.Enabled = enable;
			this.cmbDataSourceID.Enabled = enable;
			if (enable)
			{
				this.cmbSubreportName.Enabled = this.radioButtonSubreport.Checked;
				this.cmbTableName.Enabled = this.checkBoxTableName.Checked;
			}
			else
			{
				this.cmbSubreportName.Enabled = enable;
				this.cmbTableName.Enabled = enable;
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00011330 File Offset: 0x00010330
		private void cmbTableName_TextChanged(object sender, EventArgs e)
		{
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.DataSourceListView.SelectedItems[0].SubItems[1].Text = this.cmbTableName.Text;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00011388 File Offset: 0x00010388
		private void cmbSubreportName_TextChanged(object sender, EventArgs e)
		{
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.DataSourceListView.SelectedItems[0].SubItems[0].Text = this.cmbSubreportName.Text;
				this.cmbTableName.Items.Clear();
				this.GetTableName();
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000113F8 File Offset: 0x000103F8
		private void cmbDataSourceID_TextChanged(object sender, EventArgs e)
		{
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.DataSourceListView.SelectedItems[0].SubItems[2].Text = this.cmbDataSourceID.Text;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00011450 File Offset: 0x00010450
		private void checkBoxTableName_CheckStateChanged(object sender, EventArgs e)
		{
			this.cmbTableName.Enabled = this.checkBoxTableName.Checked;
			if (this.checkBoxTableName.Checked)
			{
				if (this.cmbTableName.Text != null && this.cmbTableName.Text.Length > 0)
				{
					if (this.DataSourceListView.SelectedItems.Count > 0)
					{
						this.DataSourceListView.SelectedItems[0].SubItems[1].Text = this.cmbTableName.Text;
					}
				}
			}
			else
			{
				this.DataSourceListView.SelectedItems[0].SubItems[1].Text = "";
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00011528 File Offset: 0x00010528
		private void radioButtonSubreport_CheckedChanged(object sender, EventArgs e)
		{
			this.cmbSubreportName.Enabled = this.radioButtonSubreport.Checked;
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.DataSourceListView.SelectedItems[0].SubItems[0].Text = this.cmbSubreportName.Text;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00011598 File Offset: 0x00010598
		private void radioButtonMainRpt_CheckedChanged(object sender, EventArgs e)
		{
			if (this.DataSourceListView.SelectedItems.Count > 0)
			{
				this.DataSourceListView.SelectedItems[0].SubItems[0].Text = DataSourceCollectionEditForm.MAIN_REPORT_NAME;
				this.cmbTableName.Items.Clear();
				this.GetTableName();
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00011604 File Offset: 0x00010604
		private void DataSourceCollectionEditForm_Load(object sender, EventArgs e)
		{
			if (this.DataSourceListView.Items.Count > 0)
			{
				this.EnableItemDisplayControls(true);
				this.DataSourceListView.Items[0].Selected = true;
				this.UpdateItemDisplayControls(this.DataSourceListView.Items[0]);
				this.cmbDataSourceID.Select();
				this.GetTableName();
			}
			else
			{
				this.EnableItemDisplayControls(false);
				this.btnRemoveDataSource.Enabled = false;
				this.btnAddDataSource.Select();
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000116A0 File Offset: 0x000106A0
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.webform.10.2.datasourcecollectioneditordialogbox";
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000116B8 File Offset: 0x000106B8
		protected override object GetService(Type service)
		{
			object service2;
			if (service == typeof(IHelpService))
			{
				service2 = this.m_provider.GetService(service);
			}
			else
			{
				service2 = base.GetService(service);
			}
			return service2;
		}

		// Token: 0x040001DF RID: 479
		private static string MAIN_REPORT_NAME = VSShellSys.GetString("ID_MAIN_REPORT_LISTITEM");

		// Token: 0x040001E0 RID: 480
		private static string TABLE_NAME_COLUMN_NAME = VSShellSys.GetString("ID_TABLE_NAME_COLUMN_NAME");

		// Token: 0x040001E1 RID: 481
		private static string SUBREPORT_NAME_COLUMN_NAME = VSShellSys.GetString("ID_SUBREPORT_NAME_COLUMN_NAME");

		// Token: 0x040001E2 RID: 482
		private static string DATASOURCEID_COLUMN_NAME = VSShellSys.GetString("ID_DATASOURCEID_COLUMN_NAME");

		// Token: 0x040001E3 RID: 483
		private DataSources m_datasources = null;

		// Token: 0x040001E4 RID: 484
		private string m_rptPath = null;

		// Token: 0x040001E5 RID: 485
		private ReportDocument m_rpt = null;

		// Token: 0x040001E6 RID: 486
		private IServiceProvider m_provider = null;
	}
}
