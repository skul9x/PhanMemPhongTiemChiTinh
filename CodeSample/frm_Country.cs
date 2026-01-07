using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using BusRules;
using CommonLibrary;
using Entity;

namespace CodeSample
{
	// Token: 0x02000005 RID: 5
	public partial class frm_Country : Form
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00004964 File Offset: 0x00002B64
		public frm_Country()
		{
			this.InitializeComponent();
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.Initialize();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000049F4 File Offset: 0x00002BF4
		private void SetValueforEntity()
		{
			Utility.ResetEntity(ref this.DataEntity);
			Utility.ResetEntity(ref this.CountryEntity);
			DataRow dataRow = this.CountryEntity.NewRow();
			dataRow["Country_ID"] = Utility.GetValue(this.txtID.Text, false);
			dataRow["Country_Name"] = Utility.GetValue(this.txtName.Text, false);
			dataRow["Desc"] = Utility.GetValue(this.txtDesc.Text, false);
			dataRow["Pos"] = Convert.ToInt16(this.txtPos.Text);
			dataRow["OldPos"] = this.OldPos;
			this.CountryEntity.Rows.Add(dataRow);
			this.CountryEntity.AcceptChanges();
			this.DataEntity.Tables.Add(this.CountryEntity);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004AEC File Offset: 0x00002CEC
		private void ExecuteDML()
		{
			if (this.IsValidData())
			{
				this.SetValueforEntity();
				Utility.ResetEntity(ref this.HISHeader);
				Utility.CreateHeader(ref this.HISHeader, DMLType.Insert, this.Trace);
				Utility.MergeHeader(ref this.DataEntity, this.HISHeader);
				CountryRule countryRule = new CountryRule(this.DataEntity);
				switch (this._DMLType)
				{
				case DMLType.Insert:
				{
					ResultType resultType = countryRule.Insert();
					if (resultType == 0)
					{
						DataRow dataRow = Utility.CopyData(this.CountryEntity.Rows[0], this.DataSource);
						if (dataRow != null)
						{
							this.DataSource.Rows.Add(dataRow);
							this.DataSource.AcceptChanges();
						}
						this._DMLType = DMLType.FirstOrFinished;
						Utility.GotoNewRow(this.grdList, "Country_ID", this.txtID.Text.Trim());
						this.SetControlStatus();
						Utility.ShowMsg("Thêm mới dữ liệu thành công!");
					}
					else
					{
						ResultType resultType2 = resultType;
						if (resultType2 != 3)
						{
							Utility.ShowMsg("Lỗi trong quá trình thêm mới Quốc gia. Liên hệ với VBIT");
						}
						else
						{
							Utility.ShowMsg("Đã tồn tại Quốc gia có mã: " + this.txtID.Text.Trim() + ". Đề nghị bạn xem lại");
						}
					}
					break;
				}
				case DMLType.Update:
				{
					ResultType resultType3 = countryRule.Update();
					if (resultType3 == 1)
					{
						foreach (object obj in this.DataSource.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (Utility.Int16Dbnull(dataRow2["Pos"]) == Convert.ToInt16(this.txtPos.Text))
							{
								dataRow2["Pos"] = this.OldPos;
								break;
							}
						}
						this.DataSource.AcceptChanges();
						DataRow dataRow = Utility.GetDataRow(this.DataSource, "Country_ID", this.txtID.Text.Trim());
						if (dataRow != null)
						{
							Utility.CopyData(this.CountryEntity.Rows[0], ref dataRow);
							this.DataSource.AcceptChanges();
						}
						this._DMLType = DMLType.FirstOrFinished;
						Utility.GotoNewRow(this.grdList, "Country_ID", this.txtID.Text.Trim());
						this.SetControlStatus();
						Utility.ShowMsg("Cập nhật dữ liệu thành công.");
					}
					else
					{
						ResultType resultType2 = resultType3;
						if (resultType2 != -1)
						{
							Utility.ShowMsg("Lỗi khi cập nhật Quốc gia. Liên hệ với VBIT");
						}
						else
						{
							Utility.ShowMsg("Lỗi khi cập nhật Quốc gia. Liên hệ với VBIT");
						}
					}
					break;
				}
				case DMLType.Delete:
					if (Utility.AcceptQuestion("Bạn có muốn xóa Quốc gia đang chọn hay không?", "Xác nhận xóa", true))
					{
						string text = this.txtID.Text.Trim();
						ResultType resultType4 = countryRule.Delete();
						if (resultType4 == 2)
						{
							DataRow dataRow = Utility.GetDataRow(this.DataSource, "Country_ID", text);
							if (dataRow != null)
							{
								this.DataSource.Rows.Remove(dataRow);
								this.DataSource.AcceptChanges();
							}
							this._DMLType = DMLType.FirstOrFinished;
							this.SetControlStatus();
							Utility.ShowMsg("Đã xóa Quốc gia có mã: " + text + " ra khỏi hệ thống.");
						}
						else
						{
							ResultType resultType2 = resultType4;
							if (resultType2 != 4)
							{
								Utility.ShowMsg("Lỗi khi xóa Quốc gia. Liên hệ với VBIT");
							}
							else
							{
								Utility.ShowMsg("Quốc gia có mã: " + text + " đã được sử dụng trong bảng khác nên bạn không thể xóa!");
							}
						}
					}
					break;
				}
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004EBC File Offset: 0x000030BC
		private void GetData()
		{
			this.DataSource = new CountryRule().GetCountryList();
			this.DataSource.DefaultView.Sort = "Pos,Country_Name";
			this.grdList.AutoGenerateColumns = false;
			this.grdList.DataSource = this.DataSource.DefaultView;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004F14 File Offset: 0x00003114
		private void Initialize()
		{
			this.AssName = Assembly.GetExecutingAssembly().ManifestModule.Name;
			MultiLanguage.SetLanguage(globalModule.DisplayLanguage, this, this.AssName.Split(new char[]
			{
				'.'
			})[0], globalModule.SqlConn);
			GridViewUtils gridViewUtils = new GridViewUtils(this, globalModule.Branch_ID, globalModule.UserName, this.AssName, true);
			this.Trace = new TraceInfor(globalModule.Branch_ID, globalModule.UserName, DateTime.Now.ToShortDateString(), Utility.GetIPAddress(), globalModule.SubSystemName, this.AssName.Split(new char[]
			{
				'.'
			})[0], globalModule.FunctionID, globalModule.FunctionName, Utility.GetComputerName(), Utility.GetAccountName());
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004FD4 File Offset: 0x000031D4
		private bool IsValidData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				Utility.ShowMsg("Bạn cần nhập mã nước.");
				this.txtID.Focus();
				result = false;
			}
			else if (!Utility.IsNumeric(this.txtPos.Text))
			{
				Utility.ShowMsg("Số thứ tự phải là chữ số.");
				this.txtPos.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtName.Text))
			{
				Utility.ShowMsg("Bạn cần nhập tên nước.");
				this.txtName.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005080 File Offset: 0x00003280
		private void SetControlStatus()
		{
			switch (this._DMLType)
			{
			case DMLType.Insert:
				Utility.EnabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtDesc);
				this.txtPos.Text = globalModule.getNextMaxID("Pos", "L_CountryList").ToString();
				this.OldPos = Convert.ToInt16(this.txtPos.Text);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Cancel";
				this.AllowCurrentCellChangedOnGridView = false;
				this.txtID.Focus();
				break;
			case DMLType.Update:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtDesc);
				Utility.EnabledTextBox(this.txtPos);
				this.OldPos = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdList, "Pos", this.grdList.CurrentRow.Index), 0);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Cancel";
				this.AllowCurrentCellChangedOnGridView = false;
				this.txtPos.Focus();
				break;
			case DMLType.FirstOrFinished:
				Utility.DisabledTextBox(this.txtID);
				Utility.DisabledTextBox(this.txtName);
				Utility.DisabledTextBox(this.txtDesc);
				Utility.DisabledTextBox(this.txtPos);
				this.cmdInsert.Enabled = true;
				this.cmdUpdate.Enabled = (this.grdList.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdList.RowCount > 0);
				this.cmdSave.Enabled = false;
				this.cmdClose.Text = "Close";
				this.AllowCurrentCellChangedOnGridView = true;
				this.grdList_CurrentCellChanged(this.grdList, new EventArgs());
				this.cmdInsert.Focus();
				break;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000052F8 File Offset: 0x000034F8
		private void frm_Country_Load(object sender, EventArgs e)
		{
			this.GetData();
			this.bLoaded = true;
			this.grdList_CurrentCellChanged(this.grdList, e);
			this._DMLType = DMLType.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005328 File Offset: 0x00003528
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			if (this.bLoaded && this.AllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null)
			{
				this.txtID.Text = Utility.GetValueFromGridColumn(this.grdList, "Country_ID", this.grdList.CurrentRow.Index);
				this.txtName.Text = Utility.GetValueFromGridColumn(this.grdList, "Country_Name", this.grdList.CurrentRow.Index);
				this.txtDesc.Text = Utility.GetValueFromGridColumn(this.grdList, "Desc", this.grdList.CurrentRow.Index);
				this.txtPos.Text = Utility.GetValueFromGridColumn(this.grdList, "Pos", this.grdList.CurrentRow.Index);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000541E File Offset: 0x0000361E
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			this._DMLType = DMLType.Insert;
			this.SetControlStatus();
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000542F File Offset: 0x0000362F
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this._DMLType = DMLType.Update;
			this.SetControlStatus();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00005440 File Offset: 0x00003640
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this._DMLType = DMLType.Delete;
			this.ExecuteDML();
			this._DMLType = DMLType.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00005460 File Offset: 0x00003660
		private void cmdClose_Click(object sender, EventArgs e)
		{
			if (this.cmdClose.Text.Trim().ToUpper() == "CLOSE")
			{
				base.Close();
			}
			else
			{
				this._DMLType = DMLType.FirstOrFinished;
				this.SetControlStatus();
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000054AD File Offset: 0x000036AD
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.ExecuteDML();
		}

		// Token: 0x0400003E RID: 62
		private string AssName = "";

		// Token: 0x0400003F RID: 63
		private DataTable HISHeader = new Header.HeaderDataTable();

		// Token: 0x04000040 RID: 64
		private DataTable CountryEntity = new CountryEntity.CountryEntityDataTable();

		// Token: 0x04000041 RID: 65
		private DataSet DataEntity = new DataSet();

		// Token: 0x04000042 RID: 66
		private DataTable DataSource = new DataTable();

		// Token: 0x04000043 RID: 67
		private bool AllowCurrentCellChangedOnGridView = true;

		// Token: 0x04000044 RID: 68
		private DMLType _DMLType;

		// Token: 0x04000045 RID: 69
		private TraceInfor Trace;

		// Token: 0x04000046 RID: 70
		private bool bLoaded = false;

		// Token: 0x04000047 RID: 71
		private short OldPos = 0;
	}
}
