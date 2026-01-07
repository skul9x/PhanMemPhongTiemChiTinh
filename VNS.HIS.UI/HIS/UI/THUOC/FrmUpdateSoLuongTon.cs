using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Forms.DUOC;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000AE RID: 174
	public partial class FrmUpdateSoLuongTon : Form
	{
		// Token: 0x06000E2C RID: 3628 RVA: 0x001BFC18 File Offset: 0x001BDE18
		public FrmUpdateSoLuongTon()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.grdList.CurrentCellChanged += this.grdList_CurrentCellChanged;
			this.grdDieuchinh.UpdatingCell += this.grdDieuchinh_UpdatingCell;
			this.grdDieuchinh.SelectionChanged += this.grdDieuchinh_SelectionChanged;
			this.grdList.UpdatingCell += this.grdList_UpdatingCell;
			this.grdKho.UpdatingCell += this.grdKho_UpdatingCell;
			this.cmdUp.Click += this.cmdUp_Click;
			this.cmdDown.Click += this.cmdDown_Click;
			this.lnkNgayhethan.Click += this.lnkNgayhethan_Click;
			this.cmdSave.Click += this.cmdSave_Click;
			this.cmdCauHinh.Click += this.cmdCauHinh_Click;
			this.optFIFO.CheckedChanged += this._CheckedChanged;
			this.optLIFO.CheckedChanged += this._CheckedChanged;
			this.optUutien.CheckedChanged += this._CheckedChanged;
			this.optExpireDate.CheckedChanged += this._CheckedChanged;
			this.cmdRefresh.Click += this.cmdRefresh_Click;
			this.Cauhinh();
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x001BFDF0 File Offset: 0x001BDFF0
		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			try
			{
				this.LoadThuocTrongKho();
				this.pnlDieuchinh.Height = ((this.grdList.GetDataRows().Length > 0) ? 300 : 0);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x001BFE44 File Offset: 0x001BE044
		private void grdKho_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == TThuockho.Columns.ChophepKedon)
				{
					int value = Utility.Int32Dbnull(this.grdKho.CurrentRow.Cells[TThuockho.Columns.IdKho].Value);
					int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TThuockho.Columns.IdThuoc].Value);
					int value2 = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
					SPs.ThuocCapnhattrangthaikedon(new int?(value2), new int?(value), new byte?((byte)e.Value)).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x001BFF2C File Offset: 0x001BE12C
		private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key == TThuockho.Columns.ChophepKetutruc)
				{
					int num = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TThuockho.Columns.IdKho].Value);
					int num2 = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[TThuockho.Columns.IdThuoc].Value);
					new Update(TThuockho.Schema).Set(TThuockho.Columns.ChophepKetutruc).EqualTo(e.Value).Where(TThuockho.Columns.IdThuoc).IsEqualTo(num2).And(TThuockho.Columns.IdKho).IsEqualTo(num).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x001C0018 File Offset: 0x001BE218
		private void _CheckedChanged(object sender, EventArgs e)
		{
			if (this._hasLoaded)
			{
				try
				{
					string value = "STT";
					if (this.optFIFO.Checked)
					{
						value = "FIFO";
					}
					if (this.optLIFO.Checked)
					{
						value = "LIFO";
					}
					if (this.optExpireDate.Checked)
					{
						value = "EXP";
					}
					if (this.optUutien.Checked)
					{
						value = "STT";
					}
					THU_VIEN_CHUNG.Capnhatgiatrithamsohethong("THUOC_KIEUXUATTHUOC", value);
					this.ChangeOutType();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x001C00C8 File Offset: 0x001BE2C8
		private void SetOutType()
		{
			try
			{
				string text = THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_KIEUXUATTHUOC", "STT", true);
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "FIFO"))
					{
						if (!(text2 == "LIFO"))
						{
							if (!(text2 == "EXP"))
							{
								if (text2 == "STT")
								{
									this.optUutien.Checked = true;
								}
							}
							else
							{
								this.optExpireDate.Checked = true;
							}
						}
						else
						{
							this.optLIFO.Checked = true;
						}
					}
					else
					{
						this.optFIFO.Checked = true;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x001C017C File Offset: 0x001BE37C
		private void cmdCauHinh_Click(object sender, EventArgs e)
		{
			frm_Properties frm_Properties = new frm_Properties(PropertyLib._ThuocProperties);
			if (frm_Properties.ShowDialog() == DialogResult.OK)
			{
				this.Cauhinh();
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x001C01AC File Offset: 0x001BE3AC
		private void Cauhinh()
		{
			if (PropertyLib._ThuocProperties != null)
			{
				this.grdDieuchinh.RootTable.Columns[TThuockho.Columns.SoLuong].EditType = (PropertyLib._ThuocProperties.Chophepsuasoluong ? EditType.TextBox : EditType.NoEdit);
				this.grdDieuchinh.RootTable.Columns[TThuockho.Columns.GiaBan].EditType = (PropertyLib._ThuocProperties.Chophepsuagiaban ? EditType.TextBox : EditType.NoEdit);
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x001C022C File Offset: 0x001BE42C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in this._mDataFull.GetChanges().Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num = Utility.Int32Dbnull(dataRow[TThuockho.Columns.IdThuockho]);
					int num2 = Utility.Int32Dbnull(dataRow[TThuockho.Columns.SttBan]);
					int num3 = Utility.Int32Dbnull(dataRow[TThuockho.Columns.SoLuong]);
					decimal num4 = Utility.DecimaltoDbnull(dataRow[TThuockho.Columns.GiaBan]);
					new Update(TThuockho.Schema).Set(TThuockho.Columns.SttBan).EqualTo(num2).Set(TThuockho.Columns.SoLuong).EqualTo(num3).Set(TThuockho.Columns.GiaBan).EqualTo(num4).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num).Execute();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x001C0380 File Offset: 0x001BE580
		private void grdDieuchinh_SelectionChanged(object sender, EventArgs e)
		{
			if (!Utility.isValidGrid(this.grdDieuchinh))
			{
				this.cmdUp.Enabled = false;
				this.cmdDown.Enabled = false;
			}
			else
			{
				bool enabled = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position < this.grdDieuchinh.RowCount - 1;
				bool enabled2 = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position > 0;
				this.cmdUp.Enabled = enabled2;
				this.cmdDown.Enabled = enabled;
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x001C042C File Offset: 0x001BE62C
		private void lnkNgayhethan_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x001C0430 File Offset: 0x001BE630
		private void cmdDown_Click(object sender, EventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
				this.grdDieuchinh.MoveNext();
				int num2 = this.grdDieuchinh.CurrentRow.Position + 1;
				if (this.chkAutoupdate.Checked)
				{
					new Update(TThuockho.Schema).Set(TThuockho.Columns.SttBan).EqualTo(num2).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num).Execute();
				}
				this.updateData(num.ToString(), num2);
				bool enabled = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position < this.grdDieuchinh.RowCount - 1;
				bool enabled2 = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position > 0;
				this.cmdUp.Enabled = enabled2;
				this.cmdDown.Enabled = enabled;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x001C057C File Offset: 0x001BE77C
		private void updateData(string idthuockho, int SttBan)
		{
			try
			{
				DataRow[] array = this._mDataFull.Select(TThuockho.Columns.IdThuockho + "=" + idthuockho);
				if (array.Length > 0)
				{
					array[0][TThuockho.Columns.SttBan] = SttBan;
				}
				this._mDataFull.AcceptChanges();
			}
			catch
			{
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x001C05F0 File Offset: 0x001BE7F0
		private void cmdUp_Click(object sender, EventArgs e)
		{
			try
			{
				int num = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
				this.grdDieuchinh.MovePrevious();
				int num2 = this.grdDieuchinh.CurrentRow.Position + 1;
				if (this.chkAutoupdate.Checked)
				{
					new Update(TThuockho.Schema).Set(TThuockho.Columns.SttBan).EqualTo(num2).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num).Execute();
				}
				this.updateData(num.ToString(), num2);
				bool enabled = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position < this.grdDieuchinh.RowCount - 1;
				bool enabled2 = this.grdDieuchinh.RowCount > 0 && this.grdDieuchinh.CurrentRow.Position > 0;
				this.cmdUp.Enabled = enabled2;
				this.cmdDown.Enabled = enabled;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x001C073C File Offset: 0x001BE93C
		private void grdDieuchinh_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			try
			{
				if (e.Column.Key.ToUpper() == TThuockho.Columns.SttBan.ToUpper())
				{
					int num = Utility.Int32Dbnull(e.Value);
					int num2 = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
					if (this.chkAutoupdate.Checked)
					{
						new Update(TThuockho.Schema).Set(TThuockho.Columns.SttBan).EqualTo(num).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num2).Execute();
					}
					this._mDataFull.AcceptChanges();
					this.grdDieuchinh.Refetch();
					Utility.GotoNewRowJanus(this.grdDieuchinh, TThuockho.Columns.IdThuockho, num2.ToString());
				}
				if (e.Column.Key.ToUpper() == TThuockho.Columns.SoLuong.ToUpper())
				{
					if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn sửa số lượng tồn kho?", "Cảnh báo", true))
					{
						e.Cancel = true;
						return;
					}
					int num3 = Utility.Int32Dbnull(e.Value);
					int num2 = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
					string text = Utility.sDbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TenThuoc].Value);
					if (this.chkAutoupdate.Checked)
					{
						new Update(TThuockho.Schema).Set(TThuockho.Columns.SoLuong).EqualTo(num3).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num2).Execute();
					}
					this._mDataFull.AcceptChanges();
					this.grdDieuchinh.Refetch();
					Utility.GotoNewRowJanus(this.grdDieuchinh, TThuockho.Columns.IdThuockho, num2.ToString());
					THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa số lượng tồn của thuốc: {0} thành số lượng là {1} tại kho {2} bởi {3}", new object[]
					{
						text,
						num3,
						this.txtkho.Text,
						globalVariables.UserName
					}), action.Update, "UI");
				}
				if (e.Column.Key.ToUpper() == TThuockho.Columns.GiaBan.ToUpper())
				{
					decimal num4 = Utility.DecimaltoDbnull(e.Value);
					int num2 = Utility.Int32Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value);
					string text = Utility.sDbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TenThuoc].Value);
					if (this.chkAutoupdate.Checked)
					{
						new Update(TThuockho.Schema).Set(TThuockho.Columns.GiaBan).EqualTo(num4).Where(TThuockho.Columns.IdThuockho).IsEqualTo(num2).Execute();
					}
					this._mDataFull.AcceptChanges();
					this.grdDieuchinh.Refetch();
					Utility.GotoNewRowJanus(this.grdDieuchinh, TThuockho.Columns.IdThuockho, num2.ToString());
					THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa giá bán của thuốc: {0} thành giá bán là {1} tại kho {2} bởi {3}", new object[]
					{
						text,
						num4,
						this.txtkho.Text,
						globalVariables.UserName
					}), action.Update, "UI");
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x001C0B38 File Offset: 0x001BED38
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					this.pnlDieuchinh.Height = 0;
					this._mDtkho.Rows.Clear();
				}
				else
				{
					this.pnlDieuchinh.Height = 300;
					object valueOfGridCell = Utility.getValueOfGridCell(this.grdList, TThuockho.Columns.IdThuoc);
					if (valueOfGridCell != null)
					{
						this._mDtkho = SPs.ThuocKhochuathuoc(new int?(Utility.Int32Dbnull(valueOfGridCell, 0)), this._kieuThuocvattu, new short?(globalVariables.gv_intIDNhanvien)).GetDataSet().Tables[0];
						Utility.SetDataSourceForDataGridEx(this.grdKho, this._mDtkho, true, true, "1=1", TDmucKho.Columns.TenKho);
						this._mDataFull.DefaultView.RowFilter = TThuockho.Columns.IdThuoc + "=" + valueOfGridCell.ToString();
					}
					else
					{
						this._mDtkho.Rows.Clear();
						this._mDataFull.DefaultView.RowFilter = "1=2";
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x001C0C7C File Offset: 0x001BEE7C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x001C0C88 File Offset: 0x001BEE88
		private void CauHinh()
		{
			try
			{
				this.cmdCauHinh.Visible = globalVariables.IsAdmin;
				this.grdList.RootTable.Columns[TThuockho.Columns.SoLuong].Selectable = (this.HisDuocProperties.ChoPhepSuaSLuongTon || globalVariables.IsAdmin);
				if (PropertyLib._HisDuocProperties.KieuThuocVattu == "VT")
				{
					this.grdList.RootTable.Columns[TThuockho.Columns.NgayHethan].Selectable = true;
					this.grdList.RootTable.Columns[TThuockho.Columns.GiaNhap].Selectable = true;
					this.grdList.RootTable.Columns[TThuockho.Columns.GiaBan].Selectable = true;
				}
				this.cmdSave.Visible = (this.HisDuocProperties.ChoPhepSuaSLuongTon || globalVariables.IsAdmin);
				this.timer1.Enabled = (this.HisDuocProperties.Tudonglaysolieu > 0U);
				this.timer1.Interval = Convert.ToInt32(this.HisDuocProperties.Tudonglaysolieu * 1000U);
				this.timer1.Start();
			}
			catch
			{
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x001C0DF0 File Offset: 0x001BEFF0
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				this.LoadThuocTrongKho();
				this.pnlDieuchinh.Height = ((this.grdList.GetDataRows().Length > 0) ? 300 : 0);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x001C0E44 File Offset: 0x001BF044
		private void frm_UpdateSoLuongTon_Load(object sender, EventArgs e)
		{
			this.txtkho.Init(CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA(), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.SetOutType();
			this.LoadThuocTrongKho();
			this.CauHinh();
			this._hasLoaded = true;
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x001C0EAC File Offset: 0x001BF0AC
		private void LoadThuocTrongKho()
		{
			TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtkho.MyID, -1));
			if (tdmucKho != null)
			{
				this._kieuThuocvattu = tdmucKho.KhoThuocVt;
				if (this._kieuThuocvattu != "THUOC" || this._kieuThuocvattu != "VT")
				{
					this._kieuThuocvattu = "ALL";
				}
				DataSet dataSet = SPs.ThuocLaythongtinthuoctontrongkhoTheokho(new int?(Utility.Int32Dbnull(this.txtkho.MyID, -1))).GetDataSet();
				this._mDtKhothuoc = dataSet.Tables[0];
				this._mDataFull = dataSet.Tables[1];
				Utility.SetDataSourceForDataGridEx(this.grdList, this._mDtKhothuoc, true, true, "1=1", "TEN_THUOC");
				string sttBan = TThuockho.Columns.SttBan;
				Utility.SetDataSourceForDataGridEx(this.grdDieuchinh, this._mDataFull, true, true, "1=2", this.getOrderOut());
				if (this.grdList.GetDataRows().Length > 0)
				{
					this.grdList.MoveFirst();
					this.grdList_CurrentCellChanged(this.grdList, new EventArgs());
				}
			}
			else
			{
				this._mDtKhothuoc.Rows.Clear();
				this._mDataFull.Rows.Clear();
				this._mDtkho.Rows.Clear();
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x001C1024 File Offset: 0x001BF224
		private string getOrderOut()
		{
			string result = TThuockho.Columns.SttBan + " ," + TThuockho.Columns.NgayHethan;
			if (this.optFIFO.Checked)
			{
				result = TThuockho.Columns.NgayNhap + " ," + TThuockho.Columns.NgayHethan;
			}
			if (this.optLIFO.Checked)
			{
				result = TThuockho.Columns.NgayNhap + " desc," + TThuockho.Columns.NgayHethan;
			}
			if (this.optExpireDate.Checked)
			{
				result = TThuockho.Columns.NgayHethan + " ," + TThuockho.Columns.NgayNhap;
			}
			if (this.optUutien.Checked)
			{
				result = TThuockho.Columns.SttBan + " ," + TThuockho.Columns.NgayHethan;
			}
			return result;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x001C10E8 File Offset: 0x001BF2E8
		private void ChangeOutType()
		{
			this._mDataFull.DefaultView.Sort = this.getOrderOut();
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x001C1102 File Offset: 0x001BF302
		private void grdList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x001C1108 File Offset: 0x001BF308
		private void frm_UpdateSoLuongTon_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			else if (e.KeyCode != Keys.F5)
			{
				if (e.KeyCode == Keys.S && e.Control)
				{
					this.cmdSave.PerformClick();
				}
				else if (e.Shift && e.Control && e.Alt && e.KeyCode == Keys.U)
				{
					if (this.grdDieuchinh.RootTable.Columns["so_luong"].EditType != EditType.TextBox)
					{
						this.grdDieuchinh.RootTable.Columns["so_luong"].EditType = EditType.TextBox;
					}
					else
					{
						this.grdDieuchinh.RootTable.Columns["so_luong"].EditType = EditType.NoEdit;
					}
				}
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x001C1218 File Offset: 0x001BF418
		private void timer1_Tick(object sender, EventArgs e)
		{
			try
			{
				if (this.HisDuocProperties.Tudonglaysolieu > 0U && !this.chkTamdung.Checked)
				{
					this.LoadThuocTrongKho();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x001C1268 File Offset: 0x001BF468
		private void grdDieuchinh_CurrentCellChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x001C126C File Offset: 0x001BF46C
		private void cmdInTonKho_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = BAOCAO_THUOC.ThuocBaocaoInTonKhoThuoc(Utility.Int32Dbnull(this.txtkho.MyID), new int?(Utility.Int32Dbnull(-1)), Utility.Int32Dbnull(-1), new short?(-1), this.KIEU_THUOC_VT);
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					Utility.AddColumToDataTable(ref dataTable, "STT", typeof(int));
					int num = 1;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["STT"] = num;
						num++;
					}
					dataTable.AcceptChanges();
					Utility.UpdateLogotoDatatable(ref dataTable);
					Utility.InsertThanhphanKiemKe(ref dataTable, Utility.Int32Dbnull(this.txtkho.MyID, -1), "KIEMKE");
					string pVal = string.Format("Thuộc kho :{0}", string.IsNullOrEmpty(this.txtkho.MyText));
					THU_VIEN_CHUNG.CreateXML(dataTable, "thuoc_baocaothuocton_theokho.xml");
					string text = globalVariables.gv_strTenNhanvien;
					string pVal2 = "";
					string path = "";
					string text2 = "thuoc_baocao_intonkhothuoc";
					ReportDocument report = Utility.GetReport(text2, ref pVal2, ref path);
					if (report != null)
					{
						if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
						{
							text = globalVariables.UserName;
						}
						frmPrintPreview frmPrintPreview = new frmPrintPreview("BÁO CÁO THUỐC TỒN KHO", report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = text2;
						Utility.SetParameterValue(report, "ReportCondition", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "ReportTitle", pVal2);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtNgayInPhieu.Value));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "ngay_in", this.dtNgayInPhieu.Value.ToString("dd/MM/yyyy"));
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x001C1578 File Offset: 0x001BF778
		private void cmdUpdateIdThuocKho_Click(object sender, EventArgs e)
		{
			new FrmUpdateByIdThuocKho
			{
				IdThuockho = Utility.Int64Dbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.IdThuockho].Value, -1),
				Ngayhethan = Convert.ToDateTime(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.NgayHethan].Value),
				Ngaynhap = Convert.ToDateTime(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.NgayNhap].Value),
				Gianhap = Utility.DecimaltoDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.GiaNhap].Value, 0),
				Giadv = Utility.DecimaltoDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.GiaBan].Value, 0),
				Giabhyt = Utility.DecimaltoDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0),
				Solo = Utility.sDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.SoLo].Value, ""),
				IdThuoc = Utility.Int32Dbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.IdThuoc].Value, -1),
				phuthu_dt = Utility.DecimaltoDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.PhuthuDungtuyen].Value, 0),
				phuthu_tt = Utility.DecimaltoDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.PhuthuTraituyen].Value, 0),
				TenThuoc = Utility.sDbnull(this.grdList.CurrentRow.Cells[DmucThuoc.Columns.TenThuoc].Value, ""),
				sodangky = Utility.sDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.SoDky].Value, ""),
				stt_thau = Utility.sDbnull(this.grdDieuchinh.CurrentRow.Cells[TThuockho.Columns.SoQdinhthau].Value, "")
			}.ShowDialog();
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x001C17F3 File Offset: 0x001BF9F3
		private void txtkho__OnSelectionChanged()
		{
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x001C17F8 File Offset: 0x001BF9F8
		private void grdList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					int id_ThuocKho = -1;
					int id_kho = Utility.Int32Dbnull(this.grdList.GetValue(TThuockho.Columns.IdKho));
					int id_thuoc = Utility.Int32Dbnull(this.grdList.GetValue(TThuockho.Columns.IdThuoc));
					new frm_ThuocChoXacNhan
					{
						id_ThuocKho = id_ThuocKho,
						id_kho = id_kho,
						id_thuoc = id_thuoc
					}.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x04001836 RID: 6198
		private DataTable _mDtKhothuoc = new DataTable();

		// Token: 0x04001837 RID: 6199
		private DataTable _mDataFull = new DataTable();

		// Token: 0x04001838 RID: 6200
		private DataTable _mDtkho = new DataTable();

		// Token: 0x04001839 RID: 6201
		private HisDuocProperties HisDuocProperties;

		// Token: 0x0400183A RID: 6202
		private bool _hasLoaded = false;

		// Token: 0x0400183B RID: 6203
		private string _kieuThuocvattu = "THUOC";

		// Token: 0x0400183C RID: 6204
		private string KIEU_THUOC_VT = "THUOC";
	}
}
