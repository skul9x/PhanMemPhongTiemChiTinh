using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200010F RID: 271
	public partial class frm_themmoi_noiKCBBD : Form
	{
		// Token: 0x06001C4A RID: 7242 RVA: 0x0037938C File Offset: 0x0037758C
		public frm_themmoi_noiKCBBD()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			base.KeyDown += this.frm_themmoi_noiKCBBD_KeyDown;
			this.m_dtTinh_Thanhpho = globalVariables.gv_dtDmucDiachinh.Select(DmucDiachinh.Columns.LoaiDiachinh + "=0").CopyToDataTable<DataRow>();
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00379429 File Offset: 0x00377629
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00379433 File Offset: 0x00377633
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x0037943D File Offset: 0x0037763D
		private void txtDieaseCode_TextChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00379447 File Offset: 0x00377647
		private void txtDieaseName_TextChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x00379451 File Offset: 0x00377651
		private void cboSurveys_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.MofifyCommand();
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x0037945C File Offset: 0x0037765C
		private void frm_themmoi_noiKCBBD_KeyDown(object sender, KeyEventArgs e)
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
			if (e.KeyCode == Keys.F5)
			{
				this.ClearControl();
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x003794E4 File Offset: 0x003776E4
		private void txtSurveyCode_TextChanged(object sender, EventArgs e)
		{
			this._rowFilter = "1=1";
			if (!string.IsNullOrEmpty(this.txtSurveyCode.Text))
			{
				this._rowFilter = DmucDiachinh.Columns.MaDiachinh + "='" + this.txtSurveyCode.Text.Trim() + "'";
			}
			this.m_dtTinh_Thanhpho.DefaultView.RowFilter = this._rowFilter;
			this.m_dtTinh_Thanhpho.AcceptChanges();
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00379560 File Offset: 0x00377760
		private void frm_themmoi_noiKCBBD_Load(object sender, EventArgs e)
		{
			this.IntialData();
			this.MofifyCommand();
			if (this.em_Action == action.Update)
			{
				this.GetData();
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00379594 File Offset: 0x00377794
		private void ClearControl()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				this.em_Action = action.Insert;
				this.txtClinicCode.Focus();
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x0037962C File Offset: 0x0037782C
		private void IntialData()
		{
			DataBinding.BindData(this.cboSurveys, this.m_dtTinh_Thanhpho, DmucDiachinh.Columns.MaDiachinh, DmucDiachinh.Columns.TenDiachinh);
			if (this.em_Action == action.Insert)
			{
				this.txtIntOrder.Value = Utility.Int32Dbnull(this.Query.GetMax(DmucNoiKCBBD.Columns.SttHthi)) + 1;
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0037968C File Offset: 0x0037788C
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

		// Token: 0x06001C56 RID: 7254 RVA: 0x003796DC File Offset: 0x003778DC
		private bool InValiData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtClinicCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtClinicCode, "Bạn phải nhập mã KCBBĐ");
				this.txtClinicCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtDieaseName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtDieaseName, "Bạn phải nhập tên KCBBĐ");
				this.txtClinicCode.Focus();
				result = false;
			}
			else if (this.cboSurveys.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboSurveys, "Bạn phải chọn địa chính");
				this.cboSurveys.Focus();
				result = false;
			}
			else
			{
				DmucNoiKCBBDCollection source = new DmucNoiKCBBDController().FetchByQuery(DmucNoiKCBBD.CreateQuery().AddWhere(DmucNoiKCBBD.Columns.MaKcbbd, Comparison.Equals, this.txtClinicCode.Text).AND(DmucNoiKCBBD.Columns.MaDiachinh, Comparison.Equals, Utility.sDbnull(this.cboSurveys.SelectedValue, "")));
				if (source.Count<DmucNoiKCBBD>() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã khám chữa bệnh này");
					this.txtClinicCode.Focus();
					result = false;
				}
				else
				{
					DmucNoiKCBBDCollection source2 = new DmucNoiKCBBDController().FetchByQuery(DmucNoiKCBBD.CreateQuery().AddWhere(DmucNoiKCBBD.Columns.TenKcbbd, Comparison.Equals, this.txtDieaseName.Text).AND(DmucNoiKCBBD.Columns.MaDiachinh, Comparison.Equals, Utility.sDbnull(this.cboSurveys.SelectedValue, "")));
					if (source2.Count<DmucNoiKCBBD>() > 0)
					{
						Utility.ShowMsg("Đã tồn tại tên khám chữa bệnh này");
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

		// Token: 0x06001C57 RID: 7255 RVA: 0x00379894 File Offset: 0x00377A94
		private bool InValiUpdateData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtClinicCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtClinicCode, "Bạn phải nhập mã KCBBĐ");
				this.txtClinicCode.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtDieaseName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtDieaseName, "Bạn phải nhập tên KCBBĐ");
				this.txtClinicCode.Focus();
				result = false;
			}
			else if (this.cboSurveys.SelectedIndex <= -1)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboSurveys, "Bạn phải chọn địa chính");
				this.cboSurveys.Focus();
				result = false;
			}
			else
			{
				DmucNoiKCBBDCollection source = new DmucNoiKCBBDController().FetchByQuery(DmucNoiKCBBD.CreateQuery().AddWhere(DmucNoiKCBBD.Columns.MaKcbbd, Comparison.Equals, this.txtClinicCode.Text).AND(DmucNoiKCBBD.Columns.IdKcbbd, Comparison.NotEquals, Utility.Int32Dbnull(this.txtClinic_ID.Text, -1)).AND(DmucNoiKCBBD.Columns.MaDiachinh, Comparison.Equals, Utility.sDbnull(this.cboSurveys.SelectedValue, "")));
				if (source.Count<DmucNoiKCBBD>() > 0)
				{
					Utility.ShowMsg("Đã tồn tại mã khám chữa bệnh này");
					this.txtClinicCode.Focus();
					result = false;
				}
				else if (source.Count<DmucNoiKCBBD>() > 0)
				{
					Utility.ShowMsg("Đã tồn tại tên khám chữa bệnh này");
					this.txtDieaseName.Focus();
					result = false;
				}
				else
				{
					DmucNoiKCBBDCollection source2 = new DmucNoiKCBBDController().FetchByQuery(DmucNoiKCBBD.CreateQuery().AddWhere(DmucNoiKCBBD.Columns.TenKcbbd, Comparison.Equals, this.txtDieaseName.Text).AND(DmucNoiKCBBD.Columns.IdKcbbd, Comparison.NotEquals, Utility.Int32Dbnull(this.txtClinic_ID.Text, -1)).AND(DmucNoiKCBBD.Columns.MaDiachinh, Comparison.Equals, Utility.sDbnull(this.cboSurveys.SelectedValue, "")));
					if (source2.Count<DmucNoiKCBBD>() > 0)
					{
						Utility.ShowMsg("Đã tồn tại tên khám chữa bệnh này");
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

		// Token: 0x06001C58 RID: 7256 RVA: 0x00379ACC File Offset: 0x00377CCC
		private void PerformActionInsert()
		{
			DmucNoiKCBBD.Insert(Utility.sDbnull(this.cboSurveys.SelectedValue, ""), this.txtClinicCode.Text, Utility.sDbnull(this.txtDieaseName.Text, ""), new short?(Utility.Int16Dbnull(this.txtIntOrder.Text, 1)), this.txtsDesc.Text, "");
			DataRow dataRow = globalVariables.gv_dtDmucNoiKCBBD.NewRow();
			dataRow[DmucNoiKCBBD.Columns.IdKcbbd] = Utility.Int32Dbnull(this._Query.GetMax(DmucNoiKCBBD.Columns.IdKcbbd), -1);
			dataRow[DmucNoiKCBBD.Columns.MaKcbbd] = this.txtClinicCode.Text;
			dataRow[DmucNoiKCBBD.Columns.TenKcbbd] = Utility.sDbnull(this.txtDieaseName.Text, "");
			dataRow[DmucNoiKCBBD.Columns.MaDiachinh] = Utility.sDbnull(this.cboSurveys.SelectedValue, "");
			dataRow[DmucNoiKCBBD.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
			dataRow[DmucNoiKCBBD.Columns.SttHthi] = Utility.Int16Dbnull(this.txtIntOrder.Text, 1);
			dataRow[DmucDiachinh.Columns.TenDiachinh] = Utility.sDbnull(this.cboSurveys.Text, "");
			globalVariables.gv_dtDmucNoiKCBBD.Rows.Add(dataRow);
			Utility.GotoNewRowJanus(this.grdList, DmucNoiKCBBD.Columns.MaKcbbd, this.txtClinicCode.Text);
			base.Close();
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x00379C70 File Offset: 0x00377E70
		private void PerformActionUpdate()
		{
			int num = new Update(DmucNoiKCBBD.Schema).Set(DmucNoiKCBBD.Columns.TenKcbbd).EqualTo(Utility.sDbnull(this.txtDieaseName.Text, "")).Set(DmucNoiKCBBD.Columns.MaKcbbd).EqualTo(this.txtClinicCode.Text).Set(DmucNoiKCBBD.Columns.SttHthi).EqualTo(Utility.Int16Dbnull(this.txtIntOrder.Value, 1)).Set(DmucNoiKCBBD.Columns.MaDiachinh).EqualTo(Utility.sDbnull(this.cboSurveys.SelectedValue, "")).Set(DmucNoiKCBBD.Columns.MotaThem).EqualTo(this.txtsDesc.Text).Where(DmucNoiKCBBD.Columns.IdKcbbd).IsEqualTo(Utility.DecimaltoDbnull(this.txtClinic_ID.Text, -1)).Execute();
			if (num > 0)
			{
				DataRow[] array = globalVariables.gv_dtDmucNoiKCBBD.Select(DmucNoiKCBBD.Columns.IdKcbbd + "=" + Utility.Int32Dbnull(this.txtClinic_ID.Text, -1));
				if (array.GetLength(0) > 0)
				{
					array[0][DmucNoiKCBBD.Columns.SttHthi] = Utility.Int16Dbnull(this.txtIntOrder.Text, -1);
					array[0][DmucNoiKCBBD.Columns.MaKcbbd] = this.txtClinicCode.Text;
					array[0][DmucNoiKCBBD.Columns.TenKcbbd] = Utility.sDbnull(this.txtDieaseName.Text, "");
					array[0][DmucNoiKCBBD.Columns.MaDiachinh] = Utility.sDbnull(this.cboSurveys.SelectedValue, "");
					array[0][DmucNoiKCBBD.Columns.MotaThem] = Utility.sDbnull(this.txtsDesc.Text, "");
					array[0][DmucDiachinh.Columns.TenDiachinh] = Utility.sDbnull(this.cboSurveys.Text, "");
				}
				Utility.GotoNewRowJanus(this.grdList, DmucNoiKCBBD.Columns.MaKcbbd, this.txtClinicCode.Text);
				base.Close();
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình cập nhập dữ liệu");
			}
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x00379EC0 File Offset: 0x003780C0
		private void GetData()
		{
			DmucNoiKCBBD dmucNoiKCBBD = ReadOnlyRecord<DmucNoiKCBBD>.FetchByID(Utility.Int32Dbnull(this.txtClinic_ID.Text, -1));
			if (dmucNoiKCBBD != null)
			{
				this.txtsDesc.Text = dmucNoiKCBBD.MotaThem;
				this.txtClinicCode.Text = dmucNoiKCBBD.MaKcbbd;
				this.txtDieaseName.Text = dmucNoiKCBBD.TenKcbbd;
				this.cboSurveys.SelectedIndex = Utility.GetSelectedIndex(this.cboSurveys, dmucNoiKCBBD.MaDiachinh.ToString());
				this.txtIntOrder.Value = (int)Utility.Int16Dbnull(dmucNoiKCBBD.SttHthi, 1);
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x00379F70 File Offset: 0x00378170
		private void MofifyCommand()
		{
			if (string.IsNullOrEmpty(this.txtClinicCode.Text))
			{
				Utility.SetMsgError(this.errorProvider1, this.txtClinicCode, "Bạn phải nhập mã bệnh");
				this.txtClinicCode.Focus();
			}
			if (string.IsNullOrEmpty(this.txtDieaseName.Text))
			{
				Utility.SetMsgError(this.errorProvider2, this.txtDieaseName, "Bạn phải nhập tên bệnh");
			}
			if (this.cboSurveys.SelectedIndex <= 0)
			{
				Utility.SetMsgError(this.errorProvider3, this.cboSurveys, "Bạn phải chọn kiểu bệnh");
			}
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x0037A015 File Offset: 0x00378215
		private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x04002E62 RID: 11874
		private DataTable m_dtTinh_Thanhpho = new DataTable();

		// Token: 0x04002E63 RID: 11875
		private Query Query = DmucNoiKCBBD.CreateQuery();

		// Token: 0x04002E64 RID: 11876
		private string _rowFilter = "1=1";

		// Token: 0x04002E65 RID: 11877
		public action em_Action = action.Insert;

		// Token: 0x04002E66 RID: 11878
		private Query _Query = DmucNoiKCBBD.CreateQuery();

		// Token: 0x04002E67 RID: 11879
		public GridEX grdList;
	}
}
