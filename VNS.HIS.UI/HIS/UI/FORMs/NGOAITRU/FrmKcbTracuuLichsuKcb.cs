using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.Common.Layouts;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;
using MaskedTextBox;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000CF RID: 207
	public partial class FrmKcbTracuuLichsuKcb : Form
	{
		// Token: 0x060012B9 RID: 4793 RVA: 0x0024D9D8 File Offset: 0x0024BBD8
		public FrmKcbTracuuLichsuKcb(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyPreview = true;
			LogManager.GetCurrentClassLogger();
			this.dtInput_Date.Value = (this.dtpCreatedDate.Value = (this.dtNgayNhapVien.Value = globalVariables.SysDate));
			this.dtFromDate.Value = globalVariables.SysDate;
			this.dtToDate.Value = globalVariables.SysDate;
			this.txtIdKhoaNoiTru.Visible = (this.txtPatientDept_ID.Visible = globalVariables.IsAdmin);
			this.InitEvents();
			this._thamso = args;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0024DB48 File Offset: 0x0024BD48
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x0024DB5F File Offset: 0x0024BD5F
		public bool AllowTextChanged { get; set; }

		// Token: 0x060012BC RID: 4796 RVA: 0x0024DB68 File Offset: 0x0024BD68
		private void InitEvents()
		{
			base.Load += this.frm_KCB_Tracuu_lichsu_kcb_Load;
			base.KeyDown += this.frm_KCB_Tracuu_lichsu_kcb_KeyDown;
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.txtMaBenhChinh.TextChanged += this.txtMaBenhChinh_TextChanged;
			this.txtMaBenhphu.TextChanged += this.txtMaBenhphu_TextChanged;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x0024DBE4 File Offset: 0x0024BDE4
		private void grdLuotkham_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (PropertyLib._ThamKhamProperties.ViewAfterClick && !this._buttonClick)
				{
					if (!Utility.isValidGrid(this.grdLuotkham))
					{
						this.ClearControl();
					}
					string maluotkham = Utility.sDbnull(this.grdLuotkham.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
					DataTable dataSource = this._kcbThamkham.KcbLichsuKcbTimkiemphongkham(maluotkham);
					Utility.SetDataSourceForDataGridEx_Basic(this.grdRegExam, dataSource, true, true, "", "");
					this.grbRegs.Height = ((this.grdRegExam.GetDataRows().Length <= 1) ? 0 : 50);
					this.grdRegExam.MoveFirst();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x0024DCBC File Offset: 0x0024BEBC
		private void grdRegExam_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdRegExam))
				{
					this.ClearControl();
				}
				else
				{
					this.HienthithongtinBn();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0024DD0C File Offset: 0x0024BF0C
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.SearchPatient();
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0024DD16 File Offset: 0x0024BF16
		private void InitData()
		{
			THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0024DD68 File Offset: 0x0024BF68
		private void UpdateGroup()
		{
			if (Utility.isValidGrid(this.grdLuotkham))
			{
				var source = from x in ((DataView)this.grdLuotkham.DataSource).Table.AsEnumerable()
				group x by x.Field("ma_doituong_kcb") into g
				select new
				{
					Key = g.Key,
					Count = g.Count<DataRow>()
				};
				if (source.Count() >= 2)
				{
					if (this.grdLuotkham.RootTable.Groups.Count <= 0)
					{
						GridEXColumn column = this.grdList.RootTable.Columns["ma_doituong_kcb"];
						GridEXGroup group = new GridEXGroup(column)
						{
							GroupPrefix = "Nhóm đối tượng KCB: "
						};
						this.grdLuotkham.RootTable.Groups.Add(group);
					}
				}
				else
				{
					GridEXColumn column = this.grdLuotkham.RootTable.Columns["ma_doituong_kcb"];
					GridEXGroup group = new GridEXGroup(column);
					this.grdLuotkham.RootTable.Groups.Clear();
				}
				this.grdLuotkham.UpdateData();
				this.grdLuotkham.Refresh();
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0024DEBC File Offset: 0x0024C0BC
		private void SearchPatient()
		{
			try
			{
				this.ClearControl();
				this._malankham = "";
				this._objkcbdangky = null;
				this.ObjBenhnhan = null;
				this.ObjLuotkham = null;
				if (this._dtIcdPhu != null)
				{
					this._dtIcdPhu.Clear();
				}
				if (this._mDtAssignDetail != null)
				{
					this._mDtAssignDetail.Clear();
				}
				if (this._mDtPresDetail != null)
				{
					this._mDtPresDetail.Clear();
				}
				this._mDtDanhsachbenhnhanthamkham = this._kcbThamkham.KcbLichsuKcbTimkiemBenhnhan(this.dtFromDate.Value, this.dtToDate.Value, Utility.DoTrim(this.txtmaluotkham.Text), new int?(Utility.Int32Dbnull(this.txtIdBenhnhan.Text, -1)), Utility.DoTrim(this.txtTenBN.Text), Utility.DoTrim(this.txtTheBHYT.Text), Utility.Int32Dbnull(this.txtBacsikham.MyID, -1), this._thamso);
				Utility.SetDataSourceForDataGridEx_Basic(this.grdList, this._mDtDanhsachbenhnhanthamkham, true, true, "", KcbDanhsachBenhnhan.Columns.TenBenhnhan);
				if (this._dtIcdPhu != null && !this._dtIcdPhu.Columns.Contains(DmucBenh.Columns.MaBenh))
				{
					this._dtIcdPhu.Columns.Add(DmucBenh.Columns.MaBenh, typeof(string));
				}
				if (this._dtIcdPhu != null && !this._dtIcdPhu.Columns.Contains(DmucBenh.Columns.TenBenh))
				{
					this._dtIcdPhu.Columns.Add(DmucBenh.Columns.TenBenh, typeof(string));
				}
				this.grd_ICD.DataSource = this._dtIcdPhu;
				this.grdList.MoveFirst();
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0024E0C4 File Offset: 0x0024C2C4
		private void BindDoctorAssignInfo()
		{
			try
			{
				this._mDtDoctorAssign = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				DataBinding.BindDataCombox(this.cboDoctorAssign, this._mDtDoctorAssign, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboDoctorAssign.Items.Count > 0)
					{
						this.cboDoctorAssign.SelectedIndex = 0;
					}
				}
				else if (this.cboDoctorAssign.Items.Count > 0)
				{
					this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, globalVariables.gv_intIDNhanvien.ToString(CultureInfo.InvariantCulture));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0024E1AC File Offset: 0x0024C3AC
		private void GetDataChiDinh()
		{
			this._ds = this._kcbThamkham.LaythongtinCLSVaThuoc(Utility.Int32Dbnull(this.txtPatient_ID.Text, -1), Utility.sDbnull(this._malankham, ""), Utility.Int32Dbnull(this.txtExam_ID.Text));
			this._mDtAssignDetail = this._ds.Tables[0];
			this._mDtPresDetail = this._ds.Tables[1];
			Utility.SetDataSourceForDataGridEx(this.grdAssignDetail, this._mDtAssignDetail, false, true, "", "stt_hthi_dichvu,stt_hthi_chitiet,ten_chitietdichvu");
			this._mDtDonthuocChitietView = this._mDtPresDetail.Clone();
			foreach (object obj in this._mDtPresDetail.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				dataRow["CHON"] = 0;
				DataRow[] array = this._mDtDonthuocChitietView.Select(string.Concat(new string[]
				{
					KcbDonthuocChitiet.Columns.IdThuoc,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.IdThuoc], "-1"),
					"AND ",
					KcbDonthuocChitiet.Columns.DonGia,
					"=",
					Utility.sDbnull(dataRow[KcbDonthuocChitiet.Columns.DonGia], "-1")
				}));
				if (array.Length <= 0)
				{
					this._mDtDonthuocChitietView.ImportRow(dataRow);
				}
				else
				{
					array[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SoLuong], 0);
					array[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]);
					array[0]["TT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu]));
					array[0]["TT_BHYT"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BhytChitra]);
					array[0]["TT_BN"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
					array[0]["TT_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
					array[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(array[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
					array[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dataRow[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(array[0][KcbDonthuocChitiet.Columns.SttIn], 0));
					this._mDtDonthuocChitietView.AcceptChanges();
				}
			}
			Utility.SetDataSourceForDataGridEx(this.grdPresDetail, this._mDtDonthuocChitietView, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0024E5F0 File Offset: 0x0024C7F0
		private void frm_KCB_Tracuu_lichsu_kcb_Load(object sender, EventArgs e)
		{
			try
			{
				this.AllowTextChanged = false;
				this._lstVisibleColumns = Utility.GetVisibleColumns(this.grdAssignDetail);
				this.Load_DSach_ICD();
				this.txtBacsikham.Init(THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1));
				this.BindDoctorAssignInfo();
				this.AllowTextChanged = true;
				this.CauHinhThamKham();
				this.InitData();
				this.ClearControl();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this.txtPatient_Code.Focus();
				this.txtPatient_Code.Select();
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0024E6B0 File Offset: 0x0024C8B0
		private void Load_DSach_ICD()
		{
			try
			{
				this._kcbThamkham.LaydanhsachBenh();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0024E6FC File Offset: 0x0024C8FC
		private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				DataRow[] array;
				if (this._isLike)
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "%'");
				}
				else
				{
					array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhChinh.Text, "") + "'");
				}
				if (!string.IsNullOrEmpty(this.txtMaBenhChinh.Text))
				{
					if (array.GetLength(0) == 1)
					{
						this.txtMaBenhChinh.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
						this.txtTenBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					}
					else
					{
						this.txtTenBenhChinh.Text = "";
					}
				}
				else
				{
					this.txtTenBenhChinh.Text = "";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0024E854 File Offset: 0x0024CA54
		private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
		{
			DataRow[] array;
			if (this._isLike)
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "%'");
			}
			else
			{
				array = globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" + Utility.sDbnull(this.txtMaBenhphu.Text, "") + "'");
			}
			if (!string.IsNullOrEmpty(this.txtMaBenhphu.Text))
			{
				if (array.GetLength(0) == 1)
				{
					this.txtMaBenhphu.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
					this.txtTenBenhPhu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
				}
				else
				{
					this.txtTenBenhPhu.Text = "";
				}
			}
			else
			{
				this.txtMaBenhphu.Text = "";
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0024E970 File Offset: 0x0024CB70
		private void ClearControl()
		{
			this.txtReg_ID.Text = "";
			this.txtPatientDept_ID.Clear();
			this.txtIdKhoaNoiTru.Clear();
			this.txtKhoaNoiTru.Clear();
			foreach (object obj in this.pnlThongtinBNKCB.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				else if (control is MaskedEditBox)
				{
					control.Text = "";
				}
				else if (control is AutoCompleteTextbox)
				{
					((AutoCompleteTextbox)control)._Text = "";
				}
				else if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
			}
			foreach (object obj2 in this.pnlKetluan.Controls)
			{
				Control control = (Control)obj2;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				else if (control is MaskedEditBox)
				{
					control.Text = "";
				}
				else if (control is AutoCompleteTextbox)
				{
					((AutoCompleteTextbox)control)._Text = "";
				}
				else if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
			}
			foreach (object obj3 in this.pnlother.Controls)
			{
				Control control = (Control)obj3;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
				else if (control is MaskedEditBox)
				{
					control.Text = "";
				}
				else if (control is AutoCompleteTextbox)
				{
					((AutoCompleteTextbox)control)._Text = "";
				}
				else if (control is TextBox)
				{
					((TextBox)control).Clear();
				}
			}
			this.nmrSongayDT.Value = 0m;
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0024EC90 File Offset: 0x0024CE90
		private void GetData()
		{
			try
			{
				string text = Utility.sDbnull(this.grdLuotkham.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
				this._malankham = text;
				int num = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				this.ObjLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(text).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(num).ExecuteSingle<KcbLuotkham>();
				this.ObjBenhnhan = ReadOnlyRecord<KcbDanhsachBenhnhan>.FetchByID(this.ObjLuotkham.IdBenhnhan);
				if (this.ObjLuotkham != null)
				{
					this.ClearControl();
					this.txt_idchidinhphongkham.Text = Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
					this._objkcbdangky = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text));
					if (this._objkcbdangky != null)
					{
						DataTable dataTable = this._kcbThamkham.LayThongtinBenhnhanKCB(this.ObjLuotkham.MaLuotkham, Utility.Int32Dbnull(this.ObjLuotkham.IdBenhnhan, -1), Utility.Int32Dbnull(this.txt_idchidinhphongkham.Text));
						if (dataTable.Rows.Count > 0)
						{
							DataRow dataRow = dataTable.Rows[0];
							if (dataRow != null)
							{
								this.dtInput_Date.Value = Convert.ToDateTime(dataRow[KcbLuotkham.Columns.NgayTiepdon]);
								this.txtExam_ID.Text = Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
								this.txtKhoaDieuTri.Text = Utility.sDbnull(this.grdLuotkham.GetValue("ten_khoanoitru"));
								this.txtBuong.Text = Utility.sDbnull(this.grdLuotkham.GetValue("ten_buong"));
								this.txtGiuong.Text = Utility.sDbnull(this.grdLuotkham.GetValue("ten_giuong"));
								this.txtTrangthaiNgoaitru.Text = ((Utility.sDbnull(this.grdLuotkham.GetValue("trangthai_ngoaitru")) == "0") ? "Đang khám" : "Đã khám xong");
								this.txtTrangthaiNoitru.Text = Utility.sDbnull(this.grdLuotkham.GetValue("ten_trangthai_noitru"));
								Utility.Int32Dbnull(this.txtExam_ID.Text, -1);
								this.txtGioitinh.Text = Utility.sDbnull(this.grdList.GetValue(KcbDanhsachBenhnhan.Columns.GioiTinh), "");
								this.txt_idchidinhphongkham.Text = Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
								this.lblSOkham.Text = Utility.sDbnull(this.grdRegExam.GetValue(KcbDangkyKcb.Columns.SttKham));
								this.txtPatient_Name.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
								this.txtPatient_ID.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
								this.txtPatient_Code.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MaLuotkham], "");
								this.txtDiaChi.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiaChi], "");
								this.txtDiachiBHYT.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
								this.txtObjectType_Name.Text = Utility.sDbnull(dataRow[DmucDoituongkcb.Columns.TenDoituongKcb], "");
								this.txtSoBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.MatheBhyt], "");
								this.txtBHTT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.PtramBhyt], "0");
								this.txtNgheNghiep.Text = Utility.sDbnull(dataRow[KcbDanhsachBenhnhan.Columns.NgheNghiep], "");
								this.txtHanTheBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.NgayketthucBhyt], "");
								this.dtpNgayhethanBHYT.Text = Utility.sDbnull(dataRow[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
								KcbBenhAn kcbBenhAn = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(this.ObjLuotkham.IdBenhnhan).ExecuteSingle<KcbBenhAn>();
								this.txtSoBa.Text = ((kcbBenhAn != null) ? string.Format("{0}-{1}", kcbBenhAn.LoaiBa, kcbBenhAn.SoBenhAn) : "");
								if (this.ObjBenhnhan.NgaySinh != null)
								{
									this.txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) - this.ObjBenhnhan.NgaySinh.Value.Year);
								}
								if (this._objkcbdangky != null)
								{
									this.txtReg_ID.Text = Utility.sDbnull(this._objkcbdangky.IdKham);
									this.dtpCreatedDate.Value = Convert.ToDateTime(this._objkcbdangky.NgayDangky);
									this.txtDepartment_ID.Text = Utility.sDbnull(this._objkcbdangky.IdPhongkham);
									DataRow dataRow2 = (from p in globalVariables.gv_dtDmucPhongban.AsEnumerable()
									where p[DmucKhoaphong.Columns.IdKhoaphong].Equals(this._objkcbdangky.IdPhongkham)
									select p).FirstOrDefault<DataRow>();
									if (dataRow2 != null)
									{
										this.txtPhongkham.Text = Utility.sDbnull(dataRow2["ten_khoaphong"], "");
									}
									this.txtTenDvuKham.Text = Utility.sDbnull(this._objkcbdangky.TenDichvuKcb);
									this.txtNguoiTiepNhan.Text = Utility.sDbnull(this._objkcbdangky.NguoiTao);
									try
									{
										this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, Utility.sDbnull(this._objkcbdangky.IdBacsikham, -1));
									}
									catch (Exception ex)
									{
										if (globalVariables.IsAdmin)
										{
											Utility.ShowMsg(ex.ToString());
										}
									}
								}
								this._kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(this._objkcbdangky.IdKham).ExecuteSingle<KcbChandoanKetluan>();
								if (this._kcbChandoanKetluan != null)
								{
									this.txtKet_Luan._Text = Utility.sDbnull(this._kcbChandoanKetluan.Ketluan);
									this.txtHuongdieutri._Text = this._kcbChandoanKetluan.HuongDieutri;
									this.nmrSongayDT.Value = Utility.DecimaltoDbnull(this._kcbChandoanKetluan.SongayDieutri, 0);
									this.txtHa.Text = Utility.sDbnull(this._kcbChandoanKetluan.Huyetap);
									this.txtMach.Text = Utility.sDbnull(this._kcbChandoanKetluan.Mach);
									this.txtNhipTim.Text = Utility.sDbnull(this._kcbChandoanKetluan.Nhiptim);
									this.txtNhipTho.Text = Utility.sDbnull(this._kcbChandoanKetluan.Nhiptho);
									this.txtNhietDo.Text = Utility.sDbnull(this._kcbChandoanKetluan.Nhietdo);
									this.txtCannang.Text = Utility.sDbnull(this._kcbChandoanKetluan.Cannang);
									this.txtSoNgayHen.Text = Utility.sDbnull(this._kcbChandoanKetluan.SoNgayhen);
									this.txtChieucao.Text = Utility.sDbnull(this._kcbChandoanKetluan.Chieucao);
									if (!string.IsNullOrEmpty(Utility.sDbnull(this._kcbChandoanKetluan.Nhommau)) && Utility.sDbnull(this._kcbChandoanKetluan.Nhommau) != "-1")
									{
										this.txtNhommau._Text = Utility.sDbnull(this._kcbChandoanKetluan.Nhommau);
									}
									this.AllowTextChanged = true;
									this._isLike = false;
									this.txtChanDoan._Text = Utility.sDbnull(this._kcbChandoanKetluan.Chandoan);
									this.txtChanDoanKemTheo.Text = Utility.sDbnull(this._kcbChandoanKetluan.ChandoanKemtheo);
									this.txtMaBenhChinh.Text = Utility.sDbnull(this._kcbChandoanKetluan.MabenhChinh);
									string text2 = Utility.sDbnull(this._kcbChandoanKetluan.MabenhPhu, "");
									this._isLike = true;
									this.AllowTextChanged = false;
									this._dtIcdPhu.Clear();
									if (!string.IsNullOrEmpty(text2))
									{
										string[] array = text2.Split(new char[]
										{
											','
										});
										foreach (string text3 in array)
										{
											if (!string.IsNullOrEmpty(text3))
											{
												DataRow dataRow3 = this._dtIcdPhu.NewRow();
												dataRow3[DmucBenh.Columns.MaBenh] = text3;
												dataRow3[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text3);
												this._dtIcdPhu.Rows.Add(dataRow3);
												this._dtIcdPhu.AcceptChanges();
											}
										}
										this.grd_ICD.DataSource = this._dtIcdPhu;
									}
								}
								this.GetDataChiDinh();
							}
						}
					}
					else
					{
						this.ClearControl();
					}
				}
			}
			catch (Exception ex2)
			{
				Utility.ShowMsg("Lỗi: " + ex2.Message);
			}
			finally
			{
				this.KiemTraDaInPhoiBhyt();
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0024F700 File Offset: 0x0024D900
		private void KiemTraDaInPhoiBhyt()
		{
			this.lblMessage.Visible = (this.ObjLuotkham != null && this.ObjLuotkham.MaDoituongKcb == "BHYT");
			if (this.ObjLuotkham != null && this.ObjLuotkham.MaDoituongKcb == "BHYT")
			{
				SqlQuery sqlQuery = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtPatient_ID.Text)).And(KcbPhieuDct.Columns.LoaiThanhtoan).IsEqualTo(Utility.Int32Dbnull(KieuThanhToan.NgoaiTru));
				if (sqlQuery.GetRecordCount() > 0)
				{
					KcbPhieuDct kcbPhieuDct = sqlQuery.ExecuteSingle<KcbPhieuDct>();
					if (kcbPhieuDct != null)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Đã in phôi bởi {0}, vào lúc: {1}", kcbPhieuDct.NguoiTao, kcbPhieuDct.NgayTao), true);
					}
				}
				else
				{
					this.lblMessage.Visible = false;
				}
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0024F838 File Offset: 0x0024DA38
		private string GetTenBenh(string maBenh)
		{
			string result = "";
			DataRow[] array = globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", maBenh));
			if (array.GetLength(0) > 0)
			{
				result = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
			}
			return result;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0024F89C File Offset: 0x0024DA9C
		private void HienthithongtinBn()
		{
			try
			{
				if (Utility.isValidGrid(this.grdRegExam))
				{
					this.AllowTextChanged = false;
					if (this._dtIcdPhu != null)
					{
						this._dtIcdPhu.Rows.Clear();
					}
					this.GetData();
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0024F938 File Offset: 0x0024DB38
		private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdList))
				{
					this.ClearControl();
				}
				int value = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
				DataTable dataSource = this._kcbThamkham.KcbLichsuKcbLuotkham(new int?(value));
				Utility.SetDataSourceForDataGridEx_Basic(this.grdLuotkham, dataSource, true, true, "", "");
				this.UpdateGroup();
				this.grdLuotkham.MoveFirst();
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0024F9EC File Offset: 0x0024DBEC
		private void Unlock()
		{
			try
			{
				if (this.ObjLuotkham != null)
				{
					KcbPhieuDct kcbPhieuDct = new Select().From(KcbPhieuDct.Schema).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(this.ObjLuotkham.MaLuotkham).And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(this.ObjLuotkham.IdBenhnhan).ExecuteSingle<KcbPhieuDct>();
					if (kcbPhieuDct != null)
					{
						Utility.ShowMsg("Bệnh nhân này thuộc đối tượng BHYT đã được in phôi. Bạn cần liên hệ bộ phận thanh toán hủy in phôi để mở khóa bệnh nhân");
					}
					else
					{
						new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.Locked).EqualTo(0).Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(string.Empty).Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(null).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.ObjLuotkham.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.ObjLuotkham.IdBenhnhan).Execute();
						this.ObjLuotkham.Locked = 0;
						this.GetData();
					}
				}
			}
			catch (Exception ex)
			{
				if (globalVariables.IsAdmin)
				{
					Utility.ShowMsg(ex.ToString());
				}
			}
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0024FB4C File Offset: 0x0024DD4C
		private void frm_KCB_Tracuu_lichsu_kcb_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if ((base.ActiveControl != null && base.ActiveControl.Name == this.grdList.Name) || (this.tabPageChanDoan.ActiveControl != null && this.tabPageChanDoan.ActiveControl.Name == this.txtMaBenhphu.Name))
				{
					return;
				}
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
			}
			if (e.Control & e.KeyCode == Keys.F)
			{
				this.cmdSearch.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.Control && e.KeyCode == Keys.U)
			{
				this.Unlock();
			}
			if (e.Control && e.KeyCode == Keys.F5)
			{
			}
			if (e.KeyCode == Keys.F11 && base.ActiveControl != null)
			{
				Utility.ShowMsg(base.ActiveControl.Name);
			}
			if (e.KeyCode == Keys.F1)
			{
				this.tabDiagInfo.SelectedTab = this.tabPageChanDoan;
				this.txtMach.Focus();
			}
			if (e.KeyCode == Keys.F2)
			{
				this.tabDiagInfo.SelectedTab = this.tabPageChiDinhCLS;
			}
			if (e.KeyCode == Keys.F6)
			{
				this.txtPatient_Code.SelectAll();
				this.txtPatient_Code.Focus();
			}
			else
			{
				if (e.KeyCode == Keys.F3)
				{
				}
				if (e.KeyCode == Keys.F4)
				{
				}
				if (e.KeyCode == Keys.A && e.Control)
				{
				}
				if (e.Control && e.KeyCode == Keys.N)
				{
				}
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0024FD90 File Offset: 0x0024DF90
		private void CauHinhThamKham()
		{
			if (PropertyLib._ThamKhamProperties != null)
			{
				this.uiStatusBar1.Visible = !PropertyLib._ThamKhamProperties.HideStatusBar;
				this.grdList.Height = ((PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan <= 0) ? 0 : PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan);
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0024FDEC File Offset: 0x0024DFEC
		private void grdList_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (PropertyLib._ThamKhamProperties.ViewAfterClick && !this._buttonClick)
				{
					if (!Utility.isValidGrid(this.grdList))
					{
						this.ClearControl();
					}
					int value = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
					DataTable dataSource = this._kcbThamkham.KcbLichsuKcbLuotkham(new int?(value));
					Utility.SetDataSourceForDataGridEx_Basic(this.grdLuotkham, dataSource, true, true, "", "");
					this.UpdateGroup();
					this.grdLuotkham.MoveFirst();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0024FEAC File Offset: 0x0024E0AC
		private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					string text = Utility.AutoFullPatientCode(this.txtmaluotkham.Text);
					this.ClearControl();
					this.txtmaluotkham.Text = text;
					DataTable dataTable = this._kcbThamkham.TimkiemThongtinBenhnhansaukhigoMaBN(this.txtmaluotkham.Text, -1, globalVariables.MA_KHOA_THIEN);
					this.grdList.DataSource = null;
					this.grdList.DataSource = dataTable;
					if (dataTable.Rows.Count > 0)
					{
						this.AllowTextChanged = false;
						if (this._dtIcdPhu != null)
						{
							this._dtIcdPhu.Rows.Clear();
						}
						if (!Utility.isValidGrid(this.grdList))
						{
							this.ClearControl();
						}
						this.grdList.DataSource = null;
						int value = Utility.Int32Dbnull(this.grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
						DataTable dataSource = this._kcbThamkham.KcbLichsuKcbLuotkham(new int?(value));
						Utility.SetDataSourceForDataGridEx_Basic(this.grdLuotkham, dataSource, true, true, "", "");
						this.UpdateGroup();
						this.grdLuotkham.MoveFirst();
						if (!Utility.isValidGrid(this.grdLuotkham))
						{
							this.ClearControl();
						}
						this.grdLuotkham.DataSource = null;
						string maluotkham = Utility.sDbnull(this.grdLuotkham.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
						DataTable dataSource2 = this._kcbThamkham.KcbLichsuKcbTimkiemphongkham(maluotkham);
						Utility.SetDataSourceForDataGridEx_Basic(this.grdRegExam, dataSource2, true, true, "", "");
						this.grbRegs.Height = ((this.grdRegExam.GetDataRows().Length <= 1) ? 0 : 50);
						this.grdRegExam.MoveFirst();
						this.txtPatient_Code.SelectAll();
					}
					else
					{
						string text2 = this.txtPatient_Code.Text;
						this.ClearControl();
						this.txtmaluotkham.Text = text2;
						this.txtmaluotkham.SelectAll();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00250124 File Offset: 0x0024E324
		private void mnuxemketqua_Click(object sender, EventArgs e)
		{
			this.mnuxemketqua.Tag = (this.mnuxemketqua.Checked ? "1" : "0");
			if (PropertyLib._ThamKhamProperties.HienthiKetquaCLSTrongluoiChidinh)
			{
				Utility.ShowColumns(this.grdAssignDetail, this.mnuxemketqua.Checked ? this._lstResultColumns : this._lstVisibleColumns);
			}
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00250194 File Offset: 0x0024E394
		private void cmdInphieuhen_Click(object sender, EventArgs e)
		{
			try
			{
				DataTable dataTable = SPs.KcbThamkhamInphieuhenBenhnhan(Utility.sDbnull(this.txtPatient_Code.Text, ""), new long?(Utility.Int64Dbnull(this.txtPatient_ID.Text, -1))).GetDataSet().Tables[0];
				THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_inphieuhen_benhnhan.xml");
				KcbInphieu.INPHIEU_HEN(dataTable, "PHIẾU HẸN KHÁM");
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00250228 File Offset: 0x0024E428
		private void grdLuotkham_ColumnButtonClick(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (!Utility.isValidGrid(this.grdLuotkham))
				{
					this.ClearControl();
				}
				string maluotkham = Utility.sDbnull(this.grdLuotkham.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
				DataTable dataTable = this._kcbThamkham.KcbLichsuKcbTimkiemphongkham(maluotkham);
				if (dataTable.Rows.Count > 0)
				{
					this.grdRegExam.DataSource = dataTable;
					this.grbRegs.Height = ((this.grdRegExam.GetDataRows().Length <= 1) ? 0 : 50);
					this.grdRegExam.MoveFirst();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x002502EC File Offset: 0x0024E4EC
		private void cmdLuuChandoan_Click(object sender, EventArgs e)
		{
			if (Utility.Int32Dbnull(this.txtSoNgayHen.Text) > 0)
			{
				new Update(KcbChandoanKetluan.Schema).Set(KcbChandoanKetluan.Columns.SoNgayhen).EqualTo(Utility.Int32Dbnull(this.txtSoNgayHen.Text)).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(this.txtPatient_Code.Text)).Execute();
			}
		}

		// Token: 0x04001F82 RID: 8066
		private readonly KCB_THAMKHAM _kcbThamkham = new KCB_THAMKHAM();

		// Token: 0x04001F83 RID: 8067
		private readonly DataTable _dtIcdPhu = new DataTable();

		// Token: 0x04001F84 RID: 8068
		private readonly List<string> _lstResultColumns = new List<string>
		{
			"ten_chitietdichvu",
			"ketqua_cls",
			"binhthuong_nam",
			"binhthuong_nu"
		};

		// Token: 0x04001F85 RID: 8069
		private bool _buttonClick;

		// Token: 0x04001F86 RID: 8070
		private KcbChandoanKetluan _kcbChandoanKetluan;

		// Token: 0x04001F87 RID: 8071
		private DataTable _mDtDanhsachbenhnhanthamkham = new DataTable();

		// Token: 0x04001F88 RID: 8072
		private DataSet _ds = new DataSet();

		// Token: 0x04001F89 RID: 8073
		private bool _isLike = true;

		// Token: 0x04001F8A RID: 8074
		private List<string> _lstVisibleColumns = new List<string>();

		// Token: 0x04001F8B RID: 8075
		private DataTable _mDtAssignDetail;

		// Token: 0x04001F8C RID: 8076
		private DataTable _mDtDoctorAssign;

		// Token: 0x04001F8D RID: 8077
		private DataTable _mDtDonthuocChitietView = new DataTable();

		// Token: 0x04001F8E RID: 8078
		private DataTable _mDtPresDetail = new DataTable();

		// Token: 0x04001F8F RID: 8079
		private string _malankham = "";

		// Token: 0x04001F90 RID: 8080
		public KcbDanhsachBenhnhan ObjBenhnhan = null;

		// Token: 0x04001F91 RID: 8081
		public KcbLuotkham ObjLuotkham = null;

		// Token: 0x04001F92 RID: 8082
		private KcbDangkyKcb _objkcbdangky;

		// Token: 0x04001F93 RID: 8083
		private string _thamso = "ALL";
	}
}
