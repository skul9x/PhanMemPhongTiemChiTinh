using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
	// Token: 0x02000037 RID: 55
	public partial class frm_thethuoc : Form
	{
		// Token: 0x06000384 RID: 900 RVA: 0x00071190 File Offset: 0x0006F390
		public frm_thethuoc(string args)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this._kieuKho = args.Split(new char[]
			{
				'-'
			})[0];
			this._kieuThuocVt = args.Split(new char[]
			{
				'-'
			})[1];
			this.dtNgayIn.Value = (this.dtFromDate.Value = (this.dtToDate.Value = globalVariables.SysDate));
			this.cmdExit.Click += this.cmdExit_Click;
			base.Load += this.frm_thethuoc_Load;
			base.KeyDown += this.frm_thethuoc_KeyDown;
			this.cboKho.SelectedIndexChanged += this.cboKho_SelectedIndexChanged;
			this.gridEXExporter1.GridEX = this.grdListKhoChan;
			this.chkThekhochitiet.CheckedChanged += this.chkThekhochitiet_CheckedChanged;
			this.chkChanle.CheckedChanged += this.chkChanle_CheckedChanged;
			this.chkSimple.CheckedChanged += this.chkSimple_CheckedChanged;
			this.CauHinh();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000712F8 File Offset: 0x0006F4F8
		private void chkSimple_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyTieude();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00071302 File Offset: 0x0006F502
		private void chkChanle_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyTieude();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0007130C File Offset: 0x0006F50C
		private void chkThekhochitiet_CheckedChanged(object sender, EventArgs e)
		{
			if (this._allowChanged)
			{
				if (this._item == null)
				{
					this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
				}
				this.GetKieuThuocVt();
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0007137C File Offset: 0x0006F57C
		private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this._allowChanged)
			{
				this.SelectStock();
				this.ModifyTieude();
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000713A4 File Offset: 0x0006F5A4
		private void SelectStock()
		{
			if (Utility.Int32Dbnull(this.txtkho.MyID, -1) < 0)
			{
				this._item = null;
			}
			else
			{
				this._item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(this.txtkho.MyID, -1)).ExecuteSingle<TDmucKho>();
				this.GetKieuThuocVt();
				this.BindThuocVt();
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0007142F File Offset: 0x0006F62F
		private void BindThuocVt()
		{
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00071440 File Offset: 0x0006F640
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = SPs.ThuocLayDanhmucLoaiThuocTheokho(new int?(Utility.Int32Dbnull(this.cboKho.SelectedValue, -1))).GetDataSet().Tables[0];
			this.txtLoaithuoc.Init(dataTable, new List<string>
			{
				DmucLoaithuoc.Columns.IdLoaithuoc,
				DmucLoaithuoc.Columns.MaLoaithuoc,
				DmucLoaithuoc.Columns.TenLoaithuoc
			});
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000714B8 File Offset: 0x0006F6B8
		private void AutocompleteThuoc()
		{
			try
			{
				DataTable dataTable = SPs.ThuocLayDanhmucThuocTheokho(new int?(Utility.Int32Dbnull(this.txtkho.MyID, -1))).GetDataSet().Tables[0];
				if (dataTable == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = dataTable;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00071544 File Offset: 0x0006F744
		private void ModifyTieude()
		{
			if (this._kieuThuocVt == "THUOC")
			{
				if (this.chkSimple.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_thethuoc");
					this.grdThethuoc.BringToFront();
				}
				else if (this.chkThekhochitiet.Checked)
				{
					this.baocaO_TIEUDE1.Init("thuoc_thethuoc_chitiet");
					this.grdListChitiet.BringToFront();
				}
				else if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
				{
					this.baocaO_TIEUDE1.Init("thuoc_thethuoc_tutruc");
					this.grdThethuoctutruc.BringToFront();
				}
				else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
				{
					this.baocaO_TIEUDE1.Init("thuoc_thethuoc_khochan");
					this.grdListKhoChan.BringToFront();
				}
				else
				{
					this.baocaO_TIEUDE1.Init("thuoc_thethuoc_khole");
					this.grdListKhole.BringToFront();
				}
			}
			else if (this.chkSimple.Checked)
			{
				this.baocaO_TIEUDE1.Init("vt_thevt");
				this.grdThethuoc.BringToFront();
			}
			else if (this.chkThekhochitiet.Checked)
			{
				this.baocaO_TIEUDE1.Init("vt_thevt_chitiet");
				this.grdListChitiet.BringToFront();
			}
			else if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
			{
				this.baocaO_TIEUDE1.Init("thuoc_thevt_tutruc");
				this.grdThethuoctutruc.BringToFront();
			}
			else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
			{
				this.baocaO_TIEUDE1.Init("vt_thevt_khochan");
				this.grdListKhoChan.BringToFront();
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_thevt_khole");
				this.grdListKhole.BringToFront();
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000717DC File Offset: 0x0006F9DC
		private void GetKieuThuocVt()
		{
			try
			{
				if (this._item != null)
				{
					this._kieuThuocVt = this._item.KhoThuocVt;
					this.lblLoaikho.Text = ((this._item.KieuKho == "CHAN") ? "Kho chẵn" : ((this._item.KieuKho == "LE") ? "Kho lẻ" : "Kho chẵn lẻ"));
					this.chkChanle.Enabled = (this._item.KieuKho == "CHANLE");
					this.ModifyTieude();
				}
				else
				{
					this.lblLoaikho.Text = "Không xác định";
					this._kieuThuocVt = "ALL";
				}
			}
			catch
			{
				this._kieuThuocVt = "ALL";
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000718CC File Offset: 0x0006FACC
		private void CauHinh()
		{
			this.HisDuocProperties = PropertyLib._HisDuocProperties;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000718DA File Offset: 0x0006FADA
		private void cmdExit_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x06000391 RID: 913 RVA: 0x000718E4 File Offset: 0x0006FAE4
		private void frm_thethuoc_Load(object sender, EventArgs e)
		{
			if (this._kieuThuocVt == "THUOC")
			{
				this.baocaO_TIEUDE1.Init("thuoc_thethuoc");
			}
			else
			{
				this.baocaO_TIEUDE1.Init("vt_thevt");
			}
			this.txtkho.Init(CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA(), new List<string>
			{
				TDmucKho.Columns.IdKho,
				TDmucKho.Columns.MaKho,
				TDmucKho.Columns.TenKho
			});
			DataTable dataTable = new Select().From(DmucLoaithuoc.Schema).OrderAsc(new string[]
			{
				DmucLoaithuoc.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
			this._allowChanged = true;
			this.cboThang.SelectedIndex = globalVariables.SysDate.Month - 1;
			this.dtpNam.Value = globalVariables.SysDate;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000719D0 File Offset: 0x0006FBD0
		private void cmdBaoCao_Click(object sender, EventArgs e)
		{
			try
			{
				if (Utility.Int32Dbnull(this.txtkho.MyID, -1) < 0)
				{
					Utility.ShowMsg("Bạn phải chọn Kho thuốc để xem thẻ thuốc");
					this.txtkho.Focus();
				}
				else if (this.txtthuoc.MyCode == "-1")
				{
					Utility.ShowMsg("Bạn phải chọn thuốc để xem thẻ thuốc");
					this.txtthuoc.Focus();
				}
				else
				{
					string nhomThuoc = this.txtLoaithuoc.MyID.ToString();
					DataTable dataTable = null;
					string fromDate = this.dtFromDate.Value.ToString("dd/MM/yyyy");
					string toDate = this.dtToDate.Value.ToString("dd/MM/yyyy");
					if (this.radSimple.Checked)
					{
						dataTable = BAOCAO_THUOC.ThuocThethuoc(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					else if (this.radThekhochitiet.Checked)
					{
						if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
						{
							dataTable = BAOCAO_THUOC.ThuocThethuocTutrucChitiet(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
						}
						else
						{
							dataTable = BAOCAO_THUOC.ThuocThethuocChitiet(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
						}
					}
					else if (this.radThekhoThang.Checked)
					{
						dataTable = BAOCAO_THUOC.ThuocThethuocThang(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					else if (this.radThekhotheongay.Checked)
					{
						dataTable = BAOCAO_THUOC.ThuocThethuocNgay(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					else if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
					{
						dataTable = BAOCAO_THUOC.ThuocThethuocTutruc(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						dataTable = BAOCAO_THUOC.ThuocThethuocKhochan(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					else
					{
						dataTable = BAOCAO_THUOC.ThuocThethuocKhole(fromDate, toDate, new int?(Utility.Int32Dbnull(this.txtkho.MyID)), new int?(Utility.Int32Dbnull(this.txtthuoc.MyID, -1)), nhomThuoc, new int?(this.chkBiendong.Checked ? 1 : 0));
					}
					if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, this.chkThekhochitiet.Checked ? "ThuocThethuocTutrucChitiet.xml" : "ThuocThethuocTutruc.xml");
					}
					else
					{
						THU_VIEN_CHUNG.CreateXML(dataTable, this.chkThekhochitiet.Checked ? "thethuoc_chitiet.xml" : ((this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked)) ? "Thethuoc_khochan.xml" : "Thethuoc_khole.xml"));
					}
					Utility.SetDataSourceForDataGridEx(this.chkSimple.Checked ? this.grdThethuoc : (this.chkThekhochitiet.Checked ? this.grdListChitiet : ((this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc)) ? this.grdThethuoctutruc : ((this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked)) ? this.grdListKhoChan : this.grdListKhole))), dataTable, true, true, "1=1", "");
					if (dataTable == null || dataTable.Rows.Count <= 0)
					{
						Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo", "Thông báo", MessageBoxIcon.Exclamation);
					}
					else
					{
						string fromDateToDate = Utility.FromToDateTime(this.dtFromDate.Text, this.dtToDate.Text);
						if (this.radSimple.Checked)
						{
							this.ProcessDataThethuoc(ref dataTable);
							thuoc_baocao.Thethuoc(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else if (this.radThekhochitiet.Checked)
						{
							this.ProcessDataChitiet(ref dataTable);
							thuoc_baocao.ThethuocChitiet(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else if (this.radThekhoThang.Checked)
						{
							this.ProcessDataThethuoc_Thang(ref dataTable);
							thuoc_baocao.ThethuocThang(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else if (this.radThekhotheongay.Checked)
						{
							this.ProcessDataThethuoc_Ngay(ref dataTable);
							thuoc_baocao.ThethuocNgay(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else if (this._item != null && Utility.Byte2Bool(this._item.LaTuthuoc))
						{
							this.ProcessDataTutruc(ref dataTable);
							thuoc_baocao.Thethuoctutruc(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
						{
							this.ProcessDataKhochan(ref dataTable);
							thuoc_baocao.Thethuockhochan(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
						else
						{
							this.ProcessDataKhole(ref dataTable);
							thuoc_baocao.ThethuocKhole(dataTable, this._kieuThuocVt, this.baocaO_TIEUDE1.TIEUDE, this.dtNgayIn.Value, fromDateToDate, Utility.sDbnull(this.txtkho.Text));
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00072300 File Offset: 0x00070500
		private void ProcessDataTutruc(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				int num3 = 0;
				if (mDtReport.Rows.Count == 1 && Utility.sDbnull(mDtReport.Rows[0]["YYYYMMDD"], "") == "")
				{
					mDtReport.Rows[0]["YYYYMMDD"] = num.ToString();
					mDtReport.Rows[0][TBiendongThuoc.Columns.NgayBiendong] = this.dtFromDate.Value.ToString("dd/MM/yyyy");
				}
				DataRow sourceRow = mDtReport.Rows[0];
				DateTime _dtmStartDate = this.dtFromDate.Value.Date;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_THETHUOC_TUDONGTHEMDULIEU_TUONGLAI", "0", false) == "1")
				{
					while (_dtmStartDate <= this.dtToDate.Value.Date)
					{
						DataRow[] array = mDtReport.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
						if (array.Length > 0)
						{
							sourceRow = array[0];
						}
						else
						{
							DataRow dataRow = dataTable.NewRow();
							Utility.CopyData(sourceRow, ref dataRow);
							dataRow["YYYYMMDD"] = Utility.GetYYYYMMDD(_dtmStartDate);
							dataRow[TBiendongThuoc.Columns.NgayBiendong] = _dtmStartDate.ToString("dd/MM/yyyy");
							dataRow["Tontruoc"] = 0;
							dataRow["NHAP_KLE"] = 0;
							dataRow["XUAT_BN"] = 0;
							dataRow["TRA_KHOLE"] = 0;
							dataRow["TONKC"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						_dtmStartDate = _dtmStartDate.AddDays(1.0);
					}
				}
				else
				{
					dataTable = mDtReport.Copy();
				}
				_dtmStartDate = this.dtFromDate.Value.Date;
				while (_dtmStartDate <= this.dtToDate.Value.Date)
				{
					DataRow[] array = dataTable.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
					if (array.Length > 0)
					{
						num3++;
						if (num3 == 1)
						{
							array[0]["TONKC"] = Utility.Int32Dbnull(array[0]["Tontruoc"], 0) + Utility.Int32Dbnull(array[0]["NHAP_KLE"], 0) - Utility.Int32Dbnull(array[0]["XUAT_BN"], 0) - Utility.Int32Dbnull(array[0]["TRA_KHOLE"], 0);
						}
						else
						{
							OrderedEnumerableRowCollection<DataRow> source = from p in dataTable.AsEnumerable()
							where Utility.Int32Dbnull(p["YYYYMMDD"], 0) < Utility.Int32Dbnull(Utility.GetYYYYMMDD(_dtmStartDate))
							orderby p["YYYYMMDD"] descending
							select p;
							if (source.Count<DataRow>() > 0)
							{
								DataRow dataRow2 = source.FirstOrDefault<DataRow>();
								array[0]["Tontruoc"] = Utility.Int32Dbnull(dataRow2["TONKC"], 0);
								array[0]["TONKC"] = Utility.Int32Dbnull(array[0]["Tontruoc"], 0) + Utility.Int32Dbnull(array[0]["NHAP_KLE"], 0) - Utility.Int32Dbnull(array[0]["XUAT_BN"], 0) - Utility.Int32Dbnull(array[0]["TRA_KHOLE"], 0);
							}
						}
						dataTable.AcceptChanges();
					}
					_dtmStartDate = _dtmStartDate.AddDays(1.0);
				}
			}
			catch
			{
			}
			finally
			{
				mDtReport = dataTable.Copy();
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00072894 File Offset: 0x00070A94
		private void ProcessDataKhole(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				int num3 = 0;
				if (mDtReport.Rows.Count == 1 && Utility.sDbnull(mDtReport.Rows[0]["YYYYMMDD"], "") == "")
				{
					mDtReport.Rows[0]["YYYYMMDD"] = num.ToString();
					mDtReport.Rows[0][TBiendongThuoc.Columns.NgayBiendong] = this.dtFromDate.Value.Date;
				}
				DataRow sourceRow = mDtReport.Rows[0];
				DateTime _dtmStartDate = this.dtFromDate.Value.Date;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_THETHUOC_TUDONGTHEMDULIEU_TUONGLAI", "0", false) == "1")
				{
					while (_dtmStartDate <= this.dtToDate.Value.Date)
					{
						DataRow[] array = mDtReport.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
						if (array.Length > 0)
						{
							dataTable.ImportRow(array[0]);
						}
						else
						{
							DataRow dataRow = dataTable.NewRow();
							Utility.CopyData(sourceRow, ref dataRow);
							dataRow["YYYYMMDD"] = Utility.GetYYYYMMDD(_dtmStartDate);
							dataRow[TBiendongThuoc.Columns.NgayBiendong] = _dtmStartDate.ToString("dd/MM/yyyy");
							dataRow["Tontruoc"] = 0;
							dataRow["NhapTuKhoChan"] = 0;
							dataRow["KPTRALAI"] = 0;
							dataRow["XUATKP"] = 0;
							dataRow["XuatBN"] = 0;
							dataRow["XuatTraKhoChan"] = 0;
							dataRow["Xuatkhac"] = 0;
							dataRow["TONKC"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						_dtmStartDate = _dtmStartDate.AddDays(1.0);
					}
				}
				else
				{
					dataTable = mDtReport.Copy();
				}
				_dtmStartDate = this.dtFromDate.Value.Date;
				while (_dtmStartDate <= this.dtToDate.Value.Date)
				{
					DataRow[] array = dataTable.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
					if (array.Length > 0)
					{
						num3++;
						if (num3 == 1)
						{
							array[0]["TONKC"] = Utility.Int32Dbnull(array[0]["Tontruoc"], 0) + Utility.Int32Dbnull(array[0]["NhapTuKhoChan"], 0) + Utility.Int32Dbnull(array[0]["KPTRALAI"], 0) - Utility.Int32Dbnull(array[0]["XUATKP"], 0) - Utility.Int32Dbnull(array[0]["XuatBN"], 0) - Utility.Int32Dbnull(array[0]["XuatTraKhoChan"], 0) - Utility.Int32Dbnull(array[0]["Xuatkhac"], 0);
						}
						else
						{
							OrderedEnumerableRowCollection<DataRow> source = from p in dataTable.AsEnumerable()
							where Utility.Int32Dbnull(p["YYYYMMDD"], 0) < Utility.Int32Dbnull(Utility.GetYYYYMMDD(_dtmStartDate))
							orderby p["YYYYMMDD"] descending
							select p;
							if (source.Count<DataRow>() > 0)
							{
								DataRow dataRow2 = source.FirstOrDefault<DataRow>();
								array[0]["Tontruoc"] = Utility.Int32Dbnull(dataRow2["TONKC"], 0);
								array[0]["TONKC"] = Utility.Int32Dbnull(array[0]["Tontruoc"], 0) + Utility.Int32Dbnull(array[0]["NhapTuKhoChan"], 0) + Utility.Int32Dbnull(array[0]["KPTRALAI"], 0) - Utility.Int32Dbnull(array[0]["XUATKP"], 0) - Utility.Int32Dbnull(array[0]["XuatBN"], 0) - Utility.Int32Dbnull(array[0]["XuatTraKhoChan"], 0) - Utility.Int32Dbnull(array[0]["Xuatkhac"], 0);
							}
						}
						dataTable.AcceptChanges();
					}
					_dtmStartDate = _dtmStartDate.AddDays(1.0);
				}
			}
			catch
			{
			}
			finally
			{
				mDtReport = dataTable.Copy();
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00072F40 File Offset: 0x00071140
		private void ProcessDataChitiet(ref DataTable mDtReport)
		{
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				int num3 = 0;
				int num4 = 0;
				foreach (object obj in mDtReport.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DateTime ngaybiendong = this.dtFromDate.Value;
					if (Utility.sDbnull(dataRow[TBiendongThuoc.Columns.NgayBiendong], "") != "")
					{
						ngaybiendong = Convert.ToDateTime(dataRow[TBiendongThuoc.Columns.NgayBiendong]);
					}
					long myId = Utility.Int64Dbnull(dataRow[TBiendongThuoc.Columns.IdBiendong], 0);
					num3++;
					if (num3 == 1)
					{
						dataRow["Toncuoi"] = Utility.Int32Dbnull(dataRow["Tondau"], 0) + Utility.Int32Dbnull(dataRow["SoLuongNhap"], 0) - Utility.Int32Dbnull(dataRow["SoLuongXuat"], 0);
					}
					else
					{
						OrderedEnumerableRowCollection<DataRow> source = from p in mDtReport.AsEnumerable()
						where Convert.ToDateTime(p[TBiendongThuoc.Columns.NgayBiendong]) <= ngaybiendong && Utility.Int64Dbnull(p[TBiendongThuoc.Columns.IdBiendong], 0) != myId && Utility.Int32Dbnull(p["processed"], 0) > 0
						orderby Utility.Int32Dbnull(p["processed"], 0) descending
						select p;
						if (source.Count<DataRow>() > 0)
						{
							DataRow dataRow2 = source.FirstOrDefault<DataRow>();
							dataRow["Tondau"] = Utility.Int32Dbnull(dataRow2["Toncuoi"], 0);
							dataRow["Toncuoi"] = Utility.Int32Dbnull(dataRow["Tondau"], 0) + Utility.Int32Dbnull(dataRow["SoLuongNhap"], 0) - Utility.Int32Dbnull(dataRow["SoLuongXuat"], 0);
						}
					}
					num4++;
					dataRow["processed"] = num4;
					mDtReport.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0007329C File Offset: 0x0007149C
		private void ProcessDataKhochan(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				if (mDtReport.Rows.Count == 1 && Utility.sDbnull(mDtReport.Rows[0]["YYYYMMDD"], "") == "")
				{
					mDtReport.Rows[0]["YYYYMMDD"] = num.ToString();
					mDtReport.Rows[0][TBiendongThuoc.Columns.NgayBiendong] = this.dtFromDate.Value.Date;
				}
				int num3 = 0;
				DataRow sourceRow = mDtReport.Rows[0];
				DateTime _dtmStartDate = this.dtFromDate.Value.Date;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_THETHUOC_TUDONGTHEMDULIEU_TUONGLAI", "0", false) == "1")
				{
					while (_dtmStartDate <= this.dtToDate.Value.Date)
					{
						DataRow[] array = mDtReport.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
						if (array.Length > 0)
						{
							dataTable.ImportRow(array[0]);
						}
						else
						{
							DataRow dataRow = dataTable.NewRow();
							Utility.CopyData(sourceRow, ref dataRow);
							dataRow["YYYYMMDD"] = Utility.GetYYYYMMDD(_dtmStartDate);
							dataRow[TBiendongThuoc.Columns.NgayBiendong] = _dtmStartDate.ToString("dd/MM/yyyy");
							dataRow["TonThangKetChuyen"] = 0;
							dataRow["TonThangTruocKetChuyen"] = 0;
							dataRow["SoLuongNhap"] = 0;
							dataRow["Tralaitukhole"] = 0;
							dataRow["SoLuongXuat"] = 0;
							dataRow["Tranhacungcap"] = 0;
							dataRow["Xuatkhac"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						_dtmStartDate = _dtmStartDate.AddDays(1.0);
					}
				}
				else
				{
					dataTable = mDtReport.Copy();
				}
				_dtmStartDate = this.dtFromDate.Value.Date;
				while (_dtmStartDate <= this.dtToDate.Value.Date)
				{
					DataRow[] array = dataTable.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
					if (array.Length > 0)
					{
						num3++;
						if (num3 == 1)
						{
							array[0]["TonThangKetChuyen"] = Utility.Int32Dbnull(array[0]["TonThangTruocKetChuyen"], 0) + Utility.Int32Dbnull(array[0]["SoLuongNhap"], 0) + Utility.Int32Dbnull(array[0]["Tralaitukhole"], 0) - Utility.Int32Dbnull(array[0]["SoLuongXuat"], 0) - Utility.Int32Dbnull(array[0]["Tranhacungcap"], 0) - Utility.Int32Dbnull(array[0]["Xuatkhac"], 0);
						}
						else
						{
							OrderedEnumerableRowCollection<DataRow> source = from p in dataTable.AsEnumerable()
							where Utility.Int32Dbnull(p["YYYYMMDD"], 0) < Utility.Int32Dbnull(Utility.GetYYYYMMDD(_dtmStartDate))
							orderby p["YYYYMMDD"] descending
							select p;
							if (source.Count<DataRow>() > 0)
							{
								DataRow dataRow2 = source.FirstOrDefault<DataRow>();
								array[0]["TonThangTruocKetChuyen"] = Utility.Int32Dbnull(dataRow2["TonThangKetChuyen"], 0);
								array[0]["TonThangKetChuyen"] = Utility.Int32Dbnull(array[0]["TonThangTruocKetChuyen"], 0) + Utility.Int32Dbnull(array[0]["SoLuongNhap"], 0) + Utility.Int32Dbnull(array[0]["Tralaitukhole"], 0) - Utility.Int32Dbnull(array[0]["SoLuongXuat"], 0) - Utility.Int32Dbnull(array[0]["Tranhacungcap"], 0) - Utility.Int32Dbnull(array[0]["Xuatkhac"], 0);
							}
						}
						dataTable.AcceptChanges();
					}
					_dtmStartDate = _dtmStartDate.AddDays(1.0);
				}
			}
			catch
			{
			}
			finally
			{
				mDtReport = dataTable.Copy();
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000738C4 File Offset: 0x00071AC4
		private void ProcessDataThethuoc(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				if (mDtReport.Rows.Count == 1 && Utility.sDbnull(mDtReport.Rows[0]["YYYYMMDD"], "") == "")
				{
					mDtReport.Rows[0]["YYYYMMDD"] = num.ToString();
					mDtReport.Rows[0][TBiendongThuoc.Columns.NgayBiendong] = this.dtFromDate.Value.Date.ToString("dd/MM/yyyy");
				}
				int num3 = 0;
				DataRow sourceRow = mDtReport.Rows[0];
				DateTime _dtmStartDate = this.dtFromDate.Value.Date;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_THETHUOC_TUDONGTHEMDULIEU_TUONGLAI", "0", false) == "1")
				{
					while (_dtmStartDate <= this.dtToDate.Value.Date)
					{
						DataRow[] array = mDtReport.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
						if (array.Length > 0)
						{
							dataTable.ImportRow(array[0]);
						}
						else
						{
							DataRow dataRow = dataTable.NewRow();
							Utility.CopyData(sourceRow, ref dataRow);
							dataRow["YYYYMMDD"] = Utility.GetYYYYMMDD(_dtmStartDate);
							dataRow[TBiendongThuoc.Columns.NgayBiendong] = _dtmStartDate.ToString("dd/MM/yyyy");
							dataRow["Xuat"] = 0;
							dataRow["Tondau"] = 0;
							dataRow["Toncuoi"] = 0;
							dataRow["Nhap"] = 0;
							dataTable.Rows.Add(dataRow);
						}
						_dtmStartDate = _dtmStartDate.AddDays(1.0);
					}
				}
				else
				{
					dataTable = mDtReport.Copy();
				}
				_dtmStartDate = this.dtFromDate.Value.Date;
				while (_dtmStartDate <= this.dtToDate.Value.Date)
				{
					DataRow[] array = dataTable.Select("YYYYMMDD=" + Utility.GetYYYYMMDD(_dtmStartDate));
					if (array.Length > 0)
					{
						num3++;
						if (num3 == 1)
						{
							array[0]["Toncuoi"] = Utility.Int32Dbnull(array[0]["Tondau"], 0) + Utility.Int32Dbnull(array[0]["Nhap"], 0) - Utility.Int32Dbnull(array[0]["Xuat"], 0);
						}
						else
						{
							OrderedEnumerableRowCollection<DataRow> source = from p in dataTable.AsEnumerable()
							where Utility.Int32Dbnull(p["YYYYMMDD"], 0) < Utility.Int32Dbnull(Utility.GetYYYYMMDD(_dtmStartDate))
							orderby p["YYYYMMDD"] descending
							select p;
							if (source.Count<DataRow>() > 0)
							{
								DataRow dataRow2 = source.FirstOrDefault<DataRow>();
								array[0]["Tondau"] = Utility.Int32Dbnull(dataRow2["Toncuoi"], 0);
								array[0]["Toncuoi"] = Utility.Int32Dbnull(array[0]["Tondau"], 0) + Utility.Int32Dbnull(array[0]["Nhap"], 0) - Utility.Int32Dbnull(array[0]["Xuat"], 0);
							}
						}
						dataTable.AcceptChanges();
					}
					_dtmStartDate = _dtmStartDate.AddDays(1.0);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				mDtReport = dataTable.Copy();
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00073E38 File Offset: 0x00072038
		private void ProcessDataThethuoc_Ngay(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				int num3 = 0;
				int num4 = 0;
				foreach (object obj in mDtReport.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DateTime ngaybiendong = Convert.ToDateTime(dataRow[TBiendongThuoc.Columns.NgayBiendong]);
					num3++;
					if (num3 == 1)
					{
						dataRow["Toncuoi"] = Utility.Int32Dbnull(dataRow["Tondau"], 0) + Utility.Int32Dbnull(dataRow["SoLuongNhap"], 0) - Utility.Int32Dbnull(dataRow["SoLuongXuat"], 0);
					}
					else
					{
						OrderedEnumerableRowCollection<DataRow> source = from p in mDtReport.AsEnumerable()
						where Convert.ToDateTime(p[TBiendongThuoc.Columns.NgayBiendong]) <= ngaybiendong && Utility.Int32Dbnull(p["processed"], 0) > 0
						orderby Utility.Int32Dbnull(p["processed"], 0) descending
						select p;
						if (source.Count<DataRow>() > 0)
						{
							DataRow dataRow2 = source.FirstOrDefault<DataRow>();
							dataRow["Tondau"] = Utility.Int32Dbnull(dataRow2["Toncuoi"], 0);
							dataRow["Toncuoi"] = Utility.Int32Dbnull(dataRow["Tondau"], 0) + Utility.Int32Dbnull(dataRow["SoLuongNhap"], 0) - Utility.Int32Dbnull(dataRow["SoLuongXuat"], 0);
						}
					}
					num4++;
					dataRow["processed"] = num4;
					mDtReport.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi:" + ex.Message);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00074144 File Offset: 0x00072344
		private void ProcessDataThethuoc_Thang(ref DataTable mDtReport)
		{
			DataTable dataTable = mDtReport.Clone();
			try
			{
				List<DataRow> list = new List<DataRow>();
				int num = Utility.Int32Dbnull(Utility.GetYYYYMM(this.dtFromDate.Value), 0);
				int num2 = Utility.Int32Dbnull(Utility.GetYYYYMMDD(this.dtToDate.Value), 0);
				if (mDtReport.Rows.Count == 1 && Utility.sDbnull(mDtReport.Rows[0]["YYYYMM"], "") == "")
				{
					mDtReport.Rows[0]["YYYYMM"] = num.ToString();
					mDtReport.Rows[0]["thang"] = num.ToString().Substring(4, 2);
					mDtReport.Rows[0]["nam"] = num.ToString().Substring(0, 4);
				}
				int num3 = 0;
				DataRow sourceRow = mDtReport.Rows[0];
				DateTime dateTime = this.dtFromDate.Value.Date;
				if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_THETHUOC_TUDONGTHEMDULIEU_TUONGLAI", "0", false) == "1")
				{
					while (dateTime <= this.dtToDate.Value.Date)
					{
						DataRow[] array = mDtReport.Select("YYYYMM=" + Utility.GetYYYYMM(dateTime));
						if (array.Length > 0)
						{
							dataTable.ImportRow(array[0]);
						}
						else
						{
							DataRow dataRow = dataTable.NewRow();
							Utility.CopyData(sourceRow, ref dataRow);
							dataRow["YYYYMM"] = Utility.GetYYYYMM(dateTime);
							dataRow["Xuat"] = 0;
							dataRow["Tondau"] = mDtReport.Rows[0]["Tondau"];
							dataRow["Toncuoi"] = 0;
							dataRow["Nhap"] = 0;
							dataRow["nam"] = Utility.GetYYYYMM(dateTime).Substring(0, 4);
							dataRow["thang"] = Utility.GetYYYYMM(dateTime).Substring(4, 2);
							dataTable.Rows.Add(dataRow);
						}
						dateTime = dateTime.AddMonths(1);
					}
				}
				else
				{
					dataTable = mDtReport.Copy();
				}
				dateTime = this.dtFromDate.Value.Date;
				while (dateTime <= this.dtToDate.Value.Date)
				{
					DataRow[] array = dataTable.Select("YYYYMM=" + Utility.GetYYYYMM(dateTime));
					if (array.Length > 0)
					{
						num3++;
						if (num3 == 1)
						{
							array[0]["Xuat"] = Utility.Int32Dbnull(array[0]["Xuat"], 0);
							array[0]["Toncuoi"] = Utility.Int32Dbnull(array[0]["Tondau"], 0) + Utility.Int32Dbnull(array[0]["Nhap"], 0) - Utility.Int32Dbnull(array[0]["Xuat"], 0);
						}
						else
						{
							DateTime date = dateTime;
							OrderedEnumerableRowCollection<DataRow> source = from p in dataTable.AsEnumerable()
							where Utility.Int32Dbnull(p["YYYYMM"], 0) < Utility.Int32Dbnull(Utility.GetYYYYMM(date))
							orderby p["YYYYMM"] descending
							select p;
							if (source.Any<DataRow>())
							{
								DataRow dataRow2 = source.FirstOrDefault<DataRow>();
								if (dataRow2 != null)
								{
									array[0]["Tondau"] = Utility.Int32Dbnull(dataRow2["Toncuoi"], 0);
								}
								array[0]["Toncuoi"] = Utility.Int32Dbnull(array[0]["Tondau"], 0) + Utility.Int32Dbnull(array[0]["Nhap"], 0) - Utility.Int32Dbnull(array[0]["Xuat"], 0);
							}
						}
						dataTable.AcceptChanges();
					}
					dateTime = dateTime.AddMonths(1);
				}
			}
			catch (Exception ex)
			{
			}
			finally
			{
				mDtReport = dataTable.Copy();
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00074660 File Offset: 0x00072860
		private void frm_thethuoc_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.cmdExit.PerformClick();
			}
			if (e.KeyCode == Keys.F4)
			{
				this.cmdBaoCao.PerformClick();
			}
			if (e.KeyCode == Keys.F5)
			{
				this.cmdExportToExcel.PerformClick();
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x000746C8 File Offset: 0x000728C8
		private void cmdExportToExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.chkThekhochitiet.Checked)
				{
					if (this.grdListChitiet.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu chi tiết để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListChitiet;
				}
				else
				{
					if (this._item.KieuKho == "CHAN" || (this.chkChanle.Enabled && this.chkChanle.Checked))
					{
						if (this.grdListKhoChan.RowCount <= 0)
						{
							Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
							return;
						}
						this.gridEXExporter1.GridEX = this.grdListKhoChan;
					}
					else if (this.grdListKhole.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
						return;
					}
					this.gridEXExporter1.GridEX = this.grdListKhole;
				}
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = string.Format("{0}.xls", this.baocaO_TIEUDE1.TIEUDE);
				if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
				{
					string fileName = this.saveFileDialog1.FileName;
					FileStream fileStream = new FileStream(fileName, FileMode.Create);
					fileStream.CanWrite.CompareTo(true);
					fileStream.CanRead.CompareTo(true);
					this.gridEXExporter1.Export(fileStream);
					fileStream.Dispose();
				}
				this.saveFileDialog1.Dispose();
				this.saveFileDialog1.Reset();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000748B4 File Offset: 0x00072AB4
		private void chkThekhoThang_CheckedChanged(object sender, EventArgs e)
		{
			this.chkSimple.Checked = (this.chkThekhochitiet.Checked = !this.chkThekhoThang.Checked);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x000748EB File Offset: 0x00072AEB
		private void radSimple_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyTieude();
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000748F8 File Offset: 0x00072AF8
		private void optThang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optThang.Checked)
			{
				this.cboThang.SelectedIndex = 0;
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0007498C File Offset: 0x00072B8C
		private void optQuy_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtFromDate.Value = value;
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00074B7C File Offset: 0x00072D7C
		private void optNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtToDate.Value = value3;
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00074C04 File Offset: 0x00072E04
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00074C8C File Offset: 0x00072E8C
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optQuy.Checked)
			{
				DateTime value = default(DateTime);
				DateTime value2 = default(DateTime);
				string text = Utility.sDbnull(this.cboQuy.SelectedValue);
				if (text != null)
				{
					if (text == "1")
					{
						value = new DateTime(this.dtpNam.Value.Year, 1, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 3, 31);
						goto IL_1C5;
					}
					if (text == "2")
					{
						value = new DateTime(this.dtpNam.Value.Year, 4, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 6, 30);
						goto IL_1C5;
					}
					if (text == "3")
					{
						value = new DateTime(this.dtpNam.Value.Year, 7, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 9, 30);
						goto IL_1C5;
					}
					if (text == "4")
					{
						value = new DateTime(this.dtpNam.Value.Year, 10, 1);
						value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
						goto IL_1C5;
					}
				}
				value = new DateTime(this.dtpNam.Value.Year, 1, 1);
				value2 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				IL_1C5:
				this.dtFromDate.Value = value;
				this.dtToDate.Value = value2;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00074E7C File Offset: 0x0007307C
		private void txtkho__OnSelectionChanged()
		{
			if (this._allowChanged)
			{
				this.SelectStock();
				this.ModifyTieude();
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00074EA4 File Offset: 0x000730A4
		private void txtkho__OnEnterMe()
		{
			if (this._allowChanged)
			{
				this.SelectStock();
				this.ModifyTieude();
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00074ECC File Offset: 0x000730CC
		private void txtkho_TextChanged(object sender, EventArgs e)
		{
			if (this._allowChanged)
			{
				this.SelectStock();
				this.ModifyTieude();
			}
		}

		// Token: 0x04000658 RID: 1624
		private readonly string _kieuKho = "ALL";

		// Token: 0x04000659 RID: 1625
		private string _kieuThuocVt = "THUOC";

		// Token: 0x0400065A RID: 1626
		private TDmucKho _item;

		// Token: 0x0400065B RID: 1627
		private bool _allowChanged;

		// Token: 0x0400065C RID: 1628
		private DataTable _mDtDrugData = new DataTable();

		// Token: 0x0400068A RID: 1674
		private HisDuocProperties HisDuocProperties;
	}
}
