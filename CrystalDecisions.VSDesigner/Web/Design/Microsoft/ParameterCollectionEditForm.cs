using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.VSDesigner;

namespace CrystalDecisions.Web.Design.Microsoft
{
	// Token: 0x02000036 RID: 54
	internal partial class ParameterCollectionEditForm : DesignTimeForm
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00012248 File Offset: 0x00011248
		internal ParameterCollectionEditForm(IServiceProvider provider, string rptPath, ParameterCollection paramsColl)
		{
			this.m_rptPath = rptPath;
			this.m_provider = provider;
			this.m_parameters = paramsColl;
			this.InitializeComponent();
			this.btnCancel.Text = VSShellSys.GetString("ID_BUTTON_CANCEL");
			this.btnOK.Text = VSShellSys.GetString("ID_BUTTON_OK");
			this.ReportParameterLabel.Text = VSShellSys.GetString("ID_REPORT_PARAMETERS");
			this.btnRemoveParameter.Text = VSShellSys.GetString("ID_REMOVE_DATASOURCE");
			this.btnAddParameter.Text = VSShellSys.GetString("ID_ADD_DATASOURCE");
			this.radioButtonSubreport.Text = VSShellSys.GetString("ID_SUBREPORT");
			this.radioButtonMainRpt.Text = VSShellSys.GetString("ID_MAIN_REPORT");
			this.grpbxReport.Text = VSShellSys.GetString("ID_REPORT_PROPERTY_GROUP_NAME");
			this.labelDefaultValue.Text = VSShellSys.GetString("ID_DEFAULT_VALUE");
			this.chkBxControlID.Text = VSShellSys.GetString("ID_SPECIFY_CONTROLID");
			this.labelParameterName.Text = VSShellSys.GetString("ID_PARAMETER_NAME");
			this.Text = VSShellSys.GetString("ID_PARAMETER_COLLECTION_EDITOR");
			this.InitParameterListViewContent();
			this.GetSubreportNames();
			this.GetControlID();
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000123B8 File Offset: 0x000113B8
		private void InitParameterListViewContent()
		{
			this.ParameterListView.View = System.Windows.Forms.View.Details;
			this.ParameterListView.AllowColumnReorder = true;
			this.ParameterListView.FullRowSelect = true;
			this.ParameterListView.GridLines = true;
			this.ParameterListView.MultiSelect = false;
			this.ParameterListView.HideSelection = false;
			this.ParameterListView.Columns.Add(ParameterCollectionEditForm.SUBREPORT_NAME_COLUMN_NAME, -2, HorizontalAlignment.Left);
			this.ParameterListView.Columns.Add(ParameterCollectionEditForm.PARAMETER_NAME_COLUMN_NAME, -2, HorizontalAlignment.Left);
			this.ParameterListView.Columns.Add(ParameterCollectionEditForm.PARAMETER_VALUE_COLUMN_NAME, -2, HorizontalAlignment.Left);
			if (this.m_parameters != null)
			{
				foreach (object obj in this.m_parameters)
				{
					Parameter parameter = obj as Parameter;
					if (parameter != null)
					{
						this.AddParameterToViewList((Parameter)parameter.Clone());
					}
				}
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x000124E4 File Offset: 0x000114E4
		private void AddParameterToViewList(Parameter param)
		{
			if (param != null)
			{
				ListViewItem listViewItem = new ListViewItem();
				if (param.ReportName == null || param.ReportName.Length == 0)
				{
					listViewItem.Text = ParameterCollectionEditForm.MAIN_REPORT_NAME;
				}
				else
				{
					listViewItem.Text = param.ReportName;
				}
				listViewItem.Tag = param;
				listViewItem.SubItems.Add(param.Name);
				listViewItem.SubItems.Add(this.GetParameterDisplayValue(param));
				this.ParameterListView.Items.Add(listViewItem);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00012584 File Offset: 0x00011584
		private string GetParameterDisplayValue(Parameter param)
		{
			if (param is ControlParameter)
			{
				ControlParameter controlParameter = param as ControlParameter;
				if (controlParameter.ControlID != null && controlParameter.ControlID.Length > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(controlParameter.ControlID);
					if (controlParameter.PropertyName != null && controlParameter.PropertyName.Length > 0)
					{
						stringBuilder.Append(".");
						stringBuilder.Append(controlParameter.PropertyName);
					}
					return stringBuilder.ToString();
				}
			}
			return param.DefaultValue;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00012630 File Offset: 0x00011630
		private void EnableItemDisplayControls(bool enable)
		{
			this.labelDefaultValue.Enabled = enable;
			this.txtDefaultValue.Enabled = enable;
			this.labelParameterName.Enabled = enable;
			this.cmbParameterName.Enabled = enable;
			this.grpbxReport.Enabled = enable;
			this.chkBxControlID.Enabled = enable;
			this.cmbParameterSourceID.Enabled = enable;
			if (enable)
			{
				this.cmbSubreportName.Enabled = this.radioButtonSubreport.Checked;
				this.cmbParameterSourceID.Enabled = this.chkBxControlID.Checked;
			}
			else
			{
				this.cmbSubreportName.Enabled = enable;
				this.cmbParameterSourceID.Enabled = enable;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000237 RID: 567 RVA: 0x000126F0 File Offset: 0x000116F0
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

		// Token: 0x06000238 RID: 568 RVA: 0x0001277C File Offset: 0x0001177C
		private void GetControlID()
		{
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
							if (component is System.Web.UI.Control)
							{
								System.Web.UI.Control control = component as System.Web.UI.Control;
								string id = control.ID;
								string text = this.GetValueProperty(control);
								if (component is System.Web.UI.WebControls.ListBox)
								{
									text = "Items";
								}
								if (text.Length > 0)
								{
									this.cmbParameterSourceID.Items.Add(new ParameterCollectionEditForm.ControlItem(id, text));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000128BC File Offset: 0x000118BC
		private string GetValueProperty(System.Web.UI.Control control)
		{
			System.ComponentModel.AttributeCollection attributes = TypeDescriptor.GetAttributes(control);
			foreach (object obj in attributes)
			{
				Attribute attribute = (Attribute)obj;
				if (attribute is ControlValuePropertyAttribute)
				{
					ControlValuePropertyAttribute controlValuePropertyAttribute = attribute as ControlValuePropertyAttribute;
					return controlValuePropertyAttribute.Name;
				}
			}
			return string.Empty;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00012958 File Offset: 0x00011958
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

		// Token: 0x0600023B RID: 571 RVA: 0x00012A20 File Offset: 0x00011A20
		private void GetParameterName()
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
					if (reportDocument.DataDefinition.ParameterFields.Count > 0)
					{
						arrayList = new ArrayList(reportDocument.DataDefinition.ParameterFields.Count);
					}
					foreach (object obj in reportDocument.DataDefinition.ParameterFields)
					{
						ParameterFieldDefinition parameterFieldDefinition = (ParameterFieldDefinition)obj;
						if ((parameterFieldDefinition.DiscreteOrRangeKind == DiscreteOrRangeKind.DiscreteValue || parameterFieldDefinition.DiscreteOrRangeKind == DiscreteOrRangeKind.DiscreteAndRangeValue) && parameterFieldDefinition.ParameterFieldUsage != ParameterFieldUsage.NotInUse)
						{
							arrayList.Add(parameterFieldDefinition.Name);
						}
					}
					this.AddUniqueItemsToComboBox(this.cmbParameterName, arrayList);
				}
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00012B6C File Offset: 0x00011B6C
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

		// Token: 0x0600023D RID: 573 RVA: 0x00012BF8 File Offset: 0x00011BF8
		private void btnCancel_Click(object sender, EventArgs e)
		{
			if (this.Report != null)
			{
				this.Report.Close();
			}
			base.Close();
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00012C28 File Offset: 0x00011C28
		private void btnOK_Click(object sender, EventArgs e)
		{
			if (this.m_parameters != null)
			{
				this.m_parameters.Clear();
				if (this.ParameterListView.Items.Count > 0)
				{
					foreach (object obj in this.ParameterListView.Items)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						if (listViewItem.Tag != null && listViewItem.Tag is Parameter)
						{
							this.m_parameters.Add((Parameter)listViewItem.Tag);
						}
					}
				}
			}
			if (this.Report != null)
			{
				this.Report.Close();
			}
			base.Close();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00012D24 File Offset: 0x00011D24
		private void chkBxControlID_CheckedChanged(object sender, EventArgs e)
		{
			this.cmbParameterSourceID.Enabled = this.chkBxControlID.Checked;
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				Parameter parameter2;
				if (this.chkBxControlID.Checked)
				{
					parameter2 = new ControlParameter();
					if (this.cmbParameterSourceID.Text != null && this.cmbParameterSourceID.Text.Length > 0)
					{
						ParameterCollectionEditForm.ControlItem controlItem = this.cmbParameterSourceID.SelectedItem as ParameterCollectionEditForm.ControlItem;
						if (controlItem != null)
						{
							ControlParameter controlParameter = parameter2 as ControlParameter;
							controlParameter.ControlID = controlItem.ControlID;
							controlParameter.PropertyName = controlItem.PropertyName;
						}
					}
				}
				else
				{
					parameter2 = new Parameter();
				}
				parameter2.Name = parameter.Name;
				parameter2.DefaultValue = parameter.DefaultValue;
				parameter2.ReportName = parameter.ReportName;
				this.ParameterListView.SelectedItems[0].Tag = parameter2;
				this.ParameterListView.SelectedItems[0].SubItems[2].Text = this.GetParameterDisplayValue(parameter2);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00012E84 File Offset: 0x00011E84
		private void cmbParameterSourceID_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				ControlParameter controlParameter = this.ParameterListView.SelectedItems[0].Tag as ControlParameter;
				if (controlParameter != null)
				{
					ParameterCollectionEditForm.ControlItem controlItem = this.cmbParameterSourceID.SelectedItem as ParameterCollectionEditForm.ControlItem;
					if (controlItem != null)
					{
						controlParameter.ControlID = controlItem.ControlID;
						controlParameter.PropertyName = controlItem.PropertyName;
					}
				}
				this.ParameterListView.SelectedItems[0].SubItems[2].Text = this.GetParameterDisplayValue(controlParameter);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00012F38 File Offset: 0x00011F38
		private void radioButtonMainRpt_CheckedChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				this.ParameterListView.SelectedItems[0].SubItems[0].Text = ParameterCollectionEditForm.MAIN_REPORT_NAME;
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				if (parameter != null)
				{
					parameter.ReportName = "";
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00012FBC File Offset: 0x00011FBC
		private void radioButtonSubreport_CheckedChanged(object sender, EventArgs e)
		{
			this.cmbSubreportName.Enabled = this.radioButtonSubreport.Checked;
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				this.ParameterListView.SelectedItems[0].SubItems[0].Text = this.cmbSubreportName.Text;
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				if (parameter != null)
				{
					parameter.ReportName = this.cmbSubreportName.Text;
				}
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00013064 File Offset: 0x00012064
		private void cmbSubreportName_TextChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				this.ParameterListView.SelectedItems[0].SubItems[0].Text = this.cmbSubreportName.Text;
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				if (parameter != null)
				{
					parameter.ReportName = this.cmbSubreportName.Text;
				}
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000130F4 File Offset: 0x000120F4
		private void UpdateItemDisplayControls(ListViewItem item)
		{
			if (item != null)
			{
				if (item.SubItems[0].Text != null && item.SubItems[0].Text.Equals(ParameterCollectionEditForm.MAIN_REPORT_NAME))
				{
					this.radioButtonMainRpt.Checked = true;
				}
				else
				{
					this.cmbSubreportName.Text = item.SubItems[0].Text;
					this.radioButtonSubreport.Checked = true;
				}
				this.cmbParameterName.Text = item.SubItems[1].Text;
				Parameter parameter = item.Tag as Parameter;
				if (parameter != null)
				{
					this.txtDefaultValue.Text = parameter.DefaultValue;
				}
				ControlParameter controlParameter = item.Tag as ControlParameter;
				if (controlParameter != null && controlParameter.ControlID != null && controlParameter.ControlID.Length > 0)
				{
					this.chkBxControlID.Checked = true;
					this.cmbParameterSourceID.Text = controlParameter.ControlID;
				}
				else
				{
					this.chkBxControlID.Checked = false;
				}
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00013230 File Offset: 0x00012230
		private void ParameterCollectionEditForm_Load(object sender, EventArgs e)
		{
			if (this.ParameterListView.Items.Count > 0)
			{
				this.EnableItemDisplayControls(true);
				this.ParameterListView.Items[0].Selected = true;
				this.UpdateItemDisplayControls(this.ParameterListView.Items[0]);
				this.cmbParameterName.Select();
			}
			else
			{
				this.EnableItemDisplayControls(false);
				this.btnRemoveParameter.Enabled = false;
				this.btnAddParameter.Select();
			}
			this.GetParameterName();
		}

		// Token: 0x06000246 RID: 582 RVA: 0x000132CC File Offset: 0x000122CC
		private void btnAddParameter_Click(object sender, EventArgs e)
		{
			this.EnableItemDisplayControls(true);
			this.btnRemoveParameter.Enabled = true;
			this.AddParameterToViewList(new ControlParameter
			{
				Name = ParameterCollectionEditForm.NEW_PARAM_NAME
			});
			this.ParameterListView.Items[this.ParameterListView.Items.Count - 1].Selected = true;
			this.UpdateItemDisplayControls(this.ParameterListView.Items[this.ParameterListView.Items.Count - 1]);
			this.cmbParameterName.Select();
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00013368 File Offset: 0x00012368
		private void btnRemoveParameter_Click(object sender, EventArgs e)
		{
			int num = 0;
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				num = this.ParameterListView.SelectedItems[0].Index;
			}
			foreach (object obj in this.ParameterListView.SelectedItems)
			{
				ListViewItem item = (ListViewItem)obj;
				this.ParameterListView.Items.Remove(item);
			}
			if (this.ParameterListView.Items.Count > 0)
			{
				if (num > this.ParameterListView.Items.Count - 1)
				{
					num = this.ParameterListView.Items.Count - 1;
				}
				this.ParameterListView.Items[num].Selected = true;
			}
			else
			{
				this.cmbSubreportName.Text = "";
				this.cmbParameterName.Text = "";
				this.cmbParameterSourceID.Text = "";
				this.txtDefaultValue.Text = "";
				this.EnableItemDisplayControls(false);
				this.btnRemoveParameter.Enabled = false;
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000134D4 File Offset: 0x000124D4
		private void cmbParameterName_TextChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				this.ParameterListView.SelectedItems[0].SubItems[1].Text = this.cmbParameterName.Text;
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				if (parameter != null)
				{
					parameter.Name = this.cmbParameterName.Text;
				}
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00013564 File Offset: 0x00012564
		private void txtDefaultValue_TextChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				if (!this.chkBxControlID.Checked)
				{
					this.ParameterListView.SelectedItems[0].SubItems[2].Text = this.txtDefaultValue.Text;
				}
				Parameter parameter = this.ParameterListView.SelectedItems[0].Tag as Parameter;
				if (parameter != null)
				{
					parameter.DefaultValue = this.txtDefaultValue.Text;
				}
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00013604 File Offset: 0x00012604
		private void ParameterListView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ParameterListView.SelectedItems.Count > 0)
			{
				this.EnableItemDisplayControls(true);
				this.UpdateItemDisplayControls(this.ParameterListView.SelectedItems[0]);
			}
			else
			{
				this.EnableItemDisplayControls(false);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0001365C File Offset: 0x0001265C
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.webform.10.2.paremetercollectioneditordialogbox";
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00013674 File Offset: 0x00012674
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

		// Token: 0x040001F6 RID: 502
		private static string MAIN_REPORT_NAME = VSShellSys.GetString("ID_MAIN_REPORT_LISTITEM");

		// Token: 0x040001F7 RID: 503
		private static string NEW_PARAM_NAME = VSShellSys.GetString("ID_NEWPARAMETER1");

		// Token: 0x040001F8 RID: 504
		private static string PARAMETER_NAME_COLUMN_NAME = VSShellSys.GetString("ID_PARAMETER_NAME_COLUMN_NAME");

		// Token: 0x040001F9 RID: 505
		private static string SUBREPORT_NAME_COLUMN_NAME = VSShellSys.GetString("ID_SUBREPORT_NAME_COLUMN_NAME");

		// Token: 0x040001FA RID: 506
		private static string PARAMETER_VALUE_COLUMN_NAME = VSShellSys.GetString("ID_VALUE");

		// Token: 0x040001FB RID: 507
		private ParameterCollection m_parameters = null;

		// Token: 0x040001FC RID: 508
		private string m_rptPath = null;

		// Token: 0x040001FD RID: 509
		private ReportDocument m_rpt = null;

		// Token: 0x040001FE RID: 510
		private IServiceProvider m_provider = null;

		// Token: 0x02000037 RID: 55
		internal class ControlItem
		{
			// Token: 0x06000250 RID: 592 RVA: 0x00014270 File Offset: 0x00013270
			internal ControlItem(string id, string name)
			{
				this.controlID = id;
				this.propertyName = name;
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000251 RID: 593 RVA: 0x0001428C File Offset: 0x0001328C
			// (set) Token: 0x06000252 RID: 594 RVA: 0x000142A4 File Offset: 0x000132A4
			internal string ControlID
			{
				get
				{
					return this.controlID;
				}
				set
				{
					this.controlID = value;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000253 RID: 595 RVA: 0x000142B0 File Offset: 0x000132B0
			// (set) Token: 0x06000254 RID: 596 RVA: 0x000142C8 File Offset: 0x000132C8
			internal string PropertyName
			{
				get
				{
					return this.propertyName;
				}
				set
				{
					this.propertyName = value;
				}
			}

			// Token: 0x06000255 RID: 597 RVA: 0x000142D4 File Offset: 0x000132D4
			public override string ToString()
			{
				return this.controlID;
			}

			// Token: 0x04000210 RID: 528
			internal string controlID;

			// Token: 0x04000211 RID: 529
			internal string propertyName;
		}
	}
}
