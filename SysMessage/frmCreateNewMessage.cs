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
	// Token: 0x02000002 RID: 2
	public partial class frmCreateNewMessage : Form
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002F48 File Offset: 0x00001148
		public frmCreateNewMessage()
		{
			this.InitializeComponent();
			this.InitializeEvents();
			this.m_Query = SysMessage.CreateQuery();
			this.m_QueryCmd = this.m_Query.BuildSelectCommand();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002FCC File Offset: 0x000011CC
		private void InitializeEvents()
		{
			base.Load += this.frmCreateNewMessage_Load;
			this.txtCode.TextChanged += this.txtCode_TextChanged;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdClose.Click += this.cmdClose_Click;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00003038 File Offset: 0x00001238
		private void BindingDataSource()
		{
			DataTable dataTable = new Select().From(SysRole.Schema).Where(SysRole.IParentRoleColumn.ColumnName).IsEqualTo(-2).OrderAsc(new string[]
			{
				SysRole.SRoleNameColumn.ColumnName
			}).ExecuteDataSet().Tables[0];
			dataTable.DefaultView.Sort = "sRoleName ASC";
			this.cboSubsystem.DataSource = dataTable.DefaultView;
			this.cboSubsystem.ValueMember = "iRole";
			this.cboSubsystem.DisplayMember = "sRoleName";
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000030E0 File Offset: 0x000012E0
		private bool IsValidData()
		{
			this.errorProvider1.Clear();
			bool result;
			if (string.IsNullOrEmpty(this.txtCode.Text))
			{
				this.errorProvider1.SetError(this.txtCode, "Bạn cần nhập mã Message.");
				this.txtCode.Focus();
				result = false;
			}
			else if (!string.IsNullOrEmpty(this.errorProvider1.GetError(this.txtCode).Trim()))
			{
				this.errorProvider1.SetError(this.txtCode, "Đã tồn tại Message có mã này. Đề nghị bạn nhập mã khác");
				this.txtCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtVnContent.Text))
			{
				this.errorProvider1.SetError(this.txtVnContent, "Bạn cần nhập nội dung Message bằng tiếng Việt.");
				this.txtVnContent.Focus();
				result = false;
			}
			else if (this.cboSubsystem.Items.Count <= 0)
			{
				this.errorProvider1.SetError(this.cboSubsystem, "Bạn phải tạo các phân hệ trước khi thực hiện chức năng này");
				this.cboSubsystem.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000320C File Offset: 0x0000140C
		private void FillDataIntoControlWhenUpdate()
		{
			if (this.m_objUpdateMsg == null)
			{
				Utility.ShowMsg("Lỗi không xác định được đối tượng cần cập nhật. Liên hệ với VietBaIT để được giải đáp.");
			}
			else
			{
				this.Msg_Code = this.m_objUpdateMsg.MsgCode;
				this.txtCode.Text = this.m_objUpdateMsg.MsgCode;
				this.txtVnContent.Text = this.m_objUpdateMsg.VnMsgContent;
				this.txtVnTitle.Text = this.m_objUpdateMsg.VnMsgTitle;
				this.txtEnContent.Text = this.m_objUpdateMsg.EnMsgContent;
				this.txtEnTitle.Text = this.m_objUpdateMsg.EnMsgTitle;
				this.txtDesc.Text = this.m_objUpdateMsg.SDesc;
				this.cboSubsystem.SelectedIndex = Utility.GetSelectedIndex(this.cboSubsystem, this.m_objUpdateMsg.SubsystemId.ToString());
				this.cboActType.SelectedIndex = this.GetActSelectedIndex(this.m_objUpdateMsg.ActionType);
				this.cboMsgType.SelectedIndex = this.GetMsgSelectedIndex(this.m_objUpdateMsg.MsgType);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000333C File Offset: 0x0000153C
		private void SetControlStatus()
		{
			switch (this.m_enAction)
			{
			case 0:
				Utility.EnabledTextBox(this.txtCode);
				Utility.EnabledTextBox(this.txtVnTitle);
				Utility.EnabledTextBox(this.txtVnContent);
				Utility.EnabledTextBox(this.txtEnTitle);
				Utility.EnabledTextBox(this.txtEnContent);
				Utility.EnabledComboBox(this.cboSubsystem);
				Utility.EnabledComboBox(this.cboMsgType);
				Utility.EnabledComboBox(this.cboActType);
				Utility.EnabledTextBox(this.txtDesc);
				this.txtCode.Clear();
				this.txtVnTitle.Clear();
				this.txtVnContent.Clear();
				this.txtEnTitle.Clear();
				this.txtEnContent.Clear();
				this.txtDesc.Clear();
				this.cmdSave.Enabled = true;
				this.txtCode.Focus();
				break;
			case 1:
				Utility.DisabledTextBox(this.txtCode);
				Utility.EnabledTextBox(this.txtVnTitle);
				Utility.EnabledTextBox(this.txtVnContent);
				Utility.EnabledTextBox(this.txtEnTitle);
				Utility.EnabledTextBox(this.txtEnContent);
				Utility.EnabledComboBox(this.cboSubsystem);
				Utility.EnabledComboBox(this.cboMsgType);
				Utility.EnabledComboBox(this.cboActType);
				Utility.EnabledTextBox(this.txtDesc);
				this.FillDataIntoControlWhenUpdate();
				this.cmdSave.Enabled = true;
				this.txtVnTitle.Focus();
				break;
			case 4:
				Utility.DisabledTextBox(this.txtCode);
				Utility.DisabledTextBox(this.txtVnTitle);
				Utility.DisabledTextBox(this.txtVnContent);
				Utility.DisabledTextBox(this.txtEnTitle);
				Utility.DisabledTextBox(this.txtEnContent);
				Utility.DisabledComboBox(this.cboSubsystem);
				Utility.DisabledComboBox(this.cboMsgType);
				Utility.DisabledComboBox(this.cboActType);
				Utility.DisabledTextBox(this.txtDesc);
				this.txtCode.Clear();
				this.txtVnTitle.Clear();
				this.txtVnContent.Clear();
				this.txtEnTitle.Clear();
				this.txtEnContent.Clear();
				this.txtDesc.Clear();
				this.txtCode.Focus();
				this.m_enAction = 0;
				break;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000035A0 File Offset: 0x000017A0
		private string GetMsgType(int Idx)
		{
			string result;
			switch (Idx)
			{
			case 0:
				result = "INFO";
				break;
			case 1:
				result = "WARN";
				break;
			case 2:
				result = "YESN";
				break;
			case 3:
				result = "OKC";
				break;
			case 4:
				result = "ERRO";
				break;
			default:
				result = "INFO";
				break;
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003600 File Offset: 0x00001800
		private int GetMsgSelectedIndex(string MsgType)
		{
			if (MsgType != null)
			{
				if (MsgType == "INFO")
				{
					return 0;
				}
				if (MsgType == "WARN")
				{
					return 1;
				}
				if (MsgType == "YESC")
				{
					return 2;
				}
				if (MsgType == "OKC")
				{
					return 3;
				}
				if (MsgType == "ERRO")
				{
					return 4;
				}
			}
			return 1;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003670 File Offset: 0x00001870
		private int GetActSelectedIndex(string ActType)
		{
			if (ActType != null)
			{
				if (ActType == "I")
				{
					return 0;
				}
				if (ActType == "U")
				{
					return 1;
				}
				if (ActType == "D")
				{
					return 2;
				}
				if (ActType == "S")
				{
					return 3;
				}
			}
			return 1;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000036D0 File Offset: 0x000018D0
		private string GetActType(int Idx)
		{
			string result;
			switch (Idx)
			{
			case 0:
				result = "I";
				break;
			case 1:
				result = "U";
				break;
			case 2:
				result = "D";
				break;
			case 3:
				result = "S";
				break;
			default:
				result = "S";
				break;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003724 File Offset: 0x00001924
		private void SetValueForNewObjectAttributes()
		{
			this.m_objUpdateMsg.MsgCode = Utility.GetValue(this.txtCode.Text, false);
			this.m_objUpdateMsg.VnMsgContent = Utility.GetValue(this.txtVnContent.Text, false);
			this.m_objUpdateMsg.VnMsgTitle = Utility.GetValue(this.txtVnTitle.Text, false);
			this.m_objUpdateMsg.EnMsgContent = Utility.GetValue(this.txtEnContent.Text, false);
			this.m_objUpdateMsg.EnMsgTitle = Utility.GetValue(this.txtEnTitle.Text, false);
			this.m_objUpdateMsg.SDesc = Utility.GetValue(this.txtDesc.Text, false);
			this.m_objUpdateMsg.MsgType = this.GetMsgType(this.cboMsgType.SelectedIndex);
			this.m_objUpdateMsg.ActionType = this.GetActType(this.cboActType.SelectedIndex);
			this.m_objUpdateMsg.SubsystemId = Convert.ToInt16(this.cboSubsystem.SelectedValue);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00003838 File Offset: 0x00001A38
		private void PerformInsertAction()
		{
			try
			{
				this.SetValueForNewObjectAttributes();
				if (this.m_enAction == null && ReadOnlyRecord<SysMessage>.FetchByID(this.m_objUpdateMsg.MsgCode) != null)
				{
					this.errorProvider1.SetError(this.txtCode, "Đã tồn tại mã này. Đề nghị bạn nhập mã khác");
					this.txtCode.Focus();
				}
				else
				{
					this.errorProvider1.Clear();
					this.m_objUpdateMsg.IsNew = true;
					this.m_objUpdateMsg.Save();
					DataRow dataRow = this.m_dtMsgDataSource.NewRow();
					Utility.FromObjectToDatarow(this.m_objUpdateMsg, ref dataRow);
					dataRow["CHON"] = 0;
					dataRow["sMsg_Type"] = this.cboMsgType.Text.Split(new char[]
					{
						'-'
					})[1];
					dataRow["sAct_Type"] = this.cboActType.Text.Split(new char[]
					{
						'-'
					})[1];
					dataRow["sSubSystem_Name"] = this.cboSubsystem.Text;
					this.m_dtMsgDataSource.Rows.Add(dataRow);
					this.m_dtMsgDataSource.AcceptChanges();
					this.m_enAction = 0;
					Utility.GotoNewRow(this.m_grdList, "colMsg_Code", this.m_objUpdateMsg.MsgCode);
					Utility.ShowMsg("Thêm mới dữ liệu thành công!");
					this.SetControlStatus();
				}
			}
			catch
			{
				Utility.ShowMsg("Thêm mới dữ liệu không thành công!");
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000039DC File Offset: 0x00001BDC
		private void PerformUpdateAction()
		{
			try
			{
				this.SetValueForNewObjectAttributes();
				this.m_objUpdateMsg.IsNew = false;
				this.m_objUpdateMsg.Save();
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtMsgDataSource, "Msg_Code='" + this.m_objUpdateMsg.MsgCode + "'");
				if (dataRow != null)
				{
					Utility.FromObjectToDatarow(this.m_objUpdateMsg, ref dataRow);
					dataRow["CHON"] = 0;
					dataRow["sMsg_Type"] = this.cboMsgType.Text.Split(new char[]
					{
						'-'
					})[1];
					dataRow["sAct_Type"] = this.cboActType.Text.Split(new char[]
					{
						'-'
					})[1];
					dataRow["sSubSystem_Name"] = this.cboSubsystem.Text;
					this.m_dtMsgDataSource.AcceptChanges();
				}
				this.m_enAction = 4;
				Utility.GotoNewRow(this.m_grdList, "colMsg_Code", this.m_objUpdateMsg.MsgCode);
				Utility.ShowMsg("Cập nhật dữ liệu thành công!");
				this.SetControlStatus();
				base.Close();
			}
			catch
			{
				Utility.ShowMsg("Cập nhật dữ liệu không thành công!");
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003B44 File Offset: 0x00001D44
		private void PerformAction()
		{
			if (this.IsValidData())
			{
				switch (this.m_enAction)
				{
				case 0:
					this.PerformInsertAction();
					break;
				case 1:
					this.PerformUpdateAction();
					break;
				}
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003B8C File Offset: 0x00001D8C
		private void frmCreateNewMessage_Load(object sender, EventArgs e)
		{
			this.cboMsgType.SelectedIndex = 0;
			this.cboActType.SelectedIndex = 0;
			if (this.m_objUpdateMsg == null)
			{
				this.m_objUpdateMsg = new SysMessage();
			}
			this.BindingDataSource();
			this.SetControlStatus();
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003BDD File Offset: 0x00001DDD
		private void cmdPrint_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003BE0 File Offset: 0x00001DE0
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00003BEA File Offset: 0x00001DEA
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003BF4 File Offset: 0x00001DF4
		private void txtCode_TextChanged(object sender, EventArgs e)
		{
			if (this.m_enAction == null && this.m_dtMsgDataSource.Select("Msg_Code='" + this.txtCode.Text.Trim() + "'").GetLength(0) > 0)
			{
				this.errorProvider1.SetError(this.txtCode, "Đã tồn tại mã này. Đề nghị bạn nhập mã khác");
				this.txtCode.Focus();
			}
			else
			{
				this.errorProvider1.Clear();
			}
		}

		// Token: 0x0400001A RID: 26
		public bool m_blnCancel = true;

		// Token: 0x0400001B RID: 27
		public DataTable m_dtMsgDataSource = new DataTable();

		// Token: 0x0400001C RID: 28
		public bool m_blnCallFromMenu = true;

		// Token: 0x0400001D RID: 29
		public SysMessage m_objUpdateMsg;

		// Token: 0x0400001E RID: 30
		public DataGridView m_grdList;

		// Token: 0x0400001F RID: 31
		public string Msg_Code = "";

		// Token: 0x04000020 RID: 32
		public action m_enAction;

		// Token: 0x04000021 RID: 33
		private string AssName = "";

		// Token: 0x04000022 RID: 34
		private bool m_blnLoaded = false;

		// Token: 0x04000023 RID: 35
		private Query m_Query;

		// Token: 0x04000024 RID: 36
		private QueryCommand m_QueryCmd = null;

		// Token: 0x04000025 RID: 37
		private string m_strMsgCode;

		// Token: 0x04000026 RID: 38
		private string m_strVnMsgContent;

		// Token: 0x04000027 RID: 39
		private string m_strEnMsgContent;

		// Token: 0x04000028 RID: 40
		private string m_strVnMsgTitle;

		// Token: 0x04000029 RID: 41
		private string m_strEnMsgTitle;

		// Token: 0x0400002A RID: 42
		private string m_strMsgType;

		// Token: 0x0400002B RID: 43
		private string m_strActionType;

		// Token: 0x0400002C RID: 44
		private short m_shtSubsystemID;

		// Token: 0x0400002D RID: 45
		private string m_strsDesc;
	}
}
