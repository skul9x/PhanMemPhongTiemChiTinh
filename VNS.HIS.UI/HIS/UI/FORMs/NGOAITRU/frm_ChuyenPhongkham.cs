using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
	// Token: 0x020000EF RID: 239
	public partial class frm_ChuyenPhongkham : Form
	{
		// Token: 0x06001715 RID: 5909 RVA: 0x002D746C File Offset: 0x002D566C
		public frm_ChuyenPhongkham()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x002D750C File Offset: 0x002D570C
		public frm_ChuyenPhongkham(string sthamso)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			List<string> list = sthamso.Split(new char[]
			{
				';'
			}).ToList<string>();
			foreach (string text in list)
			{
				this.kieukham = this.kieukham + "," + text.Split(new char[]
				{
					'-'
				})[1];
			}
			this.InitEvents();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x002D7634 File Offset: 0x002D5834
		private void InitEvents()
		{
			base.Load += this.frm_ChuyenPhongkham_Load;
			base.KeyDown += this.frm_ChuyenPhongkham_KeyDown;
			this.txtLoaikham._OnShowData += this.txtLoaikham__OnShowData;
			this.txtKieuKham._OnSelectionChanged += this.txtKieuKham__OnSelectionChanged;
			this.txtPhongkham._OnSelectionChanged += this.txtPhongkham__OnSelectionChanged;
			this.txtPhongkham._OnEnterMe += this.txtPhongkham__OnEnterMe;
			this.txtKieuKham._OnEnterMe += this.txtKieuKham__OnEnterMe;
			this.cmdClose.Click += this.cmdClose_Click;
			this.txtLydo._OnShowData += this.txtLydo__OnShowData;
			this.txtLydo._OnSaveAs += this.txtLydo__OnSaveAs;
			this.txtLoaikham._OnSelectionChanged += this.txtLoaikham__OnSelectionChanged;
			this.txtLoaikham._OnEnterMe += this.txtLoaikham__OnEnterMe;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x002D7758 File Offset: 0x002D5958
		private void txtLydo__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtLydo.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtLydo.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtLydo.myCode;
					this.txtLydo.Init();
					this.txtLydo.SetCode(myCode);
					this.txtLydo.Focus();
				}
			}
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x002D77F4 File Offset: 0x002D59F4
		private void txtLydo__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLydo.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLydo.myCode;
				this.txtLydo.Init();
				this.txtLydo.SetCode(myCode);
				this.txtLydo.Focus();
			}
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x002D7858 File Offset: 0x002D5A58
		private bool IsvalidDoiPhong()
		{
			SqlQuery sqlQuery = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdKham).IsEqualTo(this.objDangkyKcb_Cu.IdKham);
			bool result;
			if (sqlQuery.GetRecordCount() > 0 && this.raddoikham.Checked)
			{
				Utility.ShowMsg("Bác sĩ đã kê đơn thuốc cho lần khám này nên không thể đổi phòng. Đề nghị hủy đơn thuốc trước khi đổi phòng khám", "");
				result = false;
			}
			else
			{
				sqlQuery = new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdKham).IsEqualTo(this.objDangkyKcb_Cu.IdKham);
				if (sqlQuery.GetRecordCount() > 0 && this.raddoikham.Checked)
				{
					Utility.ShowMsg("Bác sĩ đã chỉ định cận lâm sàng cho lần khám này nên không thể đổi phòng. Đề nghị hủy chỉ định cận lâm sàng trước khi đổi phòng khám", "");
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x002D7931 File Offset: 0x002D5B31
		private void cmdClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x002D793C File Offset: 0x002D5B3C
		private void txtLoaikham__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtLoaikham.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtLoaikham.myCode;
				this.txtLoaikham.Init();
				this.txtLoaikham.SetCode(myCode);
				this.txtLoaikham.Focus();
			}
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x002D79A0 File Offset: 0x002D5BA0
		private void cmdChuyen_Click(object sender, EventArgs e)
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", true);
				if (this.cboKieuKham.SelectedIndex < 0)
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn phòng khám cần chuyển", true);
					this.cboKieuKham.Focus();
					this.cboKieuKham.SelectedIndex = -1;
				}
				else if (Utility.Int32Dbnull(this.cboKieuKham.Value) == (int)this.objDangkyKcb_Cu.IdPhongkham)
				{
					Utility.SetMsg(this.lblMsg, "Bạn phải chọn phòng khám khác " + this.txtPhonghientai.Text, true);
					this.cboKieuKham.Focus();
					this.cboKieuKham.SelectedIndex = -1;
				}
				else if (Utility.DoTrim(this.txtLydo.Text) == "")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập lý do chuyển phòng", true);
					this.txtLydo.Focus();
				}
				else if (Utility.DoTrim(this.txtLoaikham.Text) == "")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần chọn loại bệnh nhân", true);
					this.txtLoaikham.Focus();
				}
				else
				{
					this._objLuotkham.KieuKham = this.txtLoaikham.MyCode;
					if (this.radChuyenkham.Checked)
					{
						KcbDangkyKcb kcbDangkyKcb = this.TaoDangkyKcb();
						long num = this._kcbDangky.AddRegExam(kcbDangkyKcb, this._objLuotkham, false, -1);
						if (num > 0L)
						{
							this.lblMsg.Text = "Chuyển phòng khám thành công";
							this.cmdChuyen.Enabled = false;
							THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Chuyển bệnh nhân {0} từ phòng khám {1} đến phòng {2}", this.objDangkyKcb_Cu.MaLuotkham, this.txtPhonghientai.Text, this.cboKieuKham.Text), action.Insert, "");
						}
					}
					else
					{
						if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_DOIPHONG_BATCHIDINHVATHUOC", "0", false) == "1")
						{
							if (!this.IsvalidDoiPhong())
							{
								return;
							}
						}
						KcbDangkyKcb kcbDangkyKcb = this.CapnhatDangKyKcb(this.objDangkyKcb_Cu.IdKham);
						if (kcbDangkyKcb != null)
						{
							if (ChuyenPhongkham.DoiPhongkham(this.objDangkyKcb_Cu.IdKham, Utility.DoTrim(this.txtLydo.Text), this.objDichvuKCB, this._objLuotkham, kcbDangkyKcb) == ActionResult.Success)
							{
								this.lblMsg.Text = "Đổi phòng khám thành công";
								this.cmdChuyen.Enabled = false;
								THU_VIEN_CHUNG.Log(base.Name, globalVariables.UserName, string.Format("Đổi bệnh nhân {0} từ phòng khám {1} sang phòng {2}", this.objDangkyKcb_Cu.MaLuotkham, this.txtPhonghientai.Text, this.cboKieuKham.Text), action.Update, "");
								this.InMauChuyenKhoa(Utility.sDbnull(this.objDangkyKcb_Cu.MaLuotkham, ""), Utility.Int64Dbnull(this.objDangkyKcb_Cu.IdBenhnhan, -1));
								this.m_blnCancel = false;
								base.Close();
							}
						}
						else
						{
							Utility.ShowMsg("Không tồn tại lần khám để đổi phòng khám. \n Mời bạn xem lại");
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi" + ex.Message);
			}
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x002D7D4C File Offset: 0x002D5F4C
		private void InMauChuyenKhoa(string maLuotkham, long idBenhnhan)
		{
			try
			{
				DataTable dataTable = this._KCB_THAMKHAM.InMauPhieuChuyenKhoa(maLuotkham, idBenhnhan).Tables[0];
				THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_phieukham_chuyenkhoa.xml");
				string report;
				if (this.raddoikham.Checked)
				{
					report = "PHIEUKHAM_CHUYENKHOA";
				}
				else
				{
					report = "PHIEUKHAM_BENHPHAM";
				}
				KcbInphieu.INMAU_CHUYENKHAM_CHUYENKHOA(dataTable, "PHIẾU KHÁM CHUYÊN KHOA", report, this.txtLydo.Text);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x002D7E34 File Offset: 0x002D6034
		private KcbDangkyKcb TaoDangkyKcb()
		{
			EnumerableRowCollection<DataRow> source = from DataRow phong in this.m_dtDangkyPhongkham.AsEnumerable()
			where Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb], -100) == Utility.Int32Dbnull(this.txtPhongkham.MyID, -1)
			select phong;
			bool flag;
			if (source.Count<DataRow>() > 0)
			{
				Utility.ShowMsg("Bệnh nhân đã đăng ký dịch vụ khám này. Đề nghị bạn xem lại");
				flag = true;
			}
			else
			{
				flag = false;
			}
			KcbDangkyKcb result;
			if (!flag)
			{
				KcbDangkyKcb kcbDangkyKcb = new KcbDangkyKcb();
				DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
				this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this.objDangkyKcb_Cu.MaDoituongkcb).ExecuteSingle<DmucDoituongkcb>();
				if (dmucDichvukcb != null)
				{
					DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1)).ExecuteSingle<DmucKhoaphong>();
					kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdDichvukcb, -1));
					kcbDangkyKcb.IdKieukham = new int?((int)dmucDichvukcb.IdKieukham);
					kcbDangkyKcb.NhomBaocao = dmucDichvukcb.NhomBaocao;
					kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DonGia, 0);
					kcbDangkyKcb.TyleTt = new decimal?(100m);
					kcbDangkyKcb.MadoituongGia = this.objDangkyKcb_Cu.MaDoituongkcb;
					kcbDangkyKcb.NguoiTao = globalVariables.UserName;
					kcbDangkyKcb.LaPhidichvukemtheo = new byte?(0);
					kcbDangkyKcb.SttKham = new short?(-1);
					kcbDangkyKcb.SttKham = new short?(THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(dmucDichvukcb.IdPhongkham, -1)));
					kcbDangkyKcb.IdCha = new long?(-1L);
					if (dmucKhoaphong != null)
					{
						kcbDangkyKcb.IdKhoakcb = new short?(dmucKhoaphong.IdKhoaphong);
						kcbDangkyKcb.MaPhongStt = dmucKhoaphong.MaPhongStt;
					}
					if (this._objDoituongKcb != null)
					{
						kcbDangkyKcb.IdLoaidoituongkcb = new byte?(this._objDoituongKcb.IdLoaidoituongKcb);
						kcbDangkyKcb.MaDoituongkcb = this._objDoituongKcb.MaDoituongKcb;
						kcbDangkyKcb.IdDoituongkcb = new short?(this._objDoituongKcb.IdDoituongKcb);
					}
					if (Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1) > -1)
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
					}
					else
					{
						kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
					}
					kcbDangkyKcb.PhuThu = new decimal?((this._objLuotkham.DungTuyen == 1) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuTraituyen));
					if (!THU_VIEN_CHUNG.IsBaoHiem(kcbDangkyKcb.IdLoaidoituongkcb))
					{
						kcbDangkyKcb.PhuThu = new decimal?(0m);
					}
					kcbDangkyKcb.NgayDangky = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(this._objLuotkham.IdBenhnhan, -1);
					kcbDangkyKcb.TrangthaiThanhtoan = 0;
					kcbDangkyKcb.TrangthaiHuy = new byte?(0);
					kcbDangkyKcb.Noitru = new byte?(0);
					kcbDangkyKcb.TrangthaiIn = new byte?(0);
					kcbDangkyKcb.IpMaytao = globalVariables.gv_strIPAddress;
					kcbDangkyKcb.TenMaytao = globalVariables.gv_strComputerName;
					kcbDangkyKcb.TuTuc = new byte?(Utility.ByteDbnull(dmucDichvukcb.TuTuc, 0));
					if (this._objLuotkham.DungTuyen == 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYENNGOAITRU_GIADICHVU", false) == "1")
					{
						kcbDangkyKcb.TuTuc = new byte?(1);
					}
					kcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
					kcbDangkyKcb.TenDichvuKcb = Utility.sDbnull(dmucDichvukcb.TenDichvukcb);
					kcbDangkyKcb.NgayTiepdon = new DateTime?(globalVariables.SysDate);
					kcbDangkyKcb.MaLuotkham = Utility.sDbnull(this.objDangkyKcb_Cu.MaLuotkham, "");
					if (THU_VIEN_CHUNG.IsNgoaiGio())
					{
						kcbDangkyKcb.KhamNgoaigio = new byte?(1);
						kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DongiaNgoaigio, 0);
						kcbDangkyKcb.PhuThu = new decimal?((this._objLuotkham.DungTuyen == 1) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen));
					}
					else
					{
						kcbDangkyKcb.KhamNgoaigio = new byte?(0);
					}
				}
				else
				{
					kcbDangkyKcb = null;
				}
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHGIAKHAM_THONGTU37", "0", false) == "1")
				{
					THU_VIEN_CHUNG.TinhlaiGiaChiphiKcb(this.m_dtDangkyPhongkham, ref kcbDangkyKcb);
				}
				result = kcbDangkyKcb;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x002D83D8 File Offset: 0x002D65D8
		private KcbDangkyKcb CapnhatDangKyKcb(long idkham)
		{
			EnumerableRowCollection<DataRow> source = from DataRow phong in this.m_dtDangkyPhongkham.AsEnumerable()
			where Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb], -100) == Utility.Int32Dbnull(this.txtPhongkham.MyID, -1)
			select phong;
			bool flag;
			if (source.Count<DataRow>() > 0)
			{
				Utility.ShowMsg("Bệnh nhân đã đăng ký dịch vụ khám này. Đề nghị bạn xem lại");
				flag = true;
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				KcbDangkyKcb kcbDangkyKcb = ReadOnlyRecord<KcbDangkyKcb>.FetchByID(idkham);
				if (kcbDangkyKcb != null)
				{
					if (kcbDangkyKcb.TrangthaiThanhtoan == 1)
					{
						Utility.ShowMsg("Dịch vụ đã được thanh toán nên bạn không thể đổi phòng khám được. ", "Cảnh báo");
						return null;
					}
					DmucDichvukcb dmucDichvukcb = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this.objDangkyKcb_Cu.MaDoituongkcb).ExecuteSingle<DmucDoituongkcb>();
					if (dmucDichvukcb != null)
					{
						DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1)).ExecuteSingle<DmucKhoaphong>();
						kcbDangkyKcb.IdDichvuKcb = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdDichvukcb, -1));
						kcbDangkyKcb.IdKieukham = new int?((int)dmucDichvukcb.IdKieukham);
						kcbDangkyKcb.NhomBaocao = dmucDichvukcb.NhomBaocao;
						kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DonGia, 0);
						kcbDangkyKcb.TyleTt = kcbDangkyKcb.TyleTt;
						kcbDangkyKcb.MadoituongGia = this.objDangkyKcb_Cu.MaDoituongkcb;
						kcbDangkyKcb.NguoiTao = globalVariables.UserName;
						kcbDangkyKcb.LaPhidichvukemtheo = new byte?(0);
						kcbDangkyKcb.SttKham = new short?(-1);
						kcbDangkyKcb.SttKham = new short?(THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(dmucDichvukcb.IdPhongkham, -1)));
						kcbDangkyKcb.IdCha = new long?(-1L);
						if (dmucKhoaphong != null)
						{
							kcbDangkyKcb.IdKhoakcb = new short?(dmucKhoaphong.IdKhoaphong);
							kcbDangkyKcb.MaPhongStt = dmucKhoaphong.MaPhongStt;
						}
						if (this._objDoituongKcb != null)
						{
							kcbDangkyKcb.IdLoaidoituongkcb = new byte?(this._objDoituongKcb.IdLoaidoituongKcb);
							kcbDangkyKcb.MaDoituongkcb = this._objDoituongKcb.MaDoituongKcb;
							kcbDangkyKcb.IdDoituongkcb = new short?(this._objDoituongKcb.IdDoituongKcb);
						}
						if (Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1) > -1)
						{
							kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
						}
						else
						{
							kcbDangkyKcb.IdPhongkham = new short?(Utility.Int16Dbnull(dmucDichvukcb.IdPhongkham, -1));
						}
						kcbDangkyKcb.PhuThu = new decimal?((this._objLuotkham.DungTuyen == 1) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuTraituyen));
						if (!THU_VIEN_CHUNG.IsBaoHiem(kcbDangkyKcb.IdLoaidoituongkcb))
						{
							kcbDangkyKcb.PhuThu = new decimal?(0m);
						}
						kcbDangkyKcb.NgayDangky = new DateTime?(globalVariables.SysDate);
						kcbDangkyKcb.IdBenhnhan = (long)Utility.Int32Dbnull(this._objLuotkham.IdBenhnhan, -1);
						kcbDangkyKcb.TrangthaiThanhtoan = 0;
						kcbDangkyKcb.TrangthaiHuy = new byte?(0);
						kcbDangkyKcb.Noitru = new byte?(0);
						kcbDangkyKcb.TrangthaiIn = new byte?(0);
						kcbDangkyKcb.IpMaytao = globalVariables.gv_strIPAddress;
						kcbDangkyKcb.TenMaytao = globalVariables.gv_strComputerName;
						kcbDangkyKcb.TuTuc = new byte?(Utility.ByteDbnull(dmucDichvukcb.TuTuc, 0));
						if (this._objLuotkham.DungTuyen == 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYENNGOAITRU_GIADICHVU", false) == "1")
						{
							kcbDangkyKcb.TuTuc = new byte?(1);
						}
						kcbDangkyKcb.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
						kcbDangkyKcb.TenDichvuKcb = Utility.sDbnull(dmucDichvukcb.TenDichvukcb);
						kcbDangkyKcb.NgayTiepdon = new DateTime?(globalVariables.SysDate);
						kcbDangkyKcb.MaLuotkham = Utility.sDbnull(this.objDangkyKcb_Cu.MaLuotkham, "");
						if (THU_VIEN_CHUNG.IsNgoaiGio())
						{
							kcbDangkyKcb.KhamNgoaigio = new byte?(1);
							kcbDangkyKcb.DonGia = Utility.DecimaltoDbnull(dmucDichvukcb.DongiaNgoaigio, 0);
							kcbDangkyKcb.PhuThu = new decimal?((this._objLuotkham.DungTuyen == 1) ? Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(dmucDichvukcb.PhuthuDungtuyen));
						}
						else
						{
							kcbDangkyKcb.KhamNgoaigio = new byte?(0);
						}
					}
					else
					{
						kcbDangkyKcb = null;
					}
					return kcbDangkyKcb;
				}
			}
			return null;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x002D8940 File Offset: 0x002D6B40
		private void frm_ChuyenPhongkham_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdClose_Click(this.cmdClose, new EventArgs());
			}
			if (e.KeyCode == Keys.S && e.Control)
			{
				this.cmdChuyen.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x002D89B4 File Offset: 0x002D6BB4
		private void NapKieuKham()
		{
			try
			{
				this.cboKieuKham.DataSource = null;
				this.cboKieuKham.DataSource = this.m_ExamTypeRelationList;
				this.cboKieuKham.DataMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.ValueMember = DmucDichvukcb.Columns.IdDichvukcb;
				this.cboKieuKham.DisplayMember = DmucDichvukcb.Columns.TenDichvukcb;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x002D8A44 File Offset: 0x002D6C44
		private void frm_ChuyenPhongkham_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtLoaikham.Init();
				this._objLuotkham = ReadOnlyRecord<KcbLuotkham>.FetchByID(this.objDangkyKcb_Cu.MaLuotkham);
				this.txtLoaikham.SetCode(Utility.sDbnull(this._objLuotkham.KieuKham));
				this.m_dtDangkyPhongkham = this._kcbDangky.LayDsachDvuKCB(this.objDangkyKcb_Cu.MaLuotkham, Utility.Int64Dbnull(this.objDangkyKcb_Cu.IdBenhnhan));
				this.txtLydo.Init();
				this.m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(this.MA_DTUONG, this.kieukham, this.dongia);
				this.NapKieuKham();
				this.Get_PHONGKHAM(this.MA_DTUONG);
				this.Get_KIEUKHAM(this.MA_DTUONG);
				this.AutocompleteKieuKham();
				this.AutocompletePhongKham();
				this.txtKieuKham.SetId(this.objDangkyKcb_Cu.IdKieukham);
				this.txtPhongkham.Focus();
				this.txtPhongkham.SelectAll();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x002D8B74 File Offset: 0x002D6D74
		private void txtPhongkham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x002D8B85 File Offset: 0x002D6D85
		private void txtPhongkham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x002D8B8F File Offset: 0x002D6D8F
		private void txtKieuKham__OnSelectionChanged()
		{
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x002D8B99 File Offset: 0x002D6D99
		private void txtKieuKham__OnEnterMe()
		{
			this.AutoLoad = true;
			this.AutoLoadKieuKham();
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x002D8BAC File Offset: 0x002D6DAC
		private void AutoLoadKieuKham()
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtKieuKham.MyID, -1) == -1 || Utility.Int32Dbnull(this.txtPhongkham.MyID, -1) == -1)
				{
					this._DmucDichvukcb = null;
				}
				else
				{
					DataRow[] array = this.m_ExamTypeRelationList.Select(string.Concat(new string[]
					{
						"(ma_doituong_kcb='ALL' OR ma_doituong_kcb='",
						this.MA_DTUONG,
						"') AND id_kieukham=",
						this.txtKieuKham.MyID.ToString().Trim(),
						" AND  id_phongkham=",
						this.txtPhongkham.MyID.ToString().Trim()
					}));
					if (array.Length <= 0)
					{
						array = this.m_ExamTypeRelationList.Select("(ma_doituong_kcb='ALL' OR ma_doituong_kcb='" + this.MA_DTUONG + "')");
					}
					if (array.Length <= 0)
					{
						this._DmucDichvukcb = null;
					}
					else
					{
						this._DmucDichvukcb = new Select().From(DmucDichvukcb.Schema).Where(DmucDichvukcb.Columns.IdDichvukcb).IsEqualTo(array[0][DmucDichvukcb.Columns.IdDichvukcb]).ExecuteSingle<DmucDichvukcb>();
					}
				}
			}
			catch
			{
				this._DmucDichvukcb = null;
			}
			finally
			{
				this.AutoLoad = false;
			}
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x002D8D3C File Offset: 0x002D6F3C
		private void Get_PHONGKHAM(string MA_DTUONG)
		{
			this.m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
			DataTable dataTable = this.m_PhongKham.Clone();
			foreach (object obj in this.m_PhongKham.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.m_ExamTypeRelationList.Select(DmucDichvukcb.Columns.IdPhongkham + "=" + Utility.Int32Dbnull(dataRow[DmucKhoaphong.Columns.IdKhoaphong], -1)).Length > 0)
				{
					dataTable.ImportRow(dataRow);
				}
			}
			this.m_PhongKham = dataTable.Copy();
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x002D8E14 File Offset: 0x002D7014
		private void Get_KIEUKHAM(string MA_DTUONG)
		{
			this.m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, this.dongia);
			DataTable dataTable = this.m_kieuKham.Clone();
			foreach (object obj in this.m_kieuKham.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (this.m_ExamTypeRelationList.Select(DmucDichvukcb.Columns.IdKieukham + "=" + Utility.Int32Dbnull(dataRow[DmucKieukham.Columns.IdKieukham], -1)).Length > 0)
				{
					dataTable.ImportRow(dataRow);
				}
			}
			this.m_kieuKham = dataTable.Copy();
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x002D8F64 File Offset: 0x002D7164
		private void AutocompletePhongKham()
		{
			try
			{
				if (this.m_PhongKham != null)
				{
					if (!this.m_PhongKham.Columns.Contains("ShortCut"))
					{
						this.m_PhongKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_PhongKham.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim());
						string text2 = dataRow[DmucKhoaphong.Columns.MaKhoaphong].ToString().Trim();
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
				EnumerableRowCollection<string> source = from p in this.m_PhongKham.AsEnumerable()
				select string.Concat(new object[]
				{
					p.Field(DmucKhoaphong.Columns.IdKhoaphong),
					"#",
					p.Field(DmucKhoaphong.Columns.MaKhoaphong),
					"@",
					p.Field(DmucKhoaphong.Columns.TenKhoaphong),
					"@",
					p.Field("shortcut")
				});
				autoCompleteList = source.ToList<string>();
				this.txtPhongkham.AutoCompleteList = autoCompleteList;
				this.txtPhongkham.TextAlign = HorizontalAlignment.Center;
				this.txtPhongkham.CaseSensitive = false;
				this.txtPhongkham.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x002D92A0 File Offset: 0x002D74A0
		private void AutocompleteKieuKham()
		{
			try
			{
				if (this.m_kieuKham != null)
				{
					if (!this.m_kieuKham.Columns.Contains("ShortCut"))
					{
						this.m_kieuKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_kieuKham.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucKieukham.Columns.TenKieukham].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucKieukham.Columns.TenKieukham].ToString().Trim());
						string text2 = dataRow[DmucKieukham.Columns.MaKieukham].ToString().Trim();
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
				EnumerableRowCollection<string> source = from p in this.m_kieuKham.AsEnumerable()
				select string.Concat(new object[]
				{
					p.Field(DmucKieukham.Columns.IdKieukham),
					"#",
					p.Field(DmucKieukham.Columns.MaKieukham),
					"@",
					p.Field(DmucKieukham.Columns.TenKieukham),
					"@",
					p.Field("shortcut")
				});
				autoCompleteList = source.ToList<string>();
				this.txtKieuKham.AutoCompleteList = autoCompleteList;
				this.txtKieuKham.TextAlign = HorizontalAlignment.Center;
				this.txtKieuKham.CaseSensitive = false;
				this.txtKieuKham.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x002D9568 File Offset: 0x002D7768
		private void cmdInPhieukhamchuyenkhoa_Click(object sender, EventArgs e)
		{
			try
			{
				this.InMauChuyenKhoa(Utility.sDbnull(this.objDangkyKcb_Cu.MaLuotkham, ""), Utility.Int64Dbnull(this.objDangkyKcb_Cu.IdBenhnhan, -1));
				this.m_blnCancel = true;
				base.Close();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x002D95EC File Offset: 0x002D77EC
		private void txtPhongkham_Leave(object sender, EventArgs e)
		{
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x002D95F0 File Offset: 0x002D77F0
		private void cboKieuKham_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				if (!this.AutoLoad && this.cboKieuKham.SelectedIndex != -1)
				{
					int num = Utility.Int32Dbnull(this.cboKieuKham.Value);
					this.objDichvuKCB = ReadOnlyRecord<DmucDichvukcb>.FetchByID(Utility.Int32Dbnull(this.cboKieuKham.Value));
					this._objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(this._objLuotkham.MaDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
					DmucKhoaphong dmucKhoaphong = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.MaKhoaphongColumn).IsEqualTo(globalVariables.MA_KHOA_THIEN).ExecuteSingle<DmucKhoaphong>();
					if (this.objDichvuKCB != null)
					{
						this.txtKieuKham.SetId(this.objDichvuKCB.IdKieukham);
						this.txtIDPkham.Text = Utility.sDbnull(this.objDichvuKCB.IdPhongkham);
						this.cboKieuKham.Text = Utility.sDbnull(this.objDichvuKCB.TenDichvukcb);
					}
					else
					{
						this.txtKieuKham.SetId(-1);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x002D9768 File Offset: 0x002D7968
		private void raddoikham_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.raddoikham.Checked)
				{
					this.m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(this.MA_DTUONG, "ALL", -1m);
					this.NapKieuKham();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x002D97D4 File Offset: 0x002D79D4
		private void radChuyenkham_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(this.MA_DTUONG, "ALL", this.dongia);
				this.NapKieuKham();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x002D982C File Offset: 0x002D7A2C
		private void txtLoaikham__OnSelectionChanged()
		{
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x002D9830 File Offset: 0x002D7A30
		private void txtLoaikham__OnEnterMe()
		{
			try
			{
				DmucChung dmucChung = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).IsEqualTo(this.txtLoaikham.LOAI_DANHMUC).And(DmucChung.Columns.Ma).IsEqualTo(this.txtLoaikham.myCode).ExecuteSingle<DmucChung>();
				if (!string.IsNullOrEmpty(dmucChung.MotaThem))
				{
					this.m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB("ALL", dmucChung.MotaThem, this.dongia);
					this.NapKieuKham();
					this.Get_PHONGKHAM(this.MA_DTUONG);
					this.Get_KIEUKHAM(this.MA_DTUONG);
					this.AutocompleteKieuKham();
					this.AutocompletePhongKham();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x040026E6 RID: 9958
		private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();

		// Token: 0x040026E7 RID: 9959
		private readonly KCB_DANGKY _kcbDangky = new KCB_DANGKY();

		// Token: 0x040026E8 RID: 9960
		private bool AutoLoad;

		// Token: 0x040026E9 RID: 9961
		public string MA_DTUONG = "DV";

		// Token: 0x040026EA RID: 9962
		public DmucDichvukcb _DmucDichvukcb = null;

		// Token: 0x040026EB RID: 9963
		private DmucDoituongkcb _objDoituongKcb;

		// Token: 0x040026EC RID: 9964
		private KcbLuotkham _objLuotkham = new KcbLuotkham();

		// Token: 0x040026ED RID: 9965
		public decimal dongia = -1m;

		// Token: 0x040026EE RID: 9966
		private DataTable m_ExamTypeRelationList;

		// Token: 0x040026EF RID: 9967
		private DataTable m_PhongKham;

		// Token: 0x040026F0 RID: 9968
		public bool m_blnCancel = true;

		// Token: 0x040026F1 RID: 9969
		private DataTable m_dtDangkyPhongkham = new DataTable();

		// Token: 0x040026F2 RID: 9970
		private DataTable m_kieuKham;

		// Token: 0x040026F3 RID: 9971
		public KcbDangkyKcb objDangkyKcb_Cu = null;

		// Token: 0x040026F4 RID: 9972
		private string kieukham = "ALL";

		// Token: 0x040026F5 RID: 9973
		private DataTable _mDtDanhsachDichvuKcb = new DataTable();

		// Token: 0x040026F6 RID: 9974
		public DmucDichvukcb objDichvuKCB;
	}
}
