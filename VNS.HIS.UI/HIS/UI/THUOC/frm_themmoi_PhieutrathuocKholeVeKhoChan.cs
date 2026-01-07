using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000093 RID: 147
	public partial class frm_themmoi_PhieutrathuocKholeVeKhoChan : Form
	{
		// Token: 0x06000A86 RID: 2694 RVA: 0x001548D4 File Offset: 0x00152AD4
		public frm_themmoi_PhieutrathuocKholeVeKhoChan()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.Initevents();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00154984 File Offset: 0x00152B84
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_PhieutrathuocKholeVeKhoChan_KeyDown;
			this.txtLyDoXuat._OnShowData += this.txtLyDoXuat__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtNguoigiao._OnShowData += this.txtNguoigiao__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.txtKhoXuat._OnEnterMe += this.txtKhoXuat__OnEnterMe;
			this.cmdSendAll.Click += this.cmdSendAll_Click;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00154A95 File Offset: 0x00152C95
		private void cmdSendAll_Click(object sender, EventArgs e)
		{
			this.SendAllData();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00154A9F File Offset: 0x00152C9F
		private void txtKhoXuat__OnEnterMe()
		{
			this.Laythuoctrongkhoxuat();
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00154AAC File Offset: 0x00152CAC
		private void Laythuoctrongkhoxuat()
		{
			string rowFilter = "1=1";
			try
			{
				if (Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1) > 0)
				{
					rowFilter = string.Format("{0}<>{1}", TDmucKho.Columns.IdKho, Utility.Int32Dbnull(this.txtKhoXuat.MyID));
				}
			}
			catch (Exception)
			{
				rowFilter = "1=1";
			}
			this.m_dtKhoNhap.DefaultView.RowFilter = rowFilter;
			this.m_dtKhoNhap.AcceptChanges();
			this.getThuocTrongKho();
			this.AutocompleteThuoc();
			this.ModifyCommand();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00154B5C File Offset: 0x00152D5C
		private void txtNguoigiao__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNguoigiao.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoigiao.myCode;
				this.txtNguoigiao.Init();
				this.txtNguoigiao.SetCode(myCode);
				this.txtNguoigiao.Focus();
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00154BC0 File Offset: 0x00152DC0
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidDetailData())
				{
					if (Utility.isValidGrid(this.grdKhoXuat))
					{
						int value = Utility.Int32Dbnull(this.grdKhoXuat.CurrentRow.Cells["SO_LUONG"].Value, 0);
						if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) > value)
						{
							Utility.SetMsg(this.lblMsg, string.Format("Số lượng chuyển {0} phải <= Số lượng có {1}", this.txtSoluongdutru.Text, value.ToString()), true);
							this.txtSoluongdutru.SelectAll();
							this.txtSoluongdutru.Focus();
						}
						else
						{
							this.grdKhoXuat.CurrentRow.BeginEdit();
							this.grdKhoXuat.CurrentRow.Cells["SO_LUONG_CHUYEN"].Value = Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1);
							this.AddDetail(this.grdKhoXuat.CurrentRow);
							this.grdKhoXuat.CurrentRow.EndEdit();
							this.txtSoluongdutru.Clear();
							this.txtthuoc.ClearText();
							this.txtthuoc.Focus();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00154D74 File Offset: 0x00152F74
		private bool isValidDetailData()
		{
			Utility.SetMsg(this.lblMsg, "", true);
			bool result;
			if (this.txtthuoc.MyID == this.txtthuoc.DefaultID)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn " + this.ten_kieuthuoc_vt + " chuyển", true);
				this.txtthuoc.Focus();
				result = false;
			}
			else if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) <= 0m)
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập số lượng chuyển", true);
				this.txtSoluongdutru.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00154EB8 File Offset: 0x001530B8
		private void txtthuoc__OnSelectionChanged()
		{
			try
			{
				int _idthuoc = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
				if (_idthuoc > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdKhoXuat.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.cmdAddDetail.Enabled = true;
						this.grdKhoXuat.MoveTo(source.First<GridEXRow>());
					}
					else
					{
						this.cmdAddDetail.Enabled = false;
					}
					IEnumerable<GridEXRow> source2 = from p in this.grdPhieuXuatChiTiet.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source2.Count<GridEXRow>() > 0)
					{
						this.grdPhieuXuatChiTiet.MoveTo(source2.First<GridEXRow>());
					}
				}
				else
				{
					this.cmdAddDetail.Enabled = false;
					this.grdKhoXuat.MoveFirst();
				}
			}
			catch
			{
			}
			finally
			{
				Utility.SetMsg(this.lblMsg, this.cmdAddDetail.Enabled ? "" : string.Concat(new string[]
				{
					"Chú ý: ",
					this.ten_kieuthuoc_vt,
					" bạn chọn không có trong ",
					this.txtKhoXuat.Text,
					" Đề nghị chọn lại ",
					this.ten_kieuthuoc_vt,
					"!"
				}), false);
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00155114 File Offset: 0x00153314
		private void txtthuoc__OnEnterMe()
		{
			try
			{
				int _idthuoc = Utility.Int32Dbnull(this.txtthuoc.MyID, -1);
				if (_idthuoc > 0)
				{
					IEnumerable<GridEXRow> source = from p in this.grdKhoXuat.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source.Count<GridEXRow>() > 0)
					{
						this.cmdAddDetail.Enabled = true;
						this.grdKhoXuat.MoveTo(source.First<GridEXRow>());
					}
					else
					{
						this.cmdAddDetail.Enabled = false;
					}
					IEnumerable<GridEXRow> source2 = from p in this.grdPhieuXuatChiTiet.GetDataRows()
					where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
					select p;
					if (source2.Count<GridEXRow>() > 0)
					{
						this.grdPhieuXuatChiTiet.MoveTo(source2.First<GridEXRow>());
					}
				}
				else
				{
					this.cmdAddDetail.Enabled = false;
					this.grdKhoXuat.MoveFirst();
				}
			}
			catch
			{
			}
			finally
			{
				Utility.SetMsg(this.lblMsg, this.cmdAddDetail.Enabled ? "" : string.Concat(new string[]
				{
					"Chú ý: ",
					this.ten_kieuthuoc_vt,
					" bạn chọn không có trong ",
					this.txtKhoXuat.Text,
					" Đề nghị chọn lại ",
					this.ten_kieuthuoc_vt,
					"!"
				}), false);
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x001552F0 File Offset: 0x001534F0
		private void txtNguoinhan__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNguoinhan.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoinhan.myCode;
				this.txtNguoinhan.Init();
				this.txtNguoinhan.SetCode(myCode);
				this.txtNguoinhan.Focus();
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00155354 File Offset: 0x00153554
		private void txtLyDoXuat__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLyDoXuat.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNguoinhan.myCode;
				this.txtLyDoXuat.Init();
				this.txtLyDoXuat.SetCode(myCode);
				this.txtLyDoXuat.Focus();
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x001553B8 File Offset: 0x001535B8
		private void frm_themmoi_PhieutrathuocKholeVeKhoChan_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit_Click(this.cmdExit, new EventArgs());
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave_Click(this.cmdSave, new EventArgs());
			}
			if (e.KeyCode == Keys.F2)
			{
				this.grdKhoXuat.Focus();
				this.grdKhoXuat.MoveFirst();
				GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
				this.grdKhoXuat.Col = gridEXColumn.Position;
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.Alt && e.Shift && e.KeyCode == Keys.Z)
			{
				this.Test();
			}
			if (e.Control && e.KeyCode == Keys.Return)
			{
				this.SendData();
			}
			else if (e.Control && e.KeyCode == Keys.Delete)
			{
				this.RemoveDetails();
			}
			else if (e.Control && e.KeyCode == Keys.A)
			{
				this.SendAllData();
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00155538 File Offset: 0x00153738
		private void SendAllData()
		{
			try
			{
				if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
				{
					foreach (object obj in this.m_dtDataThuocKho.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["SO_LUONG_CHUYEN"] = Utility.Int32Dbnull(dataRow["SO_LUONG"], 0);
					}
					this.grdKhoXuat.CheckAllRecords();
					this.SendData();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00155618 File Offset: 0x00153818
		private void SendData()
		{
			try
			{
				this.grdKhoXuat.Focus();
				this.cmdNext_Click(this.cmdNext, new EventArgs());
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00155660 File Offset: 0x00153860
		private void Test()
		{
			if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
			{
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["SO_LUONG_CHUYEN"] = Utility.Int32Dbnull(dataRow["SO_LUONG"], 0) / 2;
				}
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00155714 File Offset: 0x00153914
		private void grdKhoXuat_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00155718 File Offset: 0x00153918
		private void cmdXoaThongTin_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow gridEXRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
			{
				int num = Utility.Int32Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet].Value);
				ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(num);
				gridEXRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0015579C File Offset: 0x0015399C
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdNext.Enabled = (this.m_dtDataThuocKho != null && this.m_dtDataThuocKho.Rows.Count > 0 && this.grdKhoXuat.GetDataRows().Length > 0);
				this.cmdSendAll.Enabled = (this.cmdNext.Enabled && this.m_enAction == action.Insert);
				this.txtKhoXuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00155878 File Offset: 0x00153A78
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00155884 File Offset: 0x00153A84
		private void cmdInPhieuNhap_Click(object sender, EventArgs e)
		{
			int num = Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(num);
			if (tphieuNhapxuatthuoc != null)
			{
				if (Utility.Byte2Bool(tphieuNhapxuatthuoc.DuTru.Value))
				{
					thuoc_phieuin_nhapxuat.InphieuDutru(num, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
				}
				else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO _2LIEN", "0", false) == "1")
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(num, "PHIẾU XUẤT", globalVariables.SysDate);
				}
				else
				{
					thuoc_phieuin_nhapxuat.InphieuXuatkho(num, "PHIẾU XUẤT", globalVariables.SysDate);
				}
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00155930 File Offset: 0x00153B30
		private void InitData()
		{
			this.txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN(), new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			if (globalVariables.gv_intIDNhanvien <= 0)
			{
				this.txtNhanvien.SetId(-1);
			}
			else
			{
				this.txtNhanvien.SetId(globalVariables.gv_intIDNhanvien);
			}
			this.LoadKho();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x001559BC File Offset: 0x00153BBC
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE();
			}
			else
			{
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
				{
					"TATCA",
					"NGOAITRU",
					"NOITRU"
				});
			}
			this.txtKhoXuat.Init(this.m_dtKhoXuat, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			this.txtKhonhan.Init(this.m_dtKhoNhap, new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00155AB8 File Offset: 0x00153CB8
		private void getData()
		{
			if (this.m_enAction == action.Update)
			{
				TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
				if (tphieuNhapxuatthuoc != null)
				{
					this.dtNgayNhap.Value = tphieuNhapxuatthuoc.NgayHoadon;
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					this.dtNgayNhap.Value = Convert.ToDateTime(tphieuNhapxuatthuoc.NgayHoadon);
					this.txtKhonhan.SetId(tphieuNhapxuatthuoc.IdKhonhap);
					this.txtKhoXuat.SetId(tphieuNhapxuatthuoc.IdKhoxuat);
					this.Laythuoctrongkhoxuat();
					this.txtNhanvien.SetId(tphieuNhapxuatthuoc.IdNhanvien);
					this.txtNo.Text = tphieuNhapxuatthuoc.TkNo;
					this.txtCo.Text = tphieuNhapxuatthuoc.TkCo;
					this.txtSoCT.Text = tphieuNhapxuatthuoc.SoChungtuKemtheo;
					this.txtNguoinhan._Text = tphieuNhapxuatthuoc.NguoiNhan;
					this.txtNguoigiao._Text = tphieuNhapxuatthuoc.NguoiGiao;
					this.txtLyDoXuat._Text = tphieuNhapxuatthuoc.MotaThem;
					this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, true, true, "1=1", "");
				}
			}
			if (this.m_enAction == action.Insert)
			{
				this.m_dtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(new int?(-100));
				Utility.SetDataSourceForDataGridEx_Basic(this.grdPhieuXuatChiTiet, this.m_dtDataPhieuChiTiet, true, true, "SO_LUONG>0", "");
			}
			this.UpdateWhenChanged();
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00155C88 File Offset: 0x00153E88
		private void frm_themmoi_PhieutrathuocKholeVeKhoChan_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.txtLyDoXuat.Init();
			this.txtNguoinhan.Init();
			this.txtNguoigiao.Init();
			this.AutocompleteThuoc();
			this.InitData();
			this.getData();
			this.ModifyCommand();
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00155CFC File Offset: 0x00153EFC
		private void AutocompleteThuoc()
		{
			try
			{
				this.m_dtDmucThuoc = SPs.ThuocLaythuoctrongkhoxuatAutocomplete(new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				if (this.m_dtDmucThuoc == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = this.m_dtDmucThuoc;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00155DA0 File Offset: 0x00153FA0
		private void getThuocTrongKho()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtKhoXuat.MyID) <= 0)
				{
					this.m_dtDataThuocKho.Clear();
				}
				else
				{
					this.m_dtDataThuocKho = SPs.ThuocLaythuoctrongkhoxuat(new int?(Utility.Int32Dbnull(this.txtKhoXuat.MyID)), new int?(this.statusHethan), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
					this.m_dtDataThuocKho.AcceptChanges();
					Utility.SetDataSourceForDataGridEx_Basic(this.grdKhoXuat, this.m_dtDataThuocKho, true, true, "So_luong>0", "");
				}
			}
			catch (Exception)
			{
				this.ModifyCommand();
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00155E64 File Offset: 0x00154064
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00155E88 File Offset: 0x00154088
		private void PerformAction()
		{
			try
			{
				switch (this.m_enAction)
				{
				case action.Insert:
					this.ThemPhieuXuatKho();
					break;
				case action.Update:
					this.UpdatePhieuXuatKho();
					break;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00155EE8 File Offset: 0x001540E8
		private TPhieuNhapxuatthuoc CreatePhieuNhapKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = new TPhieuNhapxuatthuoc();
			if (this.m_enAction == action.Update)
			{
				tphieuNhapxuatthuoc.MarkOld();
				tphieuNhapxuatthuoc.IsLoaded = true;
				tphieuNhapxuatthuoc.IdPhieu = (long)Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text, -1);
			}
			tphieuNhapxuatthuoc.Vat = new decimal?(0m);
			tphieuNhapxuatthuoc.SoHoadon = string.Empty;
			tphieuNhapxuatthuoc.IdKhonhap = new short?(Utility.Int16Dbnull(this.txtKhonhan.MyID, -1));
			tphieuNhapxuatthuoc.IdKhoxuat = new short?(Utility.Int16Dbnull(this.txtKhoXuat.MyID, -1));
			tphieuNhapxuatthuoc.MaNhacungcap = "";
			tphieuNhapxuatthuoc.MotaThem = this.txtLyDoXuat.Text;
			tphieuNhapxuatthuoc.TrangThai = new byte?(0);
			tphieuNhapxuatthuoc.KieuThuocvattu = this.KIEU_THUOC_VT;
			tphieuNhapxuatthuoc.IdNhanvien = new short?(Utility.Int16Dbnull(this.txtNhanvien.MyID, -1));
			if (Utility.Int32Dbnull(tphieuNhapxuatthuoc.IdNhanvien, -1) <= 0)
			{
				tphieuNhapxuatthuoc.IdNhanvien = new short?(globalVariables.gv_intIDNhanvien);
			}
			tphieuNhapxuatthuoc.TkNo = Utility.DoTrim(this.txtNo.Text);
			tphieuNhapxuatthuoc.TkCo = Utility.DoTrim(this.txtCo.Text);
			tphieuNhapxuatthuoc.SoChungtuKemtheo = Utility.DoTrim(this.txtSoCT.Text);
			tphieuNhapxuatthuoc.NgayHoadon = this.dtNgayNhap.Value;
			tphieuNhapxuatthuoc.NgayTao = new DateTime?(globalVariables.SysDate);
			tphieuNhapxuatthuoc.NguoiTao = globalVariables.UserName;
			tphieuNhapxuatthuoc.NguoiGiao = Utility.DoTrim(this.txtNguoigiao.Text);
			tphieuNhapxuatthuoc.NguoiNhan = Utility.DoTrim(this.txtNguoinhan.Text);
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(4);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuNhapTraLaiKhoLeVeKhoChan);
			tphieuNhapxuatthuoc.DuTru = new byte?(0);
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x001560F4 File Offset: 0x001542F4
		private TPhieuNhapxuatthuocChitiet[] CreateArrPhieuChiTiet()
		{
			List<TPhieuNhapxuatthuocChitiet> list = new List<TPhieuNhapxuatthuocChitiet>();
			foreach (object obj in this.m_dtDataPhieuChiTiet.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(new TPhieuNhapxuatthuocChitiet
				{
					IdThuoc = Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc]),
					NgayHethan = Convert.ToDateTime(dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan]).Date,
					DonGia = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia])),
					GiaBan = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan]),
					GiaNhap = Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]),
					SoLo = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo], ""),
					SoDky = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky], ""),
					SoQdinhthau = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau], ""),
					SoLuong = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]) * Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
					Vat = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat], 0)),
					MotaThem = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem]),
					IdPhieu = (long)Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu], -1),
					NgayNhap = new DateTime?(Convert.ToDateTime(dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date),
					GiaBhyt = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt])),
					GiaPhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen])),
					GiaPhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen])),
					SluongChia = new decimal?(1m),
					IdThuockho = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho], -1)),
					IdChuyen = new long?(Utility.Int64Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen], -1)),
					MaNhacungcap = Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap]),
					KieuThuocvattu = this.KIEU_THUOC_VT,
					ChietKhau = new decimal?(Utility.Int32Dbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau], -1))
				});
			}
			return list.ToArray();
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00156438 File Offset: 0x00154638
		private void ThemPhieuXuatKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().ThemPhieuXuatKho(tphieuNhapxuatthuoc, this.CreateArrPhieuChiTiet());
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					this.txtIDPhieuNhapKho.Text = Utility.sDbnull(tphieuNhapxuatthuoc.IdPhieu);
					this.txtMaPhieu.Text = Utility.sDbnull(tphieuNhapxuatthuoc.MaPhieu);
					TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
					DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
					Utility.FromObjectToDatarow(obj, ref dataRow);
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					this.m_enAction = action.Insert;
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x001565B0 File Offset: 0x001547B0
		private void UpdatePhieuXuatKho()
		{
			TPhieuNhapxuatthuoc objPhieuNhap = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().UpdatePhieuXuatKho(objPhieuNhap, this.CreateArrPhieuChiTiet());
			ActionResult actionResult2 = actionResult;
			if (actionResult2 != ActionResult.Error)
			{
				if (actionResult2 == ActionResult.Success)
				{
					TPhieuNhapxuatthuoc obj = ReadOnlyRecord<TPhieuNhapxuatthuoc>.FetchByID(Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text));
					DataRow[] array = this.p_mDataPhieuNhapKho.Select(string.Format("{0}={1}", TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.Int32Dbnull(this.txtIDPhieuNhapKho.Text)));
					if (array.GetLength(0) > 0)
					{
						array[0].Delete();
					}
					DataRow dataRow = this.p_mDataPhieuNhapKho.NewRow();
					Utility.FromObjectToDatarow(obj, ref dataRow);
					TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khonhap"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtKhoXuat.MyID, -1));
					if (tdmucKho != null)
					{
						dataRow["ten_khoxuat"] = Utility.sDbnull(tdmucKho.TenKho);
					}
					this.p_mDataPhieuNhapKho.Rows.Add(dataRow);
					Utility.GonewRowJanus(this.grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu, Utility.sDbnull(this.txtIDPhieuNhapKho.Text));
					this.m_enAction = action.Insert;
					base.Close();
					this.b_Cancel = true;
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình sửa phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00156748 File Offset: 0x00154948
		private bool InValiNhapKho()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (this.txtNguoigiao.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn người giao", true);
				this.txtNguoigiao.Focus();
				result = false;
			}
			else if (this.txtNguoinhan.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn người nhận", true);
				this.txtNguoinhan.Focus();
				result = false;
			}
			else if (Utility.DoTrim(this.txtLyDoXuat.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn lý do trả " + this.ten_kieuthuoc_vt, true);
				this.txtLyDoXuat.Focus();
				result = false;
			}
			else if (this.txtKhoXuat.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho trả", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho nhận " + this.ten_kieuthuoc_vt, true);
				this.txtKhonhan.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == this.txtKhoXuat.MyID.ToString())
			{
				Utility.SetMsg(this.lblMsg, "Kho nhận và kho trả phải khác nhau", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00156928 File Offset: 0x00154B28
		private void chkIsHetHan_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.chkIsHetHan.Checked)
				{
					this.statusHethan = 1;
				}
				else
				{
					this.statusHethan = -1;
				}
				this.getThuocTrongKho();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0015697C File Offset: 0x00154B7C
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00156988 File Offset: 0x00154B88
		private void txtFilterName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Next)
			{
				this.grdKhoXuat.Focus();
				this.grdKhoXuat.MoveFirst();
				GridEXColumn gridEXColumn = this.grdKhoXuat.RootTable.Columns["SO_LUONG_CHUYEN"];
				this.grdKhoXuat.Col = gridEXColumn.Position;
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x001569FC File Offset: 0x00154BFC
		private void grdKhoXuat_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SO_LUONG_CHUYEN")
			{
				int num = Utility.Int32Dbnull(e.Value);
				int num2 = Utility.Int32Dbnull(e.InitialValue);
				int num3 = Utility.Int32Dbnull(this.grdKhoXuat.GetValue("So_luong"));
				if (num < 0)
				{
					Utility.ShowMsg("Số lượng " + this.ten_kieuthuoc_vt + " cần chuyển phải >=0", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else if (num > num3)
				{
					Utility.ShowMsg(string.Concat(new string[]
					{
						"Số lượng ",
						this.ten_kieuthuoc_vt,
						" cần chuyển phải <= số lượng ",
						this.ten_kieuthuoc_vt,
						" có trong kho"
					}), "Thông báo", MessageBoxIcon.Exclamation);
					e.Value = num2;
					e.Cancel = true;
				}
				else
				{
					this.grdKhoXuat.CurrentRow.IsChecked = (num > 0);
				}
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00156B1D File Offset: 0x00154D1D
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00156B28 File Offset: 0x00154D28
		private void AddDetails()
		{
			try
			{
				UIAction._Visible(this.prg1, true);
				this.prg1.Value = 0;
				this.prg1.Maximum = this.grdKhoXuat.GetCheckedRows().Length;
				foreach (GridEXRow gridExRow in this.grdKhoXuat.GetCheckedRows())
				{
					this.prg1.Value++;
					this.AddDetail(gridExRow);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
			finally
			{
				UIAction._Visible(this.prg1, false);
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00156C1C File Offset: 0x00154E1C
		private void AddDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				int num = Utility.Int32Dbnull(gridExRow.Cells["sLuongAo"].Value, 0);
				int num2 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
				int num3 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
				if (num3 > 0)
				{
					string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
					dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
					string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num4 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					decimal num8 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num9 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					long num10 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen + "=" + num10.ToString());
					int num11;
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num4;
						dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
						dataRow["IsHetHan"] = num9;
						DataRow[] array2 = this.m_dtDmucThuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + num4);
						if (array2.Length > 0)
						{
							dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(array2[0][DmucThuoc.Columns.TenThuoc]);
							dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HamLuong]);
							dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HoatChat]);
							dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.NuocSanxuat]);
							dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HangSanxuat]);
						}
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuDungtuyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuDungtuyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaPhuthuTraituyen] = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.PhuthuTraituyen].Value, 0);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num8;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num7;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num10;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num5 * num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow["NGAY_HET_HAN"] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						num11 = num3;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num3;
						num11 = Utility.Int32Dbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = num2 - num11 - num;
					gridExRow.Cells["SO_LUONG_CHUYEN"].Value = 0;
					gridExRow.IsChecked = false;
					gridExRow.EndEdit();
				}
				this.grdKhoXuat.UpdateData();
				this.m_dtDataThuocKho.AcceptChanges();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00157300 File Offset: 0x00155500
		private void RemoveDetails()
		{
			try
			{
				UIAction._Visible(this.prg1, true);
				this.prg1.Value = 0;
				this.prg1.Maximum = this.grdPhieuXuatChiTiet.GetCheckedRows().Length;
				foreach (GridEXRow gridExRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
				{
					this.prg1.Value++;
					this.RemoveDetail(gridExRow);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
			finally
			{
				UIAction._Visible(this.prg1, false);
				this.UpdateWhenChanged();
				this.ResetValueInGridEx();
				this.ModifyCommand();
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x001573F4 File Offset: 0x001555F4
		private void RemoveDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
				dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
				string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
				string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
				int num = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
				long num2 = (long)Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdChuyen].Value, -1);
				decimal num3 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				int num6 = Utility.Int32Dbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
				decimal num7 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
				int num8 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
				string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
				DataRow[] array = this.m_dtDataThuocKho.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num2.ToString());
				if (array.Length <= 0)
				{
					DataRow dataRow = this.m_dtDataThuocKho.NewRow();
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num;
					dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
					dataRow["IsHetHan"] = num8;
					DataRow[] array2 = this.m_dtDmucThuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + num);
					if (array2.Length > 0)
					{
						dataRow[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(array2[0][DmucThuoc.Columns.TenThuoc]);
						dataRow[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HamLuong]);
						dataRow[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HoatChat]);
						dataRow[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.NuocSanxuat]);
						dataRow[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(array2[0][DmucThuoc.Columns.HangSanxuat]);
					}
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num7;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num4;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = num2;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num5;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num3 * num6;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
					dataRow["NGAY_HET_HAN"] = value;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
					dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
					this.m_dtDataThuocKho.Rows.Add(dataRow);
				}
				else
				{
					array[0]["SO_LUONG"] = Utility.Int32Dbnull(array[0]["SO_LUONG"]) + num6;
					this.m_dtDataThuocKho.AcceptChanges();
				}
				gridExRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.grdPhieuXuatChiTiet.Refresh();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
				this.m_dtDataThuocKho.AcceptChanges();
				this.ModifyCommand();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi hủy chuyển " + this.ten_kieuthuoc_vt + ":\n" + ex.Message);
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x001579B0 File Offset: 0x00155BB0
		private void ResetValueInGridEx()
		{
			this.grdKhoXuat.UnCheckAllRecords();
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x001579C0 File Offset: 0x00155BC0
		private void UpdateWhenChanged()
		{
			foreach (object obj in this.m_dtDataThuocKho.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = this.m_dtDataPhieuChiTiet.Select("id_chuyen=" + Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho]));
				if (array.Length > 0)
				{
					int num = Utility.Int32Dbnull(array[0]["SO_LUONG"]);
					int num2 = Utility.Int32Dbnull(dataRow["SO_LUONG_THAT"]);
					int num3 = Utility.Int32Dbnull(dataRow["SLuongAo"]);
					dataRow["SO_LUONG"] = num2 - num - num3;
				}
				dataRow["SO_LUONG_CHUYEN"] = 0;
			}
			this.m_dtDataThuocKho.AcceptChanges();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00157AD8 File Offset: 0x00155CD8
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00157AE2 File Offset: 0x00155CE2
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00157AEC File Offset: 0x00155CEC
		private void cmdTaoNhanh_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.txtKhonhan.MyID, -1) <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn kho nhận trước khi thực hiện tính năng tạo phiếu dự trù(bổ sung) cho kho nhận");
				this.txtKhonhan.Focus();
			}
			else if (this.m_dtDataPhieuChiTiet.Rows.Count <= 0 || Utility.AcceptQuestion(string.Concat(new string[]
			{
				"Bạn có chắc chắn muốn tạo nhanh phiếu dự trù cho kho ",
				this.txtKhonhan.Text,
				"\nChú ý: Nếu đồng ý tạo nhanh thì toàn bộ chi tiết đang chuyển sang kho ",
				this.txtKhonhan.Text,
				" sẽ được xóa đi."
			}), "Xác nhận", true))
			{
				this.m_dtDataPhieuChiTiet.Clear();
				this.m_PhieuDuTru = SPs.ThuocLapphieudutru(new int?(Utility.Int32Dbnull(this.txtKhonhan.MyID, -1)), this.KIEU_THUOC_VT).GetDataSet().Tables[0];
				Dictionary<int, string> dictionary = new Dictionary<int, string>();
				if (this.m_PhieuDuTru.Rows.Count <= 0)
				{
					Utility.ShowMsg("Chưa có dữ liệu dự trù. Bạn chỉ có thể sử dụng tính năng này sau khi đã lập dự trù cho " + this.ten_kieuthuoc_vt + "-Vật tư tiêu hao");
				}
				else
				{
					foreach (object obj in this.m_PhieuDuTru.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num = Utility.Int32Dbnull(dataRow[DmucThuoc.Columns.IdThuoc]);
						string str = Utility.sDbnull(dataRow[DmucThuoc.Columns.TenThuoc], "Unknown");
						int num2 = Utility.Int32Dbnull(dataRow["SO_LUONG_CHUYEN"]);
						if (num2 > 0)
						{
							DataRow[] array = this.m_dtDataThuocKho.Select(DmucThuoc.Columns.IdThuoc + "=" + num, "NGAY_HETHAN ASC");
							if (array.Length > 0)
							{
								int num3 = 0;
								DateTime dateTime = DateTime.Now;
								int num4 = Utility.Int32Dbnull(array.CopyToDataTable<DataRow>().Compute("SUM(SO_LUONG)", "1=1"), 0);
								if (num4 >= num2)
								{
									foreach (DataRow dataRow2 in array)
									{
										int num5 = 0;
										if (num2 > 0)
										{
											int num6 = Utility.Int32Dbnull(dataRow2["SO_LUONG"], 0);
											int num7;
											if (num6 > num2)
											{
												num7 = num2;
												num2 = 0;
											}
											else
											{
												num7 = num6;
												num2 -= num7;
											}
											string value = Utility.sDbnull(dataRow2["NGAY_HET_HAN"]);
											string value2 = Utility.sDbnull(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.SoLo]);
											int num8 = Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuoc], -1);
											dateTime = Convert.ToDateTime(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date;
											decimal num9 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaNhap], 0);
											decimal num10 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBan], 0);
											decimal num11 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBhyt], 0);
											decimal num12 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.Vat], 0);
											int num13 = Utility.Int32Dbnull(dataRow2["IsHetHan"], 0);
											string value3 = Utility.sDbnull(dataRow2[TThuockho.Columns.MaNhacungcap], 0);
											long num14 = (long)Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuockho], -1);
											DataRow[] array3 = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num14.ToString());
											if (array3.Length <= 0)
											{
												DataRow dataRow3 = this.m_dtDataPhieuChiTiet.NewRow();
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num8;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime;
												dataRow3["ten_donvitinh"] = Utility.sDbnull(dataRow2["ten_donvitinh"]);
												dataRow3["IsHetHan"] = num13;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num8);
												if (dmucThuoc != null)
												{
													dataRow3[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
													dataRow3[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
													dataRow3[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
													dataRow3[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
													dataRow3[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
												}
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num11;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num12;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num10;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num14;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num9 * num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
												num5 = num7;
												this.m_dtDataPhieuChiTiet.Rows.Add(dataRow3);
											}
											else
											{
												array3[0]["SO_LUONG"] = Utility.Int32Dbnull(array3[0]["SO_LUONG"]) + num3;
												num5 = Utility.Int32Dbnull(array3[0]["SO_LUONG"]);
												this.m_dtDataPhieuChiTiet.AcceptChanges();
											}
										}
										dataRow2["SO_LUONG"] = Utility.Int32Dbnull(dataRow2["SO_LUONG"], 0) - num5;
										dataRow2["SO_LUONG_CHUYEN"] = 0;
									}
								}
								else if (!dictionary.ContainsKey(num))
								{
									dictionary.Add(num, str + string.Format("-->không đủ(Số lượng có:{0}-số lượng cần chuyển:{1}", num4.ToString(), num2.ToString()));
								}
								this.ModifyCommand();
							}
							else if (!dictionary.ContainsKey(num))
							{
								dictionary.Add(num, str + "-->Không có trong kho xuất");
							}
						}
					}
					if (dictionary.Count > 0)
					{
						string str2 = string.Join("\n", dictionary.Values.ToArray<string>());
						Utility.ShowMsg("Hệ thống không tự động chuyển một số " + this.ten_kieuthuoc_vt + "(Vật tư) vì lý do sau đây:\n" + str2);
					}
					this.grdKhoXuat.UpdateData();
					this.grdPhieuXuatChiTiet.UpdateData();
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00158308 File Offset: 0x00156508
		private DataTable CreateBangThuoc(int idthuoc)
		{
			DataTable dataTable = new DataTable();
			dataTable = this.m_dtDataThuocKho.Clone();
			foreach (object obj in this.m_dtDataThuocKho.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (Utility.Int32Dbnull(dataRow["ID_THUOC"]) == idthuoc)
				{
					dataTable.ImportRow(dataRow);
				}
			}
			return dataTable;
		}

		// Token: 0x040012F0 RID: 4848
		private DataTable m_dtKhoNhap;

		// Token: 0x040012F1 RID: 4849
		private DataTable m_dtKhoXuat = new DataTable();

		// Token: 0x040012F2 RID: 4850
		private int statusHethan = 1;

		// Token: 0x040012F3 RID: 4851
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040012F4 RID: 4852
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040012F5 RID: 4853
		public action m_enAction = action.Insert;

		// Token: 0x040012F6 RID: 4854
		public bool b_Cancel = false;

		// Token: 0x040012F7 RID: 4855
		public string PerForm;

		// Token: 0x040012F8 RID: 4856
		public GridEX grdList;

		// Token: 0x040012F9 RID: 4857
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040012FA RID: 4858
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x040012FB RID: 4859
		private DataTable m_dtDmucThuoc = new DataTable();

		// Token: 0x040012FC RID: 4860
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x040012FD RID: 4861
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x04001300 RID: 4864
		private Label label2;

		// Token: 0x04001302 RID: 4866
		private Label label9;
	}
}
