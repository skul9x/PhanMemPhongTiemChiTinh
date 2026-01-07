using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.UI;
using MaskedTextBox;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A1 RID: 161
	public partial class frm_themmoi_thuoc : Form
	{
		// Token: 0x06000C84 RID: 3204 RVA: 0x0018E310 File Offset: 0x0018C510
		public frm_themmoi_thuoc(string p_strDrugOnly)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitializeEvents();
			this.m_Query = DmucThuoc.CreateQuery();
			this.m_QueryCmd = this.m_Query.BuildSelectCommand();
			if (p_strDrugOnly.ToUpper() == "DRUGONLY")
			{
			}
			this.txtCode.Enabled = false;
			this.cboDrugNature.SelectedIndex = 0;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0018E3F0 File Offset: 0x0018C5F0
		private void InitializeEvents()
		{
			this.txtDongia.KeyPress += this.txtDongia_KeyPress;
			base.KeyDown += this.frm_themmoi_thuoc_KeyDown;
			this.txtName.LostFocus += this.txtName_LostFocus;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
			this.txtDonvitinh._OnShowData += this.txtDonvitinh__OnShowData;
			this.txtDonvichia._OnShowData += this.txtDonvichia__OnShowData;
			this.chkChiathuoc.CheckedChanged += this.chkChiathuoc_CheckedChanged;
			this.txtThuoc._OnEnterMe += this.txtThuoc__OnEnterMe;
			this.txtCachsudung._OnShowData += this.txtCachsudung__OnShowData;
			this.txtNuocSX._OnShowData += this.txtNuocSX__OnShowData;
			this.txtHangSX._OnShowData += this.txtHangSX__OnShowData;
			this.txtDangBaoChe._OnShowData += this.txtDangBaoChe__OnShowData;
			this.txtKieuthuocVT._OnShowData += this.txtKieuthuocVT__OnShowData;
			this.txtnhathau._OnShowData += this.txtnhathau__OnShowData;
			this.txtloaithau._OnShowData += this.txtloaithau__OnShowData;
			this.txtnhomthau._OnShowData += this.txtnhomthau__OnShowData;
			this.cmdNew.Click += this.cmdNew_Click;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0018E594 File Offset: 0x0018C794
		private void txtKieuthuocVT__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieuthuocVT.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtKieuthuocVT.myCode;
				this.txtKieuthuocVT.Init();
				this.txtKieuthuocVT.SetCode(myCode);
				this.txtKieuthuocVT.Focus();
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0018E5F7 File Offset: 0x0018C7F7
		private void cmdNew_Click(object sender, EventArgs e)
		{
			this.m_enAction = action.Insert;
			this.SetControlStatus();
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0018E608 File Offset: 0x0018C808
		private void txtDangBaoChe__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDangBaoChe.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDangBaoChe.myCode;
				this.txtDangBaoChe.Init();
				this.txtDangBaoChe.SetCode(myCode);
				this.txtDangBaoChe.Focus();
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0018E66C File Offset: 0x0018C86C
		private void txtnhathau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtnhathau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtnhathau.myCode;
				this.txtnhathau.Init();
				this.txtnhathau.SetCode(myCode);
				this.txtnhathau.Focus();
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0018E6D0 File Offset: 0x0018C8D0
		private void txtloaithau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtloaithau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtloaithau.myCode;
				this.txtloaithau.Init();
				this.txtloaithau.SetCode(myCode);
				this.txtloaithau.Focus();
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0018E734 File Offset: 0x0018C934
		private void txtnhomthau__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtnhomthau.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtnhomthau.myCode;
				this.txtnhomthau.Init();
				this.txtnhomthau.SetCode(myCode);
				this.txtnhomthau.Focus();
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0018E798 File Offset: 0x0018C998
		private void txtHangSX__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtHangSX.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtHangSX.myCode;
				this.txtHangSX.Init();
				this.txtHangSX.SetCode(myCode);
				this.txtHangSX.Focus();
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0018E7FC File Offset: 0x0018C9FC
		private void txtNuocSX__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtNuocSX.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtNuocSX.myCode;
				this.txtNuocSX.Init();
				this.txtNuocSX.SetCode(myCode);
				this.txtNuocSX.Focus();
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0018E860 File Offset: 0x0018CA60
		private void txtCachsudung__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtCachsudung.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtCachsudung.myCode;
				this.txtCachsudung.Init();
				this.txtCachsudung.SetCode(myCode);
				this.txtCachsudung.Focus();
			}
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0018E8C4 File Offset: 0x0018CAC4
		private void txtThuoc__OnEnterMe()
		{
			try
			{
				foreach (GridEXRow gridEXRow in this.grdDmucthuoc.GetDataRows())
				{
					gridEXRow.BeginEdit();
					if (Utility.Int32Dbnull(gridEXRow.Cells[DmucThuoc.Columns.IdThuoc].Value) == Utility.Int32Dbnull(this.txtThuoc.MyID))
					{
						gridEXRow.Cells["CHON"].Value = 1;
						gridEXRow.IsChecked = true;
						break;
					}
					gridEXRow.BeginEdit();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0018E97C File Offset: 0x0018CB7C
		private void chkChiathuoc_CheckedChanged(object sender, EventArgs e)
		{
			this.txtDonvichia.Enabled = (this.txtDongiachia.Enabled = (this.txtSoluongchia.Enabled = this.chkChiathuoc.Checked));
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0018E9C0 File Offset: 0x0018CBC0
		private void txtDonvichia__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDonvitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				myCode = this.txtDonvichia.myCode;
				this.txtDonvichia.Init();
				this.txtDonvichia.SetCode(myCode);
				this.txtDonvichia.Focus();
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0018EA48 File Offset: 0x0018CC48
		private void txtDonvitinh__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtDonvitinh.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				myCode = this.txtDonvichia.myCode;
				this.txtDonvichia.Init();
				this.txtDonvichia.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0018EAD0 File Offset: 0x0018CCD0
		private void cmdThemdonvitinh_Click(object sender, EventArgs e)
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG("DONVITINH");
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtDonvitinh.myCode;
				this.txtDonvitinh.Init();
				this.txtDonvitinh.SetCode(myCode);
				this.txtDonvitinh.Focus();
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x0018EB30 File Offset: 0x0018CD30
		private void InitLoaithuoc()
		{
			int num = Utility.Int32Dbnull(this.txtLoaithuoc.MyID, -1);
			this.AutocompleteLoaithuoc();
			this.txtLoaithuoc.SetId(num);
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0018EB70 File Offset: 0x0018CD70
		private void txtLoaithuoc__OnEnterMe()
		{
			int num = Utility.Int32Dbnull(this.txtLoaithuoc.MyID, -1);
			this.AutocompleteLoaithuoc();
			this.txtLoaithuoc.SetId(num);
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x0018EBB0 File Offset: 0x0018CDB0
		private void frm_themmoi_thuoc_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Dispose();
			}
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x0018EC1B File Offset: 0x0018CE1B
		private void BindingDataSource()
		{
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0018EC20 File Offset: 0x0018CE20
		private bool IsValidData()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			bool result;
			if (string.IsNullOrEmpty(this.txtID.Text))
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần nhập mã thuốc.", true);
				this.txtMaQD40.Focus();
				result = false;
			}
			else if (this.txtKieuthuocVT.myCode == "-1")
			{
				Utility.SetMsg(this.lblMsg, "Bạn cần chọn kiểu thuốc vật tư.", true);
				this.txtKieuthuocVT.Focus();
				result = false;
			}
			else
			{
				if (!globalVariables.IsAdmin)
				{
					if (string.IsNullOrEmpty(this.txtCode.Text))
					{
						Utility.SetMsg(this.lblMsg, "Mã thuốc không được để trống và phải là duy nhất trong hệ thống", true);
						this.txtMaQD40.Focus();
						return false;
					}
				}
				if (this.txtLoaithuoc.MyID == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập thông tin loại thuốc", true);
					this.txtLoaithuoc.Focus();
					this.txtLoaithuoc.SelectAll();
					result = false;
				}
				else if (string.IsNullOrEmpty(this.txtName.Text))
				{
					Utility.SetMsg(this.lblMsg, "Tên thuốc không được để trống.", true);
					this.txtName.Focus();
					result = false;
				}
				else if (this.txtDonvitinh.myCode == "-1")
				{
					Utility.SetMsg(this.lblMsg, "Bạn cần nhập đơn vị tính", true);
					this.txtDonvitinh.Focus();
					this.txtDonvitinh.SelectAll();
					result = false;
				}
				else if (Utility.DoTrim(this.txtDongia.Text) == "")
				{
					Utility.SetMsg(this.lblMsg, "Đơn giá không được để trống.", true);
					this.txtDongia.Focus();
					result = false;
				}
				else
				{
					if (this.chkChiathuoc.Checked)
					{
						if (Utility.DecimaltoDbnull(this.txtSoluongchia.Text, 0) <= 0m)
						{
							Utility.SetMsg(this.lblMsg, "Số lượng chia phải >0.", true);
							this.txtSoluongchia.Focus();
							return false;
						}
						if (Utility.DecimaltoDbnull(this.txtDongiachia.Text, 0) <= 0m)
						{
							Utility.SetMsg(this.lblMsg, "Đơn giá chia phải >0.", true);
							this.txtDongiachia.Focus();
							return false;
						}
						if (this.txtDonvichia.myCode == "-1")
						{
							Utility.SetMsg(this.lblMsg, "Bạn phải nhập đơn vị chia thuốc", true);
							this.txtDonvichia.Focus();
							return false;
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0018EF18 File Offset: 0x0018D118
		private void CreateDefaultTableStructure()
		{
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0018EF1B File Offset: 0x0018D11B
		private void GetSameCodeDrugList()
		{
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0018EF1E File Offset: 0x0018D11E
		private void GetObjectList()
		{
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0018EF24 File Offset: 0x0018D124
		private void FillDataIntoControlWhenUpdate()
		{
			try
			{
				this.objThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(Utility.Int32Dbnull(this.txtID.Text, -1));
				if (this.objThuoc == null)
				{
					Utility.ShowMsg("Lỗi không xác định được đối tượng cần cập nhật. Liên hệ với ViSoft để được giải đáp.");
				}
				else
				{
					if (this.objThuoc != null)
					{
						this.Drug_ID = this.objThuoc.IdThuoc;
						this.txtID.Text = Utility.sDbnull(this.objThuoc.IdThuoc).Trim();
						this.txtActice._Text = Utility.sDbnull(this.objThuoc.HoatChat).Trim();
						this.txtCode.Text = Utility.sDbnull(this.objThuoc.MaThuoc);
						this.txtMaQD40.Text = Utility.sDbnull(this.objThuoc.MaQD40);
						this.txtMaQDTinh.Text = Utility.sDbnull(this.objThuoc.MaQDTinh);
						this.txtSlVuottran.Text = Utility.DecimaltoDbnull(this.objThuoc.SluongVuottran, 0).ToString();
						this.txtDongia.Text = Utility.sDbnull(this.objThuoc.DonGia);
						this.txtGiaDV.Text = Utility.sDbnull(this.objThuoc.GiaDv);
						this.txtGiaBHYT.Text = Utility.sDbnull(this.objThuoc.GiaBhyt);
						this.txtPTDT.Text = Utility.sDbnull(this.objThuoc.PhuthuDungtuyen);
						this.txtPTTT.Text = Utility.sDbnull(this.objThuoc.PhuthuTraituyen);
						this.txtName._Text = Utility.sDbnull(this.objThuoc.TenThuoc);
						this.txtDesc.Text = Utility.sDbnull(this.objThuoc.MotaThem);
						this.txtcanhbao.Text = Utility.sDbnull(this.objThuoc.CanhBao);
						this.txtLoaithuoc.SetId(Utility.sDbnull(this.objThuoc.IdLoaithuoc));
						this.txtDonvitinh.SetCode(this.objThuoc.MaDonvitinh);
						this.txtKieuthuocVT.SetCode(this.objThuoc.KieuThuocvattu);
						this.cboDrugNature.SelectedIndex = Convert.ToInt32(this.objThuoc.TinhChat);
						this.txtNumber_Register.Text = Utility.sDbnull(this.objThuoc.SoDangky);
						this.txtNuocSX._Text = Utility.sDbnull(this.objThuoc.NuocSanxuat);
						this.txtHangSX._Text = Utility.sDbnull(this.objThuoc.HangSanxuat);
						this.txtContent.Text = Utility.sDbnull(this.objThuoc.HamLuong);
						this.txtQD31.Text = this.objThuoc.QD31;
						this.txtloaithau.SetCode(this.objThuoc.LoaiThau);
						this.txtnhomthau.SetCode(this.objThuoc.NhomThau);
						this.txtnhathau.SetCode(this.objThuoc.IdNhathau);
						this.chkTutuc.Checked = Utility.Byte2Bool(this.objThuoc.TuTuc);
						this.chkSingle.Checked = Utility.Byte2Bool(this.objThuoc.SingleService);
						this.txtDangBaoChe._Text = Utility.sDbnull(this.objThuoc.DangBaoche, "");
						this.txtTEN_BHYT.Text = Utility.sDbnull(this.objThuoc.TenBhyt);
						this.chkHieuLuc.Checked = (Utility.Int32Dbnull(this.objThuoc.TrangThai, 0) == 1);
						this.optAll.Checked = (this.objThuoc.NoitruNgoaitru == "ALL");
						this.optNgoai.Checked = (this.objThuoc.NoitruNgoaitru == "NGOAI");
						this.optNoitru.Checked = (this.objThuoc.NoitruNgoaitru == "NOI");
						this.txtSoluong.Text = Utility.sDbnull(this.objThuoc.GioihanKedon, "0");
						this.txtBut.Text = Utility.sDbnull(this.objThuoc.DonviBut, "0");
						this.txtCachsudung.SetCode(this.objThuoc.CachSudung);
						this.txtSoluongchia.Text = Utility.DecimaltoDbnull(this.objThuoc.SluongChia, 0).ToString();
						this.txtDongiachia.Text = Utility.DecimaltoDbnull(this.objThuoc.DongiaChia, 0).ToString();
						this.txtDonvichia.SetCode(this.objThuoc.MaDvichia);
						this.chkChiathuoc.Checked = Utility.Byte2Bool(this.objThuoc.CoChiathuoc);
						this.LoadQheCamchidinhchung(this.objThuoc.IdThuoc);
					}
					this.GetSameCodeDrugList();
					this.GetObjectList();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0018F4EC File Offset: 0x0018D6EC
		private QheCamchidinhChungphieuCollection GetQheCamchidinhChungphieuCollection()
		{
			QheCamchidinhChungphieuCollection qheCamchidinhChungphieuCollection = new QheCamchidinhChungphieuCollection();
			foreach (GridEXRow gridEXRow in this.grdDmucthuoc.GetCheckedRows())
			{
				qheCamchidinhChungphieuCollection.Add(new QheCamchidinhChungphieu
				{
					IdDichvu = -1,
					Loai = 1,
					IdDichvuCamchidinhchung = Utility.Int32Dbnull(gridEXRow.Cells[QheCamchidinhChungphieu.Columns.IdDichvu].Value),
					IsNew = true
				});
			}
			return qheCamchidinhChungphieuCollection;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0018F608 File Offset: 0x0018D808
		private void LoadQheCamchidinhchung(int id_thuoc)
		{
			DataRow[] source = this._mDtqheCamKeChungDonthuoc.Select(string.Concat(new object[]
			{
				QheCamchidinhChungphieu.Columns.Loai,
				" IN ('THUOC', 'VT') AND (",
				QheCamchidinhChungphieu.Columns.IdDichvu,
				"=",
				id_thuoc,
				" OR ",
				QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung,
				"=",
				id_thuoc,
				")"
			}));
			GridEXRow[] dataRows = this.grdDmucthuoc.GetDataRows();
			for (int i = 0; i < dataRows.Length; i++)
			{
				GridEXRow gridExRow = dataRows[i];
				gridExRow.BeginEdit();
				if (Utility.Int32Dbnull(gridExRow.Cells["id_thuoc"].Value) != id_thuoc)
				{
					IEnumerable<DataRow> source2 = from kho in source.AsEnumerable<DataRow>()
					where Utility.Int32Dbnull(kho[QheCamchidinhChungphieu.Columns.IdDichvu], 0) == Utility.Int32Dbnull(gridExRow.Cells["id_thuoc"].Value) || Utility.Int32Dbnull(kho[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung], 0) == Utility.Int32Dbnull(gridExRow.Cells["id_thuoc"].Value)
					select kho;
					if (source2.Any<DataRow>())
					{
						gridExRow.Cells["CHON"].Value = 1;
						gridExRow.IsChecked = true;
					}
					else
					{
						gridExRow.Cells["CHON"].Value = 0;
						gridExRow.IsChecked = false;
					}
				}
				gridExRow.EndEdit();
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0018F7A8 File Offset: 0x0018D9A8
		private void SetControlStatus()
		{
			switch (this.m_enAction)
			{
			case action.Insert:
				this.CreateDefaultTableStructure();
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtMaQD40);
				Utility.EnabledTextBox(this.txtMaQDTinh);
				Utility.EnabledTextBox(this.txtCode);
				this.txtLoaithuoc.Enabled = true;
				this.txtDonvitinh.Enabled = true;
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledComboBox(this.cboDrugNature);
				this.txtDongia.Enabled = true;
				this.txtCode.Clear();
				this.txtMaQD40.Clear();
				this.txtMaQDTinh.Clear();
				this.txtContent.Clear();
				this.txtNumber_Register.Clear();
				this.txtHangSX.SetDefaultItem();
				this.txtNuocSX.SetDefaultItem();
				this.chkHieuLuc.Checked = true;
				this.txtName.Clear();
				this.txtTEN_BHYT.Clear();
				this.txtLoaithuoc.SetId(-1);
				this.txtActice.Clear();
				this.txtDangBaoChe.SetDefaultItem();
				this.txtDonvitinh.SetDefaultItem();
				this.txtDongia.Clear();
				this.txtGiaBHYT.Clear();
				this.txtCachsudung.SetDefaultItem();
				this.txtPTDT.Clear();
				this.txtSlVuottran.Text = "0";
				this.txtPTTT.Clear();
				this.optAll.Checked = true;
				this.chkTutuc.Checked = false;
				this.chkSingle.Checked = false;
				this.txtDesc.Clear();
				this.txtcanhbao.Clear();
				this.cmdSave.Enabled = true;
				this.txtID.Text = "Tự sinh";
				this.txtMaQD40.Text = "";
				this.txtMaQD40.Focus();
				break;
			case action.Update:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtCode);
				Utility.EnabledTextBox(this.txtMaQD40);
				Utility.EnabledTextBox(this.txtMaQDTinh);
				this.txtLoaithuoc.Enabled = true;
				this.txtDonvitinh.Enabled = true;
				Utility.EnabledTextBox(this.txtName);
				Utility.EnabledComboBox(this.cboDrugNature);
				this.txtDongia.Enabled = true;
				Utility.EnabledTextBox(this.txtDesc);
				Utility.EnabledTextBox(this.txtcanhbao);
				this.FillDataIntoControlWhenUpdate();
				this.cmdSave.Enabled = true;
				this.txtMaQD40.Focus();
				break;
			case action.FirstOrFinished:
				Utility.DisabledTextBox(this.txtID);
				Utility.EnabledTextBox(this.txtMaQD40);
				Utility.EnabledTextBox(this.txtMaQDTinh);
				Utility.EnabledTextBox(this.txtCode);
				this.txtLoaithuoc.Enabled = true;
				this.txtDonvitinh.Enabled = true;
				Utility.EnabledComboBox(this.cboDrugNature);
				Utility.EnabledTextBox(this.txtName);
				this.txtDongia.Enabled = true;
				Utility.EnabledTextBox(this.txtDesc);
				Utility.EnabledTextBox(this.txtcanhbao);
				this.txtLoaithuoc.SetId("-1");
				this.txtDonvitinh.SetCode("-1");
				this.txtID.Text = "Tự sinh";
				this.txtCode.Clear();
				this.txtMaQD40.Clear();
				this.txtMaQDTinh.Clear();
				this.txtName.Clear();
				this.txtDongia.Clear();
				this.txtGiaBHYT.Clear();
				this.txtPTDT.Clear();
				this.txtPTTT.Clear();
				this.txtCachsudung.SetDefaultItem();
				this.chkTutuc.Checked = false;
				this.chkSingle.Checked = false;
				this.txtDesc.Clear();
				this.txtcanhbao.Clear();
				this.m_enAction = action.Insert;
				this.m_dtObjectDataSource.Clear();
				this.m_dtSameCodeDataSource.Clear();
				this.txtMaQD40.Focus();
				break;
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0018FC00 File Offset: 0x0018DE00
		private string ChanhoaTenThuoc(string text)
		{
			string result;
			try
			{
				string text2 = text.Replace("'", "''");
				result = text2;
			}
			catch (Exception)
			{
				result = text;
			}
			return result;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0018FC44 File Offset: 0x0018DE44
		private void PerformInsertAction()
		{
			try
			{
				Utility.SetMsg(this.lblMsg, "", false);
				SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.MaThuoc).IsEqualTo(this.txtCode.Text);
				if (sqlQuery.GetRecordCount() > 0)
				{
					Utility.SetMsg(this.lblMsg, "Đã tồn tại thuốc có mã(Drug Code)=" + this.txtCode.Text.Trim() + ".Đề nghị bạn nhập mã khác", true);
					this.m_Query = DmucThuoc.CreateQuery();
				}
				else
				{
					DmucThuoc dmucThuoc = new DmucThuoc();
					dmucThuoc.TenThuoc = this.ChanhoaTenThuoc(this.txtName.Text.Trim());
					dmucThuoc.TenBhyt = this.ChanhoaTenThuoc(this.txtTEN_BHYT.Text.Trim());
					dmucThuoc.MaThuoc = Utility.sDbnull(this.txtCode.Text);
					dmucThuoc.MaQD40 = Utility.sDbnull(this.txtMaQD40.Text);
					dmucThuoc.MaQDTinh = Utility.sDbnull(this.txtMaQDTinh.Text);
					dmucThuoc.SluongVuottran = new int?((int)Utility.DecimaltoDbnull(this.txtSlVuottran.Text, 0));
					dmucThuoc.IdLoaithuoc = Utility.Int16Dbnull(this.txtLoaithuoc.MyID);
					dmucThuoc.DonGia = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
					dmucThuoc.GiaDv = new decimal?(Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0));
					dmucThuoc.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
					dmucThuoc.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
					dmucThuoc.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
					dmucThuoc.MotaThem = Utility.sDbnull(this.txtDesc.Text);
					dmucThuoc.CanhBao = Utility.sDbnull(this.txtcanhbao.Text);
					dmucThuoc.DangBaoche = Utility.DoTrim(this.txtDangBaoChe.Text);
					dmucThuoc.HamLuong = Utility.sDbnull(this.txtContent.Text);
					dmucThuoc.HangSanxuat = Utility.sDbnull(this.txtHangSX.Text);
					dmucThuoc.TrangThai = (this.chkHieuLuc.Checked ? 1 : 0);
					dmucThuoc.TuTuc = new byte?(Utility.Bool2byte(this.chkTutuc.Checked));
					dmucThuoc.NgayTao = new DateTime?(DateTime.Now);
					dmucThuoc.QD31 = Utility.DoTrim(this.txtQD31.Text);
					dmucThuoc.NguoiTao = globalVariables.UserName;
					dmucThuoc.NuocSanxuat = Utility.sDbnull(this.txtNuocSX.Text);
					dmucThuoc.IdNhathau = Utility.sDbnull(this.txtnhathau.myCode);
					dmucThuoc.LoaiThau = Utility.sDbnull(this.txtloaithau.myCode);
					dmucThuoc.NhomThau = Utility.sDbnull(this.txtnhomthau.Text);
					dmucThuoc.SoDangky = this.txtNumber_Register.Text;
					dmucThuoc.GioihanKedon = new short?((short)Utility.DecimaltoDbnull(this.txtSoluong.Text, -1));
					dmucThuoc.DonviBut = new int?((int)Utility.DecimaltoDbnull(this.txtBut.Text, -1));
					dmucThuoc.MaDonvitinh = this.txtDonvitinh.myCode;
					dmucThuoc.CachSudung = this.txtCachsudung.myCode;
					dmucThuoc.SingleService = new byte?(Utility.Bool2byte(this.chkSingle.Checked));
					dmucThuoc.CoChiathuoc = new byte?(Utility.Bool2byte(this.chkChiathuoc.Checked));
					dmucThuoc.MaDvichia = this.txtDonvichia.myCode;
					dmucThuoc.SluongChia = new int?((int)Utility.DecimaltoDbnull(this.txtSoluongchia.Text, 0));
					dmucThuoc.DongiaChia = new decimal?(Utility.DecimaltoDbnull(this.txtDongiachia.Text, 0));
					dmucThuoc.TinhChat = Convert.ToByte(this.cboDrugNature.SelectedIndex);
					dmucThuoc.HoatChat = Utility.sDbnull(this.txtActice.Text);
					dmucThuoc.IdHoatchat = new int?(Utility.Int32Dbnull(this.txtActice.MyID, -1));
					dmucThuoc.KieuThuocvattu = this.txtKieuthuocVT.myCode;
					dmucThuoc.NoitruNgoaitru = (this.optAll.Checked ? "ALL" : (this.optNoitru.Checked ? "NOI" : "NGOAI"));
					dmucThuoc.IsNew = true;
					dmucThuoc_busrule.Insert(dmucThuoc, this.GetQheCamchidinhChungphieuCollection());
					int idThuoc = dmucThuoc.IdThuoc;
					this.txtID.Text = Utility.sDbnull(dmucThuoc.IdThuoc);
					DataRow dataRow = this.m_dtDrugDataSource.NewRow();
					Utility.FromObjectToDatarow(dmucThuoc, ref dataRow);
					dataRow[DmucThuoc.Columns.TinhChat] = Convert.ToByte(this.cboDrugNature.SelectedIndex);
					dataRow["ten_loaithuoc"] = this.txtLoaithuoc.Text;
					dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
					dataRow["ten_donvichia"] = this.txtDonvichia.Text;
					dataRow["ten_cachsudung"] = this.txtCachsudung.Text;
					dataRow[DmucThuoc.Columns.NguoiTao] = globalVariables.UserName;
					dataRow[DmucThuoc.Columns.NgayTao] = DateTime.Now;
					this.m_dtDrugDataSource.Rows.Add(dataRow);
					this.txtName.AddNewItems(dataRow);
					this.m_dtDrugDataSource.AcceptChanges();
					this.m_blnCancel = false;
					this.m_enAction = action.Insert;
					try
					{
						Utility.GotoNewRowJanus(this.grdList, "id_thuoc", idThuoc.ToString().Trim());
						if (this.chkThemlientuc.Checked)
						{
							this.SetControlStatus();
						}
						else
						{
							base.Close();
						}
					}
					catch (Exception ex)
					{
					}
					Utility.SetMsg(this.lblMsg, "Thêm mới dữ liệu thành công!", false);
					this.SetControlStatus();
					this.txtMaQD40.Focus();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00190308 File Offset: 0x0018E508
		private void SaveSameCodeDrug(int p_intNewDrugID)
		{
			foreach (object obj in this.m_dtSameCodeDataSource.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				QheThuoctuongduong.Insert(p_intNewDrugID, (int)Convert.ToInt16(dataRow["id_thuoctuongduong"]));
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00190384 File Offset: 0x0018E584
		private void SaveDrug_ObjectType(int p_intNewDrugID)
		{
			foreach (object obj in this.m_dtObjectDataSource.Rows)
			{
				DataRow dataRow = (DataRow)obj;
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x001903E8 File Offset: 0x0018E5E8
		private void PerformUpdateAction()
		{
			Utility.SetMsg(this.lblMsg, "", false);
			short num = Convert.ToInt16(this.txtID.Text);
			SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.Columns.MaThuoc).IsEqualTo(this.txtCode.Text).And(DmucThuoc.Columns.IdThuoc).IsNotEqualTo(num);
			if (sqlQuery.GetRecordCount() > 0)
			{
				Utility.SetMsg(this.lblMsg, "Đã tồn tại thuốc có mã =" + this.txtCode.Text.Trim() + ".Đề nghị bạn nhập mã khác", true);
				this.m_Query = DmucThuoc.CreateQuery();
			}
			else
			{
				this.m_Query = DmucThuoc.CreateQuery();
				DmucThuoc dmucThuoc = ReadOnlyRecord<DmucThuoc>.FetchByID(this.txtID.Text);
				dmucThuoc.MaThuoc = Utility.sDbnull(this.txtCode.Text);
				dmucThuoc.MaQD40 = Utility.sDbnull(this.txtMaQD40.Text);
				dmucThuoc.MaQDTinh = Utility.sDbnull(this.txtMaQDTinh.Text);
				dmucThuoc.SluongVuottran = new int?((int)Utility.DecimaltoDbnull(this.txtSlVuottran.Text, 0));
				dmucThuoc.TenThuoc = Utility.sDbnull(this.txtName.Text, false);
				dmucThuoc.TenBhyt = Utility.sDbnull(this.txtTEN_BHYT.Text, false);
				dmucThuoc.DonGia = Utility.DecimaltoDbnull(this.txtDongia.Text, 0);
				dmucThuoc.GiaDv = new decimal?(Utility.DecimaltoDbnull(this.txtGiaDV.Text, 0));
				dmucThuoc.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(this.txtGiaBHYT.Text, 0));
				dmucThuoc.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTDT.Text, 0));
				dmucThuoc.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(this.txtPTTT.Text, 0));
				dmucThuoc.MaThuoc = Utility.GetValue(this.txtCode.Text, false);
				dmucThuoc.IdLoaithuoc = Convert.ToInt16(this.txtLoaithuoc.MyID);
				dmucThuoc.TinhChat = Convert.ToByte(this.cboDrugNature.SelectedIndex);
				dmucThuoc.MaDonvitinh = this.txtDonvitinh.myCode;
				dmucThuoc.TuTuc = new byte?(Utility.Bool2byte(this.chkTutuc.Checked));
				dmucThuoc.MotaThem = Utility.sDbnull(this.txtDesc.Text, "");
				dmucThuoc.CanhBao = Utility.sDbnull(this.txtcanhbao.Text, "");
				dmucThuoc.HoatChat = Utility.sDbnull(this.txtActice.Text);
				dmucThuoc.IdHoatchat = new int?(Utility.Int32Dbnull(this.txtActice.MyID, -1));
				dmucThuoc.NuocSanxuat = this.txtNuocSX.Text;
				dmucThuoc.HangSanxuat = this.txtHangSX.Text;
				dmucThuoc.HamLuong = this.txtContent.Text;
				dmucThuoc.QD31 = Utility.DoTrim(this.txtQD31.Text);
				dmucThuoc.IdNhathau = Utility.sDbnull(this.txtnhathau.myCode);
				dmucThuoc.LoaiThau = Utility.sDbnull(this.txtloaithau.myCode);
				dmucThuoc.SoDangky = this.txtNumber_Register.Text;
				dmucThuoc.NhomThau = Utility.sDbnull(this.txtnhomthau.Text);
				dmucThuoc.TrangThai = (this.chkHieuLuc.Checked ? 1 : 0);
				dmucThuoc.DangBaoche = Utility.DoTrim(this.txtDangBaoChe.Text);
				dmucThuoc.NguoiSua = globalVariables.UserName;
				dmucThuoc.NgaySua = new DateTime?(DateTime.Now);
				dmucThuoc.GioihanKedon = new short?((short)Utility.DecimaltoDbnull(this.txtSoluong.Text, -1));
				dmucThuoc.DonviBut = new int?((int)Utility.DecimaltoDbnull(this.txtBut.Text, -1));
				dmucThuoc.CachSudung = this.txtCachsudung.myCode;
				dmucThuoc.SingleService = new byte?(Utility.Bool2byte(this.chkSingle.Checked));
				dmucThuoc.CoChiathuoc = new byte?(Utility.Bool2byte(this.chkChiathuoc.Checked));
				dmucThuoc.MaDvichia = this.txtDonvichia.myCode;
				dmucThuoc.SluongChia = new int?((int)Utility.DecimaltoDbnull(this.txtSoluongchia.Text, 0));
				dmucThuoc.DongiaChia = new decimal?(Utility.DecimaltoDbnull(this.txtDongiachia.Text, 0));
				dmucThuoc.NoitruNgoaitru = (this.optAll.Checked ? "ALL" : (this.optNoitru.Checked ? "NOI" : "NGOAI"));
				dmucThuoc.KieuThuocvattu = this.txtKieuthuocVT.myCode;
				dmucThuoc.IsNew = false;
				dmucThuoc.MarkOld();
				dmucThuoc_busrule.Insert(dmucThuoc, this.GetQheCamchidinhChungphieuCollection());
				new Update(KcbThanhtoanChitiet.Schema).Set(KcbThanhtoanChitiet.Columns.DonviTinh).EqualTo(Utility.sDbnull(this.txtDonvitinh.Text, "Lần")).Set(KcbThanhtoanChitiet.Columns.TenChitietdichvu).EqualTo(Utility.sDbnull(this.txtName.Text, "")).Set(KcbThanhtoanChitiet.Columns.TenBhyt).EqualTo(Utility.sDbnull(this.txtTEN_BHYT.Text, "")).Where(KcbThanhtoanChitiet.Columns.IdLoaithanhtoan).IsEqualTo(3).And(KcbThanhtoanChitiet.Columns.IdChitietdichvu).IsEqualTo(dmucThuoc.IdThuoc).Execute();
				DataRow dataRow = Utility.FetchOnebyCondition(this.m_dtDrugDataSource, "id_thuoc=" + num.ToString().Trim());
				if (dataRow != null)
				{
					Utility.FromObjectToDatarow(dmucThuoc, ref dataRow);
					dataRow[DmucThuoc.Columns.TinhChat] = Convert.ToByte(this.cboDrugNature.SelectedIndex);
					dataRow["ten_loaithuoc"] = this.txtLoaithuoc.Text;
					dataRow["ten_donvitinh"] = this.txtDonvitinh.Text;
					dataRow["ten_donvichia"] = this.txtDonvichia.Text;
					dataRow["ten_cachsudung"] = this.txtCachsudung.Text;
					dataRow[DmucThuoc.Columns.HamLuong] = this.txtContent.Text;
					dataRow[DmucThuoc.Columns.SoDangky] = this.txtNumber_Register.Text;
					dataRow[DmucThuoc.Columns.NuocSanxuat] = this.txtNuocSX.Text;
					dataRow[DmucThuoc.Columns.HangSanxuat] = this.txtHangSX.Text;
					this.txtName.UpdateItems(dataRow);
					this.m_dtDrugDataSource.AcceptChanges();
				}
				this.m_enAction = action.FirstOrFinished;
				if (this.grdList != null)
				{
					Utility.GotoNewRowJanus(this.grdList, "id_thuoc", this.txtID.Text.Trim());
				}
				this.SetControlStatus();
				Utility.SetMsg(this.lblMsg, "Cập nhật dữ liệu thành công.", false);
				base.Close();
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00190B60 File Offset: 0x0018ED60
		private void PerformAction()
		{
			try
			{
				if (this.IsValidData())
				{
					if (string.IsNullOrEmpty(this.txtTEN_BHYT.Text))
					{
						this.txtTEN_BHYT.Text = Utility.sDbnull(this.txtName.Text);
					}
					switch (this.m_enAction)
					{
					case action.Insert:
						this.PerformInsertAction();
						break;
					case action.Update:
						this.PerformUpdateAction();
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Loi:" + ex.Message);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00190C08 File Offset: 0x0018EE08
		private void frmDrug_Load(object sender, EventArgs e)
		{
			this.txtKieuthuocVT.Init();
			this.InitLoaithuoc();
			this.txtDonvitinh.Init();
			this.txtDonvichia.Init();
			this.txtNuocSX.Init();
			this.txtHangSX.Init();
			this.txtDangBaoChe.Init();
			this.txtCachsudung.Init();
			this.txtnhathau.Init();
			this.txtloaithau.Init();
			this.txtnhomthau.Init();
			DataTable dataTable = new Select().OrderAsc(new string[]
			{
				DmucHoatchat.Columns.SttHienthi
			}).From(DmucHoatchat.Schema).Where(DmucHoatchat.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
			this.txtActice.Init(dataTable, new List<string>
			{
				DmucHoatchat.Columns.IdHoatchat,
				DmucHoatchat.Columns.MaHoatchat,
				DmucHoatchat.Columns.TenHoatchat
			});
			this.pnlGia.Enabled = Utility.Coquyen("quyen_suagia_trendanhmucthuoc");
			this.txtName.Init(this.m_dtDrugDataSource.Copy(), new List<string>
			{
				DmucThuoc.Columns.IdThuoc,
				DmucThuoc.Columns.MaThuoc,
				DmucThuoc.Columns.TenThuoc
			});
			this._mDtqheCamKeChungDonthuoc = new Select().From(QheCamchidinhChungphieu.Schema).Where(QheCamchidinhChungphieu.Columns.Loai).IsEqualTo(1).ExecuteDataSet().Tables[0];
			DataTable dataTable2 = new Select().From(DmucThuoc.Schema).ExecuteDataSet().Tables[0];
			Utility.AddColumToDataTable(ref dataTable2, "CHON", typeof(int));
			this.txtThuoc.Init(dataTable2, new List<string>
			{
				DmucThuoc.Columns.IdThuoc,
				DmucThuoc.Columns.MaThuoc,
				DmucThuoc.Columns.TenThuoc
			});
			Utility.SetDataSourceForDataGridEx_Basic(this.grdDmucthuoc, dataTable2, true, true, "1=1", "CHON DESC," + DmucThuoc.Columns.TenThuoc);
			this.SetControlStatus();
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00190E4C File Offset: 0x0018F04C
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
			if (dataTable != null)
			{
				if (!dataTable.Columns.Contains("ShortCut"))
				{
					dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				DataTable dataTable2 = dataTable.Clone();
				if (globalVariables.gv_dtQuyenNhanvien_Dmuc.Select(QheNhanvienDanhmuc.Columns.Loai + "= 1").Length <= 0)
				{
					dataTable2 = dataTable.Copy();
				}
				else
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (Utility.CoquyenTruycapDanhmuc(Utility.sDbnull(dataRow[DmucLoaithuoc.Columns.IdLoaithuoc]), "1"))
						{
							dataTable2.ImportRow(dataRow);
						}
					}
				}
				this.txtLoaithuoc.Init(dataTable2, new List<string>
				{
					DmucLoaithuoc.Columns.IdLoaithuoc,
					DmucLoaithuoc.Columns.MaLoaithuoc,
					DmucLoaithuoc.Columns.TenLoaithuoc
				});
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00190FBC File Offset: 0x0018F1BC
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.PerformAction();
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00190FC6 File Offset: 0x0018F1C6
		private void txtDongia_KeyPress(object sender, KeyPressEventArgs e)
		{
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00190FCC File Offset: 0x0018F1CC
		private void txtName_LostFocus(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtTEN_BHYT.Text))
			{
				this.txtTEN_BHYT.Text = Utility.sDbnull(this.txtName.Text);
			}
		}

		// Token: 0x040015AB RID: 5547
		public bool m_blnCancel = true;

		// Token: 0x040015AC RID: 5548
		public bool m_blnCallFromMenu = true;

		// Token: 0x040015AD RID: 5549
		public DmucThuoc objThuoc;

		// Token: 0x040015AE RID: 5550
		public GridEX grdList;

		// Token: 0x040015AF RID: 5551
		public DataTable m_dtDrugDataSource;

		// Token: 0x040015B0 RID: 5552
		public DataTable m_dtSameCodeDataSource = new DataTable();

		// Token: 0x040015B1 RID: 5553
		public DataTable m_dtObjectDataSource = new DataTable();

		// Token: 0x040015B2 RID: 5554
		public int Drug_ID = -1;

		// Token: 0x040015B3 RID: 5555
		public action m_enAction;

		// Token: 0x040015B4 RID: 5556
		private string AssName = "";

		// Token: 0x040015B5 RID: 5557
		private int m_intOldMaxDrugID = 0;

		// Token: 0x040015B6 RID: 5558
		private bool m_blnLoaded = false;

		// Token: 0x040015B7 RID: 5559
		private Query m_Query;

		// Token: 0x040015B8 RID: 5560
		private QueryCommand m_QueryCmd = null;

		// Token: 0x040015B9 RID: 5561
		public CallAction CallFrom = CallAction.FromMenu;

		// Token: 0x040015BA RID: 5562
		private DataTable _mDtqheCamKeChungDonthuoc = new DataTable();
	}
}
