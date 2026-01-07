using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000D4 RID: 212
	public partial class frm_Phieuravien : Form
	{
		// Token: 0x06001333 RID: 4915 RVA: 0x00262E58 File Offset: 0x00261058
		public frm_Phieuravien()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00262ED8 File Offset: 0x002610D8
		private void InitEvents()
		{
			this.txtMaluotkham.KeyDown += this.txtMaluotkham_KeyDown;
			base.KeyDown += this.frm_Phieuravien_KeyDown;
			base.Load += this.frm_Phieuravien_Load;
			this.txtKieuchuyenvien._OnSaveAs += this.txtKieuchuyenvien__OnSaveAs;
			this.txtKieuchuyenvien._OnShowData += this.txtKieuchuyenvien__OnShowData;
			this.txtKqdieutri._OnSaveAs += this.txtKqdieutri__OnSaveAs;
			this.txtKqdieutri._OnShowData += this.txtKqdieutri__OnShowData;
			this.txtTinhtrangravien._OnSaveAs += this.txtTinhtrangravien__OnSaveAs;
			this.txtTinhtrangravien._OnShowData += this.txtTinhtrangravien__OnShowData;
			this.txtPhuongphapdieutri._OnSaveAs += this.txtPhuongphapdieutri__OnSaveAs;
			this.txtPhuongphapdieutri._OnShowData += this.txtPhuongphapdieutri__OnShowData;
			this.cmdExit.Click += this.cmdExit_Click;
			this.cmdChuyen.Click += this.cmdChuyen_Click;
			this.cmdHuy.Click += this.cmdHuy_Click;
			this.cmdgetPatient.Click += this.cmdgetPatient_Click;
			this.cmdGetBV.Click += this.cmdGetBV_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.chkChuyenvien.CheckedChanged += this.chkChuyenvien_CheckedChanged;
			this.dtpNgayravien.ValueChanged += this.dtpNgayravien_ValueChanged;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x002630A4 File Offset: 0x002612A4
		private void dtpNgayravien_ValueChanged(object sender, EventArgs e)
		{
			if (this.AllowTextChanged)
			{
				if (this.objLuotkham.NgayNhapvien != null)
				{
					this.txtTongSoNgayDtri.Text = THU_VIEN_CHUNG.Songay(this.objLuotkham.NgayNhapvien.Value, this.dtpNgayravien.Value).ToString(CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x00263114 File Offset: 0x00261314
		private void chkChuyenvien_CheckedChanged(object sender, EventArgs e)
		{
			this.txtNoichuyenden.Enabled = (this.cmdGetBV.Enabled = (this.txtNguoivanchuyen.Enabled = (this.cboDoctorAssign.Enabled = (this.txtphuongtienvc.Enabled = this.chkChuyenvien.Checked))));
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x00263178 File Offset: 0x00261378
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.WaitNow(this);
				DataTable dataTable = SPs.NoitruInphieuravien(Utility.DoTrim(this.txtMaluotkham.Text)).GetDataSet().Tables[0];
				if (dataTable.Rows.Count <= 0)
				{
					Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
				}
				else
				{
					THU_VIEN_CHUNG.CreateXML(dataTable, "noitru_phieuravien.XML");
					Utility.UpdateLogotoDatatable(ref dataTable);
					string pVal = globalVariables.gv_strTenNhanvien;
					if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien))
					{
						pVal = globalVariables.UserName;
					}
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("noitru_phieuravien", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(this.baocaO_TIEUDE1.TIEUDE, report, true, dataTable.Rows.Count > 0);
						report.SetDataSource(dataTable);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "noitru_phieuravien";
						Utility.SetParameterValue(report, "StaffName", pVal);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
						Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(Convert.ToDateTime(dataTable.Rows[0]["ngay_ravien"].ToString())));
						Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
						Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, globalVariables.SysDate));
						frmPrintPreview.crptViewer.ReportSource = report;
						frmPrintPreview.ShowDialog();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x002633CC File Offset: 0x002615CC
		private void cmdGetBV_Click(object sender, EventArgs e)
		{
			frm_danhsachbenhvien frm_danhsachbenhvien = new frm_danhsachbenhvien();
			if (frm_danhsachbenhvien.ShowDialog() == DialogResult.OK)
			{
				this.txtNoichuyenden.SetId(frm_danhsachbenhvien.idBenhvien);
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0026340C File Offset: 0x0026160C
		private void cmdgetPatient_Click(object sender, EventArgs e)
		{
			frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
			if (frm_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
			{
				this.txtMaluotkham.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
				this.txtMaluotkham_KeyDown(this.txtMaluotkham, new KeyEventArgs(Keys.Return));
			}
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x00263460 File Offset: 0x00261660
		private void cmdHuy_Click(object sender, EventArgs e)
		{
			if (this.objLuotkham == null)
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn bệnh nhân trước khi thực hiện hủy chuyển viện", true);
			}
			else if (this.objLuotkham.TrangthaiNoitru == 4)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân đã được xác nhận dữ liệu nội trú để ra viện nên bạn không thể hủy ra viện", true);
			}
			else if (this.objLuotkham.TrangthaiNoitru == 5)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân đã được duyệt thanh toán nội trú để ra viện nên bạn không thể hủy ra viện", true);
			}
			else if (this.objLuotkham.TrangthaiNoitru == 6)
			{
				Utility.SetMsg(this.lblMsg, "Bệnh nhân đã kết thúc điều trị nội trú(Đã thanh toán xong) nên bạn không thể hủy ra viện", true);
			}
			else if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn hủy ra viện cho bệnh nhân {0} hay không?", this.txtTenBN.Text), "Xác nhận hủy ra viện", true))
			{
				try
				{
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							this.objLuotkham.TthaiChuyendi = new byte?(0);
							this.objLuotkham.IdBenhvienDi = new short?(-1);
							this.objLuotkham.IdBacsiChuyenvien = new short?(-1);
							this.objLuotkham.TrangthaiNoitru = 2;
							this.objLuotkham.NgayRavien = null;
							this.objLuotkham.IdRavien = new long?(-1L);
							this.objLuotkham.SoRavien = "";
							this.objLuotkham.IsNew = false;
							this.objLuotkham.MarkOld();
							this.objLuotkham.Save();
							new Delete().From(NoitruPhieuravien.Schema).Where(NoitruPhieuravien.Columns.IdRavien).IsEqualTo(Utility.Int32Dbnull(this.txtId.Text, -1)).Execute();
							NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.objLuotkham.IdRavien.Value);
							if (noitruPhanbuonggiuong != null)
							{
								noitruPhanbuonggiuong.MarkOld();
								noitruPhanbuonggiuong.IsNew = false;
								noitruPhanbuonggiuong.SoLuong = new decimal?(0m);
								noitruPhanbuonggiuong.SoluongGio = new int?(0);
								noitruPhanbuonggiuong.NgayKetthuc = null;
								noitruPhanbuonggiuong.Save();
							}
						}
						transactionScope.Complete();
						this.mv_blnCancel = false;
						Utility.SetMsg(this.lblMsg, string.Format("Hủy ra viện cho bệnh nhân {0} thành công", this.txtTenBN.Text), true);
						this.cmdHuy.Enabled = false;
						this.cmdPrint.Enabled = false;
						this.cmdChuyen.Enabled = (this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
					}
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x002637AC File Offset: 0x002619AC
		private string GetDanhsachBenhphu()
		{
			StringBuilder stringBuilder = new StringBuilder("");
			string result;
			try
			{
				int num = 0;
				if (this.dt_ICD.Rows.Count > 0)
				{
					foreach (object obj in this.dt_ICD_PHU.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (num > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(Utility.sDbnull(dataRow[DmucBenh.Columns.MaBenh], ""));
						num++;
					}
				}
				result = stringBuilder.ToString();
			}
			catch
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x002638A4 File Offset: 0x00261AA4
		private void cmdChuyen_Click(object sender, EventArgs e)
		{
			Utility.SetMsg(this.lblMsg, "", false);
			if (Utility.DoTrim(this.txtSoRaVien.Text) == "")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin số phiếu ra viện", true);
				this.txtSoRaVien.Focus();
			}
			else if (this.chkChuyenvien.Checked && this.txtNoichuyenden.MyCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn phải nhập thông tin nơi chuyển đến", true);
				this.txtNoichuyenden.Focus();
			}
			else if (this.dtpNgaynhapvien.Value >= this.dtpNgayravien.Value)
			{
				Utility.SetMsg(this.lblMsg, "Ngày ra viện không thể nhỏ hơn ngày nhập viện", true);
				this.dtpNgayravien.Focus();
			}
			else
			{
				if (Utility.Int32Dbnull(this.txtTongSoNgayDtri.Text) != THU_VIEN_CHUNG.SoNgayGiuong(this.objLuotkham))
				{
					if (!Utility.AcceptQuestion("Số ngày giường hiện tại đang không bằng số ngày điều trị. Bạn có chắc muốn lưu dữ liệu không?", "Cảnh báo", true))
					{
						return;
					}
				}
				try
				{
					if (this.m_enAct == action.Insert)
					{
						this.objRavien = new NoitruPhieuravien();
						this.objRavien.IsNew = true;
					}
					else
					{
						this.objRavien = ReadOnlyRecord<NoitruPhieuravien>.FetchByID(Utility.Int32Dbnull(this.txtId.Text));
						this.objRavien.IsNew = false;
						this.objRavien.MarkOld();
					}
					this.objRavien.NgayRavien = this.dtpNgayravien.Value;
					this.objRavien.SophieuRavien = Utility.DoTrim(this.txtSoRaVien.Text);
					this.objRavien.TongsongayDieutri = Utility.Int32Dbnull(this.txtTongSoNgayDtri.Text);
					this.objRavien.MabenhChinh = Utility.sDbnull(this.txtMaBenhChinh.Text);
					this.objRavien.MotaBenhchinh = Utility.sDbnull(this.txtTenBenhChinh.Text);
					string danhsachBenhphu = this.GetDanhsachBenhphu();
					this.objRavien.MabenhPhu = danhsachBenhphu;
					this.objRavien.IdBenhnhan = new long?(this.objLuotkham.IdBenhnhan);
					this.objRavien.MaLuotkham = this.objLuotkham.MaLuotkham;
					this.objRavien.SoBenhAn = new int?(Utility.Int32Dbnull(this.objLuotkham.SoBenhAn, -1));
					this.objRavien.IdKhoaravien = new int?((int)globalVariables.idKhoatheoMay);
					NoitruPhieuravien noitruPhieuravien = this.objRavien;
					short? idKhoanoitru = this.objLuotkham.IdKhoanoitru;
					noitruPhieuravien.IdKhoanoitru = ((idKhoanoitru != null) ? new int?((int)idKhoanoitru.GetValueOrDefault()) : null);
					this.objRavien.TrangThai = new byte?(0);
					this.objRavien.MabenhGiaiphau = this.txtBenhgiaiphau.MyCode;
					this.objRavien.MabenhBienchung = this.txtBenhbienchung.MyCode;
					this.objRavien.MabenhNguyennhan = this.txtBenhnguyennhan.MyCode;
					this.objRavien.MaKquaDieutri = this.txtKqdieutri.MyCode;
					this.objRavien.MaKieuchuyenvien = this.txtKieuchuyenvien.MyCode;
					this.objRavien.MaTinhtrangravien = this.txtTinhtrangravien.MyCode;
					this.objRavien.IdBacsiChuyenvien = new short?(Utility.Int16Dbnull(this.cboDoctorAssign.SelectedValue, -1));
					this.objRavien.PhuongphapDieutri = Utility.DoTrim(this.txtPhuongphapdieutri.Text);
					this.objRavien.TrangthaiChuyenvien = Utility.Bool2byte(this.chkChuyenvien.Checked);
					this.objRavien.IdBenhvienDi = new short?(Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1));
					this.objRavien.LoidanBacsi = Utility.DoTrim(this.txtLoidanBS.Text);
					this.objRavien.YkienDexuat = Utility.DoTrim(this.txtYkien.Text);
					this.objRavien.PhuhopChandoanlamsang = Utility.Bool2byte(this.chkPhuHopChanDoanCLS.Checked);
					this.objRavien.NgayCapgiayravien = new DateTime?(this.dtNGAY_CAP_GIAY_RVIEN.Value);
					this.objRavien.NgayTao = globalVariables.SysDate;
					KcbPhieuchuyenvien kcbPhieuchuyenvien = null;
					if (this.chkChuyenvien.Checked)
					{
						kcbPhieuchuyenvien = new Select().From(KcbPhieuchuyenvien.Schema).Where(KcbPhieuchuyenvien.Columns.IdBenhnhan).IsEqualTo(this.txtIdBn.Text).And(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(this.txtMaluotkham.Text).And(KcbPhieuchuyenvien.Columns.NoiTru).IsEqualTo(1).ExecuteSingle<KcbPhieuchuyenvien>();
						if (kcbPhieuchuyenvien == null)
						{
							kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
							kcbPhieuchuyenvien.IsNew = true;
						}
						else
						{
							kcbPhieuchuyenvien.IsNew = false;
							kcbPhieuchuyenvien.MarkOld();
						}
						kcbPhieuchuyenvien.IdBenhnhan = this.objLuotkham.IdBenhnhan;
						kcbPhieuchuyenvien.MaLuotkham = this.objLuotkham.MaLuotkham;
						kcbPhieuchuyenvien.IdBenhvienChuyenden = Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1);
						kcbPhieuchuyenvien.DauhieuCls = Utility.DoTrim(this.txtTinhtrangravien.Text);
						kcbPhieuchuyenvien.KetquaXnCls = "";
						kcbPhieuchuyenvien.ChanDoan = "";
						kcbPhieuchuyenvien.NgayChuyenvien = this.objRavien.NgayRavien;
						kcbPhieuchuyenvien.IdBacsiChuyenvien = this.objRavien.IdBacsiChuyenvien;
						kcbPhieuchuyenvien.ThuocSudung = "";
						kcbPhieuchuyenvien.TrangthaiBenhnhan = Utility.DoTrim(this.txtKqdieutri.Text);
						kcbPhieuchuyenvien.HuongDieutri = Utility.DoTrim(this.txtPhuongphapdieutri.Text);
						kcbPhieuchuyenvien.PhuongtienChuyen = Utility.DoTrim(this.txtphuongtienvc.Text);
						kcbPhieuchuyenvien.TenNguoichuyen = Utility.DoTrim(this.txtNguoivanchuyen.Text);
						kcbPhieuchuyenvien.IdRavien = new int?(Utility.Int32Dbnull(this.txtIdravien.Text, -1));
						kcbPhieuchuyenvien.IdKhoanoitru = new int?(Utility.Int32Dbnull(this.txtIdkhoanoitru.Text, -1));
						kcbPhieuchuyenvien.IdBuong = new int?(Utility.Int32Dbnull(this.txtidBuong.Text, -1));
						kcbPhieuchuyenvien.IdGiuong = new int?(Utility.Int32Dbnull(this.txtidgiuong.Text, -1));
					}
					using (TransactionScope transactionScope = new TransactionScope())
					{
						using (new SharedDbConnectionScope())
						{
							this.objRavien.Save();
							if (kcbPhieuchuyenvien != null)
							{
								kcbPhieuchuyenvien.Save();
								this.objLuotkham.TthaiChuyendi = new byte?(1);
								this.objLuotkham.IdBacsiChuyenvien = kcbPhieuchuyenvien.IdBacsiChuyenvien;
								this.objLuotkham.NgayRavien = new DateTime?(this.objRavien.NgayRavien);
								this.objLuotkham.IdBenhvienDi = new short?(Utility.Int16Dbnull(this.txtNoichuyenden.MyID, -1));
							}
							this.objLuotkham.NgayRavien = new DateTime?(this.objRavien.NgayRavien);
							this.objLuotkham.IdRavien = new long?(this.objRavien.IdRavien);
							this.objLuotkham.SoRavien = Utility.sDbnull(this.objRavien.IdRavien);
							this.objLuotkham.TrangthaiNoitru = 3;
							this.objLuotkham.IsNew = false;
							this.objLuotkham.MarkOld();
							this.objLuotkham.Save();
							NoitruPhanbuonggiuong noitruPhanbuonggiuong = ReadOnlyRecord<NoitruPhanbuonggiuong>.FetchByID(this.objLuotkham.IdRavien.Value);
							if (noitruPhanbuonggiuong != null)
							{
								noitruPhanbuonggiuong.MarkOld();
								noitruPhanbuonggiuong.IsNew = false;
								noitruPhanbuonggiuong.NgayKetthuc = new DateTime?(this.objRavien.NgayRavien);
								noitruPhanbuonggiuong.CachtinhSoluong = new byte?(0);
								noitruPhanbuonggiuong.SoluongGio = new int?((int)Math.Ceiling((noitruPhanbuonggiuong.NgayKetthuc.Value - noitruPhanbuonggiuong.NgayVaokhoa).TotalHours));
								noitruPhanbuonggiuong.SoLuong = new decimal?(THU_VIEN_CHUNG.Songay(noitruPhanbuonggiuong.NgayKetthuc.Value, noitruPhanbuonggiuong.NgayVaokhoa));
								noitruPhanbuonggiuong.Save();
							}
						}
						transactionScope.Complete();
					}
					this.mv_blnCancel = false;
					Utility.SetMsg(this.lblMsg, (this.m_enAct == action.Insert) ? "Thêm mới phiếu ra viện thành công" : "Cập nhật phiếu ra viện thành công", false);
					if (this.m_enAct == action.Insert)
					{
						this.cmdPrint.Enabled = true;
					}
					this.cmdHuy.Enabled = (this.objRavien != null && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
					this.m_enAct = action.Update;
					this.txtId.Text = this.objRavien.IdRavien.ToString();
				}
				catch (Exception ex)
				{
					Utility.CatchException(ex);
				}
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x00264288 File Offset: 0x00262488
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
			base.Close();
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0026429C File Offset: 0x0026249C
		private void txtPhuongphapdieutri__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuchuyenvien.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtKieuchuyenvien.Text;
				this.txtKieuchuyenvien.Init();
				this.txtKieuchuyenvien._Text = text;
				this.txtKieuchuyenvien.Focus();
			}
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x00264300 File Offset: 0x00262500
		private void txtPhuongphapdieutri__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtPhuongphapdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuchuyenvien.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtKieuchuyenvien.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtKieuchuyenvien.Text;
					this.txtKieuchuyenvien.Init();
					this.txtKieuchuyenvien._Text = text;
					this.txtKieuchuyenvien.Focus();
				}
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0026439C File Offset: 0x0026259C
		private void txtTinhtrangravien__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTinhtrangravien.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtTinhtrangravien.Text;
				this.txtTinhtrangravien.Init();
				this.txtTinhtrangravien._Text = text;
				this.txtTinhtrangravien.Focus();
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x00264400 File Offset: 0x00262600
		private void txtTinhtrangravien__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtTinhtrangravien.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtTinhtrangravien.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtTinhtrangravien.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtTinhtrangravien.Text;
					this.txtTinhtrangravien.Init();
					this.txtTinhtrangravien._Text = text;
					this.txtTinhtrangravien.Focus();
				}
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0026449C File Offset: 0x0026269C
		private void txtKqdieutri__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKqdieutri.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtKqdieutri.Text;
				this.txtKqdieutri.Init();
				this.txtKqdieutri._Text = text;
				this.txtKqdieutri.Focus();
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00264500 File Offset: 0x00262700
		private void txtKqdieutri__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtKqdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKqdieutri.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtKqdieutri.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtKqdieutri.Text;
					this.txtKqdieutri.Init();
					this.txtKqdieutri._Text = text;
					this.txtKqdieutri.Focus();
				}
			}
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0026459C File Offset: 0x0026279C
		private void txtKieuchuyenvien__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuchuyenvien.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string text = this.txtKieuchuyenvien.Text;
				this.txtKieuchuyenvien.Init();
				this.txtKieuchuyenvien._Text = text;
				this.txtKieuchuyenvien.Focus();
			}
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00264600 File Offset: 0x00262800
		private void txtKieuchuyenvien__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtPhuongphapdieutri.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuchuyenvien.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtKieuchuyenvien.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string text = this.txtKieuchuyenvien.Text;
					this.txtKieuchuyenvien.Init();
					this.txtKieuchuyenvien._Text = text;
					this.txtKieuchuyenvien.Focus();
				}
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0026469C File Offset: 0x0026289C
		private void Load_DSach_ICD()
		{
			try
			{
				this.dt_ICD = globalVariables.gv_dtDmucBenh;
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách ICD");
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x002646DC File Offset: 0x002628DC
		private void frm_Phieuravien_Load(object sender, EventArgs e)
		{
			try
			{
				this.LaydanhsachBacsi();
				this.baocaO_TIEUDE1.Init("noitru_phieuravien");
				this.AutocompleteBenhvien();
				this.Load_DSach_ICD();
				this.txtKieuchuyenvien.Init();
				this.txtKqdieutri.Init();
				this.txtPhuongphapdieutri.Init();
				this.txtTinhtrangravien.Init();
				this.txtphuongtienvc.Init();
				if (this.objLuotkham != null)
				{
					this.txtMaluotkham.Text = this.objLuotkham.MaLuotkham;
				}
				if (this.AutoLoad)
				{
					this.txtMaluotkham_KeyDown(this.txtMaluotkham, new KeyEventArgs(Keys.Return));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi: " + ex.Message);
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x002647C4 File Offset: 0x002629C4
		private void LaydanhsachBacsi()
		{
			try
			{
				DataTable dataTable = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
				DataBinding.BindDataCombox(this.cboDoctorAssign, dataTable, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
				if (globalVariables.gv_intIDNhanvien <= 0)
				{
					if (this.cboDoctorAssign.Items.Count > 0)
					{
						this.cboDoctorAssign.SelectedIndex = 0;
					}
				}
				else if (this.cboDoctorAssign.Items.Count > 0)
				{
					this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, globalVariables.gv_intIDNhanvien.ToString());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00264888 File Offset: 0x00262A88
		private void frm_Phieuravien_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdChuyen.PerformClick();
			}
			if (e.Control && e.KeyCode == Keys.P)
			{
				this.cmdPrint.PerformClick();
			}
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00264920 File Offset: 0x00262B20
		public void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return && Utility.DoTrim(this.txtMaluotkham.Text) != "")
				{
					this.AllowTextChanged = false;
					if (!this.AutoLoad)
					{
						DataTable dataTable = new DataTable();
						this.objLuotkham = null;
						string text = Utility.AutoFullPatientCode(this.txtMaluotkham.Text);
						this.ClearControls();
						dataTable = new KCB_THAMKHAM().TimkiemBenhnhan(this.txtMaluotkham.Text, -1, 1, 0);
						DataRow[] array = dataTable.Select(KcbLuotkham.Columns.MaLuotkham + "='" + text + "'");
						if (array.GetLength(0) <= 0)
						{
							if (dataTable.Rows.Count > 1)
							{
								frm_DSACH_BN_TKIEM frm_DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
								frm_DSACH_BN_TKIEM.MaLuotkham = this.txtMaluotkham.Text;
								frm_DSACH_BN_TKIEM.dtPatient = dataTable;
								frm_DSACH_BN_TKIEM.ShowDialog();
								if (!frm_DSACH_BN_TKIEM.has_Cancel)
								{
									this.txtMaluotkham.Text = frm_DSACH_BN_TKIEM.MaLuotkham;
								}
							}
						}
						else
						{
							this.txtMaluotkham.Text = text;
						}
					}
					DataTable dataTable2 = new KCB_THAMKHAM().NoitruTimkiemThongtinBenhnhansaukhigoMaBN(this.txtMaluotkham.Text, -1, "ALL");
					if (this.dt_ICD_PHU != null && !this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.MaBenh))
					{
						this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.MaBenh, typeof(string));
					}
					if (this.dt_ICD_PHU != null && !this.dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.TenBenh))
					{
						this.dt_ICD_PHU.Columns.Add(DmucBenh.Columns.TenBenh, typeof(string));
					}
					this.grd_ICD.DataSource = this.dt_ICD_PHU;
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						this.txtIdBn.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
						this.objLuotkham = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(this.txtIdBn.Text).And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(this.txtMaluotkham.Text).ExecuteSingle<KcbLuotkham>();
						this.dtpNgaynhapvien.Value = this.objLuotkham.NgayNhapvien.Value;
						this.txtTenBN.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
						this.txttuoi.Text = Utility.sDbnull(dataTable2.Rows[0]["Tuoi"], "");
						this.txtgioitinh.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.GioiTinh], "");
						this.txtDiachi.Text = Utility.sDbnull(dataTable2.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
						this.txtmatheBhyt.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.MatheBhyt], "");
						this.txtKhoanoitru.Text = Utility.sDbnull(dataTable2.Rows[0]["ten_khoaphong_noitru"], "");
						this.txtBuong.Text = Utility.sDbnull(dataTable2.Rows[0][NoitruDmucBuong.Columns.TenBuong], "");
						this.txtGiuong.Text = Utility.sDbnull(dataTable2.Rows[0][NoitruDmucGiuongbenh.Columns.TenGiuong], "");
						this.txtMaBenhChinh.Text = Utility.sDbnull(dataTable2.Rows[0]["mabenh_chinh"], "");
						this.txtTenBenhChinh.Text = Utility.sDbnull(this.GetTenBenh(this.txtMaBenhChinh.Text));
						this.txtIdkhoanoitru.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdKhoanoitru], "-1");
						this.txtIdravien.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdRavien], "-1");
						this.txtidBuong.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdBuong], "-1");
						this.txtidgiuong.Text = Utility.sDbnull(dataTable2.Rows[0][KcbLuotkham.Columns.IdGiuong], "-1");
						string text2 = Utility.sDbnull(dataTable2.Rows[0]["mabenh_phu"], "");
						this.isLike = true;
						this.dt_ICD_PHU.Clear();
						if (!string.IsNullOrEmpty(text2))
						{
							string[] array2 = text2.Split(new char[]
							{
								','
							});
							foreach (string text3 in array2)
							{
								if (!string.IsNullOrEmpty(text3))
								{
									DataRow dataRow = this.dt_ICD_PHU.NewRow();
									dataRow[DmucBenh.Columns.MaBenh] = text3;
									dataRow[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text3);
									this.dt_ICD_PHU.Rows.Add(dataRow);
									this.dt_ICD_PHU.AcceptChanges();
								}
							}
							this.grd_ICD.DataSource = this.dt_ICD_PHU;
						}
						this.cmdChuyen.Enabled = true;
						if (this.objLuotkham.TrangthaiNoitru == 0)
						{
							Utility.ShowMsg("Bệnh nhân chưa vào nội trú nên không thể lập phiếu ra viện. Đề nghị bạn kiểm tra lại");
							this.cmdChuyen.Enabled = false;
						}
						else
						{
							this.cmdChuyen.Enabled = (this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
							this.LoadData();
							this.dtpNgayravien.Focus();
						}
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

		// Token: 0x0600134B RID: 4939 RVA: 0x00265014 File Offset: 0x00263214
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

		// Token: 0x0600134C RID: 4940 RVA: 0x00265078 File Offset: 0x00263278
		private void LoadData()
		{
			this.txtTongSoNgayDtri.Text = THU_VIEN_CHUNG.Songay(this.dtpNgaynhapvien.Value, this.dtpNgayravien.Value).ToString();
			this.objRavien = new Select().From(NoitruPhieuravien.Schema).Where(NoitruPhieuravien.Columns.IdBenhnhan).IsEqualTo(this.objLuotkham.IdBenhnhan).And(NoitruPhieuravien.Columns.MaLuotkham).IsEqualTo(this.objLuotkham.MaLuotkham).ExecuteSingle<NoitruPhieuravien>();
			this.m_enAct = ((this.objRavien != null) ? action.Update : action.Insert);
			this.cmdPrint.Enabled = (this.objRavien != null);
			this.cmdHuy.Enabled = (this.objRavien != null && this.objLuotkham != null && this.objLuotkham.TrangthaiNoitru <= 3);
			if (this.objRavien != null)
			{
				this.txtId.Text = this.objRavien.IdRavien.ToString();
				this.dtpNgayravien.Text = this.objRavien.NgayRavien.ToString("dd/MM/yyyy");
				this.txtSoRaVien.Text = this.objRavien.SophieuRavien;
				this.txtTongSoNgayDtri.Text = this.objRavien.TongsongayDieutri.ToString();
				this.txtMaBenhChinh.Text = Utility.sDbnull(this.objRavien.MabenhChinh);
				this.txtTenBenhChinh.Text = Utility.sDbnull(this.objRavien.MotaBenhchinh, this.GetTenBenh(this.objRavien.MabenhChinh));
				string text = Utility.sDbnull(this.objRavien.MabenhPhu, "");
				this.isLike = true;
				this.dt_ICD_PHU.Clear();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[]
					{
						','
					});
					foreach (string text2 in array)
					{
						if (!string.IsNullOrEmpty(text2))
						{
							DataRow dataRow = this.dt_ICD_PHU.NewRow();
							dataRow[DmucBenh.Columns.MaBenh] = text2;
							dataRow[DmucBenh.Columns.TenBenh] = this.GetTenBenh(text2);
							this.dt_ICD_PHU.Rows.Add(dataRow);
							this.dt_ICD_PHU.AcceptChanges();
						}
					}
					this.grd_ICD.DataSource = this.dt_ICD_PHU;
				}
				this.txtBenhgiaiphau.SetCode(this.objRavien.MabenhGiaiphau);
				this.txtBenhbienchung.SetCode(this.objRavien.MabenhBienchung);
				this.txtBenhnguyennhan.SetCode(this.objRavien.MabenhNguyennhan);
				this.txtKqdieutri.SetCode(this.objRavien.MaKquaDieutri);
				this.txtKieuchuyenvien.SetCode(this.objRavien.MaKieuchuyenvien);
				this.txtTinhtrangravien.SetCode(this.objRavien.MaTinhtrangravien);
				this.txtPhuongphapdieutri.Text = this.objRavien.PhuongphapDieutri;
				this.chkChuyenvien.Checked = Utility.Byte2Bool(this.objRavien.TrangthaiChuyenvien);
				this.txtNoichuyenden.SetId(this.objRavien.IdBenhvienDi);
				this.txtLoidanBS.Text = this.objRavien.LoidanBacsi;
				this.txtYkien.Text = this.objRavien.YkienDexuat;
				this.chkPhuHopChanDoanCLS.Checked = Utility.Byte2Bool(this.objRavien.PhuhopChandoanlamsang);
				this.dtNGAY_CAP_GIAY_RVIEN.Text = this.objRavien.NgayCapgiayravien.Value.ToString("dd/MM/yyyy");
				this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, Utility.sDbnull(this.objRavien.IdBacsiChuyenvien, "-1"));
			}
			else
			{
				this.dtpNgayravien.Value = globalVariables.SysDate;
				this.txtSoRaVien.Text = THU_VIEN_CHUNG.Laysoravien();
				this.cmdPrint.Enabled = false;
				this.cmdHuy.Enabled = false;
			}
			this.chkChuyenvien_CheckedChanged(this.chkChuyenvien, new EventArgs());
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00265564 File Offset: 0x00263764
		private void AutocompleteBenhvien()
		{
			DataTable dataTable = new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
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
						string text = dataRow[DmucBenhvien.Columns.TenBenhvien].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucBenhvien.Columns.TenBenhvien].ToString().Trim());
						string text2 = dataRow[DmucBenhvien.Columns.MaBenhvien].ToString().Trim();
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
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
					select string.Concat(new object[]
					{
						p[DmucBenhvien.Columns.IdBenhvien],
						"#",
						p[DmucBenhvien.Columns.MaBenhvien],
						"@",
						p[DmucBenhvien.Columns.TenBenhvien],
						"@",
						p["shortcut"]
					});
					autoCompleteList = source.ToList<string>();
					this.txtNoichuyenden.AutoCompleteList = autoCompleteList;
					this.txtNoichuyenden.TextAlign = HorizontalAlignment.Left;
					this.txtNoichuyenden.CaseSensitive = false;
					this.txtNoichuyenden.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00265840 File Offset: 0x00263A40
		private void ClearControls()
		{
			try
			{
				this.cmdPrint.Enabled = false;
				this.cmdHuy.Enabled = false;
				foreach (object obj in this.pnlTop.Controls)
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
				foreach (object obj2 in this.pnlFill.Controls)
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
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00265AE0 File Offset: 0x00263CE0
		private void AddMaBenh(string maBenh, string tenBenh)
		{
			EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
			where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == maBenh
			select benh;
			if (!source.Any<DataRow>())
			{
				DataRow dataRow = this.dt_ICD_PHU.NewRow();
				dataRow[DmucBenh.Columns.MaBenh] = maBenh;
				EnumerableRowCollection<string> source2 = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
				where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == maBenh
				select Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]);
				if (source2.Any<string>())
				{
					dataRow[DmucBenh.Columns.TenBenh] = Utility.sDbnull(source2.FirstOrDefault<string>());
				}
				this.dt_ICD_PHU.Rows.Add(dataRow);
				this.dt_ICD_PHU.AcceptChanges();
				this.grd_ICD.AutoSizeColumns();
			}
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x00265C1C File Offset: 0x00263E1C
		private void cmdAddMaBenhPhu_Click(object sender, EventArgs e)
		{
			try
			{
				if (!(this.txtMaBenhphu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == "") && !(this.txtMaBenhphu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == ""))
				{
					EnumerableRowCollection<DataRow> source = from benh in this.dt_ICD_PHU.AsEnumerable()
					where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == this.txtMaBenhphu.Text
					select benh;
					if (!source.Any<DataRow>())
					{
						this.AddMaBenh(this.txtMaBenhphu.Text, this.TEN_BENHPHU);
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
					}
					else
					{
						this.txtMaBenhphu.ResetText();
						this.txtTenBenhPhu.ResetText();
						this.txtMaBenhphu.Focus();
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception)
			{
				Utility.ShowMsg("Có lỗi trong quá trình thêm thông tin vào lưới");
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00265D74 File Offset: 0x00263F74
		private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
		{
			try
			{
				this.hasMorethanOne = true;
				this.isLike = false;
				DataRow[] array;
				if (this.isLike)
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
						this.hasMorethanOne = false;
						this.txtTenBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
						this.txtMaBenhChinh.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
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
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00265ED0 File Offset: 0x002640D0
		private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				if (this.hasMorethanOne)
				{
					this.DSACH_ICD(this.txtMaBenhChinh, DmucChung.Columns.Ma, 0);
					this.hasMorethanOne = false;
				}
			}
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00265F1C File Offset: 0x0026411C
		private void DSACH_ICD(EditBox tEditBox, string loaitimkiem, int cp)
		{
			try
			{
				string filterExpression = "";
				if (loaitimkiem.ToUpper() == DmucChung.Columns.Ten)
				{
					filterExpression = string.Concat(new string[]
					{
						" Disease_Name like '%",
						tEditBox.Text,
						"%' OR FirstChar LIKE '%",
						tEditBox.Text,
						"%'"
					});
				}
				else if (loaitimkiem == DmucChung.Columns.Ma)
				{
					filterExpression = DmucBenh.Columns.MaBenh + " LIKE '%" + tEditBox.Text + "%'";
				}
				DataRow[] array = this.dt_ICD.Select(filterExpression);
				if (array.Length == 1)
				{
					if (cp == 0)
					{
						this.txtMaBenhChinh.Text = "";
						this.txtMaBenhChinh.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
						this.txtMaBenhChinh.Focus();
					}
					else if (cp == 1)
					{
						this.txtMaBenhphu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.MaBenh], "");
						this.hasMorethanOne = false;
						this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
						this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
					}
				}
				else if (array.Length > 1)
				{
					frm_DanhSach_ICD frm_DanhSach_ICD = new frm_DanhSach_ICD(cp);
					frm_DanhSach_ICD.dt_ICD = array.CopyToDataTable<DataRow>();
					frm_DanhSach_ICD.ShowDialog();
					if (!frm_DanhSach_ICD.has_Cancel)
					{
						List<GridEXRow> lstSelectedRows = frm_DanhSach_ICD.lstSelectedRows;
						if (cp == 0)
						{
							this.isLike = false;
							this.txtMaBenhChinh.Text = "";
							this.txtMaBenhChinh.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
							this.hasMorethanOne = false;
							this.txtMaBenhChinh_TextChanged(this.txtMaBenhChinh, new EventArgs());
							this.txtMaBenhChinh_KeyDown(this.txtMaBenhChinh, new KeyEventArgs(Keys.Return));
						}
						else if (cp == 1)
						{
							if (lstSelectedRows.Count == 1)
							{
								this.isLike = false;
								this.txtMaBenhphu.Text = "";
								this.txtMaBenhphu.Text = Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
								this.hasMorethanOne = false;
								this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
								this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
							}
							else
							{
								foreach (GridEXRow gridEXRow in lstSelectedRows)
								{
									this.isLike = false;
									this.txtMaBenhphu.Text = "";
									this.txtMaBenhphu.Text = Utility.sDbnull(gridEXRow.Cells[DmucBenh.Columns.MaBenh].Value, "");
									this.hasMorethanOne = false;
									this.txtMaBenhphu_TextChanged(this.txtMaBenhphu, new EventArgs());
									this.txtMaBenhphu_KeyDown(this.txtMaBenhphu, new KeyEventArgs(Keys.Return));
								}
								this.hasMorethanOne = true;
							}
						}
						tEditBox.Focus();
					}
					else
					{
						this.hasMorethanOne = true;
						tEditBox.Focus();
					}
				}
				else
				{
					this.hasMorethanOne = true;
					tEditBox.SelectAll();
				}
			}
			catch
			{
			}
			finally
			{
				this.isLike = true;
			}
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00266360 File Offset: 0x00264560
		private void txtMaBenhphu_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				if (e.KeyCode == Keys.Return)
				{
					if (this.hasMorethanOne)
					{
						this.DSACH_ICD(this.txtMaBenhphu, DmucChung.Columns.Ma, 1);
						this.txtMaBenhphu.SelectAll();
					}
					else
					{
						this.cmdAddMaBenhPhu_Click(this.cmdAddMaBenhPhu, new EventArgs());
						this.txtMaBenhphu.SelectAll();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x002663F4 File Offset: 0x002645F4
		private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
		{
			this.hasMorethanOne = true;
			DataRow[] array;
			if (this.isLike)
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
					this.hasMorethanOne = false;
					this.txtMaBenhphu.Text = array[0][DmucBenh.Columns.MaBenh].ToString();
					this.txtTenBenhPhu.Text = Utility.sDbnull(array[0][DmucBenh.Columns.TenBenh], "");
					this.TEN_BENHPHU = this.txtTenBenhPhu.Text;
				}
				else
				{
					this.txtTenBenhPhu.Text = "";
					this.TEN_BENHPHU = "";
				}
			}
			else
			{
				this.txtMaBenhphu.Text = "";
				this.TEN_BENHPHU = "";
			}
		}

		// Token: 0x040020CE RID: 8398
		private bool AllowTextChanged;

		// Token: 0x040020CF RID: 8399
		public bool AutoLoad = false;

		// Token: 0x040020D0 RID: 8400
		private action m_enAct = action.Insert;

		// Token: 0x040020D1 RID: 8401
		public bool mv_blnCancel = true;

		// Token: 0x040020D2 RID: 8402
		public KcbLuotkham objLuotkham = null;

		// Token: 0x040020D3 RID: 8403
		private NoitruPhieuravien objRavien;

		// Token: 0x040020D4 RID: 8404
		private DataTable dt_ICD = new DataTable();

		// Token: 0x040020D5 RID: 8405
		private DataTable dt_ICD_PHU = new DataTable();

		// Token: 0x040020D6 RID: 8406
		private string TEN_BENHPHU = "";

		// Token: 0x040020D7 RID: 8407
		private bool hasMorethanOne = true;

		// Token: 0x040020D8 RID: 8408
		private bool isLike = true;
	}
}
