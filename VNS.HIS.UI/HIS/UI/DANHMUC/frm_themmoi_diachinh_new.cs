using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
	// Token: 0x0200007A RID: 122
	public partial class frm_themmoi_diachinh_new : Form
	{
		// Token: 0x06000813 RID: 2067 RVA: 0x00114160 File Offset: 0x00112360
		public frm_themmoi_diachinh_new()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdClear.Click += this.cmdClear_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdTinhThanh.UpdatingCell += this.grdTinhThanh_UpdatingCell;
			this.grdQuanHuyen.UpdatingCell += this.grdQuanHuyen_UpdatingCell;
			this.grdXaPhuong.UpdatingCell += this.grdXaPhuong_UpdatingCell;
			base.FormClosing += this.frm_themmoi_diachinh_new_FormClosing;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00114240 File Offset: 0x00112440
		private void frm_themmoi_diachinh_new_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.m_blnHasChanged)
			{
				globalVariables.gv_dtDmucDiachinh = new Select().From(VDmucDiachinh.Schema).ExecuteDataSet().Tables[0];
				Utility.AutoCompeleteAddress(globalVariables.gv_dtDmucDiachinh);
			}
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0011428C File Offset: 0x0011248C
		private void grdXaPhuong_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdXaPhuong, DmucDiachinh.Columns.MaDiachinh);
				string valueFromGridColumn2 = Utility.GetValueFromGridColumn(this.grdXaPhuong, DmucDiachinh.Columns.TenDiachinh);
				string valueFromGridColumn3 = Utility.GetValueFromGridColumn(this.grdXaPhuong, DmucDiachinh.Columns.MotaThem);
				new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(valueFromGridColumn2).Set(DmucDiachinh.Columns.MotaThem).EqualTo(valueFromGridColumn3).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(valueFromGridColumn).Execute();
				this.m_blnHasChanged = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00114330 File Offset: 0x00112530
		private void grdQuanHuyen_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdQuanHuyen, DmucDiachinh.Columns.MaDiachinh);
				string valueFromGridColumn2 = Utility.GetValueFromGridColumn(this.grdQuanHuyen, DmucDiachinh.Columns.TenDiachinh);
				string valueFromGridColumn3 = Utility.GetValueFromGridColumn(this.grdQuanHuyen, DmucDiachinh.Columns.MotaThem);
				new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(valueFromGridColumn2).Set(DmucDiachinh.Columns.MotaThem).EqualTo(valueFromGridColumn3).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(valueFromGridColumn).Execute();
				this.m_blnHasChanged = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x001143D4 File Offset: 0x001125D4
		private void grdTinhThanh_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				string valueFromGridColumn = Utility.GetValueFromGridColumn(this.grdTinhThanh, DmucDiachinh.Columns.MaDiachinh);
				string valueFromGridColumn2 = Utility.GetValueFromGridColumn(this.grdTinhThanh, DmucDiachinh.Columns.TenDiachinh);
				string valueFromGridColumn3 = Utility.GetValueFromGridColumn(this.grdTinhThanh, DmucDiachinh.Columns.MotaThem);
				new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(valueFromGridColumn2).Set(DmucDiachinh.Columns.MotaThem).EqualTo(valueFromGridColumn3).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(valueFromGridColumn).Execute();
				this.m_blnHasChanged = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00114478 File Offset: 0x00112678
		private void LoadData()
		{
			try
			{
				this.dtTP = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(0).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdTinhThanh, this.dtTP, true, true, "1=1", DmucDiachinh.Columns.TenDiachinh);
				this.grdTinhThanh.MoveFirst();
				this.dtQH = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(1).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdQuanHuyen, this.dtQH, true, true, "1=1", DmucDiachinh.Columns.TenDiachinh);
				this.grdQuanHuyen.MoveFirst();
				this.dtXP = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(2).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx_Basic(this.grdXaPhuong, this.dtXP, true, true, "1=1", DmucDiachinh.Columns.TenDiachinh);
				this.grdXaPhuong.MoveFirst();
			}
			catch (Exception arg)
			{
				Utility.ShowMsg("Lỗi trong quá trình lấy thông tin " + arg, "Thông Báo", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x001145F0 File Offset: 0x001127F0
		private bool IsValidDataQH()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMaTinhThanh.Text))
				{
					Utility.ShowMsg("Mã tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaTinhThanh.Focus();
					this.txtMaTinhThanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenTinhthanh.Text))
				{
					Utility.ShowMsg("Tên tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenTinhthanh.Focus();
					this.txtTenTinhthanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaTinhThanh.Text))
				{
					Utility.ShowMsg("Mô tả về tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaTinhThanh.Focus();
					this.txtMoTaTinhThanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMaQuanHuyen.Text))
				{
					Utility.ShowMsg("Mã quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaQuanHuyen.Focus();
					this.txtMaQuanHuyen.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenQuanHuyen.Text))
				{
					Utility.ShowMsg("Tên quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenQuanHuyen.Focus();
					this.txtTenQuanHuyen.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaQuanHuyen.Text))
				{
					Utility.ShowMsg("Mô tả về quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaQuanHuyen.Focus();
					this.txtMoTaQuanHuyen.SelectAll();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x001147D8 File Offset: 0x001129D8
		private bool IsValidDataTP()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMaTinhThanh.Text))
				{
					Utility.ShowMsg("Mã tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaTinhThanh.Focus();
					this.txtMaTinhThanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenTinhthanh.Text))
				{
					Utility.ShowMsg("Tên tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenTinhthanh.Focus();
					this.txtTenTinhthanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaTinhThanh.Text))
				{
					Utility.ShowMsg("Mô tả về tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaTinhThanh.Focus();
					this.txtMoTaTinhThanh.SelectAll();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thêm mới thông tin", "Thông Báo", MessageBoxIcon.Hand);
				result = true;
			}
			return result;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x001148EC File Offset: 0x00112AEC
		private bool IsValidDataXP()
		{
			bool result;
			try
			{
				if (string.IsNullOrEmpty(this.txtMaTinhThanh.Text))
				{
					Utility.ShowMsg("Mã tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaTinhThanh.Focus();
					this.txtMaTinhThanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenTinhthanh.Text))
				{
					Utility.ShowMsg("Tên tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenTinhthanh.Focus();
					this.txtTenTinhthanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaTinhThanh.Text))
				{
					Utility.ShowMsg("Mô tả về tỉnh/thành không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaTinhThanh.Focus();
					this.txtMoTaTinhThanh.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMaQuanHuyen.Text))
				{
					Utility.ShowMsg("Mã quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaQuanHuyen.Focus();
					this.txtMaQuanHuyen.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenQuanHuyen.Text))
				{
					Utility.ShowMsg("Tên quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenQuanHuyen.Focus();
					this.txtTenQuanHuyen.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaQuanHuyen.Text))
				{
					Utility.ShowMsg("Mô tả về quận/huyện không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaQuanHuyen.Focus();
					this.txtMoTaQuanHuyen.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMaXaPhuong.Text))
				{
					Utility.ShowMsg("Mã xã/phường không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMaXaPhuong.Focus();
					this.txtMaXaPhuong.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtTenXaPhuong.Text))
				{
					Utility.ShowMsg("Tên xã/phường không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtTenXaPhuong.Focus();
					this.txtTenXaPhuong.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtMoTaXaPhuong.Text))
				{
					Utility.ShowMsg("Mô tả về xã/phường không được bỏ trống", "Thông Báo", MessageBoxIcon.Exclamation);
					this.txtMoTaXaPhuong.Focus();
					this.txtMoTaXaPhuong.SelectAll();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00114BB0 File Offset: 0x00112DB0
		private void frm_themmoi_diachinh_new_Load(object sender, EventArgs e)
		{
			this.LoadData();
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00114BBC File Offset: 0x00112DBC
		private void grdTinhThanh_SelectionChanged(object sender, EventArgs e)
		{
			string val = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.MaDiachinh), -1);
			this.dtQH = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaCha).IsEqualTo(val).ExecuteDataSet().Tables[0];
			this.grdQuanHuyen.DataSource = this.dtQH;
			this.grdQuanHuyen.MoveFirst();
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00114C3C File Offset: 0x00112E3C
		private void grdQuanHuyen_SelectionChanged(object sender, EventArgs e)
		{
			string val = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.MaDiachinh), -1);
			this.dtXP = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaCha).IsEqualTo(val).ExecuteDataSet().Tables[0];
			this.grdXaPhuong.DataSource = this.dtXP;
			this.grdXaPhuong.MoveFirst();
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00114CB9 File Offset: 0x00112EB9
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00114CC4 File Offset: 0x00112EC4
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				SqlQuery sqlQuery = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaTinhThanh.Text.Trim(), ""));
				if (sqlQuery.GetRecordCount() <= 0 && this.txtMaTinhThanh.TextLength > 0 && this.txtTenTinhthanh.TextLength > 0)
				{
					if (!this.IsValidDataTP())
					{
						return;
					}
					new DmucDiachinh
					{
						MaDiachinh = Utility.sDbnull(this.txtMaTinhThanh.Text.Trim(), ""),
						TenDiachinh = Utility.sDbnull(this.txtTenTinhthanh.Text.Trim(), ""),
						LoaiDiachinh = new byte?(0),
						MaCha = "",
						SttHthi = new short?(0),
						MotaThem = Utility.sDbnull(this.txtMoTaTinhThanh.Text.Trim(), ""),
						IsNew = true
					}.Save();
					Utility.SetMsg(this.lblMsgTP, "Thêm thành công TP", true);
				}
				else if (sqlQuery.GetRecordCount() > 0)
				{
					if (!this.IsValidDataTP())
					{
						return;
					}
					SqlQuery sqlQuery2 = new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(Utility.sDbnull(this.txtTenTinhthanh.Text.Trim(), "")).Set(DmucDiachinh.Columns.MotaThem).EqualTo(Utility.sDbnull(this.txtMoTaTinhThanh.Text.Trim(), "")).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaTinhThanh.Text.Trim(), ""));
					sqlQuery2.Execute();
					Utility.SetMsg(this.lblMsgTP, "Cập nhật thành công TP", true);
				}
				SqlQuery sqlQuery3 = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaQuanHuyen.Text.Trim(), ""));
				if (sqlQuery3.GetRecordCount() <= 0 && this.txtMaQuanHuyen.TextLength > 0 && this.txtTenQuanHuyen.TextLength > 0)
				{
					if (!this.IsValidDataQH())
					{
						return;
					}
					new DmucDiachinh
					{
						MaDiachinh = Utility.sDbnull(this.txtMaQuanHuyen.Text.Trim(), ""),
						TenDiachinh = Utility.sDbnull(this.txtTenQuanHuyen.Text.Trim(), ""),
						LoaiDiachinh = new byte?(1),
						MaCha = Utility.sDbnull(this.txtMaTinhThanh.Text.Trim(), ""),
						SttHthi = new short?(0),
						MotaThem = Utility.sDbnull(this.txtMoTaQuanHuyen.Text.Trim(), ""),
						IsNew = true
					}.Save();
					Utility.SetMsg(this.lblMsgQH, "Thêm thành công Quận/Huyện", true);
				}
				else if (sqlQuery3.GetRecordCount() > 0)
				{
					if (!this.IsValidDataQH())
					{
						return;
					}
					SqlQuery sqlQuery4 = new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(Utility.sDbnull(this.txtTenQuanHuyen.Text.Trim(), "")).Set(DmucDiachinh.Columns.MotaThem).EqualTo(Utility.sDbnull(this.txtMoTaQuanHuyen.Text.Trim(), "")).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaQuanHuyen.Text.Trim(), ""));
					sqlQuery4.Execute();
					Utility.SetMsg(this.lblMsgQH, "Cập nhật thành công Quận/Huyện", true);
				}
				SqlQuery sqlQuery5 = new Select().From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaXaPhuong.Text.Trim(), ""));
				if (sqlQuery5.GetRecordCount() <= 0 && this.txtMaXaPhuong.TextLength > 0 && this.txtTenXaPhuong.TextLength > 0)
				{
					if (!this.IsValidDataXP())
					{
						return;
					}
					new DmucDiachinh
					{
						MaDiachinh = Utility.sDbnull(this.txtMaXaPhuong.Text.Trim(), ""),
						TenDiachinh = Utility.sDbnull(this.txtTenXaPhuong.Text.Trim(), ""),
						LoaiDiachinh = new byte?(2),
						MaCha = Utility.sDbnull(this.txtMaQuanHuyen.Text.Trim(), ""),
						SttHthi = new short?(0),
						MotaThem = Utility.sDbnull(this.txtMoTaXaPhuong.Text.Trim(), ""),
						IsNew = true
					}.Save();
					Utility.SetMsg(this.lblMsgXP, "Thêm thành công Xã/Phường", true);
				}
				else if (sqlQuery5.GetRecordCount() > 0)
				{
					if (!this.IsValidDataXP())
					{
						return;
					}
					SqlQuery sqlQuery6 = new Update(DmucDiachinh.Schema).Set(DmucDiachinh.Columns.TenDiachinh).EqualTo(Utility.sDbnull(this.txtTenXaPhuong.Text.Trim(), "")).Set(DmucDiachinh.Columns.MotaThem).EqualTo(Utility.sDbnull(this.txtMoTaXaPhuong.Text.Trim(), "")).Where(DmucDiachinh.Columns.MaDiachinh).IsEqualTo(Utility.sDbnull(this.txtMaXaPhuong.Text.Trim(), ""));
					sqlQuery6.Execute();
					Utility.SetMsg(this.lblMsgXP, "Cập nhật thành công Xã/Phường", true);
				}
				this.m_blnHasChanged = true;
				this.LoadData();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0011534C File Offset: 0x0011354C
		private void txtMaTinhThanh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtMaTinhThanh.Text))
				{
					int length = this.dtTP.Select("ma_diachinh ='" + this.txtMaTinhThanh.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaTinhThanh.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaTinhThanh.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtTP.DefaultView.RowFilter = "1=1";
				this.dtTP.DefaultView.RowFilter = this.rowFilter;
				this.dtTP.AcceptChanges();
				this.grdTinhThanh.MoveFirst();
				Utility.SetMsg(this.lblMsgTP, (this.grdTinhThanh.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0011551C File Offset: 0x0011371C
		private void txtTenTinhthanh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtTenTinhthanh.Text))
				{
					int length = this.dtTP.Select("ten_diachinh ='" + this.txtTenTinhthanh.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenTinhthanh.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenTinhthanh.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtTP.DefaultView.RowFilter = "1=1";
				this.dtTP.DefaultView.RowFilter = this.rowFilter;
				this.dtTP.AcceptChanges();
				this.grdTinhThanh.MoveFirst();
				Utility.SetMsg(this.lblMsgTP, (this.grdTinhThanh.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x001156EC File Offset: 0x001138EC
		private void txtMaQuanHuyen_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtMaQuanHuyen.Text))
				{
					int length = this.dtQH.Select("ma_diachinh ='" + this.txtMaQuanHuyen.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaQuanHuyen.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaQuanHuyen.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtQH.DefaultView.RowFilter = "1=1";
				this.dtQH.DefaultView.RowFilter = this.rowFilter;
				this.dtQH.AcceptChanges();
				this.grdQuanHuyen.MoveFirst();
				Utility.SetMsg(this.lblMsgQH, (this.grdQuanHuyen.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x001158BC File Offset: 0x00113ABC
		private void txtTenQuanHuyen_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtTenQuanHuyen.Text))
				{
					int length = this.dtQH.Select("ten_diachinh ='" + this.txtTenQuanHuyen.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenQuanHuyen.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenQuanHuyen.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtQH.DefaultView.RowFilter = "1=1";
				this.dtQH.DefaultView.RowFilter = this.rowFilter;
				this.dtQH.AcceptChanges();
				this.grdQuanHuyen.MoveFirst();
				Utility.SetMsg(this.lblMsgQH, (this.grdQuanHuyen.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00115A8C File Offset: 0x00113C8C
		private void txtMaXaPhuong_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtMaXaPhuong.Text))
				{
					int length = this.dtXP.Select("ma_diachinh ='" + this.txtMaXaPhuong.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaXaPhuong.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ma_diachinh like '%" + this.txtMaXaPhuong.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtXP.DefaultView.RowFilter = "1=1";
				this.dtXP.DefaultView.RowFilter = this.rowFilter;
				this.dtXP.AcceptChanges();
				this.grdXaPhuong.MoveFirst();
				Utility.SetMsg(this.lblMsgXP, (this.grdXaPhuong.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00115C5C File Offset: 0x00113E5C
		private void txtTenXaPhuong_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.rowFilter = "1=1";
				if (!string.IsNullOrEmpty(this.txtTenXaPhuong.Text))
				{
					int length = this.dtXP.Select("ten_diachinh ='" + this.txtTenXaPhuong.Text.TrimStart(new char[0]).TrimEnd(new char[0]) + "'").GetLength(0);
					if (length > 0)
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenXaPhuong.Text.ToUpper().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
					else
					{
						this.rowFilter = "ten_diachinh like '%" + this.txtTenXaPhuong.Text.Trim().TrimStart(new char[0]).TrimEnd(new char[0]) + "%'";
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Lỗi trong quá trình lọc thông tin", argument);
				this.rowFilter = "1=2";
			}
			finally
			{
				this.dtXP.DefaultView.RowFilter = "1=1";
				this.dtXP.DefaultView.RowFilter = this.rowFilter;
				this.dtXP.AcceptChanges();
				this.grdXaPhuong.MoveFirst();
				Utility.SetMsg(this.lblMsgXP, (this.grdXaPhuong.GetDataRows().Length > 0) ? "Cập nhật" : "Thêm mới", true);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00115E2C File Offset: 0x0011402C
		private void grdTinhThanh_Leave(object sender, EventArgs e)
		{
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00115E2F File Offset: 0x0011402F
		private void grdTinhThanh_MouseClick(object sender, MouseEventArgs e)
		{
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00115E34 File Offset: 0x00114034
		private void grdTinhThanh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMaTinhThanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
				this.txtTenTinhthanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
				this.txtMoTaTinhThanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.MotaThem), "");
				this.txtMaQuanHuyen.Focus();
				this.txtMaTinhThanh.Enabled = false;
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00115EE4 File Offset: 0x001140E4
		private void txtMaTinhThanh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Down)
			{
				this.grdTinhThanh.Focus();
				this.grdTinhThanh.MoveFirst();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.txtTenTinhthanh.Focus();
			}
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00115F3C File Offset: 0x0011413C
		private void grdQuanHuyen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMaQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
				this.txtTenQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
				this.txtMoTaQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.MotaThem), "");
				this.txtMaQuanHuyen.Enabled = false;
				this.txtMaXaPhuong.Focus();
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00115FEC File Offset: 0x001141EC
		private void grdXaPhuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMaXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
				this.txtTenXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
				this.txtMoTaXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.MotaThem), "");
				this.cmdSave.Focus();
			}
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00116090 File Offset: 0x00114290
		private void txtMaQuanHuyen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Down)
			{
				this.grdQuanHuyen.Focus();
				this.grdQuanHuyen.MoveFirst();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.txtTenQuanHuyen.Focus();
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x001160E8 File Offset: 0x001142E8
		private void txtMaXaPhuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Down)
			{
				this.grdXaPhuong.Focus();
				this.grdXaPhuong.MoveFirst();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.txtTenXaPhuong.Focus();
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00116140 File Offset: 0x00114340
		private void txtTenTinhthanh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMoTaTinhThanh.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdTinhThanh.Focus();
				this.grdTinhThanh.MoveFirst();
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00116198 File Offset: 0x00114398
		private void txtMoTaTinhThanh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMaQuanHuyen.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdTinhThanh.Focus();
				this.grdTinhThanh.MoveFirst();
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x001161F0 File Offset: 0x001143F0
		private void txtTenQuanHuyen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMoTaQuanHuyen.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdQuanHuyen.Focus();
				this.grdQuanHuyen.MoveFirst();
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00116248 File Offset: 0x00114448
		private void txtMoTaQuanHuyen_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMaXaPhuong.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdQuanHuyen.Focus();
				this.grdQuanHuyen.MoveFirst();
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x001162A0 File Offset: 0x001144A0
		private void txtTenXaPhuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.txtMoTaXaPhuong.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdXaPhuong.Focus();
				this.grdXaPhuong.MoveFirst();
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x001162F8 File Offset: 0x001144F8
		private void txtMoTaXaPhuong_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.cmdSave.Focus();
			}
			if (e.KeyCode == Keys.Down)
			{
				this.grdXaPhuong.Focus();
				this.grdXaPhuong.MoveFirst();
			}
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00116350 File Offset: 0x00114550
		private void cmdClear_Click(object sender, EventArgs e)
		{
			this.txtMaTinhThanh.Clear();
			this.txtTenTinhthanh.Clear();
			this.txtMoTaTinhThanh.Clear();
			this.txtMaQuanHuyen.Clear();
			this.txtTenQuanHuyen.Clear();
			this.txtMoTaQuanHuyen.Clear();
			this.txtMaXaPhuong.Clear();
			this.txtTenXaPhuong.Clear();
			this.txtMoTaXaPhuong.Clear();
			this.txtMaTinhThanh.Enabled = true;
			this.txtMaQuanHuyen.Enabled = true;
			this.lblMessge.Text = "";
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x001163F5 File Offset: 0x001145F5
		private void grdXaPhuong_SelectionChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x001163F8 File Offset: 0x001145F8
		private void grdTinhThanh_DoubleClick(object sender, EventArgs e)
		{
			this.txtMaTinhThanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
			this.txtTenTinhthanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
			this.txtMoTaTinhThanh.Text = Utility.sDbnull(this.grdTinhThanh.GetValue(DmucDiachinh.Columns.MotaThem), "");
			this.txtMaQuanHuyen.Focus();
			this.txtMaTinhThanh.Enabled = false;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00116494 File Offset: 0x00114694
		private void grdQuanHuyen_DoubleClick(object sender, EventArgs e)
		{
			this.txtMaQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
			this.txtTenQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
			this.txtMoTaQuanHuyen.Text = Utility.sDbnull(this.grdQuanHuyen.GetValue(DmucDiachinh.Columns.MotaThem), "");
			this.txtMaQuanHuyen.Enabled = false;
			this.txtMaXaPhuong.Focus();
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00116530 File Offset: 0x00114730
		private void grdXaPhuong_DoubleClick(object sender, EventArgs e)
		{
			this.txtMaXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.MaDiachinh), "");
			this.txtTenXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.TenDiachinh), "");
			this.txtMoTaXaPhuong.Text = Utility.sDbnull(this.grdXaPhuong.GetValue(DmucDiachinh.Columns.MotaThem), "");
			this.cmdSave.Focus();
		}

		// Token: 0x04000F69 RID: 3945
		private readonly Logger log;

		// Token: 0x04000F6A RID: 3946
		private DataTable dtQH;

		// Token: 0x04000F6B RID: 3947
		private DataTable dtTP;

		// Token: 0x04000F6C RID: 3948
		private DataTable dtXP;

		// Token: 0x04000F6D RID: 3949
		private string rowFilter = "1=1";

		// Token: 0x04000F6E RID: 3950
		public bool m_blnHasChanged = false;
	}
}
