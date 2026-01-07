using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x02000063 RID: 99
	public partial class FrmPhauThuatThuThuat : Form
	{
		// Token: 0x0600069F RID: 1695 RVA: 0x000ED854 File Offset: 0x000EBA54
		public FrmPhauThuatThuThuat(long idChitietchidinh)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._idChitietChidinh = idChitietchidinh;
			this.txt_chandoan_truoc._OnShowData += this.txt_chandoan_truoc__OnShowData;
			this.txt_chandoan_truoc._OnSaveAs += this.txt_chandoan_truoc__OnSaveAs;
			this.txt_chandoan_sau._OnShowData += this.txt_chandoan_sau__OnShowData;
			this.txt_chandoan_sau._OnSaveAs += this.txt_chandoan_sau__OnSaveAs;
			this.txt_pptt._OnShowData += this.txt_pptt__OnShowData;
			this.txt_pptt._OnSaveAs += this.txt_pptt__OnSaveAs;
			this.txt_loaipt._OnShowData += this.txt_loaipt__OnShowData;
			this.txt_loaipt._OnSaveAs += this.txt_loaipt__OnSaveAs;
			this.txt_ppvocam._OnShowData += this.txt_ppvocam__OnShowData;
			this.txt_ppvocam._OnSaveAs += this.txt_ppvocam__OnSaveAs;
			this.txt_ptvien._OnShowData += this.txt_ptvien__OnShowData;
			this.txt_ptvien._OnSaveAs += this.txt_ptvien__OnSaveAs;
			this.txt_bacsy_gayme._OnShowData += this.txt_bacsy_gayme__OnShowData;
			this.txt_bacsy_gayme._OnSaveAs += this.txt_bacsy_gayme__OnSaveAs;
			this.txt_ytaphu._OnShowData += this.txt_ytaphu__OnShowData;
			this.txt_ytaphu._OnSaveAs += this.txt_ytaphu__OnSaveAs;
			this.txt_luocdo_danluu._OnShowData += this.txt_luocdo_danluu__OnShowData;
			this.txt_luocdo_danluu._OnSaveAs += this.txt_luocdo_danluu__OnSaveAs;
			this.txt_luocdo_bac._OnShowData += this.txt_luocdo_bac__OnShowData;
			this.txt_luocdo_bac._OnSaveAs += this.txt_luocdo_bac__OnSaveAs;
			this.txt_luocdo_khac._OnShowData += this.txt_luocdo_khac__OnShowData;
			this.txt_luocdo_khac._OnSaveAs += this.txt_luocdo_khac__OnSaveAs;
			this.dtpCreatedDate.Value = (this.dtpngaycatchi.Value = (this.dtpngayrut.Value = globalVariables.SysDate));
			this.txtid.Visible = globalVariables.IsAdmin;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x000EDAEC File Offset: 0x000EBCEC
		private void txt_luocdo_khac__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_khac.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_luocdo_khac.myCode;
				this.txt_luocdo_khac.Init();
				this.txt_luocdo_khac.SetCode(myCode);
				this.txt_luocdo_khac.Focus();
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x000EDB50 File Offset: 0x000EBD50
		private void txt_luocdo_khac__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_luocdo_khac.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_khac.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_luocdo_khac.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_luocdo_khac.myCode;
					this.txt_luocdo_khac.Init();
					this.txt_luocdo_khac.SetCode(myCode);
					this.txt_luocdo_khac.Focus();
				}
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x000EDBEC File Offset: 0x000EBDEC
		private void txt_luocdo_bac__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_bac.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_luocdo_bac.myCode;
				this.txt_luocdo_bac.Init();
				this.txt_luocdo_bac.SetCode(myCode);
				this.txt_luocdo_bac.Focus();
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000EDC50 File Offset: 0x000EBE50
		private void txt_luocdo_bac__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_luocdo_bac.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_bac.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_luocdo_bac.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_luocdo_bac.myCode;
					this.txt_luocdo_bac.Init();
					this.txt_luocdo_bac.SetCode(myCode);
					this.txt_luocdo_bac.Focus();
				}
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000EDCEC File Offset: 0x000EBEEC
		private void txt_luocdo_danluu__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_danluu.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_luocdo_danluu.myCode;
				this.txt_luocdo_danluu.Init();
				this.txt_luocdo_danluu.SetCode(myCode);
				this.txt_luocdo_danluu.Focus();
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x000EDD50 File Offset: 0x000EBF50
		private void txt_luocdo_danluu__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_luocdo_danluu.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_luocdo_danluu.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_luocdo_danluu.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_luocdo_danluu.myCode;
					this.txt_luocdo_danluu.Init();
					this.txt_luocdo_danluu.SetCode(myCode);
					this.txt_luocdo_danluu.Focus();
				}
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000EDDEC File Offset: 0x000EBFEC
		private void txt_ytaphu__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ytaphu.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_ytaphu.myCode;
				this.txt_ytaphu.Init();
				this.txt_ytaphu.SetCode(myCode);
				this.txt_ytaphu.Focus();
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000EDE50 File Offset: 0x000EC050
		private void txt_ytaphu__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_ytaphu.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ytaphu.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_ytaphu.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_ytaphu.myCode;
					this.txt_ytaphu.Init();
					this.txt_ytaphu.SetCode(myCode);
					this.txt_ytaphu.Focus();
				}
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000EDEEC File Offset: 0x000EC0EC
		private void txt_bacsy_gayme__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_bacsy_gayme.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_bacsy_gayme.myCode;
				this.txt_bacsy_gayme.Init();
				this.txt_bacsy_gayme.SetCode(myCode);
				this.txt_bacsy_gayme.Focus();
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000EDF50 File Offset: 0x000EC150
		private void txt_bacsy_gayme__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_bacsy_gayme.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_bacsy_gayme.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_bacsy_gayme.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_bacsy_gayme.myCode;
					this.txt_bacsy_gayme.Init();
					this.txt_bacsy_gayme.SetCode(myCode);
					this.txt_bacsy_gayme.Focus();
				}
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x000EDFEC File Offset: 0x000EC1EC
		private void txt_ptvien__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ptvien.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_ptvien.myCode;
				this.txt_ptvien.Init();
				this.txt_ptvien.SetCode(myCode);
				this.txt_ptvien.Focus();
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x000EE050 File Offset: 0x000EC250
		private void txt_ptvien__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_ptvien.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ptvien.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_ptvien.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_ptvien.myCode;
					this.txt_ptvien.Init();
					this.txt_ptvien.SetCode(myCode);
					this.txt_ptvien.Focus();
				}
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000EE0EC File Offset: 0x000EC2EC
		private void txt_ppvocam__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ppvocam.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_ppvocam.myCode;
				this.txt_ppvocam.Init();
				this.txt_ppvocam.SetCode(myCode);
				this.txt_ppvocam.Focus();
			}
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000EE150 File Offset: 0x000EC350
		private void txt_ppvocam__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_ppvocam.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_ppvocam.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_ppvocam.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_ppvocam.myCode;
					this.txt_ppvocam.Init();
					this.txt_ppvocam.SetCode(myCode);
					this.txt_ppvocam.Focus();
				}
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x000EE1EC File Offset: 0x000EC3EC
		private void txt_loaipt__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_loaipt.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_loaipt.myCode;
				this.txt_loaipt.Init();
				this.txt_loaipt.SetCode(myCode);
				this.txt_loaipt.Focus();
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000EE250 File Offset: 0x000EC450
		private void txt_loaipt__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_loaipt.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_loaipt.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_loaipt.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_loaipt.myCode;
					this.txt_loaipt.Init();
					this.txt_loaipt.SetCode(myCode);
					this.txt_loaipt.Focus();
				}
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x000EE2EC File Offset: 0x000EC4EC
		private void txt_pptt__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_pptt.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_pptt.myCode;
				this.txt_pptt.Init();
				this.txt_pptt.SetCode(myCode);
				this.txt_pptt.Focus();
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000EE350 File Offset: 0x000EC550
		private void txt_pptt__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_pptt.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_pptt.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_pptt.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_pptt.myCode;
					this.txt_pptt.Init();
					this.txt_pptt.SetCode(myCode);
					this.txt_pptt.Focus();
				}
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000EE3EC File Offset: 0x000EC5EC
		private void txt_chandoan_truoc__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_chandoan_truoc.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_chandoan_truoc.myCode;
				this.txt_chandoan_truoc.Init();
				this.txt_chandoan_truoc.SetCode(myCode);
				this.txt_chandoan_truoc.Focus();
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x000EE450 File Offset: 0x000EC650
		private void txt_chandoan_truoc__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_chandoan_truoc.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_chandoan_truoc.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_chandoan_truoc.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_chandoan_truoc.myCode;
					this.txt_chandoan_truoc.Init();
					this.txt_chandoan_truoc.SetCode(myCode);
					this.txt_chandoan_truoc.Focus();
				}
			}
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x000EE4EC File Offset: 0x000EC6EC
		private void txt_chandoan_sau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_chandoan_sau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txt_chandoan_sau.myCode;
				this.txt_chandoan_sau.Init();
				this.txt_chandoan_sau.SetCode(myCode);
				this.txt_chandoan_sau.Focus();
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x000EE550 File Offset: 0x000EC750
		private void txt_chandoan_sau__OnSaveAs()
		{
			if (!(Utility.DoTrim(this.txt_chandoan_sau.Text) == ""))
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txt_chandoan_sau.LOAI_DANHMUC);
				dmuc_DCHUNG.SetStatus(true, this.txt_chandoan_sau.Text);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = this.txt_chandoan_sau.myCode;
					this.txt_chandoan_sau.Init();
					this.txt_chandoan_sau.SetCode(myCode);
					this.txt_chandoan_sau.Focus();
				}
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x000EE5EC File Offset: 0x000EC7EC
		private void ClearControl()
		{
			this.txt_chandoan_sau.Clear();
			this.txt_chandoan_truoc.Clear();
			this.txt_pptt.Clear();
			this.txt_loaipt.Clear();
			this.txt_ppvocam.Clear();
			this.txt_ptvien.Clear();
			this.txt_bacsy_gayme.Clear();
			this.txtbacsythuchien.SetId(-1);
			this.txt_ytaphu.Clear();
			this.txt_luocdo_bac.Clear();
			this.txt_luocdo_danluu.Clear();
			this.txt_luocdo_khac.Clear();
			this.txtid.Clear();
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000EE69C File Offset: 0x000EC89C
		private void LoadThongTin()
		{
			try
			{
				if (Utility.Int64Dbnull(this._idChitietChidinh) >= 0L)
				{
					this._dtPhieuPttt = new DataTable();
					this._dtPhieuPttt = SPs.KcbLaythongtinPhieuPtt(new long?(this._idChitietChidinh)).GetDataSet().Tables[0];
					if (this._dtPhieuPttt.Rows.Count > 0)
					{
						foreach (object obj in this._dtPhieuPttt.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.txtid.Text = dataRow[KcbPhieuPttt.Columns.Id].ToString();
							this.txtHovaTen.Text = dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan].ToString();
							this.txtNamSinh.Text = dataRow[KcbDanhsachBenhnhan.Columns.NamSinh].ToString();
							this.txtGioiTinh.Text = dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh].ToString();
							this.txtDoituong.Text = dataRow["ten_doituong"].ToString();
							this.txtDichvu.Text = dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt].ToString();
							this.dtpCreatedDate.Value = Convert.ToDateTime(dataRow[KcbPhieuPttt.Columns.NgayPhauthuat]);
							this.dtpngaycatchi.Value = Convert.ToDateTime(dataRow[KcbPhieuPttt.Columns.LuocdoNgaycatchi]);
							this.dtpngayrut.Value = Convert.ToDateTime(dataRow[KcbPhieuPttt.Columns.LuocdoNgayrut]);
							this.txt_chandoan_truoc.Text = dataRow[KcbPhieuPttt.Columns.ChandoanTruocpt].ToString();
							this.txt_chandoan_sau.Text = dataRow[KcbPhieuPttt.Columns.ChandoanSaupt].ToString();
							this.txt_pptt.Text = dataRow[KcbPhieuPttt.Columns.PhuongphapPt].ToString();
							this.txt_loaipt.Text = dataRow[KcbPhieuPttt.Columns.LoaiPt].ToString();
							this.txt_ppvocam.Text = dataRow[KcbPhieuPttt.Columns.PpVocam].ToString();
							this.txtbacsythuchien.SetId(dataRow[KcbPhieuPttt.Columns.BacsyPt]);
							this.txt_ptvien.Text = dataRow[KcbPhieuPttt.Columns.Yta1].ToString();
							this.txt_bacsy_gayme.Text = dataRow[KcbPhieuPttt.Columns.BacsyGayme].ToString();
							this.txt_ytaphu.Text = dataRow[KcbPhieuPttt.Columns.Yta2].ToString();
							this.txt_luocdo_danluu.Text = dataRow[KcbPhieuPttt.Columns.LuocdoDanluu].ToString();
							this.txt_luocdo_bac.Text = dataRow[KcbPhieuPttt.Columns.LuocdoBac].ToString();
							this.txt_luocdo_khac.Text = dataRow[KcbPhieuPttt.Columns.LuocdoKhac].ToString();
						}
					}
					else
					{
						this._dtPhieuPttt = SPs.KcbLaythongtinChitietChidinh(new long?(this._idChitietChidinh)).GetDataSet().Tables[0];
						if (this._dtPhieuPttt.Rows.Count > 0)
						{
							foreach (object obj2 in this._dtPhieuPttt.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								this.txtHovaTen.Text = dataRow[KcbDanhsachBenhnhan.Columns.TenBenhnhan].ToString();
								this.txtNamSinh.Text = dataRow[KcbDanhsachBenhnhan.Columns.NamSinh].ToString();
								this.txtGioiTinh.Text = dataRow[KcbDanhsachBenhnhan.Columns.GioiTinh].ToString();
								this.txtDoituong.Text = dataRow["ten_doituong"].ToString();
								this.txtDichvu.Text = dataRow[DmucDichvuclsChitiet.Columns.TenChitietdichvuBhyt].ToString();
								this.txtidchitietdichvu.Text = dataRow[DmucDichvuclsChitiet.Columns.IdChitietdichvu].ToString();
								this.txtmalankham.Text = dataRow[KcbLuotkham.Columns.MaLuotkham].ToString();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsgBox("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000EEB7C File Offset: 0x000ECD7C
		private KcbPhieuPttt CreatKcbPhieuPttt()
		{
			KcbPhieuPttt kcbPhieuPttt = new KcbPhieuPttt();
			if (Utility.Int64Dbnull(this.txtid.Text) > 0L)
			{
				this.m_enAct = action.Update;
				kcbPhieuPttt = ReadOnlyRecord<KcbPhieuPttt>.FetchByID(Utility.Int64Dbnull(this.txtid.Text));
				kcbPhieuPttt.Id = Utility.Int64Dbnull(this.txtid.Text);
				kcbPhieuPttt.Ngaysua = new DateTime?(globalVariables.SysDate);
				kcbPhieuPttt.Nguoisua = globalVariables.UserName;
			}
			else
			{
				this.m_enAct = action.Insert;
				kcbPhieuPttt.Id = -1L;
				kcbPhieuPttt.Ngaytao = new DateTime?(globalVariables.SysDate);
				kcbPhieuPttt.Nguoitao = globalVariables.UserName;
				kcbPhieuPttt.IpMaytao = globalVariables.gv_strIPAddress;
			}
			kcbPhieuPttt.IdChidinhChitiet = this._idChitietChidinh;
			kcbPhieuPttt.IdChitietDichvu = (long)Utility.Int32Dbnull(this.txtidchitietdichvu.Text);
			kcbPhieuPttt.MaLuotkham = this.txtmalankham.Text.Trim();
			kcbPhieuPttt.NgayPhauthuat = new DateTime?(this.dtpCreatedDate.Value);
			kcbPhieuPttt.ChandoanTruocpt = this.txt_chandoan_truoc.Text;
			kcbPhieuPttt.ChandoanSaupt = this.txt_chandoan_sau.Text;
			kcbPhieuPttt.PhuongphapPt = this.txt_pptt.Text;
			kcbPhieuPttt.PpVocam = this.txt_ppvocam.Text;
			kcbPhieuPttt.LoaiPt = this.txt_loaipt.Text;
			kcbPhieuPttt.BacsyPt = Utility.sDbnull(this.txtbacsythuchien.MyID);
			kcbPhieuPttt.Yta1 = Utility.sDbnull(this.txt_ptvien.Text);
			kcbPhieuPttt.BacsyGayme = Utility.sDbnull(this.txt_bacsy_gayme.Text);
			kcbPhieuPttt.Yta2 = Utility.sDbnull(this.txt_ytaphu.Text);
			kcbPhieuPttt.Yta3 = "";
			kcbPhieuPttt.Yta4 = "";
			kcbPhieuPttt.LuocdoDanluu = this.txt_luocdo_danluu.Text;
			kcbPhieuPttt.LuocdoBac = this.txt_luocdo_bac.Text;
			kcbPhieuPttt.LuocdoKhac = this.txt_luocdo_khac.Text;
			kcbPhieuPttt.LuocdoNgaycatchi = new DateTime?(this.dtpngaycatchi.Value);
			kcbPhieuPttt.LuocdoNgayrut = new DateTime?(this.dtpngayrut.Value);
			return kcbPhieuPttt;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x000EEDC8 File Offset: 0x000ECFC8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.objKcbPhieuPttt = this.CreatKcbPhieuPttt();
				switch (this.m_enAct)
				{
				case action.Insert:
				{
					StoredProcedure storedProcedure = SPs.KcbPhieuPtttInsert(new long?(this.objKcbPhieuPttt.Id), new long?(this.objKcbPhieuPttt.IdChidinhChitiet), new long?(this.objKcbPhieuPttt.IdChitietDichvu), this.objKcbPhieuPttt.MaLuotkham, this.objKcbPhieuPttt.NgayPhauthuat, this.objKcbPhieuPttt.ChandoanTruocpt, this.objKcbPhieuPttt.ChandoanSaupt, this.objKcbPhieuPttt.PhuongphapPt, this.objKcbPhieuPttt.LoaiPt, this.objKcbPhieuPttt.PpVocam, this.objKcbPhieuPttt.BacsyPt, this.objKcbPhieuPttt.Yta1, this.objKcbPhieuPttt.Yta2, this.objKcbPhieuPttt.Yta3, this.objKcbPhieuPttt.Yta4, this.objKcbPhieuPttt.BacsyGayme, this.objKcbPhieuPttt.LuocdoDanluu, this.objKcbPhieuPttt.LuocdoBac, this.objKcbPhieuPttt.LuocdoNgayrut, this.objKcbPhieuPttt.LuocdoNgaycatchi, this.objKcbPhieuPttt.LuocdoKhac, this.objKcbPhieuPttt.Ngaytao, this.objKcbPhieuPttt.Nguoitao, this.objKcbPhieuPttt.IpMaytao, this.objKcbPhieuPttt.Nguoisua, this.objKcbPhieuPttt.Ngaysua);
					storedProcedure.Execute();
					this.txtid.Text = Utility.sDbnull(storedProcedure.OutputValues[0]);
					break;
				}
				case action.Update:
				{
					StoredProcedure storedProcedure2 = SPs.KcbPhieuPtttUpdate(new long?(this.objKcbPhieuPttt.Id), new long?(this.objKcbPhieuPttt.IdChidinhChitiet), new long?(this.objKcbPhieuPttt.IdChitietDichvu), this.objKcbPhieuPttt.MaLuotkham, this.objKcbPhieuPttt.NgayPhauthuat, this.objKcbPhieuPttt.ChandoanTruocpt, this.objKcbPhieuPttt.ChandoanSaupt, this.objKcbPhieuPttt.PhuongphapPt, this.objKcbPhieuPttt.LoaiPt, this.objKcbPhieuPttt.PpVocam, this.objKcbPhieuPttt.BacsyPt, this.objKcbPhieuPttt.Yta1, this.objKcbPhieuPttt.Yta2, this.objKcbPhieuPttt.Yta3, this.objKcbPhieuPttt.Yta4, this.objKcbPhieuPttt.BacsyGayme, this.objKcbPhieuPttt.LuocdoDanluu, this.objKcbPhieuPttt.LuocdoBac, this.objKcbPhieuPttt.LuocdoNgayrut, this.objKcbPhieuPttt.LuocdoNgaycatchi, this.objKcbPhieuPttt.LuocdoKhac, this.objKcbPhieuPttt.Ngaytao, this.objKcbPhieuPttt.Nguoitao, this.objKcbPhieuPttt.IpMaytao, this.objKcbPhieuPttt.Nguoisua, this.objKcbPhieuPttt.Ngaysua);
					storedProcedure2.Execute();
					break;
				}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000EF0D0 File Offset: 0x000ED2D0
		private void LoadBacsythuchien()
		{
			this.txtbacsythuchien.Init(globalVariables.gv_dtDmucNhanvien, new List<string>
			{
				DmucNhanvien.Columns.IdNhanvien,
				DmucNhanvien.Columns.MaNhanvien,
				DmucNhanvien.Columns.TenNhanvien
			});
			if (globalVariables.gv_intIDNhanvien <= 0)
			{
				this.txtbacsythuchien.SetId(-1);
			}
			else
			{
				this.txtbacsythuchien.SetId(globalVariables.gv_intIDNhanvien);
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000EF154 File Offset: 0x000ED354
		private void FrmPhauThuatThuThuat_Load(object sender, EventArgs e)
		{
			this.txt_chandoan_truoc.Init();
			this.txt_chandoan_sau.Init();
			this.txt_pptt.Init();
			this.txt_loaipt.Init();
			this.txt_ppvocam.Init();
			this.txt_luocdo_danluu.Init();
			this.txt_luocdo_bac.Init();
			this.txt_luocdo_khac.Init();
			this.txt_ytaphu.Init();
			this.txt_bacsy_gayme.Init();
			this.txt_ptvien.Init();
			this.LoadBacsythuchien();
			this.LoadThongTin();
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000EF1F4 File Offset: 0x000ED3F4
		private void cmdThemMoi_Click(object sender, EventArgs e)
		{
			this.ClearControl();
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x000EF1FE File Offset: 0x000ED3FE
		private void cmdInPhieu_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000CE1 RID: 3297
		private long _idChitietChidinh = -1L;

		// Token: 0x04000CE2 RID: 3298
		private KcbPhieuPttt objKcbPhieuPttt;

		// Token: 0x04000CE3 RID: 3299
		private DataTable _dtPhieuPttt = null;

		// Token: 0x04000CE4 RID: 3300
		public action m_enAct = action.Insert;
	}
}
