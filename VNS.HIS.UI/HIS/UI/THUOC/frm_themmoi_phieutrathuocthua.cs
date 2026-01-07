using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000B0 RID: 176
	public partial class frm_themmoi_phieutrathuocthua : Form
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000E6A RID: 3690 RVA: 0x001C6E28 File Offset: 0x001C5028
		// (remove) Token: 0x06000E6B RID: 3691 RVA: 0x001C6E64 File Offset: 0x001C5064
		public event frm_themmoi_phieutrathuocthua.OnInsertCompleted _OnInsertCompleted;

		// Token: 0x06000E6C RID: 3692 RVA: 0x001C6EA0 File Offset: 0x001C50A0
		public frm_themmoi_phieutrathuocthua(string kieu_thuoc_vt)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtpInputDate.Value = globalVariables.SysDate;
			this.kieu_thuoc_vt = kieu_thuoc_vt;
			this.InitEvents();
			this.CauHinh();
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x001C6F38 File Offset: 0x001C5138
		private void InitEvents()
		{
			base.Load += this.frm_themmoi_phieutrathuocthua_Load;
			base.KeyDown += this.frm_themmoi_phieutrathuocthua_KeyDown;
			this.cmdCheck.Click += this.cmdCheck_Click;
			this.cmdAccept.Click += this.cmdAccept_Click;
			this.mnuViewDetail.CheckedChanged += this.mnuViewDetail_CheckedChanged;
			this.cmdSave.Click += this.cmdSave_Click;
			this.grdPres.RowCheckStateChanged += this.grdPres_RowCheckStateChanged;
			this.grdPres.ColumnHeaderClick += this.grdPres_ColumnHeaderClick;
			this.grdChitiet.RowCheckStateChanged += this.grdChitiet_RowCheckStateChanged;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdConfig.Click += this.cmdConfig_Click;
			this.chkInngaysaukhiluu.CheckedChanged += this.chkInngaysaukhiluu_CheckedChanged;
			this.mnuTonghoplai.Click += this.mnuTonghoplai_Click;
			this.lnkTonghoplai.Click += this.lnkTonghoplai_Click;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x001C70A4 File Offset: 0x001C52A4
		private void lnkTonghoplai_Click(object sender, EventArgs e)
		{
			this.GetData(1);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x001C70AF File Offset: 0x001C52AF
		private void mnuTonghoplai_Click(object sender, EventArgs e)
		{
			this.GetData(1);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x001C70BA File Offset: 0x001C52BA
		private void chkInngaysaukhiluu_CheckedChanged(object sender, EventArgs e)
		{
			PropertyLib._TrathuocthuaProperties.Insaukhiluu = this.chkInngaysaukhiluu.Checked;
			PropertyLib.SaveProperty(PropertyLib._TrathuocthuaProperties);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x001C70E0 File Offset: 0x001C52E0
		private void cmdConfig_Click(object sender, EventArgs e)
		{
			try
			{
				frm_Properties frm_Properties = new frm_Properties(PropertyLib._TrathuocthuaProperties);
				frm_Properties.ShowDialog();
				this.CauHinh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x001C7124 File Offset: 0x001C5324
		private void CauHinh()
		{
			this.chkInngaysaukhiluu.Checked = PropertyLib._TrathuocthuaProperties.Insaukhiluu;
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x001C7140 File Offset: 0x001C5340
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			TPhieutrathuocthua tphieutrathuocthua = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(this.idPhieutra);
			if (tphieutrathuocthua != null)
			{
				thuoc_baocao.InPhieutrathuocthua(tphieutrathuocthua, "PHIẾU TRẢ THUỐC THỪA", globalVariables.SysDate);
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x001C7175 File Offset: 0x001C5375
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x001C717F File Offset: 0x001C537F
		private void grdChitiet_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			this.ModifyCommands();
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x001C718C File Offset: 0x001C538C
		private void grdPres_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				this.grdPres.RowCheckStateChanged -= this.grdPres_RowCheckStateChanged;
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetDataRows())
				{
					gridEXRow.BeginEdit();
					if (Utility.Int32Dbnull(gridEXRow.Cells[TPhieuCapphatChitiet.Columns.IdThuoc].Value, -1) == Utility.Int32Dbnull(this.grdPres.GetValue(TPhieuCapphatChitiet.Columns.IdThuoc)))
					{
						if (Utility.Int32Dbnull(gridEXRow.Cells[TPhieuCapphatChitiet.Columns.TrangthaiTralai].Value, 0) == 0)
						{
							gridEXRow.CheckState = gridEXRow.CheckState;
						}
						else
						{
							gridEXRow.IsChecked = false;
						}
					}
					gridEXRow.EndEdit();
				}
				this.grdPres.RowCheckStateChanged += this.grdPres_RowCheckStateChanged;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình xử lý thông tin");
			}
			finally
			{
				this.ModifyCommands();
			}
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x001C72E0 File Offset: 0x001C54E0
		private void grdPres_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
		{
			try
			{
				bool flag = false;
				foreach (GridEXRow gridEXRow in this.grdChitiet.GetDataRows())
				{
					gridEXRow.BeginEdit();
					if (Utility.Int32Dbnull(gridEXRow.Cells[TPhieuCapphatChitiet.Columns.IdThuoc].Value, -1) == Utility.Int32Dbnull(this.grdPres.GetValue(TPhieuCapphatChitiet.Columns.IdThuoc)))
					{
						if (Utility.Int32Dbnull(gridEXRow.Cells[TPhieuCapphatChitiet.Columns.TrangthaiTralai].Value, 0) == 0)
						{
							gridEXRow.CheckState = e.CheckState;
						}
						else
						{
							flag = true;
							gridEXRow.IsChecked = false;
						}
					}
					gridEXRow.EndEdit();
				}
				if (flag && this.m_enAction == action.Insert)
				{
					Utility.ShowMsg("Chú ý: Hệ thống phát hiện một số chi tiết thuốc đã được tổng hợp trả lại nên không được tổng hợp vào phiếu trả thuốc thừa đang tạo. Bạn có thể nháy chuột phải chọn mục xem chi tiết để kiểm tra lại");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommands();
			}
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x001C7434 File Offset: 0x001C5634
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				List<long> details = this.getDetails();
				TPhieutrathuocthua phieu = this.getPhieu();
				if (this.m_enAction == action.Insert)
				{
					ActionResult actionResult = new Trathuocthua().ThemPhieutrathuocthua(phieu, details);
					if (actionResult == ActionResult.Success)
					{
						this.idPhieutra = phieu.Id;
						this.cmdPrint.Enabled = true;
						this.ProcessDataInsert(phieu);
						if (this._OnInsertCompleted != null)
						{
							this._OnInsertCompleted(this.idPhieutra);
						}
						this.cmdPrint.Focus();
						if (this.chkInngaysaukhiluu.Checked)
						{
							this.cmdPrint_Click(this.cmdPrint, e);
						}
					}
				}
				else
				{
					ActionResult actionResult = new Trathuocthua().CappnhatPhieuTrathuocthua(phieu, details);
				}
				if (PropertyLib._TrathuocthuaProperties.ThoatsaukhiLuu == 0)
				{
					this.m_enAction = action.Update;
				}
				else if (PropertyLib._TrathuocthuaProperties.ThoatsaukhiLuu == 1)
				{
					base.Close();
				}
				else
				{
					this.m_enAction = action.Insert;
					this.idPhieutra = -1L;
				}
				this.lnkTonghoplai.Visible = (this.m_enAction == action.Update);
				this.cmdAccept.ContextMenuStrip = ((this.m_enAction == action.Update) ? this.contextMenuStrip2 : null);
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x001C7590 File Offset: 0x001C5790
		private void ProcessDataInsert(TPhieutrathuocthua _item)
		{
			DataRow dataRow = this.m_dtData.NewRow();
			dataRow[TPhieutrathuocthua.Columns.NgayLapphieu] = _item.NgayLapphieu;
			dataRow[TPhieutrathuocthua.Columns.Id] = _item.Id;
			dataRow[TPhieutrathuocthua.Columns.IdKhonhan] = _item.IdKhonhan;
			dataRow[TPhieutrathuocthua.Columns.IdKhoatra] = _item.IdKhoatra;
			dataRow[TPhieutrathuocthua.Columns.NguoiLapphieu] = _item.NguoiLapphieu;
			dataRow[TPhieutrathuocthua.Columns.TrangThai] = _item.TrangThai;
			dataRow[TPhieutrathuocthua.Columns.NguoiTao] = _item.NguoiTao;
			dataRow[TPhieutrathuocthua.Columns.NgayTao] = _item.NgayTao;
			if (this.m_enAction == action.Update)
			{
				dataRow[TPhieutrathuocthua.Columns.NguoiSua] = _item.NguoiSua;
				dataRow[TPhieutrathuocthua.Columns.NgaySua] = _item.NgaySua;
			}
			dataRow["ten_khoanoitru"] = this.txtKhoanoitru.Text;
			dataRow["ten_kho"] = this.txtKhothuoc.Text;
			dataRow["ten_khoanoitru"] = this.txtKhoanoitru.Text;
			dataRow["sngay_lapphieu"] = _item.NgayLapphieu.ToString("dd/MM/yyyy");
			dataRow["sngay_tra"] = "";
			this.m_dtData.Rows.InsertAt(dataRow, 0);
			this.m_dtData.AcceptChanges();
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x001C772C File Offset: 0x001C592C
		private bool IsValidData()
		{
			bool result;
			try
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "", true);
				if (this.grdChitiet.GetCheckedRows().Length <= 0)
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn cần chọn ít nhất một thuốc để trả lại", true);
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1) == -1)
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn khoa nội trú", true);
					this.txtKhoanoitru.Focus();
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtNhanvien.MyID, -1) == -1)
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn người lập phiếu", true);
					this.txtNhanvien.Focus();
					result = false;
				}
				else if (Utility.Int32Dbnull(this.txtKhothuoc.MyID, -1) == -1)
				{
					Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn kho nhận lại thuốc thừa", true);
					this.txtKhothuoc.Focus();
					result = false;
				}
				else
				{
					result = true;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi kiểm tra sự hợp lệ của dữ liệu trươc khi " + ((this.m_enAction == action.Insert) ? "thêm mới" : "cập nhật"), ex);
				result = false;
			}
			return result;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x001C78E4 File Offset: 0x001C5AE4
		private TPhieutrathuocthua getPhieu()
		{
			this._item = new TPhieutrathuocthua();
			if (this.m_enAction == action.Update)
			{
				this._item = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(this.idPhieutra);
			}
			this._item.MaPhieu = "";
			this._item.NgayLapphieu = this.dtpInputDate.Value;
			this._item.NguoiLapphieu = Utility.Int16Dbnull(this.txtNhanvien.MyID, -1);
			this._item.IdKhoatra = Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1);
			this._item.IdKhonhan = Utility.Int16Dbnull(this.txtKhothuoc.MyID, -1);
			if (this.m_enAction == action.Insert)
			{
				this._item.KieuThuocVt = this.kieu_thuoc_vt;
				this._item.TrangThai = 0;
				this._item.NguoiTao = globalVariables.UserName;
				this._item.NgayTao = globalVariables.SysDate;
			}
			else
			{
				this._item.NguoiSua = globalVariables.UserName;
				this._item.NgaySua = new DateTime?(globalVariables.SysDate);
			}
			return this._item;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x001C7A34 File Offset: 0x001C5C34
		private List<long> getDetails()
		{
			List<long> list = new List<long>();
			foreach (GridEXRow gridEXRow in this.grdChitiet.GetCheckedRows())
			{
				long item = Utility.Int64Dbnull(gridEXRow.Cells[TPhieuCapphatChitiet.Columns.IdChitiet].Value, -1);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x001C7AA8 File Offset: 0x001C5CA8
		private void mnuViewDetail_CheckedChanged(object sender, EventArgs e)
		{
			if (this.mnuViewDetail.Checked)
			{
				this.grdChitiet.BringToFront();
			}
			else
			{
				this.grdChitiet.SendToBack();
			}
			Application.DoEvents();
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x001C7AE8 File Offset: 0x001C5CE8
		private void cmdAccept_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "", true);
			if (Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1) == -1)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn khoa nội trú", true);
				this.txtKhoanoitru.Focus();
			}
			else if (Utility.Int32Dbnull(this.txtNhanvien.MyID, -1) == -1)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn người lập phiếu", true);
				this.txtNhanvien.Focus();
			}
			else if (Utility.Int32Dbnull(this.txtKhothuoc.MyID, -1) == -1)
			{
				Utility.SetMsg(this.uiStatusBar2.Panels["Msg"], "Bạn phải chọn kho nhận lại thuốc thừa", true);
				this.txtKhothuoc.Focus();
			}
			else
			{
				this.SetStatus();
			}
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x001C7C14 File Offset: 0x001C5E14
		private void SetStatus()
		{
			if (this.m_enAction == action.Insert)
			{
				string text = this.cmdAccept.Tag.ToString();
				if (text != null)
				{
					if (!(text == "0"))
					{
						if (text == "1")
						{
							this.EnabledControls(true);
						}
					}
					else
					{
						this.EnabledControls(false);
						this.SearchData();
					}
				}
			}
			else if (this._item != null)
			{
				if (!this.firstLoad && ((int)this._item.IdKhoatra != Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1) || (int)this._item.IdKhonhan != Utility.Int32Dbnull(this.txtKhothuoc.MyID, -1)))
				{
					if (Utility.AcceptQuestion("Bạn đang thay đổi khoa nội trú(hoặc kho nhận). Hệ thống sẽ lấy lại dữ liệu thuốc thừa theo sự thay đổi này.\nBạn đã chắc chắn?", "Xác nhận chọn lại", true))
					{
						return;
					}
					this.SearchData();
				}
				else
				{
					this.GetData(0);
				}
				this.firstLoad = true;
			}
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x001C7D28 File Offset: 0x001C5F28
		private void GetData(byte tonghoplai)
		{
			DataSet dataSet = DuocNoitru.ThuocNoitruLayChitietPhieutrathuocthua((int)this.idPhieutra, tonghoplai);
			Utility.SetDataSourceForDataGridEx(this.grdPres, dataSet.Tables[0], false, true, "1=1", "");
			Utility.SetDataSourceForDataGridEx(this.grdChitiet, dataSet.Tables[1], false, true, "1=1", "");
			foreach (GridEXRow gridEXRow in this.grdChitiet.GetDataRows())
			{
				gridEXRow.BeginEdit();
				gridEXRow.IsChecked = (Utility.Int32Dbnull(gridEXRow.Cells["_checked"].Value, 0) == 1);
				gridEXRow.EndEdit();
			}
			this.dtpInputDate.Value = this._item.NgayLapphieu;
			this.txtNhanvien.SetId(Utility.Int16Dbnull(this._item.NguoiLapphieu, -1));
			this.txtKhoanoitru.SetId(Utility.Int16Dbnull(this._item.IdKhoatra, -1));
			this.txtKhothuoc.SetId(Utility.Int16Dbnull(this._item.IdKhonhan, -1));
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x001C7E88 File Offset: 0x001C6088
		private void EnabledControls(bool visible)
		{
			this.dtpInputDate.Enabled = visible;
			this.txtNhanvien.Enabled = visible;
			this.txtKhoanoitru.Enabled = visible;
			this.txtKhothuoc.Enabled = visible;
			this.grpAct.Enabled = !visible;
			if (this.m_enAction == action.Insert)
			{
				this.cmdAccept.Tag = (visible ? "0" : "1");
				this.cmdAccept.Text = (visible ? "Chấp nhận" : "Chọn lại");
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x001C7F24 File Offset: 0x001C6124
		private void cmdCheck_Click(object sender, EventArgs e)
		{
			this.SearchData();
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x001C7F2E File Offset: 0x001C612E
		private void frm_themmoi_phieutrathuocthua_Load(object sender, EventArgs e)
		{
			this.InitData();
			this.ResetDataByStatus();
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x001C7F40 File Offset: 0x001C6140
		private void ResetDataByStatus()
		{
			if (this.m_enAction == action.Update)
			{
				this._item = ReadOnlyRecord<TPhieutrathuocthua>.FetchByID(this.idPhieutra);
			}
			this.cmdAccept.Tag = ((this.m_enAction == action.Update) ? "0" : "1");
			this.lnkTonghoplai.Visible = (this.m_enAction == action.Update);
			this.cmdAccept.ContextMenuStrip = ((this.m_enAction == action.Update) ? this.contextMenuStrip2 : null);
			this.SetStatus();
			this.ModifyCommands();
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x001C7FD4 File Offset: 0x001C61D4
		private void InitData()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
				this.txtKhoanoitru.Init(dataTable, new List<string>
				{
					DmucKhoaphong.Columns.IdKhoaphong,
					DmucKhoaphong.Columns.MaKhoaphong,
					DmucKhoaphong.Columns.TenKhoaphong
				});
				this.txtNhanvien.Enabled = globalVariables.IsAdmin;
				DataTable dataTable2 = new DataTable();
				if (this.kieu_thuoc_vt == "THUOC")
				{
					dataTable2 = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_TUTRUC_NOITRU();
				}
				else
				{
					dataTable2 = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
					{
						"TATCA",
						"NOITRU"
					});
				}
				this.txtKhothuoc.Init(dataTable2, new List<string>
				{
					TDmucKho.Columns.IdKho,
					TDmucKho.Columns.MaKho,
					TDmucKho.Columns.TenKho
				});
				this.txtNhanvien.Init(THU_VIEN_CHUNG.Laydanhsachnhanvien("ALL"), new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				this.txtNhanvien.SetId(globalVariables.gv_intIDNhanvien);
			}
			catch
			{
			}
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x001C8148 File Offset: 0x001C6348
		private void SearchData()
		{
			try
			{
				this.hasLoaded = false;
				int value = Utility.Int32Dbnull(this.txtKhoanoitru.MyID, -1);
				int value2 = Utility.Int32Dbnull(this.txtKhothuoc.MyID, -1);
				this.m_dsData.Clear();
				this.grdPres.DataSource = null;
				this.grdChitiet.DataSource = null;
				this.m_dsData = DuocNoitru.ThuocNoitruTimkiemThuocthuatralai(new int?(value), new int?(value2), this.kieu_thuoc_vt);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPres, this.m_dsData.Tables[0], true, true, "1=1", "");
				Utility.SetDataSourceForDataGridEx_Basic(this.grdChitiet, this.m_dsData.Tables[1], true, true, "1=1", "ten_thuoc");
			}
			catch (Exception ex)
			{
			}
			finally
			{
				this.hasLoaded = true;
				this.ModifyCommands();
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x001C825C File Offset: 0x001C645C
		private void ModifyCommands()
		{
			this.cmdSave.Enabled = ((this.m_enAction == action.Update || this.cmdAccept.Tag.ToString() == "1") && this.grdChitiet.GetCheckedRows().Length > 0);
			this.cmdPrint.Enabled = this.cmdSave.Enabled;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x001C82C8 File Offset: 0x001C64C8
		private void frm_themmoi_phieutrathuocthua_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrint_Click(this.cmdPrint, new EventArgs());
			}
		}

		// Token: 0x04001891 RID: 6289
		private bool hasLoaded = false;

		// Token: 0x04001892 RID: 6290
		public long idPhieutra = -1L;

		// Token: 0x04001893 RID: 6291
		private DataSet m_dsData = new DataSet();

		// Token: 0x04001894 RID: 6292
		private string kieu_thuoc_vt = "THUOC";

		// Token: 0x04001895 RID: 6293
		public action m_enAction = action.Insert;

		// Token: 0x04001897 RID: 6295
		public DataTable m_dtData = new DataTable();

		// Token: 0x04001898 RID: 6296
		private TPhieutrathuocthua _item = null;

		// Token: 0x04001899 RID: 6297
		private bool firstLoad = true;

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x06000E8C RID: 3724
		public delegate void OnInsertCompleted(long idcapphat);
	}
}
