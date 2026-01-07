using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x0200009E RID: 158
	public partial class frm_danhmuc_loaithuoc : Form
	{
		// Token: 0x06000C37 RID: 3127 RVA: 0x00185A68 File Offset: 0x00183C68
		public frm_danhmuc_loaithuoc()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.m_Query = DmucLoaithuoc.CreateQuery();
			this.InitEvents();
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00185AE8 File Offset: 0x00183CE8
		private void InitEvents()
		{
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdInsert.Click += this.cmdInsert_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			base.Load += this.frm_danhmuc_loaithuoc_Load;
			base.KeyDown += this.frm_danhmuc_loaithuoc_KeyDown;
			this.txtName.LostFocus += this.txtName_LostFocus;
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.txtPos.KeyPress += this.txtPos_KeyPress;
			this.txtNhom._OnShowData += this.txtNhom__OnShowData;
			this.txtKieuthuocVT._OnShowData += this.txtKieuthuocVT__OnShowData;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00185C54 File Offset: 0x00183E54
		private void txtKieuthuocVT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuthuocVT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtKieuthuocVT.myCode;
				this.txtKieuthuocVT.Init();
				this.txtKieuthuocVT.SetCode(myCode);
				this.txtKieuthuocVT.Focus();
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00185CB8 File Offset: 0x00183EB8
		private void txtNhom__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNhom.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNhom.myCode;
				this.txtNhom.Init();
				this.txtNhom.SetCode(myCode);
				this.txtNhom.Focus();
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00185D1C File Offset: 0x00183F1C
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập mã chủng loại", true);
				this.txtID.Focus();
				result = false;
			}
			else if (!Utility.IsNumeric(this.txtPos.Text))
			{
				Utility.SetMsg(this.lblMsg, "Số thứ tự phải là chữ số.", true);
				this.txtPos.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtName.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập tên chủng loại", true);
				this.txtName.Focus();
				result = false;
			}
			else if (this.txtNhom.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập Nhóm thuốc", true);
				this.txtNhom.Focus();
				result = false;
			}
			else if (this.txtKieuthuocVT.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập Kiểu nhóm thuốc", true);
				this.txtKieuthuocVT.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00185E74 File Offset: 0x00184074
		private void SetControlStatus()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
			{
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtDesc);
				this.txtNhom.Enabled = true;
				this.txtKieuthuocVT.Enabled = true;
				Utility.EnabledTextBox(this.txtDrug_Code);
				this.txtDrug_Code.Clear();
				this.txtPos.Clear();
				this.txtName.Clear();
				this.txtDesc.Clear();
				short num = Utility.Int16Dbnull(DmucLoaithuoc.CreateQuery().GetMax("stt_hthi"), 0);
				num += 1;
				this.txtPos.Text = num.ToString();
				this.m_shtOldPos = Convert.ToInt16(this.txtPos.Text);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this.m_blnAllowCurrentCellChangedOnGridView = false;
				this.txtID.Text = "Tự sinh";
				this.txtDrug_Code.Focus();
				break;
			}
			case action.Update:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				this.txtNhom.Enabled = true;
				this.txtKieuthuocVT.Enabled = true;
				Utility.EnabledTextBox(this.txtDesc);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtDrug_Code);
				this.m_shtOldPos = Utility.Int16Dbnull(Utility.GetValueFromGridColumn(this.grdList, "stt_hthi"), 0);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this.m_blnAllowCurrentCellChangedOnGridView = false;
				this.txtDrug_Code.Focus();
				break;
			case action.FirstOrFinished:
				Utility.DisabledTextBox(this.txtID);
				Utility.DisabledTextBox(this.txtName);
				Utility.DisabledTextBox(this.txtDesc);
				this.txtNhom.Enabled = false;
				this.txtKieuthuocVT.Enabled = false;
				Utility.DisabledTextBox(this.txtPos);
				Utility.DisabledTextBox(this.txtDrug_Code);
				this.cmdInsert.Enabled = true;
				this.cmdUpdate.Enabled = (this.grdList.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdList.RowCount > 0);
				this.cmdSave.Enabled = false;
				this.cmdClose.Text = "Thoát";
				this.m_blnAllowCurrentCellChangedOnGridView = true;
				this.grdList_CurrentCellChanged(this.grdList, new EventArgs());
				this.cmdInsert.Focus();
				break;
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x001861A4 File Offset: 0x001843A4
		private void GetObject()
		{
			DataRow[] array = this.m_dtLoaithuoc.Select(DmucLoaithuoc.Columns.IdLoaithuoc + "=" + this.txtID.Text);
			if (array.Length > 0)
			{
				this.m_objObjectReturn = ReadOnlyRecord<DmucLoaithuoc>.FetchByID(Convert.ToInt32(this.txtID.Text));
				this.m_blnCancel = false;
				base.Close();
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Bạn hãy chọn một dòng dữ liệu trên lưới và thực hiện lại thao tác", true);
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00186224 File Offset: 0x00184424
		private void PerformInsertAction()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocController().FetchByQuery(this.m_Query.AddWhere("ma_loaithuoc", this.txtDrug_Code.Text.Trim().ToUpper()));
			if (dmucLoaithuocCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có nhóm thuốc có mã:" + this.txtDrug_Code.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.m_Query = DmucLoaithuoc.CreateQuery();
					this.txtDrug_Code.Focus();
					return;
				}
			}
			dmucLoaithuocCollection = new DmucLoaithuocController().FetchByQuery(this.m_Query.AddWhere("ten_loaithuoc", this.txtName.Text.Trim().ToUpper()));
			if (dmucLoaithuocCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có nhóm có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.m_Query = DmucLoaithuoc.CreateQuery();
					this.txtName.Focus();
					return;
				}
			}
			this.m_Query = DmucLoaithuoc.CreateQuery();
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.MaLoaithuoc = Utility.sDbnull(this.txtDrug_Code.Text);
			dmucLoaithuoc.TenLoaithuoc = Utility.sDbnull(this.txtName.Text);
			dmucLoaithuoc.MotaThem = Utility.sDbnull(this.txtDesc.Text);
			dmucLoaithuoc.MaNhomthuoc = Utility.sDbnull(this.txtNhom.myCode, "");
			dmucLoaithuoc.SttHthi = Convert.ToInt16(this.txtPos.Text);
			dmucLoaithuoc.InRieng = new short?(Convert.ToInt16(this.chkInrieng.Checked ? 1 : 0));
			dmucLoaithuoc.KieuThuocvattu = this.txtNhom.myCode;
			dmucLoaithuoc.IsNew = true;
			dmucLoaithuoc.Save();
			int idLoaithuoc = (int)dmucLoaithuoc.IdLoaithuoc;
			DmucLoaithuocCollection dmucLoaithuocCollection2 = new DmucLoaithuocController().FetchByID(idLoaithuoc);
			if (dmucLoaithuocCollection2.Count > 0)
			{
				DataRow dataRow = this.m_dtLoaithuoc.NewRow();
				Utility.FromObjectToDatarow(dmucLoaithuocCollection2[0], ref dataRow);
				dataRow["ten_nhomthuoc"] = this.txtNhom.Text;
				this.m_dtLoaithuoc.Rows.Add(dataRow);
				this.m_enAction = action.FirstOrFinished;
				Utility.GotoNewRowJanus(this.grdList, "Id_Loaithuoc", idLoaithuoc.ToString());
				Utility.SetMsg(this.lblMsg, "Thêm mới dữ liệu thành công!", false);
				this.SetControlStatus();
				base.Activate();
			}
			else
			{
				Utility.SetMsg(this.lblMsg, "Thêm mới không thành công. Mời bạn xem lại", false);
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x001864FC File Offset: 0x001846FC
		private void PerformUpdateAction()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			int num = Convert.ToInt32(this.txtID.Text);
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocController().FetchByQuery(this.m_Query.AddWhere("ma_loaithuoc", this.txtDrug_Code.Text.Trim().ToUpper()).AND("Id_Loaithuoc", Comparison.NotEquals, num));
			if (dmucLoaithuocCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có nhóm có mã:" + this.txtDrug_Code.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.m_Query = DmucDoituongkcb.CreateQuery();
					return;
				}
			}
			dmucLoaithuocCollection = new DmucLoaithuocController().FetchByQuery(this.m_Query.AddWhere("ten_loaithuoc", this.txtName.Text.Trim().ToUpper()).AND("Id_Loaithuoc", Comparison.NotEquals, num));
			if (dmucLoaithuocCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có nhóm có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.m_Query = DmucDoituongkcb.CreateQuery();
					return;
				}
			}
			this.m_Query = DmucLoaithuoc.CreateQuery();
			DmucLoaithuoc dmucLoaithuoc = ReadOnlyRecord<DmucLoaithuoc>.FetchByID((int)Convert.ToInt16(this.txtID.Text));
			if (dmucLoaithuoc != null)
			{
				dmucLoaithuoc.MaLoaithuoc = Utility.sDbnull(this.txtDrug_Code.Text);
				dmucLoaithuoc.TenLoaithuoc = Utility.sDbnull(this.txtName.Text);
				dmucLoaithuoc.MotaThem = Utility.sDbnull(this.txtDesc.Text);
				dmucLoaithuoc.MaNhomthuoc = Utility.sDbnull(this.txtNhom.myCode, "");
				dmucLoaithuoc.SttHthi = Convert.ToInt16(this.txtPos.Text);
				dmucLoaithuoc.InRieng = new short?(Convert.ToInt16(this.chkInrieng.Checked ? 1 : 0));
				dmucLoaithuoc.KieuThuocvattu = this.txtKieuthuocVT.myCode;
				dmucLoaithuoc.IsNew = false;
				dmucLoaithuoc.MarkOld();
				dmucLoaithuoc.Save();
			}
			DataRow[] array = this.m_dtLoaithuoc.Select(DmucLoaithuoc.Columns.IdLoaithuoc + "=" + this.txtID.Text);
			if (array.Length > 0)
			{
				array[0][DmucLoaithuoc.Columns.MaLoaithuoc] = Utility.sDbnull(this.txtDrug_Code.Text);
				array[0][DmucLoaithuoc.Columns.TenLoaithuoc] = Utility.sDbnull(this.txtName.Text);
				array[0][DmucLoaithuoc.Columns.MotaThem] = Utility.sDbnull(this.txtDesc.Text);
				array[0][DmucLoaithuoc.Columns.MaNhomthuoc] = Utility.sDbnull(this.txtNhom.myCode, "");
				array[0][DmucLoaithuoc.Columns.SttHthi] = Convert.ToInt16(this.txtPos.Text);
				array[0][DmucLoaithuoc.Columns.InRieng] = Convert.ToInt16(this.chkInrieng.Checked ? 1 : 0);
				array[0][DmucLoaithuoc.Columns.KieuThuocvattu] = this.txtKieuthuocVT.myCode;
				array[0]["ten_nhomthuoc"] = this.txtNhom.Text;
			}
			this.m_enAction = action.FirstOrFinished;
			Utility.GotoNewRowJanus(this.grdList, "Id_Loaithuoc", this.txtID.Text.Trim());
			this.SetControlStatus();
			Utility.SetMsg(this.lblMsg, "Cập nhật dữ liệu thành công.", false);
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x001868D0 File Offset: 0x00184AD0
		private void PerformDeleteAction()
		{
			if (Utility.AcceptQuestion("Bạn có muốn xóa Loại thuốc đang chọn hay không?", "Xác nhận xóa", true))
			{
				short num = Convert.ToInt16(this.txtID.Text.Trim());
				if (new DmucThuocController().FetchByQuery(DmucThuoc.CreateQuery().AddWhere("Id_Loaithuoc", Comparison.Equals, num)).Count > 0)
				{
					Utility.SetMsg(this.lblMsg, "Loại thuốc này đã được sử dụng trong danh mục thuốc(vật tư) nên bạn không thể xóa", true);
				}
				else
				{
					DataRow[] array = this.m_dtLoaithuoc.Select(DmucLoaithuoc.Columns.IdLoaithuoc + "=" + this.txtID.Text);
					int num2 = ActiveRecord<DmucLoaithuoc>.Delete(num);
					if (array.Length > 0)
					{
						this.m_dtLoaithuoc.Rows.Remove(array[0]);
						this.m_dtLoaithuoc.AcceptChanges();
						this.m_enAction = action.FirstOrFinished;
						this.SetControlStatus();
						Utility.SetMsg(this.lblMsg, "Đã xóa Loại có mã: " + num + " ra khỏi hệ thống.", false);
					}
					else
					{
						Utility.SetMsg(this.lblMsg, "Lỗi khi xóa loại thuốc", true);
					}
				}
			}
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x001869FC File Offset: 0x00184BFC
		private void PerformAction()
		{
			if (this.IsValidData())
			{
				switch (this.m_enAction)
				{
				case action.Insert:
					this.PerformInsertAction();
					break;
				case action.Update:
					this.PerformUpdateAction();
					break;
				case action.Delete:
					this.PerformDeleteAction();
					break;
				}
				this.grdList.Refresh();
			}
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00186A5C File Offset: 0x00184C5C
		private void GetData()
		{
			this.m_dtLoaithuoc = SPs.ThuocLaydulieuDanhmucloaithuoc(this.txtKieuthuocVT.myCode).GetDataSet().Tables[0];
			Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dtLoaithuoc, true, true, "", "stt_hthi,ten_loaithuoc");
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00186AB0 File Offset: 0x00184CB0
		private void frm_danhmuc_loaithuoc_Load(object sender, EventArgs e)
		{
			this.txtNhom.Init();
			this.txtKieuthuocVT.Init();
			this.GetData();
			this.m_blnLoaded = true;
			this.grdList_CurrentCellChanged(this.grdList, e);
			this.m_enAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00186B00 File Offset: 0x00184D00
		private void txtPos_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = Utility.NumbersOnly(e.KeyChar, this.txtPos);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00186B1C File Offset: 0x00184D1C
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			if (this.m_blnLoaded && this.m_blnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null)
			{
				this.txtID.Text = Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.IdLoaithuoc);
				this.txtDrug_Code.Text = Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.MaLoaithuoc);
				this.txtName.Text = Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.TenLoaithuoc);
				this.txtDesc.Text = Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.MotaThem);
				this.txtPos.Text = Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.SttHthi);
				this.txtNhom.SetCode(Utility.GetValueFromGridColumn(this.grdList, "MA_NHOMTHUOC"));
				this.txtKieuthuocVT.SetCode(Utility.GetValueFromGridColumn(this.grdList, DmucLoaithuoc.Columns.KieuThuocvattu));
				this.chkInrieng.Checked = (Utility.Int32Dbnull(Utility.GetValueFromGridColumn(this.grdList, "IN_RIENG"), 0) == 1);
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00186C54 File Offset: 0x00184E54
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			if (this.m_blnLoaded && this.m_blnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && !this.m_blnCallFromMenu)
			{
				this.GetObject();
			}
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00186CA4 File Offset: 0x00184EA4
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			this.grdList_DoubleClick(this.grdList, new EventArgs());
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00186CB9 File Offset: 0x00184EB9
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Insert;
			this.SetControlStatus();
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00186CCA File Offset: 0x00184ECA
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Update;
			this.SetControlStatus();
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00186CDB File Offset: 0x00184EDB
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Delete;
			this.PerformAction();
			this.m_enAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00186CFC File Offset: 0x00184EFC
		private void cmdClose_Click(object sender, EventArgs e)
		{
			if (this.cmdClose.Text.Trim().ToUpper() == "THOÁT")
			{
				base.Close();
			}
			else
			{
				this.m_enAction = action.FirstOrFinished;
				this.SetControlStatus();
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00186D49 File Offset: 0x00184F49
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00186D54 File Offset: 0x00184F54
		private void frm_danhmuc_loaithuoc_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.N && this.cmdInsert.Enabled)
			{
				this.cmdInsert.PerformClick();
			}
			if (e.KeyCode == Keys.Escape && this.cmdClose.Enabled)
			{
				this.cmdClose.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.S && this.cmdSave.Enabled)
			{
				this.cmdSave.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C && this.cmdUpdate.Enabled)
			{
				this.cmdUpdate.PerformClick();
			}
			if (e.KeyCode == Keys.Delete && this.cmdDelete.Enabled)
			{
				this.cmdDelete.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00186E93 File Offset: 0x00185093
		private void cmdPrint_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00186E96 File Offset: 0x00185096
		private void txtName_LostFocus(object sender, EventArgs e)
		{
		}

		// Token: 0x04001522 RID: 5410
		public bool m_blnCancel = true;

		// Token: 0x04001523 RID: 5411
		public bool m_blnCallFromMenu = true;

		// Token: 0x04001524 RID: 5412
		public DmucLoaithuoc m_objObjectReturn = null;

		// Token: 0x04001525 RID: 5413
		private string AssName = "";

		// Token: 0x04001526 RID: 5414
		private DataTable m_dtLoaithuoc = new DataTable();

		// Token: 0x04001527 RID: 5415
		private bool m_blnAllowCurrentCellChangedOnGridView = true;

		// Token: 0x04001528 RID: 5416
		private action m_enAction;

		// Token: 0x04001529 RID: 5417
		private bool m_blnLoaded = false;

		// Token: 0x0400152A RID: 5418
		private short m_shtOldPos = 0;

		// Token: 0x0400152B RID: 5419
		private Query m_Query;
	}
}
