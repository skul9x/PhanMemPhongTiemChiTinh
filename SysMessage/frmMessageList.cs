using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SubSonic;
using VietBa.HISLink.Models;
using VietBaIT.CommonLibrary;

namespace VietBa.HISLink.CommonLibrary
{
	// Token: 0x02000003 RID: 3
	public partial class frmMessageList : Form
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00005734 File Offset: 0x00003934
		public frmMessageList()
		{
			this.InitializeComponent();
			this.InitializeEvents();
			this.VietBaInitialize();
			this.m_Query = SysMessage.CreateQuery();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000057B4 File Offset: 0x000039B4
		private void VietBaInitialize()
		{
			string name = base.GetType().Assembly.ManifestModule.Name;
			GridViewUtils gridViewUtils = new GridViewUtils(this, globalVariables.Branch_ID, globalVariables.UserName, name, true);
			Utility.InitSubSonic(globalVariables.SqlConnectionString, globalVariables.ProviderName);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000057FC File Offset: 0x000039FC
		private void SetControlStatus()
		{
			this.cmdInsert.Enabled = true;
			this.cmdUpdate.Enabled = (this.m_dtMsgDataSource.Rows.Count > 0);
			this.cmdDelete.Enabled = (this.m_dtMsgDataSource.Rows.Count > 0);
			this.cmdSearch.Enabled = (this.m_dtMsgDataSource.Rows.Count > 0);
			this.cmdClose.Enabled = true;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00005884 File Offset: 0x00003A84
		private void InitializeEvents()
		{
			base.Load += this.frmMessageList_Load;
			this.cmdInsert.Click += this.cmdInsert_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00005950 File Offset: 0x00003B50
		private void CustomizeToolBarButtons()
		{
			try
			{
				if (this.m_blnAllowCurrentCellChangedOnGridView)
				{
					if (this.grdList.RowCount <= 0)
					{
						this.cmdInsert.Enabled = true;
						this.cmdUpdate.Enabled = false;
						this.cmdDelete.Enabled = false;
						this.cmdSearchOnGrid.Enabled = false;
						this.cmdPrint.Enabled = false;
						this.cmdXML.Enabled = false;
					}
					else if (this.grdList.CurrentCell != null)
					{
						this.cmdInsert.Enabled = true;
						this.cmdUpdate.Enabled = true;
						this.cmdDelete.Enabled = true;
						this.cmdSearchOnGrid.Enabled = true;
						this.cmdXML.Enabled = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00005A44 File Offset: 0x00003C44
		private void InitialData()
		{
			this.m_dtMsgDataSource = DataService.GetDataSet(new QueryCommand("SELECT Msg.*,0 as CHON,'' as sSubSystem_Name,'' as sMsg_Type,'' as sAct_Type from Sys_Messages Msg where 1=2")).Tables[0];
			DataTable dataTable = new Select().From(SysRole.Schema).Where(SysRole.IParentRoleColumn.ColumnName).IsEqualTo(-2).OrderAsc(new string[]
			{
				SysRole.SRoleNameColumn.ColumnName
			}).ExecuteDataSet().Tables[0];
			Utility.AddColumnAlltoDataTable(ref dataTable, "iRole", "sRoleName", "");
			dataTable.DefaultView.Sort = "sRoleName ASC";
			this.cboSubsystem.DataSource = dataTable.DefaultView;
			this.cboSubsystem.ValueMember = "iRole";
			this.cboSubsystem.DisplayMember = "sRoleName";
			this.cboActType.SelectedIndex = 0;
			this.cboMsgType.SelectedIndex = 0;
			Utility.SetDataSourceForDataGridView(this.grdList, this.m_dtMsgDataSource, false, true, "", "SubSystem_ID,Msg_Type,Msg_Code");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00005B5C File Offset: 0x00003D5C
		private SysMessage GetObjectForUpdateOrDelete()
		{
			SysMessage result;
			try
			{
				if (this.grdList.RowCount < 0 || this.grdList.CurrentCell == null)
				{
					result = null;
				}
				else
				{
					result = ReadOnlyRecord<SysMessage>.FetchByID(Utility.GetValueFromGridColumn(this.grdList, "ColMsg_Code", this.grdList.CurrentCell.RowIndex));
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005BD8 File Offset: 0x00003DD8
		private void PerformInsertOrUpdateAction()
		{
			frmCreateNewMessage frmCreateNewMessage = new frmCreateNewMessage();
			frmCreateNewMessage.m_dtMsgDataSource = this.m_dtMsgDataSource;
			frmCreateNewMessage.m_enAction = this.m_enAction;
			frmCreateNewMessage.m_blnCallFromMenu = false;
			frmCreateNewMessage.m_grdList = this.grdList;
			frmCreateNewMessage.m_objUpdateMsg = this.GetObjectForUpdateOrDelete();
			if (this.m_enAction != 1 || frmCreateNewMessage.m_objUpdateMsg != null)
			{
				frmCreateNewMessage.ShowDialog();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005C48 File Offset: 0x00003E48
		private void PerformDeleteAction()
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có muốn xóa Message đang chọn hay không?", "Xác nhận xóa", true))
				{
					string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdList, "ColMsg_Code", this.grdList.CurrentCell.RowIndex);
					if (ActiveRecord<SysMessage>.Delete(valueFromGridColumn) <= 0)
					{
						Utility.ShowMsg("Lỗi khi xóa đối tượng Message");
					}
					else
					{
						DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtMsgDataSource, "Msg_Code='" + valueFromGridColumn + "'");
						if (dataRow != null)
						{
							this.m_dtMsgDataSource.Rows.Remove(dataRow);
							this.m_dtMsgDataSource.AcceptChanges();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005D10 File Offset: 0x00003F10
		private void PerformAction()
		{
			switch (this.m_enAction)
			{
			case 0:
				this.PerformInsertOrUpdateAction();
				break;
			case 1:
				this.PerformInsertOrUpdateAction();
				break;
			case 2:
				this.PerformDeleteAction();
				break;
			}
			this.CustomizeToolBarButtons();
			this.grdList.Refresh();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005D69 File Offset: 0x00003F69
		private void frmMessageList_Load(object sender, EventArgs e)
		{
			this.InitialData();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005D74 File Offset: 0x00003F74
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.RowCount > 0 && this.grdList.CurrentCell != null)
				{
					this.cmdUpdate.PerformClick();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00005DD0 File Offset: 0x00003FD0
		private string GetMsgType(int Idx)
		{
			string result;
			switch (Idx)
			{
			case 1:
				result = "INFO";
				break;
			case 2:
				result = "WARN";
				break;
			case 3:
				result = "YES";
				break;
			case 4:
				result = "OKC";
				break;
			case 5:
				result = "ERRO";
				break;
			default:
				result = "NONE";
				break;
			}
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00005E30 File Offset: 0x00004030
		private string GetActType(int Idx)
		{
			string result;
			switch (Idx)
			{
			case 1:
				result = "I";
				break;
			case 2:
				result = "U";
				break;
			case 3:
				result = "D";
				break;
			case 4:
				result = "S";
				break;
			default:
				result = "NONE";
				break;
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00005E84 File Offset: 0x00004084
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.m_blnAllowCurrentCellChangedOnGridView = false;
			this.m_dtMsgDataSource = SPs.SearchMessage(Utility.EmptytoDefaultValue(this.txtMsgCode.Text, "NONE"), (this.cboMsgType.SelectedIndex == 0) ? "NONE" : this.GetMsgType(this.cboMsgType.SelectedIndex), (this.cboActType.SelectedIndex == 0) ? "NONE" : this.GetActType(this.cboActType.SelectedIndex), new short?((this.cboSubsystem.SelectedIndex == 0) ? Convert.ToInt16(-1) : Convert.ToInt16(this.cboSubsystem.SelectedValue)), Utility.EmptytoDefaultValue(this.txtVncontent.Text, "NONE"), Utility.EmptytoDefaultValue(this.txtEnContent.Text, "NONE")).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridView(this.grdList, this.m_dtMsgDataSource, false, true, "", "SubSystem_ID,Msg_Type,Msg_Code");
			if (this.m_dtMsgDataSource.Rows.Count <= 0)
			{
				Utility.CreateMessage(this.lblMessage, "Không có dữ liệu trả về theo điều kiện bạn chọn", true);
			}
			else
			{
				Utility.CreateMessage(this.lblMessage, "", false);
			}
			this.m_blnAllowCurrentCellChangedOnGridView = true;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00005FCD File Offset: 0x000041CD
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			this.m_enAction = 0;
			this.PerformAction();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00005FDE File Offset: 0x000041DE
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this.m_enAction = 1;
			this.PerformAction();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00005FEF File Offset: 0x000041EF
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAction = 2;
			this.PerformAction();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00006000 File Offset: 0x00004200
		private void cmdConfirm_Click(object sender, EventArgs e)
		{
			this.m_enAction = 7;
			this.PerformAction();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00006011 File Offset: 0x00004211
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000601B File Offset: 0x0000421B
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			this.CustomizeToolBarButtons();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00006028 File Offset: 0x00004228
		private void cmdXML_Click(object sender, EventArgs e)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "XML files|*.XML";
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					this.m_dtMsgDataSource.DataSet.WriteXml(saveFileDialog.FileName);
					Utility.ShowMsg("Đã đẩy dữ liệu Message ra file XML thành công!");
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000062 RID: 98
		public bool m_blnCancel = true;

		// Token: 0x04000063 RID: 99
		public bool m_blnCallFromMenu = true;

		// Token: 0x04000064 RID: 100
		public SysMessage m_objObjectReturn = null;

		// Token: 0x04000065 RID: 101
		private string AssName = "";

		// Token: 0x04000066 RID: 102
		private DataTable m_dtMsgDataSource = new DataTable();

		// Token: 0x04000067 RID: 103
		private bool m_blnAllowCurrentCellChangedOnGridView = true;

		// Token: 0x04000068 RID: 104
		private action m_enAction;

		// Token: 0x04000069 RID: 105
		private bool m_blnLoaded = false;

		// Token: 0x0400006A RID: 106
		private short m_shtOldPos = 0;

		// Token: 0x0400006B RID: 107
		private Query m_Query;
	}
}
