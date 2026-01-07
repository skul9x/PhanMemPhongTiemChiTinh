using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Janus.Windows.UI;
using Janus.Windows.UI.Dock;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000046 RID: 70
	public class BHYT_20A : UserControl
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00084D61 File Offset: 0x00082F61
		public BHYT_20A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00084D88 File Offset: 0x00082F88
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_20A_KeyDown;
			base.Load += this.BHYT_20A_Load;
			this.optChitiet.CheckedChanged += this.optChitiet_CheckedChanged;
			this.optTonghop.CheckedChanged += this.optTonghop_CheckedChanged;
			this.txtTinhthanh._OnSelectionChanged += this.txtTinhthanh__OnSelectionChanged;
			this.txtLoaithuoc._OnSelectionChanged += this.txtLoaithuoc__OnSelectionChanged;
			this.txtLoaithuoc._OnEnterMe += this.txtLoaithuoc__OnEnterMe;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00084EC4 File Offset: 0x000830C4
		private void txtLoaithuoc__OnEnterMe()
		{
			this.AutocompleteThuocTheoLoaithuoc();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00084ECE File Offset: 0x000830CE
		private void txtLoaithuoc__OnEnter()
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00084ED1 File Offset: 0x000830D1
		private void txtLoaithuoc__OnSelectionChanged()
		{
			this.AutocompleteThuocTheoLoaithuoc();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00084EDB File Offset: 0x000830DB
		private void txtTinhthanh__OnSelectionChanged()
		{
			this.AutocompleteKCBBD();
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00084EE8 File Offset: 0x000830E8
		private void BHYT_20A_Load(object sender, EventArgs e)
		{
			this.radChonNgay.Checked = true;
			this.radChonNgay.Focus();
			this.dtpFromDate.Value = (this.dtpToDate.Value = (this.dtpNam.Value = globalVariables.SysDate));
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00084F3E File Offset: 0x0008313E
		private void optTonghop_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommands();
			this.baocaO_TIEUDE1.Init("BHYT_20A");
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00084F59 File Offset: 0x00083159
		private void optChitiet_CheckedChanged(object sender, EventArgs e)
		{
			this.ModifyCommands();
			this.baocaO_TIEUDE1.Init("BHYT_20A");
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00084F74 File Offset: 0x00083174
		public void Init()
		{
			this.log = LogManager.GetCurrentClassLogger();
			this.baocaO_TIEUDE1.Init();
			this.m_dataThuoc = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.KieuThuocvattuColumn).IsEqualTo("THUOC").ExecuteDataSet().Tables[0];
			this.Autocomplete_TinhTP();
			this.AutocompleteThuoc();
			this.AutocompleteLoaithuoc();
			this.dtpNgayIn.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			this.baocaO_TIEUDE1.Init("BHYT_20A");
			DataBinding.BindData(this.cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(new List<string>
			{
				"DV",
				"BHYT"
			}), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
			this.txtNhomBHYT.Init();
			if (this.cboTuyen.Items.Count > 0)
			{
				this.cboTuyen.SelectedIndex = 0;
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0008512C File Offset: 0x0008332C
		private void AutocompleteKCBBD()
		{
			DataTable dataTable = null;
			try
			{
				DataRow[] array = globalVariables.gv_dtDmucNoiKCBBD.Select(DmucNoiKCBBD.MaDiachinhColumn.ColumnName + "='" + Utility.DoTrim(this.txtTPCode.Text) + "'");
				if (array.Length <= 0)
				{
					this.txtTinhthanh.AutoCompleteList = null;
				}
				else
				{
					dataTable = array.CopyToDataTable<DataRow>();
					if (dataTable != null)
					{
						if (!dataTable.Columns.Contains("ShortCut"))
						{
							dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
						}
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string text = dataRow[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString().Trim());
							string text2 = dataRow[DmucNoiKCBBD.MaKcbbdColumn.ColumnName].ToString().Trim();
							string[] array2 = text.ToLower().Split(new char[]
							{
								' '
							});
							string text3 = "";
							foreach (string text4 in array2)
							{
								if (text4.Trim() != "")
								{
									text3 = text3 + text4 + " ";
								}
							}
							text2 += text3;
							foreach (string text4 in array2)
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
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucNoiKCBBD.IdKcbbdColumn.ColumnName].ToString(),
					"#",
					p[DmucNoiKCBBD.MaKcbbdColumn.ColumnName].ToString(),
					"@",
					p[DmucNoiKCBBD.TenKcbbdColumn.ColumnName].ToString(),
					"@",
					p["shortcut"].ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtKCBBD.AutoCompleteList = autoCompleteList;
				this.txtKCBBD.TextAlign = HorizontalAlignment.Center;
				this.txtKCBBD.CaseSensitive = false;
				this.txtKCBBD.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000854E0 File Offset: 0x000836E0
		private void Autocomplete_TinhTP()
		{
			DataTable dataTable = null;
			try
			{
				dataTable = new Select(new string[]
				{
					DmucDiachinh.Columns.TenDiachinh,
					DmucDiachinh.Columns.MaDiachinh
				}).From(DmucDiachinh.Schema).Where(DmucDiachinh.Columns.LoaiDiachinh).IsEqualTo(0).ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString().Trim());
						string text2 = dataRow[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString().Trim();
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
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"#",
					p[DmucDiachinh.MaDiachinhColumn.ColumnName].ToString(),
					"@",
					p[DmucDiachinh.TenDiachinhColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtTinhthanh.AutoCompleteList = autoCompleteList;
				this.txtTinhthanh.TextAlign = HorizontalAlignment.Center;
				this.txtTinhthanh.CaseSensitive = false;
				this.txtTinhthanh.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00085888 File Offset: 0x00083A88
		private void AutocompleteLoaithuoc()
		{
			DataTable dataTable = null;
			try
			{
				dataTable = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.KieuThuocvattuColumn).IsEqualTo("THUOC").ExecuteDataSet().Tables[0];
				if (dataTable != null)
				{
					if (!dataTable.Columns.Contains("ShortCut"))
					{
						dataTable.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString().Trim() + " " + Utility.Bodau(dataRow[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString().Trim());
						string text2 = dataRow[DmucLoaithuoc.MaLoaithuocColumn.ColumnName].ToString().Trim();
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
				EnumerableRowCollection<string> source = from p in dataTable.AsEnumerable()
				select string.Concat(new string[]
				{
					p[DmucLoaithuoc.IdLoaithuocColumn.ColumnName].ToString(),
					"#",
					p[DmucLoaithuoc.MaLoaithuocColumn.ColumnName].ToString(),
					"@",
					p[DmucLoaithuoc.TenLoaithuocColumn.ColumnName].ToString(),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.txtLoaithuoc.AutoCompleteList = autoCompleteList;
				this.txtLoaithuoc.TextAlign = HorizontalAlignment.Center;
				this.txtLoaithuoc.CaseSensitive = false;
				this.txtLoaithuoc.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00085B80 File Offset: 0x00083D80
		private void AutocompleteThuocTheoLoaithuoc()
		{
			try
			{
				DataRow[] array = this.m_dataThuoc.Select((Utility.Int32Dbnull(this.txtdrugtype_id.Text, -1) == -1) ? "1=1" : (DmucThuoc.IdLoaithuocColumn.ColumnName + "=" + Utility.DoTrim(this.txtdrugtype_id.Text)));
				if (array.Length <= 0)
				{
					this.txtthuoc.dtData = null;
					this.txtthuoc.ChangeDataSource();
					this.txtthuoc.setDefaultValue();
					this.txtthuoc._Text = "";
				}
				else
				{
					DataTable dataTable = array.CopyToDataTable<DataRow>();
					if (dataTable.Select((Utility.Int32Dbnull(this.txtDrugID.Text, -1) == -1) ? "1=1" : (DmucThuoc.IdThuocColumn.ColumnName + "=" + Utility.Int32Dbnull(this.txtDrugID.Text, -1))).Length <= 0)
					{
						this.txtthuoc.dtData = null;
						this.txtthuoc.ChangeDataSource();
						this.txtthuoc.setDefaultValue();
						this.txtthuoc._Text = "";
					}
					else if (dataTable != null)
					{
						if (dataTable == null || dataTable.Rows.Count == 0)
						{
							this.txtthuoc.dtData = null;
							this.txtthuoc.ChangeDataSource();
							this.txtthuoc.setDefaultValue();
							this.txtthuoc._Text = "";
						}
						else
						{
							this.txtthuoc.dtData = dataTable;
							this.txtthuoc.ChangeDataSource();
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00085D88 File Offset: 0x00083F88
		private void AutocompleteThuoc()
		{
			try
			{
				if (this.m_dataThuoc == null)
				{
					this.txtthuoc.dtData = null;
				}
				else
				{
					this.txtthuoc.dtData = this.m_dataThuoc;
					this.txtthuoc.ChangeDataSource();
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00085DF0 File Offset: 0x00083FF0
		private void BHYT_20A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00085E1C File Offset: 0x0008401C
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.radTheo20AHD.Checked)
				{
					this.gridEXExporter1.GridEX = this.grdExcel;
					if (this.gridEXExporter1.GridEX.RowCount <= 0)
					{
						Utility.ShowMsg("Không có dữ liệu", "Thông báo");
					}
					else
					{
						this.saveFileDialog1.Filter = "Excel File(*.xlsx)|*.xls";
						this.saveFileDialog1.FileName = "BaoCaoBHYT-19a.xlsx";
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
				}
				else
				{
					string text = "BHYT_20A_EXCEL";
					string pathExcel = Utility.GetPathExcel(text);
					C1XLBook c1XLBook = new C1XLBook();
					c1XLBook.Load(pathExcel);
					c1XLBook.DefaultFont = new Font("Time New Roman", 11f, FontStyle.Regular);
					XLSheet xlsheet = c1XLBook.Sheets[0];
					DataTable dataTH = this.m_dataTH;
					int num = 5;
					int num2 = 0;
					string value = string.Format("Từ ngày {0} đến ngày {1}. Tuyến {2}", this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"), this.cboTuyen.Text);
					xlsheet[3, num2].SetValue(value, HamDungChung.styleStringCenter(c1XLBook));
					int num3 = 1;
					if (this.chktuyen.Checked)
					{
						for (int i = 0; i < dataTH.Rows.Count; i++)
						{
							if (i == 0)
							{
								xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num++;
								xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["loai_thuoc"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
								num3++;
								num++;
							}
							else
							{
								if (dataTH.Rows[i]["DoiTuong"].ToString() != dataTH.Rows[i - 1]["DoiTuong"].ToString())
								{
									xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["DoiTuong"]), HamDungChung.styleStringLeft_Bold(c1XLBook));
									num++;
									xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["loai_thuoc"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
									num3++;
									num++;
								}
								if (dataTH.Rows[i]["id_loaithuoc"].ToString() != dataTH.Rows[i - 1]["id_loaithuoc"].ToString())
								{
									xlsheet[num, num2].SetValue(string.Format("{0}.{1}", num3, Convert.ToString(dataTH.Rows[i]["loai_thuoc"])), HamDungChung.styleStringLeft_Bold(c1XLBook));
									num3++;
									num++;
								}
							}
							xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QD40"]), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QDTinh"]), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTH.Rows[i]["hoat_chat"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 3].SetValue(Convert.ToString(dataTH.Rows[i]["ten_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 4].SetValue(Convert.ToString(dataTH.Rows[i]["dang_baoche"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 5].SetValue(Convert.ToString(dataTH.Rows[i]["ham_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 6].SetValue(Convert.ToString(dataTH.Rows[i]["so_dangky"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 7].SetValue(Convert.ToString(dataTH.Rows[i]["ten_donvitinh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Rows[i]["so_luong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTH.Rows[i]["so_luongnt"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTH.Rows[i]["don_gia"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							num++;
						}
					}
					else
					{
						for (int i = 0; i < dataTH.Rows.Count; i++)
						{
							xlsheet[num, num2].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QD40"]), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num, num2 + 1].SetValue(Convert.ToString(dataTH.Rows[i]["ma_QDTinh"]), HamDungChung.styleStringCenter(c1XLBook));
							xlsheet[num, num2 + 2].SetValue(Convert.ToString(dataTH.Rows[i]["hoat_chat"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 3].SetValue(Convert.ToString(dataTH.Rows[i]["ten_bhyt"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 4].SetValue(Convert.ToString(dataTH.Rows[i]["dang_baoche"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 5].SetValue(Convert.ToString(dataTH.Rows[i]["ham_luong"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 6].SetValue(Convert.ToString(dataTH.Rows[i]["so_dangky"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 7].SetValue(Convert.ToString(dataTH.Rows[i]["ten_donvitinh"]), HamDungChung.styleStringLeft(c1XLBook));
							xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Rows[i]["so_luong"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTH.Rows[i]["so_luongnt"]), HamDungChung.styleNumber(c1XLBook));
							xlsheet[num, num2 + 10].SetValue(Convert.ToDecimal(dataTH.Rows[i]["don_gia"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTH.Rows[i]["thanh_tien"]), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
							num++;
						}
					}
					xlsheet[num, num2 + 8].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(so_luong)", "1=1")), HamDungChung.styleNumber(c1XLBook));
					xlsheet[num, num2 + 9].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(so_luongnt)", "1=1")), HamDungChung.styleNumber(c1XLBook));
					xlsheet[num, num2 + 11].SetValue(Convert.ToDecimal(dataTH.Compute("Sum(thanh_tien)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					string value2 = string.Format("Ngày {0} tháng {1} năm {2}", this.dtpNgayIn.Value.Day, this.dtpNgayIn.Value.Month, this.dtpNgayIn.Value.Year);
					xlsheet[num + 2, 10].SetValue(value2, HamDungChung.styleStringCenter_UnBorder(c1XLBook));
					xlsheet[num + 3, 2].SetValue("NGƯỜI LẬP BẢNG", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num + 3, 6].SetValue("PHÒNG TÀI CHÍNH KẾ TOÁN", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					xlsheet[num + 3, 10].SetValue("GIÁM ĐỐC BỆNH VIỆN", HamDungChung.styleDecimalBoldAllBorder_Money(c1XLBook));
					string text2 = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
					string path = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					c1XLBook.Save(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text,
						text2,
						".xls"
					}));
					Process.Start(new ProcessStartInfo(string.Concat(new string[]
					{
						AppDomain.CurrentDomain.BaseDirectory,
						"\\TemplateExcel\\ExportExcel\\",
						text,
						text2,
						".xls"
					})));
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi: " + ex.Message);
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00086A4C File Offset: 0x00084C4C
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00086A57 File Offset: 0x00084C57
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00086A64 File Offset: 0x00084C64
		private void PrintReport(bool view)
		{
			try
			{
				this.prgBar.Visible = true;
				if (this.m_dataTH != null)
				{
					string text;
					if (this.chktuyen.Checked)
					{
						text = "BHYT_20A_PHANTUYEN";
					}
					else
					{
						text = "BHYT_20A";
					}
					if (this.m_dataTH.Rows.Count > 0 && this.m_dataTH.Columns.Count > 0)
					{
						string text2 = "";
						string path = "";
						ReportDocument report = Utility.GetReport(text, ref text2, ref path);
						if (report != null)
						{
							frmPrintPreview frmPrintPreview = new frmPrintPreview(Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE), report, true, true);
							if (this.m_dataTH.Rows.Count > 0)
							{
								Utility.UpdateLogotoDatatable(ref this.m_dataTH);
								frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
								frmPrintPreview.mv_sReportCode = text;
								report.SetDataSource(this.m_dataTH);
								Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
								Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
								Utility.SetParameterValue(report, "ReportCondition", this.GetReportCondition());
								Utility.SetParameterValue(report, "NTN", Utility.FormatDateTimeWithThanhPho(this.dtpNgayIn.Value));
								Utility.SetParameterValue(report, "sBangChu", new MoneyByLetter().sMoneyToLetter(this.SumOfTotal(this.m_dataTH)));
								Utility.SetParameterValue(report, "sTitleReport", this.baocaO_TIEUDE1.TIEUDE);
								frmPrintPreview.crptViewer.ReportSource = report;
								if (view)
								{
									frmPrintPreview.ShowDialog();
								}
								else
								{
									report.PrintOptions.PaperSize = PaperSize.PaperA4;
									report.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
									report.PrintToPrinter(1, false, 1, 1);
								}
								this.prgBar.Visible = false;
							}
						}
					}
				}
			}
			catch (Exception argument)
			{
				this.log.Error<Exception>("Loi trong qua trinh in bao cao : (0)", argument);
				this.prgBar.Visible = false;
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00086CAC File Offset: 0x00084EAC
		private string GetReportCondition()
		{
			string text = "";
			string text2 = text;
			text = string.Concat(new string[]
			{
				text2,
				"Từ ngày ",
				this.dtpFromDate.Value.ToString("dd/MM/yyyy"),
				" đến ngày ",
				this.dtpToDate.Value.ToString("dd/MM/yyyy")
			});
			return text + (("Nhóm BHYT: " + this.txtNhomBHYT.myCode == "-1") ? "Tất cả" : (this.txtNhomBHYT.Text + "; Tuyến: " + this.cboTuyen.Text + " ;"));
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00086D78 File Offset: 0x00084F78
		private string SumOfTotal(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.Compute("SUM(THANH_TIEN)", "1=1"));
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00086D9F File Offset: 0x00084F9F
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.LoadTH();
			this.ModifyCommands();
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00086DB0 File Offset: 0x00084FB0
		private void LoadTH()
		{
			try
			{
				if (this.chktuyen.Checked)
				{
					this.m_dataTH = new BAOCAO_BHYT().BHYT_20A_PHANTUYEN(this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"), "BHYT", new int?(-1), new int?(Utility.Int32Dbnull(this.txtDrugID.Text, -1)), new short?(Utility.Int16Dbnull(this.txtdrugtype_id.Text, -1)), this.txtNhomBHYT.myCode, new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedValue, -1)), Utility.sDbnull(globalVariables.gv_strNoiDKKCBBD, "01"), globalVariables.gv_strNoicapBHYT, Utility.sDbnull(this.txtKCBBDCode.Text, -1), this.chkKhacMa.Checked ? "KHAC" : "BANG", new int?(-1));
					THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT20A_PHANTUYEN.xml");
					Utility.SetDataSourceForDataGridEx(this.grdListPhanTuyen, this.m_dataTH, true, true, "1=1", "");
					this.grdExcel.DataSource = this.m_dataTH;
				}
				else
				{
					this.m_dataTH = new BAOCAO_BHYT().BHYT_20A(this.dtpFromDate.Value.ToString("dd/MM/yyyy"), this.dtpToDate.Value.ToString("dd/MM/yyyy"), "BHYT", new int?(-1), new int?(Utility.Int32Dbnull(this.txtDrugID.Text, -1)), new short?(Utility.Int16Dbnull(this.txtdrugtype_id.Text, -1)), this.txtNhomBHYT.myCode, new int?(Utility.Int32Dbnull(this.cboTuyen.SelectedValue, -1)), Utility.sDbnull(globalVariables.gv_strNoiDKKCBBD, "01"), globalVariables.gv_strNoicapBHYT, Utility.sDbnull(this.txtKCBBDCode.Text, -1), this.chkKhacMa.Checked ? "KHAC" : "BANG", new int?(-1));
					THU_VIEN_CHUNG.CreateXML(this.m_dataTH, "BHYT20A.xml");
					Utility.SetDataSourceForDataGridEx(this.grdList, this.m_dataTH, true, true, "1=1", "");
					this.grdExcel.DataSource = this.m_dataTH;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00087070 File Offset: 0x00085270
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this.m_dataTH != null && this.m_dataTH.Rows.Count > 0);
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000870D8 File Offset: 0x000852D8
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00087124 File Offset: 0x00085324
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0008716D File Offset: 0x0008536D
		private void baocaO_TIEUDE1_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00087170 File Offset: 0x00085370
		private void radChonQuy_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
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
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00087360 File Offset: 0x00085560
		private void radChonThang_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				this.cboThang.SelectedIndex = 0;
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000873F4 File Offset: 0x000855F4
		private void radChonNam_CheckedChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0008747C File Offset: 0x0008567C
		private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonThang.Checked)
			{
				object selectedValue = this.cboThang.SelectedValue;
				DateTime value = new DateTime(this.dtpNam.Value.Year, Utility.Int32Dbnull(selectedValue), 1);
				this.dtpFromDate.Value = value;
				DateTime value2 = value.AddMonths(1).AddDays(-1.0);
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00087504 File Offset: 0x00085704
		private void cboQuy_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.radChonQuy.Checked)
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
				this.dtpFromDate.Value = value;
				this.dtpToDate.Value = value2;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000876F4 File Offset: 0x000858F4
		private void dtpNam_ValueChanged(object sender, EventArgs e)
		{
			if (this.radChonNam.Checked)
			{
				DateTime value = this.dtpNam.Value;
				DateTime value2 = new DateTime(this.dtpNam.Value.Year, 1, 1);
				this.dtpFromDate.Value = value2;
				DateTime value3 = new DateTime(this.dtpNam.Value.Year, 12, 31);
				this.dtpToDate.Value = value3;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0008777C File Offset: 0x0008597C
		private void chktuyen_CheckedChanged(object sender, EventArgs e)
		{
			if (this.chktuyen.Checked)
			{
				this.m_dataTH = null;
				this.grdList.DataSource = (this.grdListPhanTuyen.DataSource = null);
				this.grdList.SendToBack();
				this.grdListPhanTuyen.BringToFront();
			}
			else
			{
				this.m_dataTH = null;
				this.grdList.DataSource = (this.grdListPhanTuyen.DataSource = null);
				this.grdListPhanTuyen.SendToBack();
				this.grdList.BringToFront();
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00087818 File Offset: 0x00085A18
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00087850 File Offset: 0x00085A50
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_20A));
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem2 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem3 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem4 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem5 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem6 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem7 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem8 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem9 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem10 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem11 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem12 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem13 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem14 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem15 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem16 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem17 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem18 = new UIComboBoxItem();
			UIComboBoxItem uicomboBoxItem19 = new UIComboBoxItem();
			GridEXLayout gridEXLayout = new GridEXLayout();
			GridEXLayout gridEXLayout2 = new GridEXLayout();
			GridEXLayout gridEXLayout3 = new GridEXLayout();
			this.pnlHeader = new Panel();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.pnlSearch = new Panel();
			this.chktuyen = new UICheckBox();
			this.radChonNgay = new UIRadioButton();
			this.cboQuy = new UIComboBox();
			this.radChonNam = new UIRadioButton();
			this.radChonQuy = new UIRadioButton();
			this.radChonThang = new UIRadioButton();
			this.dtpNam = new CalendarCombo();
			this.cboThang = new UIComboBox();
			this.cboTuyen = new UIComboBox();
			this.txtNhomBHYT = new AutoCompleteTextbox_Danhmucchung();
			this.groupBox1 = new GroupBox();
			this.optChitiet = new RadioButton();
			this.txtKCBBDCode = new TextBox();
			this.optTonghop = new RadioButton();
			this.txtdrugtype_id = new TextBox();
			this.txtTPCode = new TextBox();
			this.txtDrugtypeCode = new TextBox();
			this.txtDrugID = new TextBox();
			this.txtDrugCode = new TextBox();
			this.label1 = new Label();
			this.cboObjectType = new ComboBox();
			this.label4 = new Label();
			this.txtTinhthanh = new AutoCompleteTextbox();
			this.label6 = new Label();
			this.txtKCBBD = new AutoCompleteTextbox();
			this.chkKhacMa = new UICheckBox();
			this.txtLoaithuoc = new AutoCompleteTextbox();
			this.txtthuoc = new AutoCompleteTextbox_Thuoc();
			this.label8 = new Label();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.dtpFromDate = new CalendarCombo();
			this.label9 = new Label();
			this.label2 = new Label();
			this.pnlfunctions = new Panel();
			this.uiGroupBox1 = new UIGroupBox();
			this.radTheo3360 = new RadioButton();
			this.radTheo20AHD = new RadioButton();
			this.dtpNgayIn = new CalendarCombo();
			this.label5 = new Label();
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.grdList = new GridEX();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.saveFileDialog1 = new SaveFileDialog();
			this.grdListPhanTuyen = new GridEX();
			this.grdExcel = new GridEX();
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlfunctions.SuspendLayout();
			((ISupportInitialize)this.uiGroupBox1).BeginInit();
			this.uiGroupBox1.SuspendLayout();
			((ISupportInitialize)this.grdList).BeginInit();
			((ISupportInitialize)this.grdListPhanTuyen).BeginInit();
			((ISupportInitialize)this.grdExcel).BeginInit();
			base.SuspendLayout();
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(1024, 37);
			this.pnlHeader.TabIndex = 5;
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT21A";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(1024, 33);
			this.baocaO_TIEUDE1.TabIndex = 1;
			this.baocaO_TIEUDE1.TIEUDE = "THỐNG KÊ TÌNH HÌNH DỊCH VỤ KỸ THUẬT";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.Load += this.baocaO_TIEUDE1_Load;
			this.pnlSearch.Controls.Add(this.chktuyen);
			this.pnlSearch.Controls.Add(this.radChonNgay);
			this.pnlSearch.Controls.Add(this.cboQuy);
			this.pnlSearch.Controls.Add(this.radChonNam);
			this.pnlSearch.Controls.Add(this.radChonQuy);
			this.pnlSearch.Controls.Add(this.radChonThang);
			this.pnlSearch.Controls.Add(this.dtpNam);
			this.pnlSearch.Controls.Add(this.cboThang);
			this.pnlSearch.Controls.Add(this.cboTuyen);
			this.pnlSearch.Controls.Add(this.txtNhomBHYT);
			this.pnlSearch.Controls.Add(this.groupBox1);
			this.pnlSearch.Controls.Add(this.txtTinhthanh);
			this.pnlSearch.Controls.Add(this.label6);
			this.pnlSearch.Controls.Add(this.txtKCBBD);
			this.pnlSearch.Controls.Add(this.chkKhacMa);
			this.pnlSearch.Controls.Add(this.txtLoaithuoc);
			this.pnlSearch.Controls.Add(this.txtthuoc);
			this.pnlSearch.Controls.Add(this.label8);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Controls.Add(this.label9);
			this.pnlSearch.Controls.Add(this.label2);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 37);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(1024, 61);
			this.pnlSearch.TabIndex = 9;
			this.chktuyen.Checked = true;
			this.chktuyen.CheckState = CheckState.Checked;
			this.chktuyen.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chktuyen.ForeColor = Color.Black;
			this.chktuyen.Location = new Point(631, 5);
			this.chktuyen.Name = "chktuyen";
			this.chktuyen.Size = new Size(251, 23);
			this.chktuyen.TabIndex = 300;
			this.chktuyen.TabStop = false;
			this.chktuyen.Text = "Phân tuyến";
			this.chktuyen.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.chktuyen.CheckedChanged += this.chktuyen_CheckedChanged;
			this.radChonNgay.Checked = true;
			this.radChonNgay.Location = new Point(3, 28);
			this.radChonNgay.Name = "radChonNgay";
			this.radChonNgay.Size = new Size(82, 23);
			this.radChonNgay.TabIndex = 291;
			this.radChonNgay.TabStop = true;
			this.radChonNgay.Text = "Chọn ngày ";
			this.radChonNgay.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.cboQuy.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem.FormatStyle.Alpha = 0;
			uicomboBoxItem.IsSeparator = false;
			uicomboBoxItem.Text = "Quý 1";
			uicomboBoxItem.Value = 1;
			uicomboBoxItem2.FormatStyle.Alpha = 0;
			uicomboBoxItem2.IsSeparator = false;
			uicomboBoxItem2.Text = "Quý 2";
			uicomboBoxItem2.Value = 2;
			uicomboBoxItem3.FormatStyle.Alpha = 0;
			uicomboBoxItem3.IsSeparator = false;
			uicomboBoxItem3.Text = "Quý 3";
			uicomboBoxItem3.Value = 3;
			uicomboBoxItem4.FormatStyle.Alpha = 0;
			uicomboBoxItem4.IsSeparator = false;
			uicomboBoxItem4.Text = "Quý 4";
			uicomboBoxItem4.Value = 4;
			this.cboQuy.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem,
				uicomboBoxItem2,
				uicomboBoxItem3,
				uicomboBoxItem4
			});
			this.cboQuy.Location = new Point(268, 4);
			this.cboQuy.Name = "cboQuy";
			this.cboQuy.Size = new Size(101, 21);
			this.cboQuy.TabIndex = 286;
			this.cboQuy.Text = "Chọn Quý";
			this.cboQuy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboQuy.SelectedIndexChanged += this.cboQuy_SelectedIndexChanged;
			this.radChonNam.Location = new Point(373, 4);
			this.radChonNam.Name = "radChonNam";
			this.radChonNam.Size = new Size(82, 23);
			this.radChonNam.TabIndex = 290;
			this.radChonNam.Text = "Chọn Năm";
			this.radChonNam.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonNam.CheckedChanged += this.radChonNam_CheckedChanged;
			this.radChonQuy.Location = new Point(194, 4);
			this.radChonQuy.Name = "radChonQuy";
			this.radChonQuy.Size = new Size(82, 23);
			this.radChonQuy.TabIndex = 289;
			this.radChonQuy.Text = "Chọn Quý";
			this.radChonQuy.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonQuy.CheckedChanged += this.radChonQuy_CheckedChanged;
			this.radChonThang.Location = new Point(3, 4);
			this.radChonThang.Name = "radChonThang";
			this.radChonThang.Size = new Size(82, 23);
			this.radChonThang.TabIndex = 288;
			this.radChonThang.Text = "Chọn tháng";
			this.radChonThang.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.radChonThang.CheckedChanged += this.radChonThang_CheckedChanged;
			this.dtpNam.CustomFormat = "yyyy ";
			this.dtpNam.DateFormat = DateFormat.Custom;
			this.dtpNam.DropDownCalendar.Name = "";
			this.dtpNam.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpNam.Location = new Point(461, 4);
			this.dtpNam.Name = "dtpNam";
			this.dtpNam.ShowUpDown = true;
			this.dtpNam.Size = new Size(75, 21);
			this.dtpNam.TabIndex = 287;
			this.dtpNam.UseCompatibleTextRendering = true;
			this.dtpNam.Value = new DateTime(2014, 1, 1, 0, 0, 0, 0);
			this.dtpNam.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
			this.dtpNam.ValueChanged += this.dtpNam_ValueChanged;
			this.cboThang.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			uicomboBoxItem5.FormatStyle.Alpha = 0;
			uicomboBoxItem5.IsSeparator = false;
			uicomboBoxItem5.Text = "Tháng 1";
			uicomboBoxItem5.Value = "1";
			uicomboBoxItem6.FormatStyle.Alpha = 0;
			uicomboBoxItem6.IsSeparator = false;
			uicomboBoxItem6.Text = "Tháng 2";
			uicomboBoxItem6.Value = "2";
			uicomboBoxItem7.FormatStyle.Alpha = 0;
			uicomboBoxItem7.IsSeparator = false;
			uicomboBoxItem7.Text = "Tháng 3";
			uicomboBoxItem7.Value = "3";
			uicomboBoxItem8.FormatStyle.Alpha = 0;
			uicomboBoxItem8.IsSeparator = false;
			uicomboBoxItem8.Text = "Tháng 4";
			uicomboBoxItem8.Value = "4";
			uicomboBoxItem9.FormatStyle.Alpha = 0;
			uicomboBoxItem9.IsSeparator = false;
			uicomboBoxItem9.Text = "Tháng 5";
			uicomboBoxItem9.Value = "5";
			uicomboBoxItem10.FormatStyle.Alpha = 0;
			uicomboBoxItem10.IsSeparator = false;
			uicomboBoxItem10.Text = "Tháng 6";
			uicomboBoxItem10.Value = "6";
			uicomboBoxItem11.FormatStyle.Alpha = 0;
			uicomboBoxItem11.IsSeparator = false;
			uicomboBoxItem11.Text = "Tháng 7";
			uicomboBoxItem11.Value = "7";
			uicomboBoxItem12.FormatStyle.Alpha = 0;
			uicomboBoxItem12.IsSeparator = false;
			uicomboBoxItem12.Text = "Tháng 8";
			uicomboBoxItem12.Value = "8";
			uicomboBoxItem13.FormatStyle.Alpha = 0;
			uicomboBoxItem13.IsSeparator = false;
			uicomboBoxItem13.Text = "Tháng 9";
			uicomboBoxItem13.Value = "9";
			uicomboBoxItem14.FormatStyle.Alpha = 0;
			uicomboBoxItem14.IsSeparator = false;
			uicomboBoxItem14.Text = "Tháng 10";
			uicomboBoxItem14.Value = "10";
			uicomboBoxItem15.FormatStyle.Alpha = 0;
			uicomboBoxItem15.IsSeparator = false;
			uicomboBoxItem15.Text = "Tháng 11";
			uicomboBoxItem15.Value = "11";
			uicomboBoxItem16.FormatStyle.Alpha = 0;
			uicomboBoxItem16.IsSeparator = false;
			uicomboBoxItem16.Text = "Tháng 12";
			uicomboBoxItem16.Value = "12";
			this.cboThang.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem5,
				uicomboBoxItem6,
				uicomboBoxItem7,
				uicomboBoxItem8,
				uicomboBoxItem9,
				uicomboBoxItem10,
				uicomboBoxItem11,
				uicomboBoxItem12,
				uicomboBoxItem13,
				uicomboBoxItem14,
				uicomboBoxItem15,
				uicomboBoxItem16
			});
			this.cboThang.Location = new Point(91, 4);
			this.cboThang.Name = "cboThang";
			this.cboThang.Size = new Size(100, 21);
			this.cboThang.TabIndex = 285;
			this.cboThang.Text = "Chọn tháng";
			this.cboThang.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.cboThang.SelectedIndexChanged += this.cboThang_SelectedIndexChanged;
			this.cboTuyen.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
			this.cboTuyen.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			uicomboBoxItem17.FormatStyle.Alpha = 0;
			uicomboBoxItem17.IsSeparator = false;
			uicomboBoxItem17.Text = "Tất cả";
			uicomboBoxItem17.Value = -1;
			uicomboBoxItem18.FormatStyle.Alpha = 0;
			uicomboBoxItem18.IsSeparator = false;
			uicomboBoxItem18.Text = "Đúng tuyến";
			uicomboBoxItem18.Value = 1;
			uicomboBoxItem19.FormatStyle.Alpha = 0;
			uicomboBoxItem19.IsSeparator = false;
			uicomboBoxItem19.Text = "Trái tuyến";
			uicomboBoxItem19.Value = 0;
			this.cboTuyen.Items.AddRange(new UIComboBoxItem[]
			{
				uicomboBoxItem17,
				uicomboBoxItem18,
				uicomboBoxItem19
			});
			this.cboTuyen.Location = new Point(865, 4);
			this.cboTuyen.Name = "cboTuyen";
			this.cboTuyen.SelectedIndex = 0;
			this.cboTuyen.Size = new Size(10, 21);
			this.cboTuyen.TabIndex = 278;
			this.cboTuyen.TabStop = false;
			this.cboTuyen.Text = "Tất cả";
			this.cboTuyen.Visible = false;
			this.cboTuyen.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
			this.txtNhomBHYT._backcolor = Color.FromArgb(192, 255, 255);
			this.txtNhomBHYT._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtNhomBHYT._TextAlign = HorizontalAlignment.Left;
			this.txtNhomBHYT.AddValues = true;
			this.txtNhomBHYT.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtNhomBHYT.AutoCompleteList");
			this.txtNhomBHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtNhomBHYT.CaseSensitive = false;
			this.txtNhomBHYT.CompareNoID = true;
			this.txtNhomBHYT.DefaultCode = "-1";
			this.txtNhomBHYT.DefaultID = "-1";
			this.txtNhomBHYT.Drug_ID = null;
			this.txtNhomBHYT.ExtraWidth = 100;
			this.txtNhomBHYT.FillValueAfterSelect = false;
			this.txtNhomBHYT.LOAI_DANHMUC = "NHOMBHYT";
			this.txtNhomBHYT.Location = new Point(862, 7);
			this.txtNhomBHYT.MaxHeight = 300;
			this.txtNhomBHYT.MinTypedCharacters = 2;
			this.txtNhomBHYT.MyCode = "-1";
			this.txtNhomBHYT.MyID = "-1";
			this.txtNhomBHYT.Name = "txtNhomBHYT";
			this.txtNhomBHYT.RaiseEvent = false;
			this.txtNhomBHYT.RaiseEventEnter = false;
			this.txtNhomBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhomBHYT.SelectedIndex = -1;
			this.txtNhomBHYT.Size = new Size(10, 21);
			this.txtNhomBHYT.splitChar = '@';
			this.txtNhomBHYT.splitCharIDAndCode = '#';
			this.txtNhomBHYT.TabIndex = 5;
			this.txtNhomBHYT.TakeCode = false;
			this.txtNhomBHYT.txtMyCode = null;
			this.txtNhomBHYT.txtMyCode_Edit = null;
			this.txtNhomBHYT.txtMyID = null;
			this.txtNhomBHYT.txtMyID_Edit = null;
			this.txtNhomBHYT.txtMyName = null;
			this.txtNhomBHYT.txtMyName_Edit = null;
			this.txtNhomBHYT.txtNext = null;
			this.groupBox1.Controls.Add(this.optChitiet);
			this.groupBox1.Controls.Add(this.txtKCBBDCode);
			this.groupBox1.Controls.Add(this.optTonghop);
			this.groupBox1.Controls.Add(this.txtdrugtype_id);
			this.groupBox1.Controls.Add(this.txtTPCode);
			this.groupBox1.Controls.Add(this.txtDrugtypeCode);
			this.groupBox1.Controls.Add(this.txtDrugID);
			this.groupBox1.Controls.Add(this.txtDrugCode);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.cboObjectType);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.groupBox1.Location = new Point(865, 9);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(10, 17);
			this.groupBox1.TabIndex = 93;
			this.groupBox1.TabStop = false;
			this.groupBox1.Visible = false;
			this.optChitiet.AutoSize = true;
			this.optChitiet.Location = new Point(108, 13);
			this.optChitiet.Name = "optChitiet";
			this.optChitiet.Size = new Size(63, 19);
			this.optChitiet.TabIndex = 1;
			this.optChitiet.Text = "Chi tiết";
			this.optChitiet.UseVisualStyleBackColor = true;
			this.txtKCBBDCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBDCode.Location = new Point(449, 11);
			this.txtKCBBDCode.Name = "txtKCBBDCode";
			this.txtKCBBDCode.Size = new Size(49, 21);
			this.txtKCBBDCode.TabIndex = 99;
			this.txtKCBBDCode.Text = "-1";
			this.optTonghop.AutoSize = true;
			this.optTonghop.Checked = true;
			this.optTonghop.Location = new Point(24, 12);
			this.optTonghop.Name = "optTonghop";
			this.optTonghop.Size = new Size(78, 19);
			this.optTonghop.TabIndex = 0;
			this.optTonghop.TabStop = true;
			this.optTonghop.Text = "Tổng hợp";
			this.optTonghop.UseVisualStyleBackColor = true;
			this.txtdrugtype_id.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtdrugtype_id.Location = new Point(177, 13);
			this.txtdrugtype_id.Name = "txtdrugtype_id";
			this.txtdrugtype_id.Size = new Size(49, 21);
			this.txtdrugtype_id.TabIndex = 111;
			this.txtdrugtype_id.Text = "-1";
			this.txtTPCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTPCode.Location = new Point(394, 11);
			this.txtTPCode.Name = "txtTPCode";
			this.txtTPCode.Size = new Size(49, 21);
			this.txtTPCode.TabIndex = 98;
			this.txtTPCode.Text = "-1";
			this.txtDrugtypeCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDrugtypeCode.Location = new Point(232, 13);
			this.txtDrugtypeCode.Name = "txtDrugtypeCode";
			this.txtDrugtypeCode.Size = new Size(49, 21);
			this.txtDrugtypeCode.TabIndex = 108;
			this.txtDrugtypeCode.Text = "-1";
			this.txtDrugID.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDrugID.Location = new Point(284, 13);
			this.txtDrugID.Name = "txtDrugID";
			this.txtDrugID.Size = new Size(49, 21);
			this.txtDrugID.TabIndex = 109;
			this.txtDrugID.Text = "-1";
			this.txtDrugCode.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtDrugCode.Location = new Point(339, 12);
			this.txtDrugCode.Name = "txtDrugCode";
			this.txtDrugCode.Size = new Size(49, 21);
			this.txtDrugCode.TabIndex = 110;
			this.txtDrugCode.Text = "-1";
			this.label1.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label1.ForeColor = Color.Black;
			this.label1.Location = new Point(440, 19);
			this.label1.Name = "label1";
			this.label1.Size = new Size(73, 23);
			this.label1.TabIndex = 102;
			this.label1.Text = "Đối tượng:";
			this.label1.TextAlign = ContentAlignment.MiddleRight;
			this.label1.Visible = false;
			this.cboObjectType.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cboObjectType.FormattingEnabled = true;
			this.cboObjectType.Location = new Point(514, 19);
			this.cboObjectType.Name = "cboObjectType";
			this.cboObjectType.Size = new Size(27, 23);
			this.cboObjectType.TabIndex = 0;
			this.cboObjectType.Visible = false;
			this.label4.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label4.ForeColor = Color.RoyalBlue;
			this.label4.Location = new Point(4, 0);
			this.label4.Name = "label4";
			this.label4.Size = new Size(10, 23);
			this.label4.TabIndex = 95;
			this.label4.Text = "Nhóm:";
			this.txtTinhthanh._backcolor = Color.FromArgb(192, 255, 255);
			this.txtTinhthanh._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTinhthanh._TextAlign = HorizontalAlignment.Left;
			this.txtTinhthanh.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtTinhthanh.AutoCompleteList");
			this.txtTinhthanh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtTinhthanh.CaseSensitive = false;
			this.txtTinhthanh.CompareNoID = true;
			this.txtTinhthanh.DefaultCode = "-1";
			this.txtTinhthanh.DefaultID = "-1";
			this.txtTinhthanh.Drug_ID = null;
			this.txtTinhthanh.ExtraWidth = 200;
			this.txtTinhthanh.FillValueAfterSelect = false;
			this.txtTinhthanh.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtTinhthanh.Location = new Point(461, 30);
			this.txtTinhthanh.MaxHeight = 289;
			this.txtTinhthanh.MinTypedCharacters = 2;
			this.txtTinhthanh.MyCode = "-1";
			this.txtTinhthanh.MyID = "-1";
			this.txtTinhthanh.MyText = "";
			this.txtTinhthanh.Name = "txtTinhthanh";
			this.txtTinhthanh.RaiseEvent = true;
			this.txtTinhthanh.RaiseEventEnter = false;
			this.txtTinhthanh.RaiseEventEnterWhenEmpty = false;
			this.txtTinhthanh.SelectedIndex = -1;
			this.txtTinhthanh.Size = new Size(164, 21);
			this.txtTinhthanh.splitChar = '@';
			this.txtTinhthanh.splitCharIDAndCode = '#';
			this.txtTinhthanh.TabIndex = 7;
			this.txtTinhthanh.TakeCode = false;
			this.txtTinhthanh.txtMyCode = this.txtTPCode;
			this.txtTinhthanh.txtMyCode_Edit = null;
			this.txtTinhthanh.txtMyID = null;
			this.txtTinhthanh.txtMyID_Edit = null;
			this.txtTinhthanh.txtMyName = null;
			this.txtTinhthanh.txtMyName_Edit = null;
			this.txtTinhthanh.txtNext = null;
			this.label6.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label6.ForeColor = Color.Black;
			this.label6.Location = new Point(865, 5);
			this.label6.Name = "label6";
			this.label6.Size = new Size(10, 23);
			this.label6.TabIndex = 107;
			this.label6.Text = "Thuốc:";
			this.label6.TextAlign = ContentAlignment.MiddleRight;
			this.label6.Visible = false;
			this.txtKCBBD._backcolor = Color.FromArgb(192, 255, 255);
			this.txtKCBBD._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD._TextAlign = HorizontalAlignment.Left;
			this.txtKCBBD.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtKCBBD.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtKCBBD.AutoCompleteList");
			this.txtKCBBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtKCBBD.CaseSensitive = false;
			this.txtKCBBD.CompareNoID = true;
			this.txtKCBBD.DefaultCode = "-1";
			this.txtKCBBD.DefaultID = "-1";
			this.txtKCBBD.Drug_ID = null;
			this.txtKCBBD.ExtraWidth = 0;
			this.txtKCBBD.FillValueAfterSelect = false;
			this.txtKCBBD.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtKCBBD.Location = new Point(729, 30);
			this.txtKCBBD.MaxHeight = 289;
			this.txtKCBBD.MinTypedCharacters = 2;
			this.txtKCBBD.MyCode = "-1";
			this.txtKCBBD.MyID = "-1";
			this.txtKCBBD.MyText = "";
			this.txtKCBBD.Name = "txtKCBBD";
			this.txtKCBBD.RaiseEvent = false;
			this.txtKCBBD.RaiseEventEnter = false;
			this.txtKCBBD.RaiseEventEnterWhenEmpty = false;
			this.txtKCBBD.SelectedIndex = -1;
			this.txtKCBBD.Size = new Size(146, 21);
			this.txtKCBBD.splitChar = '@';
			this.txtKCBBD.splitCharIDAndCode = '#';
			this.txtKCBBD.TabIndex = 8;
			this.txtKCBBD.TakeCode = false;
			this.txtKCBBD.txtMyCode = this.txtKCBBDCode;
			this.txtKCBBD.txtMyCode_Edit = null;
			this.txtKCBBD.txtMyID = null;
			this.txtKCBBD.txtMyID_Edit = null;
			this.txtKCBBD.txtMyName = null;
			this.txtKCBBD.txtMyName_Edit = null;
			this.txtKCBBD.txtNext = null;
			this.chkKhacMa.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.chkKhacMa.ForeColor = Color.Black;
			this.chkKhacMa.Location = new Point(631, 30);
			this.chkKhacMa.Name = "chkKhacMa";
			this.chkKhacMa.Size = new Size(92, 23);
			this.chkKhacMa.TabIndex = 8;
			this.chkKhacMa.Text = "Khác KCBBĐ:";
			this.chkKhacMa.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
			this.txtLoaithuoc._backcolor = Color.FromArgb(192, 255, 255);
			this.txtLoaithuoc._Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtLoaithuoc._TextAlign = HorizontalAlignment.Left;
			this.txtLoaithuoc.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtLoaithuoc.AutoCompleteList");
			this.txtLoaithuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtLoaithuoc.CaseSensitive = false;
			this.txtLoaithuoc.CompareNoID = true;
			this.txtLoaithuoc.DefaultCode = "-1";
			this.txtLoaithuoc.DefaultID = "-1";
			this.txtLoaithuoc.Drug_ID = null;
			this.txtLoaithuoc.ExtraWidth = 100;
			this.txtLoaithuoc.FillValueAfterSelect = false;
			this.txtLoaithuoc.Location = new Point(865, 9);
			this.txtLoaithuoc.MaxHeight = 300;
			this.txtLoaithuoc.MinTypedCharacters = 2;
			this.txtLoaithuoc.MyCode = "-1";
			this.txtLoaithuoc.MyID = "-1";
			this.txtLoaithuoc.MyText = "";
			this.txtLoaithuoc.Name = "txtLoaithuoc";
			this.txtLoaithuoc.RaiseEvent = true;
			this.txtLoaithuoc.RaiseEventEnter = true;
			this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
			this.txtLoaithuoc.SelectedIndex = -1;
			this.txtLoaithuoc.Size = new Size(10, 21);
			this.txtLoaithuoc.splitChar = '@';
			this.txtLoaithuoc.splitCharIDAndCode = '#';
			this.txtLoaithuoc.TabIndex = 3;
			this.txtLoaithuoc.TakeCode = false;
			this.txtLoaithuoc.txtMyCode = this.txtDrugtypeCode;
			this.txtLoaithuoc.txtMyCode_Edit = null;
			this.txtLoaithuoc.txtMyID = this.txtdrugtype_id;
			this.txtLoaithuoc.txtMyID_Edit = null;
			this.txtLoaithuoc.txtMyName = null;
			this.txtLoaithuoc.txtMyName_Edit = null;
			this.txtLoaithuoc.txtNext = null;
			this.txtLoaithuoc.Visible = false;
			this.txtthuoc._backcolor = Color.FromArgb(192, 255, 255);
			this.txtthuoc._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.txtthuoc.AllowedSelectPrice = false;
			this.txtthuoc.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.txtthuoc.AutoCompleteList = (List<string>)componentResourceManager.GetObject("txtthuoc.AutoCompleteList");
			this.txtthuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtthuoc.CaseSensitive = false;
			this.txtthuoc.CompareNoID = true;
			this.txtthuoc.DefaultCode = "-1";
			this.txtthuoc.DefaultID = "-1";
			this.txtthuoc.Drug_ID = null;
			this.txtthuoc.ExtraWidth = 0;
			this.txtthuoc.ExtraWidth_Pre = 0;
			this.txtthuoc.FillValueAfterSelect = true;
			this.txtthuoc.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.txtthuoc.GridView = false;
			this.txtthuoc.Location = new Point(856, 7);
			this.txtthuoc.MaxHeight = 300;
			this.txtthuoc.MinTypedCharacters = 2;
			this.txtthuoc.MyCode = "-1";
			this.txtthuoc.MyID = "-1";
			this.txtthuoc.MyText = "";
			this.txtthuoc.Name = "txtthuoc";
			this.txtthuoc.RaiseEvent = false;
			this.txtthuoc.RaiseEventEnter = false;
			this.txtthuoc.RaiseEventEnterWhenEmpty = false;
			this.txtthuoc.SelectedIndex = -1;
			this.txtthuoc.Size = new Size(10, 21);
			this.txtthuoc.splitChar = '@';
			this.txtthuoc.splitCharIDAndCode = '#';
			this.txtthuoc.TabIndex = 4;
			this.txtthuoc.TakeCode = false;
			this.txtthuoc.txtMyCode = this.txtDrugCode;
			this.txtthuoc.txtMyCode_Edit = null;
			this.txtthuoc.txtMyID = this.txtDrugID;
			this.txtthuoc.txtMyID_Edit = null;
			this.txtthuoc.txtMyName = null;
			this.txtthuoc.txtMyName_Edit = null;
			this.txtthuoc.txtNext = null;
			this.txtthuoc.Visible = false;
			this.label8.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label8.Location = new Point(713, 6);
			this.label8.Name = "label8";
			this.label8.Size = new Size(10, 23);
			this.label8.TabIndex = 96;
			this.label8.Text = "Tuyến:";
			this.label8.Visible = false;
			this.cmdSearch.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(881, 6);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(140, 46);
			this.cmdSearch.TabIndex = 9;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.cmdSearch.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.label3.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label3.Location = new Point(200, 27);
			this.label3.Name = "label3";
			this.label3.Size = new Size(62, 23);
			this.label3.TabIndex = 94;
			this.label3.Text = "đến ngày:";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpToDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpToDate.Location = new Point(268, 30);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(101, 21);
			this.dtpToDate.TabIndex = 2;
			this.dtpToDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpToDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.dtpFromDate.Location = new Point(87, 30);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(104, 21);
			this.dtpFromDate.TabIndex = 1;
			this.dtpFromDate.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpFromDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.label9.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label9.Location = new Point(391, 35);
			this.label9.Name = "label9";
			this.label9.Size = new Size(71, 23);
			this.label9.TabIndex = 97;
			this.label9.Text = "Tỉnh/T.Phố:";
			this.label2.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label2.ForeColor = Color.Black;
			this.label2.Location = new Point(865, 6);
			this.label2.Name = "label2";
			this.label2.Size = new Size(10, 23);
			this.label2.TabIndex = 106;
			this.label2.Text = "Loại thuốc:";
			this.label2.TextAlign = ContentAlignment.MiddleRight;
			this.label2.Visible = false;
			this.pnlfunctions.Controls.Add(this.uiGroupBox1);
			this.pnlfunctions.Controls.Add(this.dtpNgayIn);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 545);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(1024, 55);
			this.pnlfunctions.TabIndex = 10;
			this.uiGroupBox1.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.uiGroupBox1.Controls.Add(this.radTheo3360);
			this.uiGroupBox1.Controls.Add(this.radTheo20AHD);
			this.uiGroupBox1.Location = new Point(468, 2);
			this.uiGroupBox1.Name = "uiGroupBox1";
			this.uiGroupBox1.Size = new Size(112, 50);
			this.uiGroupBox1.TabIndex = 56;
			this.uiGroupBox1.VisualStyle = PanelVisualStyle.Office2003;
			this.radTheo3360.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.radTheo3360.AutoSize = true;
			this.radTheo3360.Checked = true;
			this.radTheo3360.Location = new Point(8, 8);
			this.radTheo3360.Name = "radTheo3360";
			this.radTheo3360.Size = new Size(53, 19);
			this.radTheo3360.TabIndex = 53;
			this.radTheo3360.TabStop = true;
			this.radTheo3360.Text = "3360";
			this.radTheo3360.UseVisualStyleBackColor = true;
			this.radTheo20AHD.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.radTheo20AHD.AutoSize = true;
			this.radTheo20AHD.Location = new Point(8, 28);
			this.radTheo20AHD.Name = "radTheo20AHD";
			this.radTheo20AHD.Size = new Size(61, 19);
			this.radTheo20AHD.TabIndex = 52;
			this.radTheo20AHD.Text = "20-HD";
			this.radTheo20AHD.UseVisualStyleBackColor = true;
			this.dtpNgayIn.CustomFormat = "dd/MM/yyyy";
			this.dtpNgayIn.DateFormat = DateFormat.Custom;
			this.dtpNgayIn.DropDownCalendar.Name = "";
			this.dtpNgayIn.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpNgayIn.ForeColor = Color.Black;
			this.dtpNgayIn.Location = new Point(73, 8);
			this.dtpNgayIn.Name = "dtpNgayIn";
			this.dtpNgayIn.ShowUpDown = true;
			this.dtpNgayIn.Size = new Size(126, 21);
			this.dtpNgayIn.TabIndex = 51;
			this.dtpNgayIn.Value = new DateTime(2014, 5, 5, 0, 0, 0, 0);
			this.dtpNgayIn.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(6, 6);
			this.label5.Name = "label5";
			this.label5.Size = new Size(61, 23);
			this.label5.TabIndex = 52;
			this.label5.Text = "Ngày in:";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.prgBar.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.prgBar.Location = new Point(9, 30);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(453, 20);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(868, 7);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(132, 39);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Excel";
			this.cmdExcel.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(596, 7);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(132, 39);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPrint.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(732, 7);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(132, 39);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.cmdPreview.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
			this.grdList.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = DockStyle.Fill;
			this.grdList.FilterMode = FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdList.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new Point(0, 98);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.Size = new Size(1024, 447);
			this.grdList.TabIndex = 273;
			this.grdList.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdList.TotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdList.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdListPhanTuyen.AlternatingColors = true;
			gridEXLayout2.LayoutString = componentResourceManager.GetString("grdListPhanTuyen_DesignTimeLayout.LayoutString");
			this.grdListPhanTuyen.DesignTimeLayout = gridEXLayout2;
			this.grdListPhanTuyen.Dock = DockStyle.Fill;
			this.grdListPhanTuyen.FilterMode = FilterMode.Automatic;
			this.grdListPhanTuyen.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdListPhanTuyen.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdListPhanTuyen.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.grdListPhanTuyen.GroupByBoxVisible = false;
			this.grdListPhanTuyen.Location = new Point(0, 98);
			this.grdListPhanTuyen.Name = "grdListPhanTuyen";
			this.grdListPhanTuyen.RecordNavigator = true;
			this.grdListPhanTuyen.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListPhanTuyen.Size = new Size(1024, 447);
			this.grdListPhanTuyen.TabIndex = 276;
			this.grdListPhanTuyen.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdListPhanTuyen.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdListPhanTuyen.TotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdListPhanTuyen.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdListPhanTuyen.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
			this.grdExcel.ColumnAutoResize = true;
			gridEXLayout3.LayoutString = componentResourceManager.GetString("grdExcel_DesignTimeLayout.LayoutString");
			this.grdExcel.DesignTimeLayout = gridEXLayout3;
			this.grdExcel.Dock = DockStyle.Bottom;
			this.grdExcel.DynamicFiltering = true;
			this.grdExcel.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdExcel.FocusCellDisplayMode = FocusCellDisplayMode.UseSelectedFormatStyle;
			this.grdExcel.Font = new Font("Microsoft Sans Serif", 8.25f);
			this.grdExcel.GroupByBoxVisible = false;
			this.grdExcel.GroupMode = GroupMode.Collapsed;
			this.grdExcel.GroupRowFormatStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold);
			this.grdExcel.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
			this.grdExcel.GroupTotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdExcel.GroupTotals = GroupTotals.Always;
			this.grdExcel.Location = new Point(0, 439);
			this.grdExcel.Name = "grdExcel";
			this.grdExcel.RecordNavigator = true;
			this.grdExcel.RowHeaderContent = RowHeaderContent.RowIndex;
			this.grdExcel.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.Size = new Size(1024, 106);
			this.grdExcel.TabIndex = 277;
			this.grdExcel.TabStop = false;
			this.grdExcel.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
			this.grdExcel.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdExcel.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdExcel.Visible = false;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.grdExcel);
			base.Controls.Add(this.grdListPhanTuyen);
			base.Controls.Add(this.grdList);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlHeader);
			base.Name = "BHYT_20A";
			base.Size = new Size(1024, 600);
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			((ISupportInitialize)this.uiGroupBox1).EndInit();
			this.uiGroupBox1.ResumeLayout(false);
			this.uiGroupBox1.PerformLayout();
			((ISupportInitialize)this.grdList).EndInit();
			((ISupportInitialize)this.grdListPhanTuyen).EndInit();
			((ISupportInitialize)this.grdExcel).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400075F RID: 1887
		private DataTable m_dataTH;

		// Token: 0x04000760 RID: 1888
		private DataTable m_dataThuoc;

		// Token: 0x04000761 RID: 1889
		private Logger log;

		// Token: 0x04000762 RID: 1890
		private IContainer components = null;

		// Token: 0x04000763 RID: 1891
		private Panel pnlHeader;

		// Token: 0x04000764 RID: 1892
		private Panel pnlSearch;

		// Token: 0x04000765 RID: 1893
		private Panel pnlfunctions;

		// Token: 0x04000766 RID: 1894
		private ProgressBar prgBar;

		// Token: 0x04000767 RID: 1895
		private UIButton cmdExcel;

		// Token: 0x04000768 RID: 1896
		private UIButton cmdPrint;

		// Token: 0x04000769 RID: 1897
		private UIButton cmdPreview;

		// Token: 0x0400076A RID: 1898
		private GridEX grdList;

		// Token: 0x0400076B RID: 1899
		private TextBox txtKCBBDCode;

		// Token: 0x0400076C RID: 1900
		private ComboBox cboObjectType;

		// Token: 0x0400076D RID: 1901
		private Label label1;

		// Token: 0x0400076E RID: 1902
		private TextBox txtTPCode;

		// Token: 0x0400076F RID: 1903
		private UICheckBox chkKhacMa;

		// Token: 0x04000770 RID: 1904
		public AutoCompleteTextbox txtKCBBD;

		// Token: 0x04000771 RID: 1905
		public AutoCompleteTextbox txtTinhthanh;

		// Token: 0x04000772 RID: 1906
		private Label label9;

		// Token: 0x04000773 RID: 1907
		private Label label8;

		// Token: 0x04000774 RID: 1908
		private Label label4;

		// Token: 0x04000775 RID: 1909
		private GroupBox groupBox1;

		// Token: 0x04000776 RID: 1910
		private RadioButton optChitiet;

		// Token: 0x04000777 RID: 1911
		private RadioButton optTonghop;

		// Token: 0x04000778 RID: 1912
		private UIButton cmdSearch;

		// Token: 0x04000779 RID: 1913
		private Label label3;

		// Token: 0x0400077A RID: 1914
		public CalendarCombo dtpToDate;

		// Token: 0x0400077B RID: 1915
		public CalendarCombo dtpFromDate;

		// Token: 0x0400077C RID: 1916
		private CalendarCombo dtpNgayIn;

		// Token: 0x0400077D RID: 1917
		private Label label5;

		// Token: 0x0400077E RID: 1918
		private GridEXExporter gridEXExporter1;

		// Token: 0x0400077F RID: 1919
		private SaveFileDialog saveFileDialog1;

		// Token: 0x04000780 RID: 1920
		private TextBox txtDrugCode;

		// Token: 0x04000781 RID: 1921
		private TextBox txtDrugID;

		// Token: 0x04000782 RID: 1922
		private TextBox txtDrugtypeCode;

		// Token: 0x04000783 RID: 1923
		private Label label6;

		// Token: 0x04000784 RID: 1924
		private Label label2;

		// Token: 0x04000785 RID: 1925
		private AutoCompleteTextbox txtLoaithuoc;

		// Token: 0x04000786 RID: 1926
		private AutoCompleteTextbox_Thuoc txtthuoc;

		// Token: 0x04000787 RID: 1927
		private TextBox txtdrugtype_id;

		// Token: 0x04000788 RID: 1928
		private BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x04000789 RID: 1929
		private AutoCompleteTextbox_Danhmucchung txtNhomBHYT;

		// Token: 0x0400078A RID: 1930
		private UIComboBox cboTuyen;

		// Token: 0x0400078B RID: 1931
		private UIRadioButton radChonNgay;

		// Token: 0x0400078C RID: 1932
		private UIComboBox cboQuy;

		// Token: 0x0400078D RID: 1933
		private UIRadioButton radChonNam;

		// Token: 0x0400078E RID: 1934
		private UIRadioButton radChonQuy;

		// Token: 0x0400078F RID: 1935
		private UIRadioButton radChonThang;

		// Token: 0x04000790 RID: 1936
		private CalendarCombo dtpNam;

		// Token: 0x04000791 RID: 1937
		private UIComboBox cboThang;

		// Token: 0x04000792 RID: 1938
		private UICheckBox chktuyen;

		// Token: 0x04000793 RID: 1939
		private GridEX grdListPhanTuyen;

		// Token: 0x04000794 RID: 1940
		private GridEX grdExcel;

		// Token: 0x04000795 RID: 1941
		private UIGroupBox uiGroupBox1;

		// Token: 0x04000796 RID: 1942
		private RadioButton radTheo3360;

		// Token: 0x04000797 RID: 1943
		private RadioButton radTheo20AHD;
	}
}
