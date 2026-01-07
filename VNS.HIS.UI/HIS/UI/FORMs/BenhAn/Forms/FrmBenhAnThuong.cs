using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.BenhAn.Forms
{
	// Token: 0x0200005B RID: 91
	public partial class FrmBenhAnThuong : Form
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x000C95E8 File Offset: 0x000C77E8
		public FrmBenhAnThuong()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.txtMaBN.KeyDown += this.txtMaBN_KeyDown;
			this.txtMaLanKham.KeyDown += this.txtMaLanKham_KeyDown;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000C967C File Offset: 0x000C787C
		private void InitEvents()
		{
			this.txtChanDoanBanDau._OnSaveAs += this.txtChanDoanKemTheo__OnSaveAs;
			this.txtChanDoanBanDau._OnShowData += this.txtChanDoanBanDau__OnShowData;
			this.txtBAT_LDVV._OnSaveAs += this.txtBAT_LDVV__OnSaveAs;
			this.txtBAT_LDVV._OnShowData += this.txtBAT_LDVV__OnShowData;
			this.txtBAT_QTBL._OnSaveAs += this.txtBAT_QTBL__OnSaveAs;
			this.txtBAT_QTBL._OnShowData += this.txtBAT_QTBL__OnShowData;
			this.txtBAT_BT._OnSaveAs += this.txtBAT_BT__OnSaveAs;
			this.txtBAT_BT._OnShowData += this.txtBAT_BT__OnShowData;
			this.txtBAT_GD._OnSaveAs += this.txtBAT_GD__OnSaveAs;
			this.txtBAT_GD._OnShowData += this.txtBAT_GD__OnShowData;
			this.txtBAT_TT._OnSaveAs += this.txtBAT_TT__OnSaveAs;
			this.txtBAT_TT._OnShowData += this.txtBAT_TT__OnShowData;
			this.txtBAT_CBP._OnSaveAs += this.txtBAT_CBP__OnSaveAs;
			this.txtBAT_CBP._OnShowData += this.txtBAT_CBP__OnShowData;
			this.txtBAT_TTLQCLSC._OnSaveAs += this.txtBAT_TTLQCLSC__OnSaveAs;
			this.txtBAT_TTLQCLSC._OnShowData += this.txtBAT_TTLQCLSC__OnShowData;
			this.TXTKBChanDoanBD._OnSaveAs += this.TXTKBChanDoanBD__OnSaveAs;
			this.TXTKBChanDoanBD._OnShowData += this.TXTKBChanDoanBD__OnShowData;
			this.TXTKBDaXuLy._OnSaveAs += this.TXTKBDaXuLy__OnSaveAs;
			this.TXTKBDaXuLy._OnShowData += this.TXTKBDaXuLy__OnShowData;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000C986C File Offset: 0x000C7A6C
		private void GetDanhMucChung()
		{
			this.txtChanDoanBanDau.Init();
			this.txtBAT_LDVV.Init();
			this.txtBAT_QTBL.Init();
			this.txtBAT_BT.Init();
			this.txtBAT_GD.Init();
			this.txtBAT_TT.Init();
			this.txtBAT_CBP.Init();
			this.txtBAT_TTLQCLSC.Init();
			this.TXTKBChanDoanBD.Init();
			this.TXTKBDaXuLy.Init();
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000C98F4 File Offset: 0x000C7AF4
		private void txtChanDoanBanDau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoanBanDau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtChanDoanBanDau.myCode;
				this.txtChanDoanBanDau.Init();
				this.txtChanDoanBanDau.SetCode(myCode);
				this.txtChanDoanBanDau.Focus();
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x000C9958 File Offset: 0x000C7B58
		private void txtChanDoanKemTheo__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtChanDoanBanDau.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtChanDoanBanDau.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtChanDoanBanDau.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtChanDoanBanDau.myCode;
					this.txtChanDoanBanDau.Init();
					this.txtChanDoanBanDau.SetCode(myCode);
					this.txtChanDoanBanDau.Focus();
				}
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x000C99F4 File Offset: 0x000C7BF4
		private void txtBAT_LDVV__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_LDVV.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_LDVV.myCode;
				this.txtBAT_LDVV.Init();
				this.txtBAT_LDVV.SetCode(myCode);
				this.txtBAT_LDVV.Focus();
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000C9A58 File Offset: 0x000C7C58
		private void txtBAT_LDVV__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_LDVV.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_LDVV.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_LDVV.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_LDVV.myCode;
					this.txtBAT_LDVV.Init();
					this.txtBAT_LDVV.SetCode(myCode);
					this.txtBAT_LDVV.Focus();
				}
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x000C9AF4 File Offset: 0x000C7CF4
		private void txtBAT_QTBL__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_QTBL.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_QTBL.myCode;
				this.txtBAT_QTBL.Init();
				this.txtBAT_QTBL.SetCode(myCode);
				this.txtBAT_QTBL.Focus();
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x000C9B58 File Offset: 0x000C7D58
		private void txtBAT_QTBL__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_QTBL.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_QTBL.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_QTBL.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_QTBL.myCode;
					this.txtBAT_QTBL.Init();
					this.txtBAT_QTBL.SetCode(myCode);
					this.txtBAT_QTBL.Focus();
				}
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000C9BF4 File Offset: 0x000C7DF4
		private void txtBAT_BT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_BT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_BT.myCode;
				this.txtBAT_BT.Init();
				this.txtBAT_BT.SetCode(myCode);
				this.txtBAT_BT.Focus();
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000C9C58 File Offset: 0x000C7E58
		private void txtBAT_BT__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_BT.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_BT.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_BT.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_BT.myCode;
					this.txtBAT_BT.Init();
					this.txtBAT_BT.SetCode(myCode);
					this.txtBAT_BT.Focus();
				}
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x000C9CF4 File Offset: 0x000C7EF4
		private void txtBAT_GD__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_GD.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_GD.myCode;
				this.txtBAT_GD.Init();
				this.txtBAT_GD.SetCode(myCode);
				this.txtBAT_GD.Focus();
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000C9D58 File Offset: 0x000C7F58
		private void txtBAT_GD__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_GD.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_GD.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_GD.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_GD.myCode;
					this.txtBAT_GD.Init();
					this.txtBAT_GD.SetCode(myCode);
					this.txtBAT_GD.Focus();
				}
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x000C9DF4 File Offset: 0x000C7FF4
		private void txtBAT_TT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_TT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_TT.myCode;
				this.txtBAT_TT.Init();
				this.txtBAT_TT.SetCode(myCode);
				this.txtBAT_TT.Focus();
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000C9E58 File Offset: 0x000C8058
		private void txtBAT_TT__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_TT.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_TT.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_TT.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_TT.myCode;
					this.txtBAT_TT.Init();
					this.txtBAT_TT.SetCode(myCode);
					this.txtBAT_TT.Focus();
				}
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000C9EF4 File Offset: 0x000C80F4
		private void txtBAT_CBP__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_CBP.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_CBP.myCode;
				this.txtBAT_CBP.Init();
				this.txtBAT_CBP.SetCode(myCode);
				this.txtBAT_CBP.Focus();
			}
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000C9F58 File Offset: 0x000C8158
		private void txtBAT_CBP__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_CBP.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_CBP.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_CBP.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_CBP.myCode;
					this.txtBAT_CBP.Init();
					this.txtBAT_CBP.SetCode(myCode);
					this.txtBAT_CBP.Focus();
				}
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000C9FF4 File Offset: 0x000C81F4
		private void txtBAT_TTLQCLSC__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_TTLQCLSC.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtBAT_TTLQCLSC.myCode;
				this.txtBAT_TTLQCLSC.Init();
				this.txtBAT_TTLQCLSC.SetCode(myCode);
				this.txtBAT_TTLQCLSC.Focus();
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000CA058 File Offset: 0x000C8258
		private void txtBAT_TTLQCLSC__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txtBAT_TTLQCLSC.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtBAT_TTLQCLSC.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txtBAT_TTLQCLSC.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txtBAT_TTLQCLSC.myCode;
					this.txtBAT_TTLQCLSC.Init();
					this.txtBAT_TTLQCLSC.SetCode(myCode);
					this.txtBAT_TTLQCLSC.Focus();
				}
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000CA0F4 File Offset: 0x000C82F4
		private void TXTKBChanDoanBD__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.TXTKBChanDoanBD.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.TXTKBChanDoanBD.myCode;
				this.TXTKBChanDoanBD.Init();
				this.TXTKBChanDoanBD.SetCode(myCode);
				this.TXTKBChanDoanBD.Focus();
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000CA158 File Offset: 0x000C8358
		private void TXTKBChanDoanBD__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.TXTKBChanDoanBD.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.TXTKBChanDoanBD.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.TXTKBChanDoanBD.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.TXTKBChanDoanBD.myCode;
					this.TXTKBChanDoanBD.Init();
					this.TXTKBChanDoanBD.SetCode(myCode);
					this.TXTKBChanDoanBD.Focus();
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000CA1F4 File Offset: 0x000C83F4
		private void TXTKBDaXuLy__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.TXTKBDaXuLy.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.TXTKBDaXuLy.myCode;
				this.TXTKBDaXuLy.Init();
				this.TXTKBDaXuLy.SetCode(myCode);
				this.TXTKBDaXuLy.Focus();
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000CA258 File Offset: 0x000C8458
		private void TXTKBDaXuLy__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.TXTKBDaXuLy.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.TXTKBDaXuLy.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.TXTKBDaXuLy.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.TXTKBDaXuLy.myCode;
					this.TXTKBDaXuLy.Init();
					this.TXTKBDaXuLy.SetCode(myCode);
					this.TXTKBDaXuLy.Focus();
				}
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x000CA2F4 File Offset: 0x000C84F4
		private void txtMaBN_KeyDown(object sender, KeyEventArgs e)
		{
			this.ClearControl();
			if (e.KeyCode == Keys.Return && this.txtMaBN.Text.Trim() != "")
			{
				this.FindPatientId(this.txtMaBN.Text.Trim());
				this._suaBenhAn = false;
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000CA358 File Offset: 0x000C8558
		private void LayThongTinBenhNhan(string idBenhnhan)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema).Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(idBenhnhan)).ExecuteSingle<KcbDanhsachBenhnhan>();
			try
			{
				this.txtDiaChi.Text = Utility.sDbnull(kcbDanhsachBenhnhan.DiaChi, "");
				this.txtHoTen.Text = Utility.sDbnull(kcbDanhsachBenhnhan.TenBenhnhan, "");
				this.txtNamSinh.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NamSinh, "");
				this.cboGioiTinh.SelectedValue = Utility.sDbnull(kcbDanhsachBenhnhan.GioiTinh, "");
				this.txtNgheNghiep.Text = Utility.sDbnull(kcbDanhsachBenhnhan.NgheNghiep, "");
				this.dtThoiDiemDkKham.Value = kcbDanhsachBenhnhan.NgayTiepdon;
				this.txtDanToc.Text = Utility.sDbnull(kcbDanhsachBenhnhan.DanToc);
				QueryCommand queryCommand = KcbLuotkham.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select max(ma_luotkham) as ma_luotkham from Kcb_Luotkham where id_benhnhan = " + idBenhnhan;
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					this._maBenhNhanText = idBenhnhan;
					string str = dataTable.Rows[0]["ma_luotkham"].ToString();
					QueryCommand queryCommand2 = KcbLuotkham.CreateQuery().BuildCommand();
					queryCommand2.CommandType = CommandType.Text;
					queryCommand2.CommandSql = "Select *,(STUFF((SELECT ', ' + dbo.TRIM(( SELECT TOP 1 (CASE dmuc_dichvucls_chitiet.co_chitiet WHEN 0 THEN dmuc_dichvucls_chitiet.mota_them  ELSE kcb_ketqua_cls.ten_thongso END)  + ': ' + kcb_ketqua_cls.ket_qua FROM   dmuc_dichvucls_chitiet   WHERE  kcb_ketqua_cls.id_dichvuchitiet = dmuc_dichvucls_chitiet.id_chitietdichvu)) FROM   kcb_ketqua_cls  WHERE  kcb_ketqua_cls.ma_luotkham = Kcb_Luotkham.ma_luotkham FOR XML PATH('')),1,1,'')) AS ketqua_cls, (STUFF((SELECT ', ' + dbo.TRIM((SELECT TOP 1 dmuc_dichvucls_chitiet.mota_them FROM   dmuc_dichvucls_chitiet WHERE  kcb_chidinhcls_chitiet.id_chitietdichvu =  dmuc_dichvucls_chitiet.id_chitietdichvu) ) FROM   kcb_chidinhcls_chitiet WHERE  kcb_chidinhcls_chitiet.ma_luotkham = Kcb_Luotkham.ma_luotkham AND kcb_chidinhcls_chitiet.id_dichvu IN (SELECT dd.id_dichvu FROM dmuc_dichvucls dd WHERE  dd.nhom_in_cls != 'XN')FOR XML PATH('')), 1,  1, '')) AS chidinh from Kcb_Luotkham where Kcb_Luotkham.ma_luotkham ='" + str + "'";
					DataTable dataTable2 = DataService.GetDataSet(queryCommand2).Tables[0];
					this.txtBAT_TTLQCLSC.Text = Utility.sDbnull(dataTable2.Rows[0]["ketqua_cls"].ToString()) + " - " + Utility.sDbnull(dataTable2.Rows[0]["chidinh"].ToString());
					this.txtDoiTuong.Text = Utility.sDbnull(dataTable2.Rows[0]["ma_doituong_kcb"].ToString());
					this.dtInsToDate.Text = dataTable2.Rows[0]["ngayketthuc_bhyt"].ToString();
					this.txtSoBaoHiemYte.Text = Utility.sDbnull(dataTable2.Rows[0]["mathe_bhyt"].ToString());
				}
				else
				{
					MessageBox.Show("Không tồn tại mã bệnh nhân vừa nhập");
					this.txtMaBN.Focus();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tìm kiếm thông tin BN:\\n" + ex.Message);
				this.txtMaBN.Focus();
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000CA648 File Offset: 0x000C8848
		private void FindPatientId(string idBenhnhan)
		{
			this.LayThongTinBenhNhan(idBenhnhan);
			this.dtDieuTriNgoaiTruTu.Value = (this.dtDieuTriNgoaiTruDen.Value = DateTime.Now);
			try
			{
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.sDbnull(this.txtMaBN.Text));
				if (sqlQuery.GetRecordCount() > 0)
				{
					this.EmAction = action.Update;
					this.LayDuLieu();
					this.txtNgaySinh.Focus();
					this.cmdInBenhAn.Enabled = true;
				}
				else
				{
					this.EmAction = action.Insert;
					this.txtMaBenhAn.Clear();
					this.txtNgaySinh.Focus();
					this.cmdInBenhAn.Enabled = false;
					this.label94.Text = "- Bệnh nhân chưa có bệnh án: Ấn Lưu, hoặc nhập số bệnh án cũ và Lưu";
					this.label95.Text = "- Người Tạo:";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000CA768 File Offset: 0x000C8968
		private void SinhMaBenhAn()
		{
			if (this.EmAction == action.Insert)
			{
				QueryCommand queryCommand = KcbLuotkham.CreateQuery().BuildCommand();
				queryCommand.CommandType = CommandType.Text;
				queryCommand.CommandSql = "Select *  from Kcb_Luotkham where ma_luotkham ='" + this.txtMaLanKham.Text + "'";
				DataTable dataTable = DataService.GetDataSet(queryCommand).Tables[0];
				if (Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString().Trim(), "-1") == "-1" || Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString().Trim(), "-1") == "")
				{
					this.txtMaBenhAn.Text = THU_VIEN_CHUNG.SinhMaBenhAn(this.Loaibenhan);
				}
				else
				{
					this.txtMaBenhAn.Text = Utility.sDbnull(dataTable.Rows[0]["so_benh_an"].ToString());
				}
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000CA890 File Offset: 0x000C8A90
		private void LayDuLieu()
		{
			try
			{
				KcbBenhAn kcbBenhAn = new Select(new string[]
				{
					"*"
				}).From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text.Trim())).ExecuteSingle<KcbBenhAn>();
				if (kcbBenhAn != null)
				{
					string loaiBa = kcbBenhAn.LoaiBa;
					switch (loaiBa)
					{
					case "DTD":
						this.Text = "Bệnh án ĐáiTháo Đường";
						break;
					case "BAS":
						this.Text = "Bệnh án Basedow";
						break;
					case "RHM":
						this.Text = "Bệnh án Răng Hàm Mặt";
						break;
					case "TMH":
						this.Text = "Bệnh án Tai Mũi Họng";
						break;
					case "COP":
						this.Text = "Bệnh án Cop";
						break;
					case "VGB":
						this.Text = "Bệnh án Viêm Gan B";
						break;
					case "THA":
						this.Text = "Bệnh án Tăng huyết áp";
						break;
					}
					this.txtID_BA.Text = Utility.sDbnull(kcbBenhAn.Id, "");
					this.txtMaBenhAn.Text = Utility.sDbnull(kcbBenhAn.SoBenhAn, -1);
					this.txtMaBN.Text = Utility.sDbnull(kcbBenhAn.IdBnhan, "");
					this.txtNgaySinh.Text = Utility.sDbnull(kcbBenhAn.NgaySinh, "");
					this.txtThangSinh.Text = Utility.sDbnull(kcbBenhAn.ThangSinh, "");
					this.txtDanToc.Text = Utility.sDbnull(kcbBenhAn.DanToc, "");
					this.txtNoiLamViec.Text = Utility.sDbnull(kcbBenhAn.NoiLamviec, "");
					this.txtThongTinLienHe.Text = Utility.sDbnull(kcbBenhAn.ThongtinLhe, "");
					this.txtDienThoai.Text = Utility.sDbnull(kcbBenhAn.DthoaiLhe, "");
					this.txtChanDoanBanDau.Text = Utility.sDbnull(kcbBenhAn.CdoanGioithieu, "");
					this.chkYTe.Checked = (Utility.Int16Dbnull(kcbBenhAn.YTe) == 1);
					this.chkTuDen.Checked = (Utility.Int16Dbnull(kcbBenhAn.YTe) == 2);
					this.dtThoiDiemDkKham.Value = Convert.ToDateTime(kcbBenhAn.NgayKham);
					this.txtBAT_LDVV._Text = Utility.sDbnull(kcbBenhAn.BatLdvv);
					this.txtBAT_QTBL._Text = Utility.sDbnull(kcbBenhAn.BatBhQtbl);
					this.txtBAT_BT._Text = Utility.sDbnull(kcbBenhAn.BatHbBt);
					this.txtBAT_GD._Text = Utility.sDbnull(kcbBenhAn.BatHbGd);
					this.txtBAT_TT._Text = Utility.sDbnull(kcbBenhAn.BatKbTt);
					this.txtBAT_CBP._Text = Utility.sDbnull(kcbBenhAn.BatKbCbp);
					this.txtBAT_TTLQCLSC._Text = Utility.sDbnull(kcbBenhAn.BatKbKqcls);
					this.TXTKBChanDoanBD._Text = Utility.sDbnull(kcbBenhAn.BatKbCdbd);
					this.TXTKBDaXuLy._Text = Utility.sDbnull(kcbBenhAn.BatKbDxl);
					this.txtkbChanDoanRaVien.Text = Utility.sDbnull(kcbBenhAn.BatKbCdrv);
					this.txtMach.Text = Utility.sDbnull(kcbBenhAn.KcbMach, "");
					this.txtNhietDo.Text = Utility.sDbnull(kcbBenhAn.KcbNhietdo);
					this.txtHuyetApTu.Text = Utility.sDbnull(kcbBenhAn.KcbHuyetap1);
					this.txtHuyetApDen.Text = Utility.sDbnull(kcbBenhAn.KcbHuyetap2);
					this.txtNhipTho.Text = Utility.sDbnull(kcbBenhAn.KcbNhiptho);
					this.txtCanNang.Text = Utility.sDbnull(kcbBenhAn.KcbCannang);
					this.txtChieuCao.Text = Utility.sDbnull(kcbBenhAn.KcbChieucao);
					if (Utility.DoubletoDbnull(kcbBenhAn.KcbBmi) > 0.0)
					{
						this.txtBMI.Text = Utility.sDbnull(kcbBenhAn.KcbBmi);
					}
					this.dtDieuTriNgoaiTruTu.Value = Convert.ToDateTime(kcbBenhAn.KcbDtriTungay);
					this.dtDieuTriNgoaiTruDen.Value = Convert.ToDateTime(kcbBenhAn.KcbDtriDenngay);
					this.txtDoiTuong.Text = Utility.sDbnull(kcbBenhAn.DoiTuong);
					this.txtSoBaoHiemYte.Text = Utility.sDbnull(kcbBenhAn.SoBhyt);
					this.txtDiaChi.Text = Utility.sDbnull(kcbBenhAn.DiaChi);
					this.label94.Text = "Bệnh nhân đã có bệnh án";
					this.label95.Text = Utility.sDbnull(kcbBenhAn.NguoiTao);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi tìm kiếm thông tin BN:\\n" + ex.Message);
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000CAE2C File Offset: 0x000C902C
		private void PerformAction()
		{
			switch (this.EmAction)
			{
			case action.Insert:
				this.InsertPatient();
				break;
			case action.Update:
				this.UpdatePatient();
				break;
			case action.Delete:
				this.DeletePatient();
				break;
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x000CAE78 File Offset: 0x000C9078
		private void DeletePatient()
		{
			try
			{
				if (Utility.AcceptQuestion("Bạn có chắc chắn xóa BỆNH ÁN", "Thông Báo", true))
				{
					new Delete().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(this.Loaibenhan).Execute();
					new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(this.txtMaBN.Text.Trim(), -1)).Execute();
					this.ClearControl();
					this.FindPatientId(this._maBenhNhanText);
				}
				else
				{
					this.FindPatientId(this._maBenhNhanText);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000CAFA0 File Offset: 0x000C91A0
		private void UpdatePatient()
		{
			try
			{
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.InPhieuLog).IsEqualTo(Utility.Int16Dbnull(1)).And(KcbBenhAn.Columns.IdBnhan).IsEqualTo(Utility.Int32Dbnull(this._maBenhNhanText, -1));
				if (sqlQuery.GetRecordCount() > 0)
				{
					MessageBox.Show("Bệnh án đã được in, vui lòng mở khóa bệnh án để chỉnh sửa");
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).And(KcbBenhAn.Columns.IdBnhan).IsNotEqualTo(Utility.sDbnull(this.txtMaBN.Text, -1)).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(Utility.sDbnull(this.Loaibenhan));
					if (sqlQuery2.GetRecordCount() > 0)
					{
						MessageBox.Show("Mã bệnh đã được sử dụng, Kiểm tra lại?");
					}
					else
					{
						KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
						kcbBenhAn.Save();
						MessageBox.Show("Sửa thành công");
						if (this.chkDongSauKhiLuu.Checked)
						{
							base.Close();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000CB120 File Offset: 0x000C9320
		private void InsertPatient()
		{
			try
			{
				if (this._suaBenhAn)
				{
					if (string.IsNullOrEmpty(this.txtMaBenhAn.Text))
					{
						this.SinhMaBenhAn();
					}
				}
				else
				{
					this.SinhMaBenhAn();
				}
				SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.sDbnull(this.txtMaBenhAn.Text)).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(Utility.sDbnull(this.Loaibenhan));
				if (sqlQuery.GetRecordCount() > 0)
				{
					MessageBox.Show("Mã bệnh đã được sử dụng, Kiểm tra lại?");
				}
				else
				{
					KcbBenhAn kcbBenhAn = this.CreateBenhAnNgoaiTru();
					kcbBenhAn.IsNew = true;
					kcbBenhAn.Save();
					new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.SoBenhAn).EqualTo(string.Format("{0}-{1}", kcbBenhAn.LoaiBa, kcbBenhAn.SoBenhAn)).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(kcbBenhAn.MaLuotkham).And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(kcbBenhAn.IdBnhan).Execute();
					MessageBox.Show("Lưu Thành Công Thông Tin Bệnh Án");
					if (this.chkDongSauKhiLuu.Checked)
					{
						base.Close();
					}
					else
					{
						this.FindPatientId(this.txtMaBN.Text);
					}
				}
				this.txtMaBenhAn.Enabled = false;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000CB2D4 File Offset: 0x000C94D4
		private KcbBenhAn CreateBenhAnNgoaiTru()
		{
			KcbBenhAn kcbBenhAn = new KcbBenhAn();
			KcbBenhAn result;
			try
			{
				if (this.EmAction == action.Update)
				{
					kcbBenhAn.IsLoaded = true;
					kcbBenhAn.MarkOld();
					kcbBenhAn.Id = (long)Utility.Int32Dbnull(this.txtID_BA.Text, -1);
					kcbBenhAn.NgaySua = new DateTime?(globalVariables.SysDate);
					kcbBenhAn.NguoiSua = globalVariables.UserName;
				}
				if (this.EmAction == action.Insert)
				{
					kcbBenhAn.NguoiTao = globalVariables.UserName;
					kcbBenhAn.NgayTao = new DateTime?(globalVariables.SysDate);
				}
				kcbBenhAn.LoaiBa = this.Loaibenhan;
				kcbBenhAn.MaLuotkham = this.txtMaLanKham.Text;
				kcbBenhAn.SoBenhAn = Utility.sDbnull(this.txtMaBenhAn.Text);
				kcbBenhAn.IdBnhan = (long)Utility.Int32Dbnull(this.txtMaBN.Text);
				kcbBenhAn.NgaySinh = Utility.sDbnull(this.txtNgaySinh.Text);
				kcbBenhAn.ThangSinh = Utility.sDbnull(this.txtThangSinh.Text);
				kcbBenhAn.DanToc = Utility.sDbnull(this.txtDanToc.Text);
				kcbBenhAn.NoiLamviec = Utility.sDbnull(this.txtNoiLamViec.Text);
				kcbBenhAn.ThongtinLhe = Utility.sDbnull(this.txtThongTinLienHe.Text);
				kcbBenhAn.DthoaiLhe = Utility.sDbnull(this.txtDienThoai.Text);
				kcbBenhAn.CdoanGioithieu = Utility.sDbnull(this.txtChanDoanBanDau.Text);
				kcbBenhAn.NgayKham = new DateTime?(Convert.ToDateTime(this.dtThoiDiemDkKham.Value));
				if (this.chkYTe.Checked)
				{
					kcbBenhAn.YTe = new short?(1);
				}
				else if (this.chkTuDen.Checked)
				{
					kcbBenhAn.YTe = new short?(2);
				}
				else
				{
					kcbBenhAn.YTe = new short?(3);
				}
				kcbBenhAn.BatLdvv = Utility.sDbnull(this.txtBAT_LDVV.Text);
				kcbBenhAn.BatBhQtbl = Utility.sDbnull(this.txtBAT_QTBL.Text);
				kcbBenhAn.BatHbBt = Utility.sDbnull(this.txtBAT_BT.Text);
				kcbBenhAn.BatHbGd = Utility.sDbnull(this.txtBAT_GD.Text);
				kcbBenhAn.BatKbTt = Utility.sDbnull(this.txtBAT_TT.Text);
				kcbBenhAn.BatKbCbp = Utility.sDbnull(this.txtBAT_CBP.Text);
				kcbBenhAn.BatKbKqcls = Utility.sDbnull(this.txtBAT_TTLQCLSC.Text);
				kcbBenhAn.BatKbCdbd = Utility.sDbnull(this.TXTKBChanDoanBD.Text);
				kcbBenhAn.BatKbDxl = Utility.sDbnull(this.TXTKBDaXuLy.Text);
				kcbBenhAn.BatKbCdrv = Utility.sDbnull(this.txtkbChanDoanRaVien.Text);
				kcbBenhAn.KcbMach = Utility.sDbnull(this.txtMach.Text);
				kcbBenhAn.KcbNhietdo = Utility.sDbnull(this.txtNhietDo.Text);
				kcbBenhAn.KcbHuyetap1 = Utility.sDbnull(this.txtHuyetApTu.Text);
				kcbBenhAn.KcbHuyetap2 = Utility.sDbnull(this.txtHuyetApDen.Text);
				kcbBenhAn.KcbNhiptho = Utility.sDbnull(this.txtNhipTho.Text);
				kcbBenhAn.KcbCannang = Utility.sDbnull(this.txtCanNang.Text);
				kcbBenhAn.KcbChieucao = Utility.sDbnull(this.txtChieuCao.Text);
				kcbBenhAn.KcbBmi = Utility.sDbnull(this.txtBMI.Text);
				kcbBenhAn.TrangThai = new short?(0);
				kcbBenhAn.KcbDtriTungay = new DateTime?(Convert.ToDateTime(this.dtDieuTriNgoaiTruTu.Value));
				kcbBenhAn.KcbDtriDenngay = new DateTime?(Convert.ToDateTime(this.dtDieuTriNgoaiTruDen.Value));
				kcbBenhAn.DoiTuong = Utility.sDbnull(this.txtDoiTuong.Text);
				kcbBenhAn.SoBhyt = Utility.sDbnull(this.txtSoBaoHiemYte.Text);
				kcbBenhAn.DiaChi = Utility.sDbnull(this.txtDiaChi.Text);
				kcbBenhAn.NamSinh = new short?(Utility.Int16Dbnull(this.txtNamSinh.Text));
				kcbBenhAn.InPhieuLog = new short?(Utility.Int16Dbnull(0));
				kcbBenhAn.LoaiBenhAn = new short?(Utility.Int16Dbnull(3));
				result = kcbBenhAn;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.ToString());
				result = kcbBenhAn;
			}
			return result;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x000CB778 File Offset: 0x000C9978
		private void cmdSave_Click_1(object sender, EventArgs e)
		{
			try
			{
				if (this.KiemTraDuLieu())
				{
					this.PerformAction();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000CB7CC File Offset: 0x000C99CC
		private bool KiemTraDuLieu()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMaBN.Text))
			{
				Utility.ShowMsg("Chưa chọn bệnh nhân ", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMaBN.Focus();
				result = false;
			}
			else if (this.txtMaBN.Text != this._maBenhNhanText)
			{
				Utility.ShowMsg("Mã bệnh nhân đã bị thay đổi:Chọn lại Bệnh Nhân", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMaBN.Focus();
				result = false;
			}
			else
			{
				if (this._suaBenhAn)
				{
					if (this.txtMaBenhAn.Text != "")
					{
						if (globalVariables.SO_BENH_AN == -1)
						{
							return true;
						}
						if (Utility.Int32Dbnull(this.txtMaBenhAn.Text) < globalVariables.SO_BENH_AN)
						{
							Utility.ShowMsg("Số Bệnh án phải nhỏ hơn " + globalVariables.SO_BENH_AN, "Thông báo", MessageBoxIcon.Exclamation);
							this.txtMaBenhAn.Focus();
							this.txtMaBenhAn.SelectAll();
							return false;
						}
						SqlQuery sqlQuery = new Select().From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(this.txtMaBenhAn.Text).And(KcbBenhAn.Columns.LoaiBa).IsEqualTo(this.Loaibenhan);
						if (sqlQuery.GetRecordCount() > 0)
						{
							Utility.ShowMsg("Số Bệnh án đã được dùng cho bệnh nhân khác ", "Thông báo", MessageBoxIcon.Exclamation);
							return false;
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000CB96C File Offset: 0x000C9B6C
		private void cmdInBenhAn_Click_1(object sender, EventArgs e)
		{
			DataTable dataTable = SPs.KcbThamkhamLaythongtinBenhanNgoaitru(this.txtMaBN.Text).GetDataSet().Tables[0];
			THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_benh_an_thuong");
			string text = "thamkham_benh_an_thuong";
			string loaibenhan = this.Loaibenhan;
			switch (loaibenhan)
			{
			case "VGB":
				text = "thamkham_benh_an_thuong";
				break;
			case "DTD":
				text = "thamkham_benh_an_thuong";
				break;
			case "THA":
				text = "thamkham_benh_an_thuong";
				break;
			case "BAS":
				text = "thamkham_benh_an_thuong";
				break;
			case "COP":
				text = "thamkham_benh_an_thuong";
				break;
			case "TMH":
				text = "thamkham_benhan_taimuihong";
				break;
			case "RHM":
				text = "thamkham_benhan_rhm";
				break;
			}
			string text2 = "";
			string path = "";
			ReportDocument report = Utility.GetReport(text, ref text2, ref path);
			if (report != null)
			{
				try
				{
					frmPrintPreview frmPrintPreview = new frmPrintPreview("BỆNH ÁN: " + text2, report, true, true);
					report.SetDataSource(dataTable);
					frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
					frmPrintPreview.mv_sReportCode = text;
					Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
					Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
					Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
					Utility.SetParameterValue(report, "Phone", globalVariables.Branch_Phone);
					Utility.SetParameterValue(report, "sTitleReport", text2);
					Utility.SetParameterValue(report, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
					Utility.SetParameterValue(report, "txtTrinhky", Utility.getTrinhky(frmPrintPreview.mv_sReportFileName, Convert.ToDateTime(dataTable.Rows[0]["ngay_tiepdon"].ToString())));
					frmPrintPreview.crptViewer.ReportSource = report;
					frmPrintPreview.ShowDialog();
					KcbBenhAn kcbBenhAn = new KcbBenhAn
					{
						IsLoaded = true
					};
					kcbBenhAn.MarkOld();
					kcbBenhAn.Id = (long)Utility.Int32Dbnull(this.txtID_BA.Text, -1);
					kcbBenhAn.NgayIn = new DateTime?(globalVariables.SysDate);
					kcbBenhAn.NguoiIn = globalVariables.UserName;
					kcbBenhAn.Save();
				}
				catch (Exception ex)
				{
					Utility.ShowMsg("Lỗi:" + ex.Message);
				}
				finally
				{
					Utility.FreeMemory(report);
				}
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000CBC74 File Offset: 0x000C9E74
		private void txtMaBenhAn_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
			else
			{
				this._suaBenhAn = true;
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000CBCB8 File Offset: 0x000C9EB8
		private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
		{
			this.ClearControl();
			if (e.KeyCode == Keys.Return && this.txtMaLanKham.Text.Trim() != "")
			{
				KcbChandoanKetluan kcbChandoanKetluan = new Select(new string[]
				{
					"*"
				}).From(KcbChandoanKetluan.Schema).Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(Utility.Int32Dbnull(this.txtMaLanKham.Text.Trim())).ExecuteSingle<KcbChandoanKetluan>();
				if (kcbChandoanKetluan != null)
				{
					this.txtMaBN.Text = Utility.sDbnull(kcbChandoanKetluan.IdBenhnhan, "");
					this._maBenhNhanText = this.txtMaBN.Text;
					this.FindPatientId(this.txtMaBN.Text.Trim());
					this._suaBenhAn = false;
				}
				else
				{
					MessageBox.Show("Mã lần khám không tồn tại,Kiểm tra lại ");
					this.txtMaLanKham.Focus();
				}
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000CBDC4 File Offset: 0x000C9FC4
		private void txtMaLanKham_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000CBDFC File Offset: 0x000C9FFC
		private void txtMaBN_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x000CBE34 File Offset: 0x000CA034
		private void txtNgaySinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x000CBE6C File Offset: 0x000CA06C
		private void txtThangSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000CBEA4 File Offset: 0x000CA0A4
		private void txtNamSinh_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x000CBEDC File Offset: 0x000CA0DC
		private void txtNgaySinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtNgaySinh.Text))
			{
				if (this.txtNgaySinh.Text.Length > 2)
				{
					Utility.ShowMsg("Ngày sinh phải nhỏ hơn 2 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtNgaySinh.Focus();
					this.txtNgaySinh.SelectAll();
				}
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000CBF48 File Offset: 0x000CA148
		private void txtThangSinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtThangSinh.Text))
			{
				if (this.txtThangSinh.Text.Length > 2)
				{
					Utility.ShowMsg("Tháng phải nhỏ hơn 2 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtThangSinh.Focus();
					this.txtThangSinh.SelectAll();
				}
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000CBFB4 File Offset: 0x000CA1B4
		private void txtNamSinh_Leave(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtNamSinh.Text))
			{
				if (this.txtNamSinh.Text.Length > 4 || this.txtNamSinh.Text.Length < 4)
				{
					Utility.ShowMsg("Năm sinh phải là 4 số", "Thông báo", MessageBoxIcon.Exclamation);
					this.txtNamSinh.Focus();
					this.txtNamSinh.SelectAll();
				}
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000CC038 File Offset: 0x000CA238
		private void AutoDongFrom()
		{
			try
			{
				this.Try2CreateFolder();
				this._allowTextChanged = false;
				using (StreamReader streamReader = new StreamReader(this._strBenhAn))
				{
					string text = streamReader.ReadLine();
					if (text != null)
					{
						this.chkDongSauKhiLuu.Checked = (text.Trim() == "1");
					}
					streamReader.BaseStream.Flush();
					streamReader.Close();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
			finally
			{
				this._allowTextChanged = true;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000CC108 File Offset: 0x000CA308
		private void Try2CreateFolder()
		{
			if (this._strBenhAn != null && !Directory.Exists(Path.GetDirectoryName(this._strBenhAn)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(this._strBenhAn));
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x000CC148 File Offset: 0x000CA348
		private void chkInSauKhiLuu_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this._allowTextChanged)
				{
					using (StreamWriter streamWriter = new StreamWriter(this._strBenhAn))
					{
						streamWriter.WriteLine(this.chkDongSauKhiLuu.Checked ? "1" : "0");
						streamWriter.Flush();
						streamWriter.Close();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x000CC1F0 File Offset: 0x000CA3F0
		private void txtMaBenhAn_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000CC1F4 File Offset: 0x000CA3F4
		private void txtMaBenhAn_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtMaBenhAn.Text.Trim() != "")
			{
				KcbBenhAn kcbBenhAn = new Select(new string[]
				{
					"*"
				}).From(KcbBenhAn.Schema).Where(KcbBenhAn.Columns.SoBenhAn).IsEqualTo(Utility.Int32Dbnull(this.txtMaBenhAn.Text.Trim())).ExecuteSingle<KcbBenhAn>();
				if (kcbBenhAn != null)
				{
					this.txtMaBN.Text = Utility.sDbnull(kcbBenhAn.IdBnhan, "");
					this._maBenhNhanText = this.txtMaBN.Text;
					this.FindPatientId(this.txtMaBN.Text.Trim());
					this._suaBenhAn = false;
				}
				else
				{
					MessageBox.Show("Không Tồn Số Bệnh Án Vừa Nhập ");
					this.txtMaBenhAn.Focus();
				}
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000CC2F9 File Offset: 0x000CA4F9
		private void cmdDelete_Click(object sender, EventArgs e)
		{
			this.EmAction = action.Delete;
			this.PerformAction();
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000CC30C File Offset: 0x000CA50C
		private void ClearControl()
		{
			this.txtNgaySinh.Clear();
			this.txtThangSinh.Clear();
			this.txtDienThoai.Clear();
			this.txtDanToc.Clear();
			this.txtMaLanKham.Clear();
			this.txtThongTinLienHe.Clear();
			this.txtChanDoanBanDau.Clear();
			this.txtNoiLamViec.Clear();
			foreach (object obj in this.KHAMBENH.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
			foreach (object obj2 in this.LDVV.Controls)
			{
				Control control = (Control)obj2;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
			foreach (object obj3 in this.HOIBENH.Controls)
			{
				Control control = (Control)obj3;
				if (control is EditBox)
				{
					EditBox editBox = new EditBox();
					editBox = (EditBox)control;
					editBox.Clear();
				}
				if (control is CalendarCombo)
				{
					CalendarCombo calendarCombo = new CalendarCombo();
					calendarCombo = (CalendarCombo)control;
					calendarCombo.NullValue = true;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is MaskedEditBox)
				{
					MaskedEditBox maskedEditBox = new MaskedEditBox();
					maskedEditBox = (MaskedEditBox)control;
					maskedEditBox.Clear();
				}
				if (control is RichTextBox)
				{
					RichTextBox richTextBox = new RichTextBox();
					richTextBox = (RichTextBox)control;
					richTextBox.Clear();
				}
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000CC728 File Offset: 0x000CA928
		private void Frm_BenhAnThuong_Load_1(object sender, EventArgs e)
		{
			try
			{
				this.GetDanhMucChung();
				if (this.txtMaBN.Text.Trim() == "")
				{
					this.txtMaBN.SelectAll();
					this.txtMaBN.Focus();
				}
				else
				{
					this._maBenhNhanText = this.txtMaBN.Text;
					this.LayThongTinBenhNhan(this.txtMaBN.Text);
					this.dtDieuTriNgoaiTruTu.Value = (this.dtDieuTriNgoaiTruDen.Value = globalVariables.SysDate);
					if (this.EmAction == action.Insert)
					{
						this.SinhMaBenhAn();
						this.cmdInBenhAn.Enabled = false;
						this.txtNgaySinh.Focus();
					}
					if (this.EmAction == action.Update)
					{
						this.LayDuLieu();
						this.cmdInBenhAn.Enabled = true;
						this.txtNgaySinh.Focus();
						this.txtMaBenhAn.Enabled = false;
					}
					this.chkDongSauKhiLuu.Checked = true;
					this.AutoDongFrom();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000CC884 File Offset: 0x000CAA84
		private void Frm_BenhAnThuong_KeyDown_1(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdInBenhAn.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			if (e.KeyCode == Keys.F1)
			{
				this.txtMaBN.SelectAll();
				this.txtMaBN.Focus();
			}
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000CC938 File Offset: 0x000CAB38
		private void txtCanNang_TextChanged(object sender, EventArgs e)
		{
			this.txtBMI.Text = string.Format("{0:0.00}", Convert.ToDouble(Utility.DoubletoDbnull(this.txtCanNang.Text, 0)) / (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieuCao.Text, 100)) / 100.0 * (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieuCao.Text, 100)) / 100.0)));
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x000CC9CC File Offset: 0x000CABCC
		private void txtChieuCao_TextChanged(object sender, EventArgs e)
		{
			this.txtBMI.Text = string.Format("{0:0.00}", Convert.ToDouble(Utility.DoubletoDbnull(this.txtCanNang.Text, 0)) / (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieuCao.Text, 100)) / 100.0 * (Convert.ToDouble(Utility.DoubletoDbnull(this.txtChieuCao.Text, 100)) / 100.0)));
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x000CCA60 File Offset: 0x000CAC60
		private void txtCanNang_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (Regex.IsMatch(e.KeyChar.ToString(CultureInfo.InvariantCulture), "[^0-9^+^\\-^\\/^\\*^\\(^\\)]"))
			{
				e.Handled = true;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000CCA9C File Offset: 0x000CAC9C
		private void txtChieuCao_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (Regex.IsMatch(e.KeyChar.ToString(CultureInfo.InvariantCulture), "[^0-9^+^\\-^\\/^\\*^\\(^\\)]"))
			{
				e.Handled = true;
			}
		}

		// Token: 0x04000A8A RID: 2698
		private readonly string _strBenhAn = Application.StartupPath + "\\CAUHINH\\BAn_NTru_DongSauLuu.txt";

		// Token: 0x04000A8B RID: 2699
		private bool _allowTextChanged;

		// Token: 0x04000A8C RID: 2700
		private string _maBenhNhanText = "";

		// Token: 0x04000A8D RID: 2701
		private bool _suaBenhAn;

		// Token: 0x04000A8E RID: 2702
		public action EmAction = action.Insert;

		// Token: 0x04000A8F RID: 2703
		public string Loaibenhan = "";
	}
}
