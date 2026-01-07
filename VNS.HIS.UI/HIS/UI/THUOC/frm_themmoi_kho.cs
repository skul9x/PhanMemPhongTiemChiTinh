using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.UI;
using Janus.Windows.UI.StatusBar;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
	// Token: 0x020000A6 RID: 166
	public partial class frm_themmoi_kho : Form
	{
		// Token: 0x06000D4C RID: 3404 RVA: 0x001A6EA4 File Offset: 0x001A50A4
		public frm_themmoi_kho()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			base.KeyDown += this.frm_Add_DCHUNG_KeyDown;
			this.cmdExit.Click += this.cmdExit_Click;
			this.txtTEN.LostFocus += this.txtTEN_LostFocus;
			this.txtMa.TextChanged += this.txtMa_TextChanged;
			this.txtTEN.LostFocus += this.txtTEN_LostFocus;
			this.txtTEN.TextChanged += this.txtTEN_TextChanged;
			this.optThuoc.Checked = true;
			this.txtKieubiendong._OnShowData += this.txtKieubiendong__OnShowData;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x001A6FD8 File Offset: 0x001A51D8
		private void txtKieubiendong__OnShowData()
		{
			DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(this.txtKieubiendong.LOAI_DANHMUC);
			dmuc_DCHUNG.ShowDialog();
			if (!dmuc_DCHUNG.m_blnCancel)
			{
				string myCode = this.txtKieubiendong.myCode;
				this.txtKieubiendong.Init();
				this.txtKieubiendong.SetCode(myCode);
				this.txtKieubiendong.Focus();
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x001A703C File Offset: 0x001A523C
		private void SetCOntrolStatus()
		{
			Utility.ResetMessageError(this.errorProvider3);
			if (string.IsNullOrEmpty(this.txtMa.Text))
			{
				Utility.SetMsgError(this.errorProvider3, this.txtMa, "Nhập mã kho thuốc");
			}
			if (string.IsNullOrEmpty(this.txtTEN.Text))
			{
				Utility.SetMsgError(this.errorProvider3, this.txtTEN, "Nhập tên kho thuốc");
			}
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x001A70B8 File Offset: 0x001A52B8
		private void InsertData()
		{
			try
			{
				TDmucKho tdmucKho = this.CreateKhoThuoc();
				tdmucKho.IsNew = true;
				tdmucKho.Save();
				this.m_blnCancel = false;
				this.txtIDKHO.Text = Utility.sDbnull(tdmucKho.IdKho);
				tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtIDKHO.Text, -1));
				if (tdmucKho != null)
				{
					DataRow row = this.p_dtDataChung.NewRow();
					Utility.FromObjectToDatarow(tdmucKho, ref row);
					this.p_dtDataChung.Rows.Add(row);
					Utility.GonewRowJanus(this.grdList, TDmucKho.Columns.IdKho, Utility.sDbnull(this.txtIDKHO.Text));
				}
				foreach (QheDoituongKho objThemDoiTuongKho in this.CreateDoiTuongKhoThem())
				{
					QuanHeDoiTuongKho.THEM_DOITUONG_KHO(objThemDoiTuongKho);
				}
				Utility.ShowMsg("Bạn thực hiện thêm mới thành công", "Thông báo", MessageBoxIcon.Asterisk);
				if (this.chkTrangThaiForm.Checked)
				{
					base.Close();
				}
				else
				{
					this.NhapLienTuc();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x001A71F8 File Offset: 0x001A53F8
		private void UpdateData()
		{
			try
			{
				TDmucKho tdmucKho = this.CreateKhoThuoc();
				tdmucKho.Save();
				this.m_blnCancel = false;
				tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.Int32Dbnull(this.txtIDKHO.Text, -1));
				DataRow[] array = this.p_dtDataChung.Select(string.Format("{0}={1}", TDmucKho.Columns.IdKho, Utility.Int32Dbnull(this.txtIDKHO.Text)));
				if (array.GetLength(0) > 0)
				{
					array[0].Delete();
				}
				this.p_dtDataChung.AcceptChanges();
				if (tdmucKho != null)
				{
					DataRow row = this.p_dtDataChung.NewRow();
					Utility.FromObjectToDatarow(tdmucKho, ref row);
					this.p_dtDataChung.Rows.Add(row);
					Utility.GonewRowJanus(this.grdList, TDmucKho.Columns.IdKho, Utility.sDbnull(this.txtIDKHO.Text));
				}
				new Delete().From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(this.txtIDKHO.Text, -1)).Execute();
				foreach (QheDoituongKho objThemDoiTuongKho in this.CreateDoiTuongKhoThem())
				{
					QuanHeDoiTuongKho.THEM_DOITUONG_KHO(objThemDoiTuongKho);
				}
				Utility.ShowMsg("Bạn đã cập nhật dữ liệu thành công", "Thông báo", MessageBoxIcon.Asterisk);
				if (this.chkTrangThaiForm.Checked)
				{
					base.Close();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x001A73A8 File Offset: 0x001A55A8
		private QheDoituongKho[] CreateDoiTuongKhoThem()
		{
			QheDoituongKho[] array = new QheDoituongKho[this.grdDoiTuong.RowCount];
			int num = 0;
			foreach (GridEXRow gridEXRow in this.grdDoiTuong.GetCheckedRows())
			{
				array[num] = new QheDoituongKho();
				array[num].IdKho = Utility.Int32Dbnull(this.txtIDKHO.Text);
				array[num].MaDoituongKcb = Utility.sDbnull(gridEXRow.Cells[QheDoituongKho.Columns.MaDoituongKcb].Value);
				array[num].SttHthi = new int?(Utility.Int32Dbnull(gridEXRow.Cells[QheDoituongKho.Columns.SttHthi].Value));
				num++;
			}
			return array;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x001A7470 File Offset: 0x001A5670
		private TDmucKho CreateKhoThuoc()
		{
			TDmucKho tdmucKho = new TDmucKho();
			if (this.em_Action == action.Update)
			{
				tdmucKho.IsLoaded = true;
				tdmucKho.MarkOld();
				tdmucKho.IdKho = Utility.Int32Dbnull(this.txtIDKHO.Text, -1);
				tdmucKho.NgaySua = new DateTime?(globalVariables.SysDate);
				tdmucKho.NguoiSua = globalVariables.UserName;
			}
			tdmucKho.MaKho = Utility.sDbnull(this.txtMa.Text.ToUpper());
			tdmucKho.ChophepChongia = new byte?(Utility.Bool2byte(this.chkChongiakhikedon.Checked));
			tdmucKho.TenKho = this.txtTEN.Text;
			tdmucKho.SttHthi = new int?(Utility.Int32Dbnull(this.txt_STT_HTHI.Value));
			tdmucKho.IdKhoaphong = Utility.Int16Dbnull(this.txtKhoanoitru.MyID, -1);
			tdmucKho.KhoThuocVt = (this.optThuoc.Checked ? "THUOC" : (this.optVT.Checked ? "VT" : "THUOCVT"));
			tdmucKho.KtraTon = new byte?(Utility.ByteDbnull(this.chkSoLuongTon.Checked, 0));
			tdmucKho.LaTuthuoc = new byte?(Utility.ByteDbnull(this.chkTuThuoc.Checked, 0));
			tdmucKho.MotaThem = Utility.sDbnull(this.txtGhiChu.Text);
			tdmucKho.LaQuaythuoc = new byte?(this.chkKhoBan.Checked ? 1 : 0);
			tdmucKho.TrangThai = new byte?(this.chkHienThi.Checked ? 1 : 0);
			tdmucKho.KieuBiendong = this.txtKieubiendong.myCode;
			tdmucKho.NgayTao = new DateTime?(globalVariables.SysDate);
			tdmucKho.NguoiTao = globalVariables.UserName;
			tdmucKho.LoaiKho = new byte?(Utility.Bool2byte(this.optKhoAo.Checked));
			tdmucKho.ChophepKedon = new byte?(Utility.Bool2byte(this.chkchophepkedon.Checked));
			byte b = 0;
			if (this.radKhoLe.Checked)
			{
				b = 1;
			}
			if (this.radKhoChan.Checked)
			{
				b = 2;
			}
			if (this.optChanle.Checked)
			{
				b = 3;
			}
			tdmucKho.KieuKho = ((b == 1) ? "LE" : ((b == 2) ? "CHAN" : "CHANLE"));
			string loaiBnhan = "TATCA";
			if (this.radTatCa.Checked)
			{
				loaiBnhan = "TATCA";
			}
			if (this.radNgoaiTru.Checked)
			{
				loaiBnhan = "NGOAITRU";
			}
			if (this.radNoiTru.Checked)
			{
				loaiBnhan = "NOITRU";
			}
			tdmucKho.LoaiBnhan = loaiBnhan;
			return tdmucKho;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x001A7772 File Offset: 0x001A5972
		private void txtTEN_LostFocus(object sender, EventArgs e)
		{
			this.txtTEN.Text = Utility.chuanhoachuoi(this.txtTEN.Text);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x001A7791 File Offset: 0x001A5991
		private void txtTEN_TextChanged(object sender, EventArgs e)
		{
			this.SetCOntrolStatus();
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x001A779C File Offset: 0x001A599C
		private void cmdSave_Click(object sender, EventArgs e)
		{
			if (this.IsValidData())
			{
				this.PerformAction();
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x001A77C0 File Offset: 0x001A59C0
		private bool IsValidData()
		{
			bool result;
			if (string.IsNullOrEmpty(this.txtMa.Text))
			{
				Utility.ShowMsg("Bạn phải nhập thông tin mã ", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtMa.Focus();
				result = false;
			}
			else if (string.IsNullOrEmpty(this.txtTEN.Text))
			{
				Utility.ShowMsg("Bạn phải nhập thông tin tên ", "Thông báo", MessageBoxIcon.Exclamation);
				this.txtTEN.Focus();
				result = false;
			}
			else
			{
				if (this.em_Action == action.Insert)
				{
					SqlQuery sqlQuery = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.MaKho).IsEqualTo(this.txtMa.Text);
					sqlQuery.Or(TDmucKho.Columns.TenKho).IsEqualTo(this.txtTEN.Text);
					if (sqlQuery.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Mã kho hoặc tên Tên kho đã tồn tại, Bạn xem lại, hoặc nhập thông tin khác", "Thông báo", MessageBoxIcon.Exclamation);
						this.txtMa.Focus();
						return false;
					}
				}
				else
				{
					SqlQuery sqlQuery2 = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsNotEqualTo(Utility.Int32Dbnull(this.txtIDKHO.Text));
					sqlQuery2.And(TDmucKho.Columns.TenKho).IsEqualTo(this.txtTEN.Text).And(TDmucKho.Columns.MaKho).IsEqualTo(this.txtMa.Text);
					if (sqlQuery2.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Mã kho và Tên kho đã tồn tại, Bạn xem lại, hoặc nhập thông tin khác", "Thông báo", MessageBoxIcon.Exclamation);
						this.txtMa.Focus();
						return false;
					}
					SqlQuery sqlQuery3 = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsNotEqualTo(Utility.Int32Dbnull(this.txtIDKHO.Text));
					sqlQuery3.And(TDmucKho.Columns.TenKho).IsEqualTo(this.txtTEN.Text);
					if (sqlQuery3.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Tên kho đã tồn tại, Bạn xem lại, hoặc nhập Tên kho khác", "Thông báo", MessageBoxIcon.Exclamation);
						this.txtMa.Focus();
						return false;
					}
					SqlQuery sqlQuery4 = new Select().From(TDmucKho.Schema).Where(TDmucKho.Columns.IdKho).IsNotEqualTo(Utility.Int32Dbnull(this.txtIDKHO.Text));
					sqlQuery4.And(TDmucKho.Columns.MaKho).IsEqualTo(this.txtMa.Text);
					if (sqlQuery4.GetRecordCount() > 0)
					{
						Utility.ShowMsg("Mã kho đã tồn tại, Bạn xem lại, hoặc nhập mã kho khác", "Thông báo", MessageBoxIcon.Exclamation);
						this.txtMa.Focus();
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x001A7AA4 File Offset: 0x001A5CA4
		private void PerformAction()
		{
			switch (this.em_Action)
			{
			case action.Insert:
				this.InsertData();
				break;
			case action.Update:
				this.UpdateData();
				break;
			}
			this.b_Cancel = true;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x001A7AE4 File Offset: 0x001A5CE4
		private void frm_Add_DCHUNG_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.KeyCode == Keys.S)
			{
				this.cmdSave.PerformClick();
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			if (e.KeyCode == Keys.F5)
			{
				this.NhapLienTuc();
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x001A7B6C File Offset: 0x001A5D6C
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x001A7B78 File Offset: 0x001A5D78
		private void Getdata()
		{
			TDmucKho tdmucKho = ReadOnlyRecord<TDmucKho>.FetchByID(Utility.sDbnull(this.txtIDKHO.Text, -1));
			if (tdmucKho != null)
			{
				this.txt_STT_HTHI.Text = Utility.sDbnull(tdmucKho.SttHthi, 1);
				this.txtMa.Text = Utility.sDbnull(tdmucKho.MaKho, "");
				this.txtTEN.Text = Utility.sDbnull(tdmucKho.TenKho, "");
				this.radKhoChan.Checked = (tdmucKho.KieuKho == "CHAN");
				this.radKhoLe.Checked = (tdmucKho.KieuKho == "LE");
				this.optChanle.Checked = (tdmucKho.KieuKho == "CHANLE");
				this.chkChongiakhikedon.Checked = Utility.Byte2Bool(tdmucKho.ChophepChongia);
				this.txtKieubiendong.SetCode(tdmucKho.KieuBiendong);
				if (Utility.sDbnull(tdmucKho.KhoThuocVt) == "VT")
				{
					this.optVT.Checked = true;
				}
				else if (Utility.sDbnull(tdmucKho.KhoThuocVt) == "THUOC")
				{
					this.optThuoc.Checked = true;
				}
				else
				{
					this.optThuocVT.Checked = true;
				}
				this.optKhothuong.Checked = (Utility.ByteDbnull(tdmucKho.LoaiKho, 0) == 0);
				this.optKhoAo.Checked = (Utility.ByteDbnull(tdmucKho.LoaiKho, 0) == 1);
				this.txtKhoanoitru.SetId(Utility.sDbnull(tdmucKho.IdKhoaphong, "-1"));
				this.chkSoLuongTon.Checked = (Utility.Int32Dbnull(tdmucKho.KtraTon) == 1);
				this.chkTuThuoc.Checked = (Utility.Int32Dbnull(tdmucKho.LaTuthuoc) == 1);
				this.chkHienThi.Checked = (Utility.Int32Dbnull(tdmucKho.TrangThai) == 1);
				this.chkchophepkedon.Checked = (Utility.Int32Dbnull(tdmucKho.ChophepKedon) == 1);
				int num = 0;
				if (Utility.sDbnull(tdmucKho.LoaiBnhan, "") == "TATCA")
				{
					num = 0;
				}
				else if (Utility.sDbnull(tdmucKho.LoaiBnhan, "") == "NGOAITRU")
				{
					num = 1;
				}
				else if (Utility.sDbnull(tdmucKho.LoaiBnhan, "") == "NOITRU")
				{
					num = 2;
				}
				this.radTatCa.Checked = (num == 0);
				this.radNgoaiTru.Checked = (num == 1);
				this.radNoiTru.Checked = (num == 2);
				this.txtGhiChu.Text = Utility.sDbnull(tdmucKho.MotaThem);
				this.chkKhoBan.Checked = (Utility.Int32Dbnull(tdmucKho.LaQuaythuoc) == 1);
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x001A7EAB File Offset: 0x001A60AB
		private void txtMa_TextChanged(object sender, EventArgs e)
		{
			this.SetCOntrolStatus();
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x001A7EB5 File Offset: 0x001A60B5
		private void NhapLienTuc()
		{
			this.em_Action = action.Insert;
			this.ClearControl();
			this.InitData();
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x001A7ED0 File Offset: 0x001A60D0
		private void InitData()
		{
			if (this.em_Action == action.Insert)
			{
				int num = Utility.Int32Dbnull(this._Query.GetMax(TDmucKho.Columns.SttHthi), 0);
				this.txt_STT_HTHI.Value = Utility.Int32Dbnull(num + 1);
				this.txtMa.Focus();
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x001A7F34 File Offset: 0x001A6134
		private void ClearControl()
		{
			foreach (object obj in this.grpControl.Controls)
			{
				Control control = (Control)obj;
				if (control is EditBox)
				{
					control.Text = string.Empty;
				}
				if (control is UIComboBox)
				{
					UIComboBox uicomboBox = new UIComboBox();
					uicomboBox = (UIComboBox)control;
					uicomboBox.SelectedIndex = 0;
				}
				if (control is UICheckBox)
				{
					UICheckBox uicheckBox = new UICheckBox();
					uicheckBox = (UICheckBox)control;
					uicheckBox.Checked = false;
				}
				if (control is UIRadioButton)
				{
					UIRadioButton uiradioButton = new UIRadioButton();
					uiradioButton = (UIRadioButton)control;
					uiradioButton.Checked = false;
				}
			}
			foreach (GridEXRow gridEXRow in this.grdDoiTuong.GetRows())
			{
				gridEXRow.IsChecked = false;
			}
			this.txtMa.Enabled = true;
			this.txtMa.Focus();
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x001A8094 File Offset: 0x001A6294
		private int MaxStt()
		{
			return new Select(new Aggregate[]
			{
				Aggregate.Max(TDmucKho.Columns.SttHthi)
			}).From(TDmucKho.Schema).ExecuteScalar<int>() + 1;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x001A80D8 File Offset: 0x001A62D8
		private void frm_themmoi_kho_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtKieubiendong.Init();
				this.AutoFromThemKho();
				this.SetCOntrolStatus();
				this.Laydanhsachkhoa();
				if (this.em_Action == action.Update)
				{
					this.Getdata();
				}
				else
				{
					this.InitData();
				}
				this.txtTEN.Focus();
				this.m_Doituong = new Select().From(DmucDoituongkcb.Schema).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				Utility.SetDataSourceForDataGridEx(this.grdDoiTuong, this.m_Doituong, false, false, "", "");
				if (this.em_Action == action.Update)
				{
					this.LoadMoiQuanHe();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x001A81CC File Offset: 0x001A63CC
		private void LoadMoiQuanHe()
		{
			SqlQuery sqlQuery = new Select().From(QheDoituongKho.Schema).Where(QheDoituongKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(this.txtIDKHO.Text));
			DataTable dataTable = sqlQuery.ExecuteAsCollection<QheDoituongKhoCollection>().ToDataTable();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				foreach (GridEXRow gridEXRow in this.grdDoiTuong.GetRows())
				{
					if (dataRow[QheDoituongKho.Columns.MaDoituongKcb].ToString() == gridEXRow.Cells[QheDoituongKho.Columns.MaDoituongKcb].Value.ToString())
					{
						gridEXRow.BeginEdit();
						gridEXRow.IsChecked = true;
						gridEXRow.Cells[QheDoituongKho.Columns.SttHthi].Value = dataRow[QheDoituongKho.Columns.SttHthi].ToString();
						gridEXRow.EndEdit();
					}
				}
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x001A8328 File Offset: 0x001A6528
		private void Laydanhsachkhoa()
		{
			DataTable dataTable = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", -1);
			this.txtKhoanoitru.Init(dataTable, new List<string>
			{
				DmucKhoaphong.Columns.IdKhoaphong,
				DmucKhoaphong.Columns.MaKhoaphong,
				DmucKhoaphong.Columns.TenKhoaphong
			});
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x001A837C File Offset: 0x001A657C
		private void AutoFromThemKho()
		{
			try
			{
				this.Try2CreateFolder();
				this.AllowTextChanged = false;
				if (File.Exists(this.strFromThemKho))
				{
					using (StreamReader streamReader = new StreamReader(this.strFromThemKho))
					{
						string text = streamReader.ReadLine();
						if (text != null)
						{
							this.chkTrangThaiForm.Checked = (text.Trim() == "1");
						}
						streamReader.BaseStream.Flush();
						streamReader.Close();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
			finally
			{
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x001A8458 File Offset: 0x001A6658
		private void Try2CreateFolder()
		{
			try
			{
				if (!Directory.Exists(Path.GetDirectoryName(this.strFromThemKho)))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(this.strFromThemKho));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x001A84B4 File Offset: 0x001A66B4
		private void chkTrangThaiForm_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowTextChanged)
				{
					using (StreamWriter streamWriter = new StreamWriter(this.strFromThemKho))
					{
						streamWriter.WriteLine(this.chkTrangThaiForm.Checked ? "1" : "0");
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

		// Token: 0x06000D66 RID: 3430 RVA: 0x001A855C File Offset: 0x001A675C
		private void grpControl_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040016E2 RID: 5858
		private readonly string strFromThemKho = Application.StartupPath + "\\CAUHINH\\FromThemKho.txt";

		// Token: 0x040016E3 RID: 5859
		private bool AllowTextChanged;

		// Token: 0x040016E4 RID: 5860
		public string Loai = "";

		// Token: 0x040016E5 RID: 5861
		public action em_Action = action.Insert;

		// Token: 0x040016E6 RID: 5862
		public GridEX grdList;

		// Token: 0x040016E7 RID: 5863
		private DataTable m_Doituong = new DataTable();

		// Token: 0x040016E8 RID: 5864
		public bool m_blnCancel = true;

		// Token: 0x040016E9 RID: 5865
		public DataTable p_dtDataChung = new DataTable();

		// Token: 0x040016EA RID: 5866
		private readonly Query _Query = TDmucKho.CreateQuery();

		// Token: 0x040016EB RID: 5867
		public bool b_Cancel = false;
	}
}
