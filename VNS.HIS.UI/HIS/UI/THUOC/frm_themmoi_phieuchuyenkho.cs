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
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x02000092 RID: 146
	public partial class frm_themmoi_phieuchuyenkho : Form
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x0014D630 File Offset: 0x0014B830
		public frm_themmoi_phieuchuyenkho()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtNgayNhap.Value = globalVariables.SysDate;
			this.Initevents();
			this.txtthuoc._OnGridSelectionChanged += this.txtdrug__OnGridSelectionChanged;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0014D6F8 File Offset: 0x0014B8F8
		private void Initevents()
		{
			this.cmdExit.Click += this.cmdExit_Click;
			this.grdKhoXuat.KeyDown += this.grdKhoXuat_KeyDown;
			base.KeyDown += this.frm_themmoi_phieuchuyenkho_KeyDown;
			this.txtLyDoXuat._OnShowData += this.txtLyDoXuat__OnShowData;
			this.txtNguoinhan._OnShowData += this.txtNguoinhan__OnShowData;
			this.txtNguoigiao._OnShowData += this.txtNguoigiao__OnShowData;
			this.txtthuoc._OnEnterMe += this.txtthuoc__OnEnterMe;
			this.txtthuoc._OnSelectionChanged += this.txtthuoc__OnSelectionChanged;
			this.cmdAddDetail.Click += this.cmdAddDetail_Click;
			this.txtKhoXuat._OnEnterMe += this.txtKhoXuat__OnEnterMe;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0014D7F1 File Offset: 0x0014B9F1
		private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			this.txtthuoc.MyID = ID;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0014D801 File Offset: 0x0014BA01
		private void txtKhoXuat__OnEnterMe()
		{
			this.Laythuoctrongkhoxuat();
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0014D80C File Offset: 0x0014BA0C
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

		// Token: 0x06000A58 RID: 2648 RVA: 0x0014D8BC File Offset: 0x0014BABC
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

		// Token: 0x06000A59 RID: 2649 RVA: 0x0014D920 File Offset: 0x0014BB20
		private void cmdAddDetail_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.isValidDetailData())
				{
					if (Utility.isValidGrid(this.grdKhoXuat))
					{
						decimal d = Utility.DecimaltoDbnull(this.grdKhoXuat.CurrentRow.Cells["SO_LUONG"].Value, 0);
						if (Utility.DecimaltoDbnull(this.txtSoluongdutru.Text, -1) > d)
						{
							Utility.SetMsg(this.lblMsg, string.Format("Số lượng chuyển {0} phải <= Số lượng có {1}", this.txtSoluongdutru.Text, d.ToString()), true);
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

		// Token: 0x06000A5A RID: 2650 RVA: 0x0014DAD0 File Offset: 0x0014BCD0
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

		// Token: 0x06000A5B RID: 2651 RVA: 0x0014DC14 File Offset: 0x0014BE14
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

		// Token: 0x06000A5C RID: 2652 RVA: 0x0014DE70 File Offset: 0x0014C070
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

		// Token: 0x06000A5D RID: 2653 RVA: 0x0014E04C File Offset: 0x0014C24C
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

		// Token: 0x06000A5E RID: 2654 RVA: 0x0014E0B0 File Offset: 0x0014C2B0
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

		// Token: 0x06000A5F RID: 2655 RVA: 0x0014E114 File Offset: 0x0014C314
		private void frm_themmoi_phieuchuyenkho_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000A60 RID: 2656 RVA: 0x0014E294 File Offset: 0x0014C494
		private void SendAllData()
		{
			try
			{
				if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
				{
					foreach (object obj in this.m_dtDataThuocKho.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataRow["SO_LUONG_CHUYEN"] = Utility.DecimaltoDbnull(dataRow["SO_LUONG"], 0);
					}
					this.grdKhoXuat.CheckAllRecords();
					this.SendData();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0014E374 File Offset: 0x0014C574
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

		// Token: 0x06000A62 RID: 2658 RVA: 0x0014E3BC File Offset: 0x0014C5BC
		private void Test()
		{
			if (globalVariables.IsAdmin && this.m_enAction == action.Insert && Utility.isValidGrid(this.grdKhoXuat))
			{
				foreach (object obj in this.m_dtDataThuocKho.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					dataRow["SO_LUONG_CHUYEN"] = Utility.DecimaltoDbnull(dataRow["SO_LUONG"], 0) / 2m;
				}
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0014E478 File Offset: 0x0014C678
		private void grdKhoXuat_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0014E47C File Offset: 0x0014C67C
		private void cmdXoaThongTin_Click(object sender, EventArgs e)
		{
			foreach (GridEXRow gridEXRow in this.grdPhieuXuatChiTiet.GetCheckedRows())
			{
				long num = Utility.Int64Dbnull(gridEXRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.IdPhieuchitiet].Value);
				ActiveRecord<TPhieuNhapxuatthuocChitiet>.Delete(num);
				gridEXRow.Delete();
				this.grdPhieuXuatChiTiet.UpdateData();
				this.m_dtDataPhieuChiTiet.AcceptChanges();
			}
			this.ModifyCommand();
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0014E500 File Offset: 0x0014C700
		private void ModifyCommand()
		{
			try
			{
				this.cmdSave.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdInPhieuNhap.Enabled = (this.grdPhieuXuatChiTiet.RowCount > 0);
				this.cmdNext.Enabled = (this.m_dtDataThuocKho != null && this.m_dtDataThuocKho.Rows.Count > 0 && this.grdKhoXuat.GetDataRows().Length > 0);
				this.cmdSendAll.Enabled = (this.cmdNext.Enabled && this.m_enAction == action.Insert);
				this.txtKhoXuat.Enabled = (this.grdPhieuXuatChiTiet.RowCount <= 0);
				this.cmdTaoNhanh.Visible = true;
				if (Utility.Int32Dbnull(this.txtKhonhan.MyID) > 0 && this.m_enAction == action.Insert)
				{
					this.cmdTaoNhanh.Enabled = true;
				}
				else
				{
					this.cmdTaoNhanh.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0014E638 File Offset: 0x0014C838
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0014E644 File Offset: 0x0014C844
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

		// Token: 0x06000A68 RID: 2664 RVA: 0x0014E6F0 File Offset: 0x0014C8F0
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

		// Token: 0x06000A69 RID: 2665 RVA: 0x0014E77C File Offset: 0x0014C97C
		private void LoadKho()
		{
			if (this.KIEU_THUOC_VT == "THUOC")
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_ALL();
			}
			else
			{
				this.m_dtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
				this.m_dtKhoNhap = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string>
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

		// Token: 0x06000A6A RID: 2666 RVA: 0x0014E878 File Offset: 0x0014CA78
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

		// Token: 0x06000A6B RID: 2667 RVA: 0x0014EA48 File Offset: 0x0014CC48
		private void frm_themmoi_phieuchuyenkho_Load(object sender, EventArgs e)
		{
			this.ten_kieuthuoc_vt = ((this.KIEU_THUOC_VT == "VT") ? "Vật tư" : "Thuốc");
			this.txtLyDoXuat.Init();
			this.txtNguoinhan.Init();
			this.txtNguoigiao.Init();
			bool flag = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) == 1;
			if (!flag)
			{
				flag = PropertyLib._AppProperties.GridView;
			}
			this.txtthuoc.GridView = flag;
			this.AutocompleteThuoc();
			this.InitData();
			this.getData();
			this.ModifyCommand();
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0014EAFC File Offset: 0x0014CCFC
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

		// Token: 0x06000A6D RID: 2669 RVA: 0x0014EBA0 File Offset: 0x0014CDA0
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

		// Token: 0x06000A6E RID: 2670 RVA: 0x0014EC64 File Offset: 0x0014CE64
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.InValiNhapKho())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0014EC88 File Offset: 0x0014CE88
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

		// Token: 0x06000A70 RID: 2672 RVA: 0x0014ECE8 File Offset: 0x0014CEE8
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
			tphieuNhapxuatthuoc.LoaiPhieu = new byte?(2);
			tphieuNhapxuatthuoc.TenLoaiphieu = Utility.TenLoaiPhieu(LoaiPhieu.PhieuXuatKho);
			tphieuNhapxuatthuoc.DuTru = new byte?(Utility.Bool2byte(this.chkPhieudutru.Checked));
			return tphieuNhapxuatthuoc;
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0014EF04 File Offset: 0x0014D104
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
					SoLuong = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong], 0)),
					ThanhTien = new decimal?(Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap]) * Utility.DecimaltoDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong])),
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

		// Token: 0x06000A72 RID: 2674 RVA: 0x0014F23C File Offset: 0x0014D43C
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
					this.m_enAction = action.Update;
					this.b_Cancel = true;
					base.Close();
				}
			}
			else
			{
				Utility.ShowMsg("Lỗi trong quá trình thêm phiếu", "Thông báo lỗi", MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0014F3B4 File Offset: 0x0014D5B4
		private void UpdatePhieuXuatKho()
		{
			TPhieuNhapxuatthuoc tphieuNhapxuatthuoc = this.CreatePhieuNhapKho();
			ActionResult actionResult = new XuatThuoc().UpdatePhieuXuatKho(tphieuNhapxuatthuoc, this.CreateArrPhieuChiTiet());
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
					THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Sửa phiếu chuyển kho với số phiếu là :{0} - Từ kho {1} đến kho {2}", tphieuNhapxuatthuoc.IdPhieu, tphieuNhapxuatthuoc.IdKhoxuat, tphieuNhapxuatthuoc.IdKhonhap), action.Delete, "UI");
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

		// Token: 0x06000A74 RID: 2676 RVA: 0x0014F590 File Offset: 0x0014D790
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
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn lý do " + (this.chkPhieudutru.Checked ? " dự trù" : (" xuất " + this.ten_kieuthuoc_vt)), true);
				this.txtLyDoXuat.Focus();
				result = false;
			}
			else if (this.txtKhoXuat.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho xuất", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải chọn kho để nhập " + this.ten_kieuthuoc_vt, true);
				this.txtKhonhan.Focus();
				result = false;
			}
			else if (this.txtKhonhan.MyID.ToString() == this.txtKhoXuat.MyID.ToString())
			{
				Utility.SetMsg(this.lblMsg, "Kho nhập và kho xuất phải khác nhau", true);
				this.txtKhoXuat.Focus();
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0014F790 File Offset: 0x0014D990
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

		// Token: 0x06000A76 RID: 2678 RVA: 0x0014F7E4 File Offset: 0x0014D9E4
		private void cmdGetData_Click(object sender, EventArgs e)
		{
			this.getThuocTrongKho();
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0014F7F0 File Offset: 0x0014D9F0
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

		// Token: 0x06000A78 RID: 2680 RVA: 0x0014F864 File Offset: 0x0014DA64
		private void grdKhoXuat_UpdatingCell(object sender, UpdatingCellEventArgs e)
		{
			if (e.Column.Key == "SO_LUONG_CHUYEN")
			{
				decimal d = Utility.DecimaltoDbnull(e.Value);
				decimal num = Utility.DecimaltoDbnull(e.InitialValue);
				decimal d2 = Utility.DecimaltoDbnull(this.grdKhoXuat.GetValue("So_luong"));
				if (d < 0m)
				{
					Utility.ShowMsg("Số lượng " + this.ten_kieuthuoc_vt + " cần chuyển phải >=0", "Thông báo", MessageBoxIcon.Exclamation);
					e.Cancel = true;
				}
				else if (d > d2)
				{
					Utility.ShowMsg(string.Concat(new string[]
					{
						"Số lượng ",
						this.ten_kieuthuoc_vt,
						" cần chuyển phải <= số lượng ",
						this.ten_kieuthuoc_vt,
						" có trong kho"
					}), "Thông báo", MessageBoxIcon.Exclamation);
					e.Value = num;
					e.Cancel = true;
				}
				else
				{
					this.grdKhoXuat.CurrentRow.IsChecked = (d > 0m);
				}
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0014F998 File Offset: 0x0014DB98
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.AddDetails();
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0014F9A4 File Offset: 0x0014DBA4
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

		// Token: 0x06000A7B RID: 2683 RVA: 0x0014FA98 File Offset: 0x0014DC98
		private void AddDetail(GridEXRow gridExRow)
		{
			try
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				decimal d = Utility.DecimaltoDbnull(gridExRow.Cells["sLuongAo"].Value, 0);
				decimal d2 = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG_THAT"].Value);
				decimal num = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG_CHUYEN"].Value, 0);
				if (num > 0m)
				{
					string value = Utility.sDbnull(gridExRow.Cells["NGAY_HET_HAN"].Value);
					dateTime = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan].Value).Date;
					dateTime2 = Convert.ToDateTime(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap].Value).Date;
					string value2 = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoLo].Value);
					int num2 = Utility.Int32Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuoc].Value, -1);
					decimal num3 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
					decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
					decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
					decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.Vat].Value, 0);
					int num7 = Utility.Int32Dbnull(gridExRow.Cells["IsHetHan"].Value, 0);
					string value3 = Utility.sDbnull(gridExRow.Cells[TThuockho.Columns.MaNhacungcap].Value, 0);
					long num8 = Utility.Int64Dbnull(gridExRow.Cells[TThuockho.Columns.IdThuockho].Value, -1);
					DataRow[] array = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdChuyen + "=" + num8.ToString());
					decimal d3;
					if (array.Length <= 0)
					{
						DataRow dataRow = this.m_dtDataPhieuChiTiet.NewRow();
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num2;
						dataRow["ten_donvitinh"] = Utility.sDbnull(gridExRow.Cells["ten_donvitinh"].Value);
						dataRow["IsHetHan"] = num7;
						DataRow[] array2 = this.m_dtDmucThuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + num2);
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
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num6;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num5;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoDky] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoDky].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(gridExRow.Cells[TPhieuNhapxuatthuocChitiet.Columns.SoQdinhthau].Value);
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num4;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num8;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num3 * num;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
						dataRow["NGAY_HET_HAN"] = value;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = dateTime;
						dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
						d3 = num;
						this.m_dtDataPhieuChiTiet.Rows.Add(dataRow);
					}
					else
					{
						array[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]) + num;
						d3 = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]);
						this.m_dtDataPhieuChiTiet.AcceptChanges();
					}
					gridExRow.BeginEdit();
					gridExRow.Cells["SO_LUONG"].Value = d2 - d3 - d;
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

		// Token: 0x06000A7C RID: 2684 RVA: 0x001501A0 File Offset: 0x0014E3A0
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

		// Token: 0x06000A7D RID: 2685 RVA: 0x00150294 File Offset: 0x0014E494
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
				long num2 = Utility.Int64Dbnull(gridExRow.Cells[TThuockho.Columns.IdChuyen].Value, -1);
				decimal num3 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaNhap].Value, 0);
				decimal num4 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBhyt].Value, 0);
				decimal num5 = Utility.DecimaltoDbnull(gridExRow.Cells[TThuockho.Columns.GiaBan].Value, 0);
				decimal num6 = Utility.DecimaltoDbnull(gridExRow.Cells["SO_LUONG"].Value, 0);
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
					array[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]) + num6;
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

		// Token: 0x06000A7E RID: 2686 RVA: 0x00150850 File Offset: 0x0014EA50
		private void ResetValueInGridEx()
		{
			this.grdKhoXuat.UnCheckAllRecords();
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00150860 File Offset: 0x0014EA60
		private void UpdateWhenChanged()
		{
			foreach (object obj in this.m_dtDataThuocKho.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = this.m_dtDataPhieuChiTiet.Select("id_chuyen=" + Utility.sDbnull(dataRow[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho]));
				if (array.Length > 0)
				{
					decimal d = Utility.DecimaltoDbnull(array[0]["SO_LUONG"]);
					decimal d2 = Utility.DecimaltoDbnull(dataRow["SO_LUONG_THAT"]);
					decimal d3 = Utility.DecimaltoDbnull(dataRow["SLuongAo"]);
					dataRow["SO_LUONG"] = d2 - d - d3;
				}
				dataRow["SO_LUONG_CHUYEN"] = 0;
			}
			this.m_dtDataThuocKho.AcceptChanges();
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00150980 File Offset: 0x0014EB80
		private void cmdPrevius_Click(object sender, EventArgs e)
		{
			this.RemoveDetails();
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0015098A File Offset: 0x0014EB8A
		private void cboKhoNhap_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ModifyCommand();
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00150994 File Offset: 0x0014EB94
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
						decimal num2 = Utility.DecimaltoDbnull(dataRow["SO_LUONG_CHUYEN"]);
						if (num2 > 0m)
						{
							DataRow[] array = this.m_dtDataThuocKho.Select(DmucThuoc.Columns.IdThuoc + "=" + num, "NGAY_HETHAN ASC");
							if (array.Length > 0)
							{
								decimal d = 0m;
								DateTime dateTime = DateTime.Now;
								decimal d2 = Utility.DecimaltoDbnull(array.CopyToDataTable<DataRow>().Compute("SUM(SO_LUONG)", "1=1"), 0);
								if (d2 >= num2)
								{
									foreach (DataRow dataRow2 in array)
									{
										decimal d3 = 0m;
										if (num2 > 0m)
										{
											decimal num3 = Utility.DecimaltoDbnull(dataRow2["SO_LUONG"], 0);
											decimal num4;
											if (num3 > num2)
											{
												num4 = num2;
												num2 = 0m;
											}
											else
											{
												num4 = num3;
												num2 -= num4;
											}
											string value = Utility.sDbnull(dataRow2["NGAY_HET_HAN"]);
											string value2 = Utility.sDbnull(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.SoLo]);
											int num5 = Utility.Int32Dbnull(dataRow2[TThuockho.Columns.IdThuoc], -1);
											dateTime = Convert.ToDateTime(dataRow2[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap]).Date;
											decimal num6 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaNhap], 0);
											decimal num7 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBan], 0);
											decimal num8 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.GiaBhyt], 0);
											decimal num9 = Utility.DecimaltoDbnull(dataRow2[TThuockho.Columns.Vat], 0);
											int num10 = Utility.Int32Dbnull(dataRow2["IsHetHan"], 0);
											string value3 = Utility.sDbnull(dataRow2[TThuockho.Columns.MaNhacungcap], 0);
											long num11 = Utility.Int64Dbnull(dataRow2[TThuockho.Columns.IdThuockho], -1);
											DataRow[] array3 = this.m_dtDataPhieuChiTiet.Select(TPhieuNhapxuatthuocChitiet.Columns.IdThuockho + "=" + num11.ToString());
											if (array3.Length <= 0)
											{
												DataRow dataRow3 = this.m_dtDataPhieuChiTiet.NewRow();
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MotaThem] = string.Empty;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuoc] = num5;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayNhap] = dateTime;
												dataRow3["ten_donvitinh"] = Utility.sDbnull(dataRow2["ten_donvitinh"]);
												dataRow3["IsHetHan"] = num10;
												DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(num5);
												if (dmucThuoc != null)
												{
													dataRow3[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(dmucThuoc.TenThuoc);
													dataRow3[DmucThuoc.Columns.HamLuong] = Utility.sDbnull(dmucThuoc.HamLuong);
													dataRow3[DmucThuoc.Columns.HoatChat] = Utility.sDbnull(dmucThuoc.HoatChat);
													dataRow3[DmucThuoc.Columns.NuocSanxuat] = Utility.sDbnull(dmucThuoc.NuocSanxuat);
													dataRow3[DmucThuoc.Columns.HangSanxuat] = Utility.sDbnull(dmucThuoc.HangSanxuat);
												}
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBhyt] = num8;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.Vat] = num9;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaNhap] = num6;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.DonGia] = num6;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.MaNhacungcap] = value3;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLo] = value2;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdThuockho] = -1;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.GiaBan] = num7;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdChuyen] = num11;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.SoLuong] = num4;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ThanhTien] = num6 * num4;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.ChietKhau] = 0;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.NgayHethan] = value;
												dataRow3[TPhieuNhapxuatthuocChitiet.Columns.IdPhieu] = -1;
												d3 = num4;
												this.m_dtDataPhieuChiTiet.Rows.Add(dataRow3);
											}
											else
											{
												array3[0]["SO_LUONG"] = Utility.DecimaltoDbnull(array3[0]["SO_LUONG"]) + d;
												d3 = Utility.DecimaltoDbnull(array3[0]["SO_LUONG"]);
												this.m_dtDataPhieuChiTiet.AcceptChanges();
											}
										}
										dataRow2["SO_LUONG"] = Utility.DecimaltoDbnull(dataRow2["SO_LUONG"], 0) - d3;
										dataRow2["SO_LUONG_CHUYEN"] = 0;
									}
								}
								else if (!dictionary.ContainsKey(num))
								{
									dictionary.Add(num, str + string.Format("-->không đủ(Số lượng có:{0}-số lượng cần chuyển:{1}", d2.ToString(), num2.ToString()));
								}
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

		// Token: 0x06000A83 RID: 2691 RVA: 0x001511E0 File Offset: 0x0014F3E0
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

		// Token: 0x040012AC RID: 4780
		private DataTable m_dtKhoNhap;

		// Token: 0x040012AD RID: 4781
		private DataTable m_dtKhoXuat = new DataTable();

		// Token: 0x040012AE RID: 4782
		private int statusHethan = 1;

		// Token: 0x040012AF RID: 4783
		public DataTable p_mDataPhieuNhapKho = new DataTable();

		// Token: 0x040012B0 RID: 4784
		private DataTable m_dtDataPhieuChiTiet = new DataTable();

		// Token: 0x040012B1 RID: 4785
		public action m_enAction = action.Insert;

		// Token: 0x040012B2 RID: 4786
		public bool b_Cancel = false;

		// Token: 0x040012B3 RID: 4787
		public string PerForm;

		// Token: 0x040012B4 RID: 4788
		public GridEX grdList;

		// Token: 0x040012B5 RID: 4789
		public string KIEU_THUOC_VT = "THUOC";

		// Token: 0x040012B6 RID: 4790
		private DataTable m_PhieuDuTru = new DataTable();

		// Token: 0x040012B7 RID: 4791
		private DataTable m_dtDmucThuoc = new DataTable();

		// Token: 0x040012B8 RID: 4792
		private string ten_kieuthuoc_vt = "Thuốc";

		// Token: 0x040012B9 RID: 4793
		private DataTable m_dtDataThuocKho = new DataTable();

		// Token: 0x040012BC RID: 4796
		private Label label2;

		// Token: 0x040012BE RID: 4798
		private Label label9;
	}
}
