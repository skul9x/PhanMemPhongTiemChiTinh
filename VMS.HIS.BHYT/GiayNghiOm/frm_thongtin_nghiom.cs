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
using Janus.Windows.Ribbon;
using SubSonic;
using VMS.HIS.BHYT.Class;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VMS.HIS.BHYT.GiayNghiOm
{
	// Token: 0x0200000D RID: 13
	public partial class frm_thongtin_nghiom : Form
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00018ED0 File Offset: 0x000170D0
		public frm_thongtin_nghiom()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.dtpngaysinh.Value = (this.dtpNgaycapphat.Value = (this.dtpngaynghi.Value = (this.dtphetngay.Value = globalVariables.SysDate)));
			this.lblMessage.Text = "";
			this.txtlydohuy._OnSaveAs += this.txtlydohuy__OnSaveAs;
			this.txtlydohuy._OnShowData += this.txtlydohuy__OnShowData;
			this.txtlydonghiom._OnSaveAs += this.txtlydonghiom__OnSaveAs;
			this.txtlydonghiom._OnShowData += this.txtlydonghiom__OnShowData;
			this.txtdonvilamviec._OnSaveAs += this.txtdonvilamviec__OnSaveAs;
			this.txtdonvilamviec._OnShowData += this.txtdonvilamviec__OnShowData;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00018FF8 File Offset: 0x000171F8
		private void txtdonvilamviec__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtlydonghiom.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdonvilamviec.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtdonvilamviec.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtdonvilamviec.myCode;
					this.txtdonvilamviec.Init();
					this.txtdonvilamviec.SetCode(myCode);
					this.txtdonvilamviec.Focus();
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00019094 File Offset: 0x00017294
		private void txtdonvilamviec__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtdonvilamviec.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtdonvilamviec.myCode;
				this.txtdonvilamviec.Init();
				this.txtdonvilamviec.SetCode(myCode);
				this.txtdonvilamviec.Focus();
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000190F8 File Offset: 0x000172F8
		private void txtlydohuy__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtlydohuy.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtlydohuy.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtlydohuy.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtlydohuy.myCode;
					this.txtlydohuy.Init();
					this.txtlydohuy.SetCode(myCode);
					this.txtlydohuy.Focus();
				}
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00019194 File Offset: 0x00017394
		private void txtlydohuy__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtlydohuy.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtlydohuy.myCode;
				this.txtlydohuy.Init();
				this.txtlydohuy.SetCode(myCode);
				this.txtlydohuy.Focus();
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000191F8 File Offset: 0x000173F8
		private void txtlydonghiom__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtlydonghiom.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtlydonghiom.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtlydonghiom.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtlydonghiom.myCode;
					this.txtlydonghiom.Init();
					this.txtlydonghiom.SetCode(myCode);
					this.txtlydonghiom.Focus();
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00019294 File Offset: 0x00017494
		private void txtlydonghiom__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtlydonghiom.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtlydonghiom.myCode;
				this.txtlydonghiom.Init();
				this.txtlydonghiom.SetCode(myCode);
				this.txtlydonghiom.Focus();
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000192F8 File Offset: 0x000174F8
		private void LoadNghiOmInfo()
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_CAPPHAT_SONGHIOM", "0", false) != "1"))
				{
					Utility.ResetMessageError(this.errorProvider1);
					if (globalVariables.UserName != null)
					{
						this._dtCapPhat = this._nghiOm.LayNghiomCapPhat(globalVariables.IsAdmin ? "ADMIN" : globalVariables.UserName);
						if (this._dtCapPhat.Rows.Count <= 0)
						{
							this.pNghiom.Enabled = false;
							Utility.SetMsgError(this.errorProvider1, this.pNghiom, "Đã xử dụng hết số nghỉ ốm được cấp ");
						}
						this.grdNghiomCapPhat.DataSource = this._dtCapPhat;
						this.grdNghiomCapPhat.AutoSizeColumns();
						NghiomLog nghiomLog = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien).OrderDesc(new string[]
						{
							NghiomLog.Columns.IdNghiomLog
						}).And(NghiomLog.Columns.TrangThai).IsEqualTo(0).ExecuteSingle<NghiomLog>();
						if (nghiomLog != null)
						{
							Utility.GotoNewRowJanus(this.grdNghiomCapPhat, NghiomLog.Columns.IdCapphat, Utility.sDbnull(nghiomLog.IdCapphat));
						}
						else
						{
							this.grdNghiomCapPhat.MoveFirst();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00019494 File Offset: 0x00017694
		private void GetDanhmucDungChung()
		{
			this.txtdonvilamviec.Init();
			this.txtlydonghiom.Init();
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000194B0 File Offset: 0x000176B0
		private void frm_thongtin_nghiom_Load(object sender, EventArgs e)
		{
			try
			{
				this.GetDanhmucDungChung();
				this.LaydanhsachbacsiChidinh();
				this.LoadNghiOmInfo();
				this.txtMaluotkham.Focus();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00019508 File Offset: 0x00017708
		private void cmdLoadnghiom_Click(object sender, EventArgs e)
		{
			this.LoadNghiOmInfo();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00019514 File Offset: 0x00017714
		private void LoadMauNghiomTheoCoSo(int status)
		{
			try
			{
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				int num = Utility.Int32Dbnull(this.grdNghiomCapPhat.GetValue(NghiomMau.Columns.IdMau));
				string empty = string.Empty;
				NghiomMau nghiomMau = ReadOnlyRecord<NghiomMau>.FetchByID(num);
				if (nghiomMau != null)
				{
					StoredProcedure storedProcedure = SPs.SinhSysNghiomMau(new int?(num), nghiomMau.MauNghiom, nghiomMau.KiHieu, nghiomMau.MaQuyen, "BV01", new int?(1));
					DataTable dataTable = storedProcedure.GetDataSet().Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						text = Utility.sDbnull(dataTable.Rows[0][SysNghiomMau.Columns.MauNghiom]);
						text4 = Utility.sDbnull(dataTable.Rows[0][SysNghiomMau.Columns.SerieHientai]);
						text2 = Utility.sDbnull(dataTable.Rows[0][SysNghiomMau.Columns.KiHieu]);
						text3 = Utility.sDbnull(dataTable.Rows[0][SysNghiomMau.Columns.MaQuyen]);
					}
				}
				this.txtMaunghiom.Text = text;
				this.txtSerie.Text = text4;
				this.txtKiHieu.Text = text2;
				this.txtSerieDau.Text = Utility.sDbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value, "");
				this.txtSerieCuoi.Text = Utility.sDbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieCuoi].Value, "");
				int num2 = Utility.Int32Dbnull(text4);
				this.txtSerie.Text = Utility.sDbnull((num2 <= 0) ? Utility.Int32Dbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value, 0) : num2);
				this.txtSerie.MaxLength = Utility.DoTrim(this.txtSerieCuoi.Text).Length;
				this.txtSerie.Text = this.txtSerie.Text.PadLeft(Utility.sDbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value).Length, '0');
				this.txtMaQuyen.Text = text3;
				this._nghiomCapphatID = Utility.Int32Dbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.IdCapphat].Value, 0);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00019800 File Offset: 0x00017A00
		private void grdNghiomCapPhat_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (!(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_CAPPHAT_SONGHIOM", "0", false) != "1"))
				{
					if (this.grdNghiomCapPhat.CurrentRow != null)
					{
						if (this.grdNghiomCapPhat.CurrentRow.RowType == RowType.Record)
						{
							this.LoadMauNghiomTheoCoSo(1);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0001989C File Offset: 0x00017A9C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000198B3 File Offset: 0x00017AB3
		private string Maluotkham { get; set; }

		// Token: 0x06000096 RID: 150 RVA: 0x000198BC File Offset: 0x00017ABC
		private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
		{
			try
			{
				this.Maluotkham = Utility.sDbnull(this.txtMaluotkham.Text.Trim());
				if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaluotkham.Text.Length < 8)
				{
					this.Maluotkham = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(this.txtMaluotkham.Text, 0), "000000");
					this.txtMaluotkham.Text = this.Maluotkham;
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00019978 File Offset: 0x00017B78
		private void LoadThongTin(string maLk)
		{
			this.ClearControl();
			this.lblMessage.Text = "";
			this.txtidnghiomlog.Text = "-1";
			DataTable dataTable = SPs.KcbGetthongtinNgaykham(Utility.sDbnull(maLk)).GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.txtidbenhnhan.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "-1");
				this.txttenbenhnhan.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
				this.dtpngaysinh.Value = Convert.ToDateTime(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.NgaySinh]);
				this.txtdiachi.Text = Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
				this.txtkhoaphong.Text = Utility.sDbnull(dataTable.Rows[0]["ten_khoaphong"], "");
				this.txttuoi.Text = Utility.sDbnull(dataTable.Rows[0]["tuoi"], "");
				this.txtmathebhyt.Text = Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.MatheBhyt], "") + "-" + Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.NoiDongtrusoKcbbd], "") + Utility.sDbnull(dataTable.Rows[0][KcbLuotkham.Columns.MaKcbbd], "");
				this.txtgioitinh.Text = ((Utility.sDbnull(dataTable.Rows[0][KcbDanhsachBenhnhan.Columns.IdGioitinh]) == "0") ? "Nam" : "Nữ");
				this.txtchandoan.Text = Utility.sDbnull(dataTable.Rows[0]["chan_doan"], "");
				this._objLuotkham = SPs.KcbGetthongtinLuotkham(maLk, new long?(Utility.Int64Dbnull(this.txtidbenhnhan.Text))).ExecuteTypedList<KcbLuotkham>().FirstOrDefault<KcbLuotkham>();
				if (this._objLuotkham != null)
				{
					DataTable dataTable2 = SPs.NghiomLogsGetthongtin(this._objLuotkham.MaLuotkham, new long?(Utility.Int64Dbnull(this._objLuotkham.IdBenhnhan))).GetDataSet().Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						DataRow[] source = dataTable2.Select("trang_thai = 0 ");
						if (source.Any<DataRow>())
						{
							using (DataTable dataTable3 = source.CopyToDataTable<DataRow>())
							{
								this.txtidnghiomlog.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.IdNghiomLog], "-1");
								this.txtdonvilamviec.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.DonviLamviec], "");
								this.txtBacsi.SetId(Utility.Int16Dbnull(dataTable3.Rows[0][NghiomLog.Columns.BacsyKhambenh], -1));
								this.txtchandoan.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.ChandoanPpdt], "");
								this.dtpngaynghi.Value = Convert.ToDateTime(dataTable3.Rows[0][NghiomLog.Columns.NghiTungay]);
								this.dtphetngay.Value = Convert.ToDateTime(dataTable3.Rows[0][NghiomLog.Columns.NghiDenngay]);
								this.txtsongaynghi.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.NghiSongay], "0");
								this.txthotencha.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.HotenCha], "");
								this.txthotenme.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.HotenMe], "");
								this.txtlydonghiom.Text = Utility.sDbnull(dataTable3.Rows[0][NghiomLog.Columns.GhiChu], "");
								Utility.SetMsg(this.lblMessage, string.Format("Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} (In lần thứ: {4} bởi tài khoản {5} ", new object[]
								{
									dataTable3.Rows[0][NghiomLog.Columns.MauNghiom],
									dataTable3.Rows[0][NghiomLog.Columns.MaQuyen],
									dataTable3.Rows[0][NghiomLog.Columns.KiHieu],
									dataTable3.Rows[0][NghiomLog.Columns.Serie],
									dataTable3.Rows[0][NghiomLog.Columns.LanIn],
									dataTable3.Rows[0][NghiomLog.Columns.NguoiIn]
								}), false);
							}
						}
						else
						{
							this.txtidnghiomlog.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.IdNghiomLog], "-1");
							this.txtdonvilamviec.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.DonviLamviec], "");
							this.txtBacsi.SetId(Utility.Int16Dbnull(dataTable2.Rows[0][NghiomLog.Columns.BacsyKhambenh], -1));
							this.txtchandoan.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.ChandoanPpdt], "");
							this.dtpngaynghi.Value = Convert.ToDateTime(dataTable2.Rows[0][NghiomLog.Columns.NghiTungay]);
							this.dtphetngay.Value = Convert.ToDateTime(dataTable2.Rows[0][NghiomLog.Columns.NghiDenngay]);
							this.txtsongaynghi.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.NghiSongay], "0");
							this.txthotencha.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.HotenCha], "");
							this.txthotenme.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.HotenMe], "");
							this.txtlydonghiom.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.GhiChu], "");
							this.txtlydohuy.Text = Utility.sDbnull(dataTable2.Rows[0][NghiomLog.Columns.MaLydo], "");
							Utility.SetMsg(this.lblMessage, string.Format("Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3}- Nhưng đã được hủy bởi tài khoản: {4} - Lý do hủy: {5} ", new object[]
							{
								dataTable2.Rows[0][NghiomLog.Columns.MauNghiom],
								dataTable2.Rows[0][NghiomLog.Columns.MaQuyen],
								dataTable2.Rows[0][NghiomLog.Columns.KiHieu],
								dataTable2.Rows[0][NghiomLog.Columns.Serie],
								dataTable2.Rows[0][NghiomLog.Columns.NguoiHuy],
								dataTable2.Rows[0][NghiomLog.Columns.MaLydo]
							}), true);
							this.cmdChuyen.Enabled = globalVariables.IsAdmin;
						}
					}
				}
				else
				{
					Utility.ShowMsg("Không tồn tại bệnh nhân");
				}
				this.txtdonvilamviec.Focus();
			}
			else
			{
				Utility.ShowMsg("Không tồn tại bệnh nhân");
			}
			this.ModifyCommand();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0001A214 File Offset: 0x00018414
		private void LaydanhsachbacsiChidinh()
		{
			try
			{
				this.txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
				{
					DmucNhanvien.Columns.IdNhanvien,
					DmucNhanvien.Columns.MaNhanvien,
					DmucNhanvien.Columns.TenNhanvien
				});
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					this.txtBacsi.SetId(-1);
				}
				else
				{
					this.txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0001A2C8 File Offset: 0x000184C8
		private NghiomLog CreateNghiomLog()
		{
			SqlQuery sqlQuery = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(this.txtidnghiomlog.Text, -1)).And(NghiomLog.Columns.TrangThai).IsEqualTo(0);
			NghiomLog nghiomLog = new NghiomLog();
			if (sqlQuery.GetRecordCount() <= 0)
			{
				nghiomLog.IsNew = true;
				nghiomLog.IdNghiomLog = -1L;
				nghiomLog.NgayTao = new DateTime?(globalVariables.SysDate);
				nghiomLog.NguoiTao = globalVariables.UserName;
				nghiomLog.IpMaytao = globalVariables.gv_strIPAddress;
				nghiomLog.IdCapphat = Utility.Int64Dbnull(this.grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.IdCapphat].Value);
				nghiomLog.MauNghiom = Utility.sDbnull(this.txtMaunghiom.Text);
				nghiomLog.KiHieu = Utility.sDbnull(this.txtKiHieu.Text);
				nghiomLog.MaQuyen = Utility.sDbnull(this.txtMaQuyen.Text);
				nghiomLog.Serie = Utility.sDbnull(this.txtSerie.Text);
			}
			else
			{
				NghiomLog nghiomLog2 = sqlQuery.ExecuteSingle<NghiomLog>();
				nghiomLog.IsNew = false;
				nghiomLog.MarkOld();
				nghiomLog.IdNghiomLog = Utility.Int64Dbnull(nghiomLog2.IdNghiomLog, -1);
				nghiomLog.NguoiSua = globalVariables.UserName;
				nghiomLog.NgaySua = new DateTime?(globalVariables.SysDate);
				nghiomLog.IpMaysua = globalVariables.gv_strIPAddress;
				nghiomLog.IdCapphat = Utility.Int64Dbnull(nghiomLog2.IdCapphat);
				nghiomLog.MauNghiom = Utility.sDbnull(nghiomLog2.MauNghiom);
				nghiomLog.KiHieu = Utility.sDbnull(nghiomLog2.KiHieu);
				nghiomLog.MaQuyen = Utility.sDbnull(nghiomLog2.MaQuyen);
				nghiomLog.Serie = Utility.sDbnull(nghiomLog2.Serie);
			}
			nghiomLog.IdBenhnhan = Utility.Int64Dbnull(this._objLuotkham.IdBenhnhan, -1);
			nghiomLog.MaLuotkham = Utility.sDbnull(this._objLuotkham.MaLuotkham);
			nghiomLog.DonviLamviec = Utility.sDbnull(this.txtdonvilamviec.Text);
			nghiomLog.ChandoanPpdt = Utility.sDbnull(this.txtchandoan.Text);
			nghiomLog.NghiTungay = this.dtpngaynghi.Value;
			nghiomLog.NghiDenngay = this.dtphetngay.Value;
			nghiomLog.NghiSongay = Utility.DecimaltoDbnull(this.txtsongaynghi.Text);
			nghiomLog.HotenCha = Utility.sDbnull(this.txthotencha.Text);
			nghiomLog.HotenMe = Utility.sDbnull(this.txthotenme.Text);
			nghiomLog.IdNhanvien = new short?(Utility.Int16Dbnull(globalVariables.gv_intIDNhanvien));
			nghiomLog.BacsyKhambenh = new short?(Utility.Int16Dbnull(this.txtBacsi.MyID));
			nghiomLog.TrangThai = new short?(0);
			nghiomLog.MaLydo = "";
			nghiomLog.GhiChu = Utility.sDbnull(this.txtlydonghiom.Text);
			nghiomLog.NgayCapphat = this.dtpNgaycapphat.Value;
			return nghiomLog;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0001A610 File Offset: 0x00018810
		private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.Maluotkham = Utility.sDbnull(this.txtMaluotkham.Text.Trim());
				if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaluotkham.Text.Length < 8)
				{
					this.Maluotkham = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
					this.txtMaluotkham.Text = this.Maluotkham;
					this.txtMaluotkham.Select(this.txtMaluotkham.Text.Length, this.txtMaluotkham.Text.Length);
				}
				if (!string.IsNullOrEmpty(this.txtMaluotkham.Text))
				{
					this.LoadThongTin(this.txtMaluotkham.Text.Trim());
				}
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0001A6FF File Offset: 0x000188FF
		private void txtMaluotkham_TextChanged(object sender, EventArgs e)
		{
			this.Maluotkham = Utility.sDbnull(this.txtMaluotkham.Text);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0001A71C File Offset: 0x0001891C
		private void cmdgetPatient_Click(object sender, EventArgs e)
		{
			this.Maluotkham = Utility.sDbnull(this.txtMaluotkham.Text.Trim());
			if (!string.IsNullOrEmpty(this.Maluotkham) && this.txtMaluotkham.Text.Length < 8)
			{
				this.Maluotkham = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
				this.txtMaluotkham.Text = this.Maluotkham;
				this.txtMaluotkham.Select(this.txtMaluotkham.Text.Length, this.txtMaluotkham.Text.Length);
			}
			if (!string.IsNullOrEmpty(this.txtMaluotkham.Text))
			{
				this.LoadThongTin(this.txtMaluotkham.Text.Trim());
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0001A7F8 File Offset: 0x000189F8
		private void dtpngaynghi_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpngaynghi.Value > this.dtphetngay.Value)
			{
				Utility.sDbnull("Nghỉ từ ngày không thể lớn hơn hết ngày");
				this.dtpngaynghi.Value = this.dtphetngay.Value;
			}
			else
			{
				int num = int.Parse((this.dtphetngay.Value.Date - this.dtpngaynghi.Value.Date).TotalDays.ToString());
				this.txtsongaynghi.Text = (num + 1).ToString();
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0001A8AC File Offset: 0x00018AAC
		private void dtphetngay_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtphetngay.Value < this.dtpngaynghi.Value)
			{
				Utility.sDbnull("Nghỉ từ ngày không thể lớn hơn hết ngày");
				this.dtphetngay.Value = this.dtpngaynghi.Value;
			}
			else
			{
				int num = int.Parse((this.dtphetngay.Value.Date - this.dtpngaynghi.Value.Date).TotalDays.ToString());
				this.txtsongaynghi.Text = (num + 1).ToString();
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0001A960 File Offset: 0x00018B60
		private bool IsvalidData()
		{
			bool result;
			if (this.grdNghiomCapPhat.RowCount <= 0)
			{
				Utility.ShowMsg("Bạn cần khai báo mẫu quyển nghỉ ốm trước khi sử dụng tính năng cấp giấy nghỉ ốm cho người bệnh này");
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtMaunghiom.Text))
			{
				Utility.ShowMsg("Mẫu số nghỉ ốm không được để trống");
				this.txtMaunghiom.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtMaQuyen.Text))
			{
				Utility.ShowMsg("Mã quyển không được để trống");
				this.txtMaQuyen.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtKiHieu.Text))
			{
				Utility.ShowMsg("Ký hiệu nghỉ ốm không được để trống");
				this.txtKiHieu.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtSerie.Text))
			{
				Utility.ShowMsg("Số serie không được để trống");
				this.txtSerie.Focus();
				result = false;
			}
			else
			{
				QueryCommand queryCommand = NghiomLog.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = string.Concat(new string[]
				{
					"SELECT * FROM nghiom_capphat lhm WHERE lhm.mau_nghiom = '",
					Utility.DoTrim(this.txtMaunghiom.Text),
					"' AND lhm.MA_QUYEN = '",
					Utility.DoTrim(this.txtMaQuyen.Text),
					"' AND lhm.KI_HIEU ='",
					Utility.DoTrim(this.txtKiHieu.Text),
					"' AND (CONVERT(INT,lhm.SERIE_DAU) <= CONVERT(INT,'",
					Utility.DoTrim(this.txtSerie.Text),
					"') AND CONVERT(INT, lhm.SERIE_CUOI) >= CONVERT(INT,'",
					Utility.DoTrim(this.txtSerie.Text),
					"'))"
				});
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tồn tại số serie trong dải serie của lần cấp phát đang chọn. Mời bạn kiểm tra lại");
					result = false;
				}
				else
				{
					NghiomLog nghiomLog = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.MauNghiom).IsEqualTo(Utility.DoTrim(this.txtMaunghiom.Text)).And(NghiomLog.Columns.KiHieu).IsEqualTo(Utility.DoTrim(this.txtKiHieu.Text)).And(NghiomLog.Columns.MaQuyen).IsEqualTo(Utility.DoTrim(this.txtMaQuyen.Text)).And(NghiomLog.Columns.Serie).IsEqualTo(Utility.DoTrim(this.txtSerie.Text)).ExecuteSingle<NghiomLog>();
					if (nghiomLog != null)
					{
						this.LoadNghiOmInfo();
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0001AC20 File Offset: 0x00018E20
		private void cmdChuyen_Click(object sender, EventArgs e)
		{
			this._objLuotkham = SPs.KcbGetthongtinLuotkham(this.txtMaluotkham.Text, new long?(Utility.Int64Dbnull(this.txtidbenhnhan.Text))).ExecuteTypedList<KcbLuotkham>().FirstOrDefault<KcbLuotkham>();
			if (this._objLuotkham != null)
			{
				if (Utility.Int64Dbnull(this.txtidnghiomlog.Text, -1) <= 0L)
				{
					if (!this.IsvalidData())
					{
						return;
					}
					NghiomLog nghiomLog = this.CreateNghiomLog();
					int num = this._nghiOm.ThemMoiNghiOmLog(nghiomLog);
					if (num > 0)
					{
						this.LoadMauNghiomTheoCoSo(1);
						this.txtidnghiomlog.Text = nghiomLog.IdNghiomLog.ToString();
						Utility.SetMsg(this.lblMessage, string.Format("Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} ", new object[]
						{
							nghiomLog.MauNghiom,
							nghiomLog.MaQuyen,
							nghiomLog.KiHieu,
							nghiomLog.Serie
						}), false);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Thêm mớithông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}", nghiomLog.MaLuotkham, nghiomLog.Serie), action.Insert, "UI");
					}
					else
					{
						Utility.ShowMsg("Thêm dữ liệu không thành công", "Thông Báo", MessageBoxIcon.Exclamation);
					}
				}
				else
				{
					NghiomLog nghiomLog = this.CreateNghiomLog();
					int num = this._nghiOm.CapNhatNghiOmLog(nghiomLog);
					if (num > 0)
					{
						Utility.SetMsg(this.lblMessage, string.Format("Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} ", new object[]
						{
							nghiomLog.MauNghiom,
							nghiomLog.MaQuyen,
							nghiomLog.KiHieu,
							nghiomLog.Serie
						}), false);
						Utility.ShowMsg("Cập nhật dữ liệu thành công");
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Cập nhật thông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}", nghiomLog.MaLuotkham, nghiomLog.Serie), action.Update, "UI");
					}
					else
					{
						Utility.ShowMsg("Cập nhật dữ liệu không thành công", "Thông Báo", MessageBoxIcon.Exclamation);
					}
				}
			}
			else
			{
				Utility.ShowMsg("Không tồn tại bệnh nhân");
			}
			this.ModifyCommand();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0001AE54 File Offset: 0x00019054
		private void frm_thongtin_nghiom_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdChuyen.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0001AEDE File Offset: 0x000190DE
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0001AEE8 File Offset: 0x000190E8
		private void ClearControl()
		{
			foreach (object obj in this.uiGroupBox2.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
			}
			foreach (object obj2 in this.uiGroupBox4.Controls)
			{
				Control control = (Control)obj2;
				if (control is EditBox)
				{
					((EditBox)control).Clear();
				}
			}
			this.txtdonvilamviec.Clear();
			this.txtlydonghiom.Clear();
			this.txtlydohuy.Clear();
			this.dtpNgaycapphat.Value = (this.dtphetngay.Value = (this.dtpngaysinh.Value = (this.dtpngaynghi.Value = globalVariables.SysDate)));
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0001B044 File Offset: 0x00019244
		private void ModifyCommand()
		{
			if (Utility.Int64Dbnull(this.txtidnghiomlog.Text, -1) > 0L)
			{
				this.cmdHuy.Enabled = (this.cmdPrint.Enabled = true);
			}
			else
			{
				this.cmdHuy.Enabled = (this.cmdPrint.Enabled = false);
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0001B0B4 File Offset: 0x000192B4
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtlydohuy.Text))
			{
				Utility.ShowMsg("Lý do hủy không dược để trống");
				this.txtlydohuy.Focus();
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(this.txtidnghiomlog.Text, -1)).And(NghiomLog.Columns.TrangThai).IsEqualTo(0);
				if (sqlQuery.GetRecordCount() <= 0)
				{
					Utility.ShowMsg("Không có dữ liệu để hủy");
					this.txtlydohuy.Focus();
				}
				else if (Utility.Int64Dbnull(this.txtidnghiomlog.Text, -1) <= 0L)
				{
					Utility.ShowMsg("Không có dữ liệu để hủy");
					this.txtlydohuy.Focus();
				}
				else
				{
					if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy giấy nghỉ ốm của người bệnh {0}. Chú ý: Số seria không thể sử dụng lại!", this.txttenbenhnhan.Text.Trim()), "Cảnh báo", true))
					{
					}
					NghiomLog nghiomLog = sqlQuery.ExecuteSingle<NghiomLog>();
					if (nghiomLog != null)
					{
						new Update(NghiomLog.Schema).Set(NghiomLog.Columns.TrangThai).EqualTo(1).Set(NghiomLog.Columns.MaLydo).EqualTo(this.txtlydohuy.Text.Trim()).Set(NghiomLog.Columns.NguoiHuy).EqualTo(globalVariables.UserName).Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(this.txtidnghiomlog.Text)).Execute();
						Utility.SetMsg(this.lblMessage, string.Format("Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3}; Nhưng đã được hủy", new object[]
						{
							nghiomLog.MauNghiom,
							nghiomLog.MaQuyen,
							nghiomLog.KiHieu,
							nghiomLog.Serie
						}), true);
						THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Hủy thông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}", nghiomLog.MaLuotkham, nghiomLog.Serie), action.Delete, "UI");
					}
					this.ModifyCommand();
				}
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0001B2E0 File Offset: 0x000194E0
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this._objLuotkham = SPs.KcbGetthongtinLuotkham(this.txtMaluotkham.Text, new long?(Utility.Int64Dbnull(this.txtidbenhnhan.Text))).ExecuteTypedList<KcbLuotkham>().FirstOrDefault<KcbLuotkham>();
			if (this._objLuotkham != null)
			{
				DataTable dataTable = SPs.NghiomLaythongtinInphieuchungnhan(this._objLuotkham.MaLuotkham, new long?(this._objLuotkham.IdBenhnhan), globalVariables.UserName).GetDataSet().Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this._nghiOm.InPhieuChungNhan(dataTable, "GIẤY CHỨNG NHẬN NGHỈ VIỆC HƯỞNG BẢO HIỂM XÃ HỘI");
					new Update(NghiomLog.Schema).Set(NghiomLog.Columns.NguoiIn).EqualTo(globalVariables.UserName).Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(this.txtidnghiomlog.Text)).Execute();
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu để in");
				}
			}
		}

		// Token: 0x040000F8 RID: 248
		private NghiOm _nghiOm = new NghiOm();

		// Token: 0x040000F9 RID: 249
		private DataTable _dtCapPhat;

		// Token: 0x040000FA RID: 250
		private int _nghiomCapphatID = -1;

		// Token: 0x040000FB RID: 251
		private KcbLuotkham _objLuotkham = new KcbLuotkham();
	}
}
