using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.Libs.Utilities.UserControls;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x02000079 RID: 121
	public partial class frm_dmuc_benhvien : Form
	{
		// Token: 0x060007F6 RID: 2038 RVA: 0x001111C4 File Offset: 0x0010F3C4
		public frm_dmuc_benhvien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._mQuery = DmucBenhvien.CreateQuery();
			this.InitEvents();
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0011124C File Offset: 0x0010F44C
		private void InitEvents()
		{
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.grdList.DoubleClick += this.grdList_DoubleClick;
			this.grdList.KeyDown += this.grdList_KeyDown;
			this.cmdClose.Click += this.cmdClose_Click;
			this.cmdInsert.Click += this.cmdInsert_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdUpdate.Click += this.cmdUpdate_Click;
			this.cmdDelete.Click += this.cmdDelete_Click;
			base.Load += this.frmMeasureUnitList_Load;
			this.txtPos.KeyPress += this.txtPos_KeyPress;
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00111348 File Offset: 0x0010F548
		private bool IsValidData()
		{
			this.errorProvider1.Clear();
			bool result;
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				this.errorProvider1.SetError(this.txtID, "Bạn cần nhập mã loại bệnh viện.");
				this.txtID.Focus();
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(DmucBenhvien.Schema).Where(DmucBenhvien.Columns.MaBenhvien).IsEqualTo(Utility.DoTrim(this.txtObjectCode.Text));
				if (this._mEnAction == action.Update)
				{
					sqlQuery.And(DmucBenhvien.Columns.IdBenhvien).IsNotEqualTo(Utility.Int32Dbnull(this.txtID.Text, -1));
				}
				if (sqlQuery.GetRecordCount() > 0)
				{
					this.errorProvider1.SetError(this.txtObjectCode, "Đã tồn tại bệnh viện có mã " + Utility.DoTrim(this.txtObjectCode.Text) + ". Mời bạn nhập mã khác");
					this.txtObjectCode.Focus();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtName.Text))
				{
					this.errorProvider1.SetError(this.txtName, "Bạn cần nhập tên loại bệnh viện.");
					this.txtName.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x001114A8 File Offset: 0x0010F6A8
		private void SetControlStatus()
		{
			switch (this._mEnAction)
			{
			case action.Insert:
			{
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtThanhpho);
				this.txtObjectCode.Enabled = true;
				this.txtPos.Clear();
				this.cboTuyen.SelectedIndex = 0;
				this.txtName.Clear();
				this.txtThanhpho.Clear();
				short num = Utility.Int16Dbnull(DmucBenhvien.CreateQuery().GetMax(DmucBenhvien.Columns.SttHthi), 0);
				num += 1;
				this.txtPos.Text = num.ToString();
				this._mShtOldPos = Convert.ToInt16(this.txtPos.Text);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this._mBlnAllowCurrentCellChangedOnGridView = false;
				this.txtID.Text = "Tự sinh";
				this.txtPos.Focus();
				break;
			}
			case action.Update:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledTextBox(this.txtPos);
				Utility.EnabledTextBox(this.txtThanhpho);
				this.txtObjectCode.Enabled = true;
				this._mShtOldPos = Utility.Int16Dbnull(this.grdList.GetValue(DmucBenhvien.Columns.SttHthi), 0);
				this.cmdInsert.Enabled = false;
				this.cmdUpdate.Enabled = false;
				this.cmdDelete.Enabled = false;
				this.cmdSave.Enabled = true;
				this.cmdClose.Text = "Hủy";
				this._mBlnAllowCurrentCellChangedOnGridView = false;
				this.txtPos.Focus();
				break;
			case action.FirstOrFinished:
				Utility.DisabledTextBox(this.txtID);
				Utility.DisabledTextBox(this.txtName);
				Utility.DisabledTextBox(this.txtThanhpho);
				Utility.DisabledTextBox(this.txtPos);
				this.txtObjectCode.Enabled = false;
				this.cmdInsert.Enabled = true;
				this.cmdUpdate.Enabled = (this.grdList.RowCount > 0);
				this.cmdDelete.Enabled = (this.grdList.RowCount > 0);
				this.cmdSave.Enabled = false;
				this.cmdClose.Text = "Thoát";
				this._mBlnAllowCurrentCellChangedOnGridView = true;
				this.grdList_CurrentCellChanged(this.grdList, new EventArgs());
				this.cmdInsert.Focus();
				break;
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0011178B File Offset: 0x0010F98B
		private void GetObject()
		{
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00111790 File Offset: 0x0010F990
		private void PerformInsertAction()
		{
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienController().FetchByQuery(this._mQuery.AddWhere(DmucBenhvien.Columns.TenBenhvien, this.txtName.Text.Trim().ToUpper()));
			if (dmucBenhvienCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có bệnh viện có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					this.txtName.Focus();
					this._mQuery = DmucBenhvien.CreateQuery();
					return;
				}
			}
			this._mQuery = DmucBenhvien.CreateQuery();
			int num = this.CreateHospital();
			if (num > 0)
			{
				this.ProcessData(num);
				this._mEnAction = action.FirstOrFinished;
				Utility.GotoNewRowJanus(this.grdList, DmucBenhvien.Columns.IdBenhvien, num.ToString());
				Utility.ShowMsg("Thêm mới dữ liệu thành công!");
				this.SetControlStatus();
				base.Activate();
			}
			else
			{
				Utility.ShowMsg("Thêm mới không thành công. Mời bạn xem lại");
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00111894 File Offset: 0x0010FA94
		private int CreateHospital()
		{
			int result;
			try
			{
				DmucBenhvien dmucBenhvien = new DmucBenhvien();
				if (this._mEnAction == action.Update)
				{
					dmucBenhvien = new Select().From(DmucBenhvien.Schema).Where(DmucBenhvien.Columns.IdBenhvien).IsEqualTo(Utility.Int16Dbnull(this.txtID.Text, -1)).ExecuteSingle<DmucBenhvien>();
				}
				dmucBenhvien.MaBenhvien = this.txtObjectCode.Text;
				dmucBenhvien.TenBenhvien = Utility.GetValue(this.txtName.Text, false);
				dmucBenhvien.Tuyen = Utility.sDbnull(this.cboTuyen.SelectedIndex + 1, "-1");
				dmucBenhvien.SttHthi = new short?(Utility.Int16Dbnull(this.txtPos.Text));
				dmucBenhvien.MaThanhpho = this.txtThanhpho.MyCode;
				dmucBenhvien.Trangthai = new bool?(Utility.Byte2Bool(this.chkhoatdong.Checked));
				if (this._mEnAction == action.Update)
				{
					dmucBenhvien.MarkOld();
					dmucBenhvien.IsNew = false;
				}
				else
				{
					dmucBenhvien.IsNew = true;
				}
				dmucBenhvien.Save();
				result = dmucBenhvien.IdBenhvien;
			}
			catch
			{
				result = -1;
			}
			return result;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x001119F4 File Offset: 0x0010FBF4
		private void PerformUpdateAction()
		{
			this._mQuery = DmucBenhvien.CreateQuery();
			int num = Convert.ToInt32(this.txtID.Text);
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienController().FetchByQuery(this._mQuery.AddWhere(DmucBenhvien.Columns.TenBenhvien, Comparison.Equals, this.txtName.Text.Trim().ToUpper()).AND(DmucBenhvien.Columns.IdBenhvien, Comparison.NotEquals, num));
			if (dmucBenhvienCollection.Count > 0)
			{
				if (!Utility.AcceptQuestion("Đã có bệnh viện có tên:" + this.txtName.Text.Trim() + ". Bạn có muốn tiếp tục ghi hay không?", "Cảnh báo", true))
				{
					return;
				}
			}
			int num2 = this.CreateHospital();
			if (num2 > -1)
			{
				this.m_DataSource.Sort(DmucBenhvien.Columns.SttHthi, true);
				this.ProcessData1();
				this._mEnAction = action.FirstOrFinished;
				Utility.GotoNewRowJanus(this.grdList, DmucBenhvien.Columns.IdBenhvien, this.txtID.Text.Trim());
				this.SetControlStatus();
				Utility.ShowMsg("Cập nhật dữ liệu thành công.");
			}
			else
			{
				Utility.ShowMsg("Bạn gặp lỗi trong quá trình cập  nhập", "Thông báo");
			}
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00111B20 File Offset: 0x0010FD20
		private void ProcessData(int v_intObjectTypeID)
		{
			DataRow dataRow = this._dsTable.NewRow();
			dataRow[DmucBenhvien.Columns.MaThanhpho] = this.txtThanhpho.MyCode;
			dataRow[DmucBenhvien.Columns.SttHthi] = Convert.ToInt16(this.txtPos.Text);
			dataRow[DmucBenhvien.Columns.TenBenhvien] = Utility.sDbnull(this.txtName.Text, "");
			dataRow[DmucBenhvien.Columns.MaBenhvien] = Utility.sDbnull(this.txtObjectCode.Text, "");
			dataRow[DmucBenhvien.Columns.Tuyen] = Utility.sDbnull(this.cboTuyen.SelectedIndex + 1, "-1");
			dataRow[DmucBenhvien.Columns.IdBenhvien] = v_intObjectTypeID;
			dataRow[DmucBenhvien.Columns.Trangthai] = Utility.Byte2Bool(this.chkhoatdong.Checked);
			this._dsTable.Rows.Add(dataRow);
			this._dsTable.AcceptChanges();
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00111C34 File Offset: 0x0010FE34
		private void ProcessData1()
		{
			foreach (object obj in this._dsTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow[DmucBenhvien.Columns.IdBenhvien].ToString() == this.txtID.Text)
				{
					dataRow[DmucBenhvien.Columns.MaThanhpho] = this.txtThanhpho.MyCode;
					dataRow[DmucBenhvien.Columns.SttHthi] = Convert.ToInt16(this.txtPos.Text);
					dataRow[DmucBenhvien.Columns.TenBenhvien] = Utility.sDbnull(this.txtName.Text, "");
					dataRow[DmucBenhvien.Columns.MaBenhvien] = Utility.sDbnull(this.txtObjectCode.Text, "");
					dataRow[DmucBenhvien.Columns.Tuyen] = Utility.sDbnull(this.cboTuyen.SelectedIndex + 1, "-1");
					dataRow[DmucBenhvien.Columns.Trangthai] = Utility.Byte2Bool(this.chkhoatdong.Checked);
					break;
				}
			}
			this._dsTable.AcceptChanges();
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00111DAC File Offset: 0x0010FFAC
		private void PerformDeleteAction()
		{
			int num = Convert.ToInt32(this.txtID.Text.Trim());
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new Select().From(KcbPhieuchuyenvien.Schema).Where(KcbPhieuchuyenvien.Columns.IdBenhvienChuyenden).IsEqualTo(num).ExecuteSingle<KcbPhieuchuyenvien>();
			if (kcbPhieuchuyenvien != null)
			{
				Utility.ShowMsg("Bệnh viện bạn đang chọn xóa đã được sử dụng trong các phiếu chuyển viện nên bạn không thể xóa");
			}
			else
			{
				KcbLuotkham kcbLuotkham = new Select().From(KcbLuotkham.Schema).WhereExpression(KcbLuotkham.Columns.IdBenhvienDen).IsEqualTo(num).OrExpression(KcbLuotkham.Columns.IdBenhvienDi).IsEqualTo(num).CloseExpression().ExecuteSingle<KcbLuotkham>();
				if (kcbLuotkham != null)
				{
					Utility.ShowMsg("Bệnh viện bạn đang chọn xóa đã được sử dụng trong hệ thống nên bạn không thể xóa");
				}
				else
				{
					NoitruPhieuravien noitruPhieuravien = new Select().From(NoitruPhieuravien.Schema).Where(NoitruPhieuravien.Columns.IdBenhvienDi).IsEqualTo(num).ExecuteSingle<NoitruPhieuravien>();
					if (kcbLuotkham != null)
					{
						Utility.ShowMsg("Bệnh viện bạn đang chọn xóa đã được sử dụng trong các phiếu ra viện nên bạn không thể xóa");
					}
					else if (Utility.AcceptQuestion("Bạn có muốn xóa bệnh viện đang chọn hay không?", "Xác nhận xóa", true))
					{
						DataRow[] array = this._dsTable.Select(DmucBenhvien.Columns.IdBenhvien + "=" + num);
						int num2 = new Delete().From(DmucBenhvien.Schema).Where(DmucBenhvien.IdBenhvienColumn).IsEqualTo(num).Execute();
						if (num2 > 0)
						{
							array[0].Delete();
							this._mEnAction = action.FirstOrFinished;
							this.SetControlStatus();
							Utility.ShowMsg("Đã xóa bệnh viện có mã: " + num + " ra khỏi hệ thống.");
						}
						else
						{
							Utility.ShowMsg("Lỗi khi xóa ");
						}
					}
				}
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00111F74 File Offset: 0x00110174
		private void PerformAction()
		{
			switch (this._mEnAction)
			{
			case action.Insert:
				if (!this.IsValidData())
				{
					return;
				}
				this.PerformInsertAction();
				break;
			case action.Update:
				if (!this.IsValidData())
				{
					return;
				}
				this.PerformUpdateAction();
				break;
			case action.Delete:
				this.PerformDeleteAction();
				break;
			}
			this.grdList.Refresh();
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00111FE0 File Offset: 0x001101E0
		private void GetData()
		{
			this._dsTable = SPs.SpDmucBenhVienSelectAll().GetDataSet().Tables[0];
			this._dsTable.DefaultView.Sort = DmucBenhvien.Columns.SttHthi;
			Utility.SetDataSourceForDataGridEx(this.grdList, this._dsTable, true, true, "1=1", DmucBenhvien.Columns.SttHthi);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00112040 File Offset: 0x00110240
		private void frmMeasureUnitList_Load(object sender, EventArgs e)
		{
			this.cboTuyen.SelectedIndex = 0;
			this.AutocompleteThanhpho();
			this.GetData();
			this._mBlnLoaded = true;
			this.grdList_CurrentCellChanged(this.grdList, e);
			this._mEnAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0011208C File Offset: 0x0011028C
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				if (this._mBlnLoaded && this._mBlnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && this.grdList.CurrentRow.RowType == RowType.Record)
				{
					this.txtID.Text = Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.IdBenhvien), "-1");
					this.txtName.Text = Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.TenBenhvien), "");
					this.txtPos.Text = Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.SttHthi), "100");
					this.txtThanhpho.SetCode(Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.MaThanhpho), "-1"));
					this.txtObjectCode.Text = Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.MaBenhvien), "");
					this.cboTuyen.Text = Utility.sDbnull(this.grdList.GetValue(DmucBenhvien.Columns.Tuyen), "");
					this.chkhoatdong.Checked = Convert.ToBoolean(this.grdList.GetValue(DmucBenhvien.Columns.Trangthai));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x001122C0 File Offset: 0x001104C0
		private void AutocompleteThanhpho()
		{
			DataTable dataTable = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(0).ExecuteDataSet().Tables[0];
			try
			{
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucDiachinh.Columns.TenDiachinh].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucDiachinh.Columns.TenDiachinh].ToString().Trim());
						string text2 = dataRow[DmucDiachinh.Columns.MaDiachinh].ToString().Trim();
						string[] array = text.ToLower().Split(new char[]
						{
							' '
						});
						string text3 = "";
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text3 = text3 + text4 + " ";
							}
						}
						text2 += text3;
						foreach (string text4 in array)
						{
							if (text4.Trim() != "")
							{
								text2 += text4.Substring(0, 1);
							}
						}
						dataRow["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"#",
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"@",
					p[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtThanhpho.AutoCompleteList = autoCompleteList;
				this.txtThanhpho.TextAlign = HorizontalAlignment.Left;
				this.txtThanhpho.CaseSensitive = false;
				this.txtThanhpho.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x001125A8 File Offset: 0x001107A8
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			if (this._mBlnLoaded && this._mBlnAllowCurrentCellChangedOnGridView && this.grdList.RowCount > 0 && this.grdList.CurrentRow != null && !this.m_blnCallFromMenu)
			{
				this.GetObject();
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x001125F8 File Offset: 0x001107F8
		private void grdList_KeyDown(object sender, KeyEventArgs e)
		{
			this.grdList_DoubleClick(this.grdList, new EventArgs());
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0011260D File Offset: 0x0011080D
		private void txtPos_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = Utility.NumbersOnly(e.KeyChar, this.txtPos);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00112628 File Offset: 0x00110828
		private void cmdInsert_Click(object sender, EventArgs e)
		{
			this._mEnAction = action.Insert;
			this.SetControlStatus();
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00112639 File Offset: 0x00110839
		private void cmdUpdate_Click(object sender, EventArgs e)
		{
			this._mEnAction = action.Update;
			this.SetControlStatus();
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0011264A File Offset: 0x0011084A
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this._mEnAction = action.Delete;
			this.PerformAction();
			this._mEnAction = action.FirstOrFinished;
			this.SetControlStatus();
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0011266C File Offset: 0x0011086C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			if (this.cmdClose.Text.Trim().ToUpper() == "THOÁT")
			{
				base.Close();
			}
			else
			{
				this._mEnAction = action.FirstOrFinished;
				this.SetControlStatus();
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x001126B9 File Offset: 0x001108B9
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x001126C4 File Offset: 0x001108C4
		private void frm_dmuc_benhvien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.N && this.cmdInsert.Enabled)
			{
				this.cmdInsert.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.S && this.cmdSave.Enabled)
			{
				this.cmdSave.PerformClick();
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.C && this.cmdUpdate.Enabled)
			{
				this.cmdUpdate.PerformClick();
			}
			if (e.KeyCode == Keys.Escape && this.cmdClose.Enabled)
			{
				this.cmdClose.PerformClick();
			}
			if (e.KeyCode == Keys.Delete && this.cmdDelete.Enabled)
			{
				this.cmdDelete.PerformClick();
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x001127D5 File Offset: 0x001109D5
		private void txtInsurance_Level_KeyPress(object sender, KeyPressEventArgs e)
		{
			Utility.OnlyDigit(e);
		}

		// Token: 0x04000F33 RID: 3891
		public bool m_blnCancel = true;

		// Token: 0x04000F34 RID: 3892
		public bool m_blnCallFromMenu = true;

		// Token: 0x04000F35 RID: 3893
		public DmucBenhvien m_objObjectReturn = null;

		// Token: 0x04000F36 RID: 3894
		private string AssName = "";

		// Token: 0x04000F37 RID: 3895
		private DmucBenhvienCollection m_DataSource = new DmucBenhvienCollection();

		// Token: 0x04000F38 RID: 3896
		private bool _mBlnAllowCurrentCellChangedOnGridView = true;

		// Token: 0x04000F39 RID: 3897
		private action _mEnAction;

		// Token: 0x04000F3A RID: 3898
		private DataTable _dsTable = new DataTable();

		// Token: 0x04000F3B RID: 3899
		private bool _mBlnLoaded = false;

		// Token: 0x04000F3C RID: 3900
		private short _mShtOldPos = 0;

		// Token: 0x04000F3D RID: 3901
		private Query _mQuery;

		// Token: 0x04000F4B RID: 3915
		private DataGridViewTextBoxColumn colObjectType_ID;

		// Token: 0x04000F4C RID: 3916
		private DataGridViewTextBoxColumn colObjectType_Name;

		// Token: 0x04000F4D RID: 3917
		private DataGridViewTextBoxColumn colsHospital_fee;
	}
}
