using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000111 RID: 273
	public partial class frm_themmoi_benh : Form
	{
		// Token: 0x06001C71 RID: 7281 RVA: 0x0037C654 File Offset: 0x0037A854
		public frm_themmoi_benh()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.txtDieaseName.LostFocus += this.txtDieaseName_LostFocus;
			this.m_dtDiseaseType = new Select().From(DmucLoaibenh.Schema).ExecuteDataSet().Tables[0];
			this.txtDieaseCode.CharacterCasing = CharacterCasing.Upper;
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x0037C6E6 File Offset: 0x0037A8E6
		private void txtDieaseName_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x0037C6E9 File Offset: 0x0037A8E9
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x0037C6F4 File Offset: 0x0037A8F4
		private void frm_themmoi_benh_Load(object sender, EventArgs e)
		{
			this.IntialData();
			this.MofifyCommand();
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x0037C727 File Offset: 0x0037A927
		private void txtDieaseCode_TextChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x0037C731 File Offset: 0x0037A931
		private void txtDieaseName_TextChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0037C73B File Offset: 0x0037A93B
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x0037C745 File Offset: 0x0037A945
		private void cboDieaseType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x0037C750 File Offset: 0x0037A950
		private void frm_themmoi_benh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x0037C7C0 File Offset: 0x0037A9C0
		private void txtDiease_ID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x0037C7C4 File Offset: 0x0037A9C4
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				if (this.InValiData())
				{
					this.PerformActionInsert();
				}
				break;
			case action.Update:
				if (this.InValiUpdateData())
				{
					this.PerformActionUpdate();
				}
				break;
			}
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x0037C814 File Offset: 0x0037AA14
		private void PerformActionInsert()
		{
			try
			{
				DmucBenh.Insert(this.txtDieaseCode.Text, Utility.sDbnull(this.cboDieaseType.SelectedValue, "-1"), Utility.sDbnull(this.txtDieaseName.Text, ""), this.txtsDesc.Text, "");
				DataRow dataRow = this.m_dtDisease.NewRow();
				dataRow[DmucBenh.Columns.IdBenh] = Utility.Int16Dbnull(this._Query.GetMax(DmucBenh.Columns.IdBenh), -1);
				dataRow[DmucBenh.Columns.MaBenh] = this.txtDieaseCode.Text;
				dataRow[DmucBenh.Columns.TenBenh] = Utility.sDbnull(this.txtDieaseName.Text, "");
				dataRow[DmucBenh.Columns.MaLoaibenh] = Utility.Int16Dbnull(this.cboDieaseType.SelectedValue, -1);
				dataRow[DmucBenh.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
				dataRow["ten_loaibenh"] = Utility.sDbnull(this.cboDieaseType.Text, "");
				this.m_dtDisease.Rows.Add(dataRow);
				this.m_dtDisease.AcceptChanges();
				globalVariables.gv_dtDmucBenh.ImportRow(dataRow);
				Utility.GonewRowJanus(this.grdDiease, DmucBenh.Columns.IdBenh, Utility.sDbnull(dataRow[DmucBenh.Columns.IdBenh], "-1"));
				base.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x0037C9C4 File Offset: 0x0037ABC4
		private void PerformActionUpdate()
		{
			int num = new Update(DmucBenh.Schema).Set(DmucBenh.Columns.MotaThem).EqualTo(this.txtsDesc.Text).Set(DmucBenh.Columns.MaLoaibenh).EqualTo(this.cboDieaseType.SelectedValue).Set(DmucBenh.Columns.MaBenh).EqualTo(this.txtDieaseCode.Text).Set(DmucBenh.Columns.TenBenh).EqualTo(this.txtDieaseName.Text).Where(DmucBenh.Columns.IdBenh).IsEqualTo(Utility.Int32Dbnull(this.txtDiease_ID.Text, -1)).Execute();
			if (num > 0)
			{
				DataRow[] array = this.m_dtDisease.Select(DmucBenh.Columns.IdBenh + "=" + Utility.Int32Dbnull(this.txtDiease_ID.Text, -1));
				if (array.GetLength(0) > 0)
				{
					array[0][DmucBenh.Columns.MaBenh] = this.txtDieaseCode.Text;
					array[0][DmucBenh.Columns.TenBenh] = Utility.sDbnull(this.txtDieaseName.Text, "");
					array[0][DmucBenh.Columns.MaLoaibenh] = Utility.sDbnull(this.cboDieaseType.SelectedValue, "-1");
					array[0][DmucBenh.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
					array[0]["ten_loaibenh"] = Utility.sDbnull(this.cboDieaseType.Text, "");
				}
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.IdBenh + "=" + Utility.Int32Dbnull(this.txtDiease_ID.Text, -1));
				if (array.GetLength(0) > 0)
				{
					array[0][DmucBenh.Columns.MaBenh] = this.txtDieaseCode.Text;
					array[0][DmucBenh.Columns.TenBenh] = Utility.sDbnull(this.txtDieaseName.Text, "");
					array[0][DmucBenh.Columns.MaLoaibenh] = Utility.sDbnull(this.cboDieaseType.SelectedValue, "-1");
					array[0][DmucBenh.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
					array[0]["ten_loaibenh"] = Utility.sDbnull(this.cboDieaseType.Text, "");
				}
				this.m_dtDisease.AcceptChanges();
				base.Close();
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin");
			}
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x0037CC88 File Offset: 0x0037AE88
		private void GetData()
		{
			DmucBenh dmucBenh = ReadOnlyRecord<DmucBenh>.FetchByID(Utility.Int32Dbnull(this.txtDiease_ID.Text, -1));
			if (dmucBenh != null)
			{
				this.txtsDesc.Text = dmucBenh.MotaThem;
				this.txtDieaseCode.Text = dmucBenh.MaBenh;
				this.txtDieaseName.Text = dmucBenh.TenBenh;
				this.cboDieaseType.SelectedValue = dmucBenh.MaLoaibenh;
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x0037CD04 File Offset: 0x0037AF04
		private void IntialData()
		{
			DataBinding.BindDataCombox(this.cboDieaseType, this.m_dtDiseaseType, DmucLoaibenh.Columns.MaLoaibenh, DmucLoaibenh.Columns.TenLoaibenh);
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0037CD23 File Offset: 0x0037AF23
		private void MofifyCommand()
		{
			Utility.ResetMessageError(this.errorProvider1);
			Utility.ResetMessageError(this.errorProvider2);
			Utility.ResetMessageError(this.errorProvider3);
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0037CD4C File Offset: 0x0037AF4C
		private bool InValiData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtDieaseCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtDieaseCode, "Bạn phải nhập mã bệnh");
				this.txtDieaseCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtDieaseName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtDieaseName, "Bạn phải nhập tên bệnh");
				this.txtDieaseName.Focus();
				result = false;
			}
			else if (this.cboDieaseType.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboDieaseType, "Bạn phải chọn kiểu bệnh");
				this.cboDieaseType.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.MaBenh).IsEqualTo(this.txtDieaseCode.Text).And(DmucBenh.Columns.MaLoaibenh).IsEqualTo(this.cboDieaseType.SelectedValue);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã bệnh, Yêu cầu nhập lại");
					this.txtDieaseCode.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.TenBenh).IsEqualTo(this.txtDieaseName.Text).And(DmucBenh.Columns.MaLoaibenh).IsEqualTo(this.cboDieaseType.SelectedValue);
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Đã tồn tại tên bệnh, Yêu cầu nhập lại");
						this.txtDieaseName.Focus();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0037CF00 File Offset: 0x0037B100
		private bool InValiUpdateData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtDieaseCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtDieaseCode, "Bạn phải nhập mã bệnh");
				this.txtDieaseCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtDieaseName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtDieaseName, "Bạn phải nhập tên bệnh");
				this.txtDieaseCode.Focus();
				result = false;
			}
			else if (this.cboDieaseType.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboDieaseType, "Bạn phải chọn kiểu bệnh");
				this.cboDieaseType.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.MaBenh).IsEqualTo(this.txtDieaseCode.Text).And(DmucBenh.Columns.MaLoaibenh).IsEqualTo(this.cboDieaseType.SelectedValue).And(DmucBenh.Columns.IdBenh).IsNotEqualTo(this.txtDiease_ID.Text);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã bệnh, Yêu cầu nhập lại");
					this.txtDieaseCode.Focus();
					result = false;
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.TenBenh).IsEqualTo(this.txtDieaseName.Text).And(DmucBenh.Columns.MaLoaibenh).IsEqualTo(this.cboDieaseType.SelectedValue).And(DmucBenh.Columns.IdBenh).IsNotEqualTo(this.txtDiease_ID.Text);
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Đã tồn tại tên bệnh, Yêu cầu nhập lại");
						this.txtDieaseName.Focus();
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x04002E95 RID: 11925
		public action em_Action = action.Insert;

		// Token: 0x04002E96 RID: 11926
		public DataTable m_dtDisease;

		// Token: 0x04002E97 RID: 11927
		public GridEX grdDiease;

		// Token: 0x04002E98 RID: 11928
		private DataTable m_dtDiseaseType = new DataTable();

		// Token: 0x04002E99 RID: 11929
		private Query _Query = DmucBenh.CreateQuery();
	}
}
