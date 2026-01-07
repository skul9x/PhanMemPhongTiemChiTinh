using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Transactions;
using System.Windows.Forms;
using Excel;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.DUOC
{
	// Token: 0x02000097 RID: 151
	public partial class frm_IE_Excel : Form
	{
		// Token: 0x06000B32 RID: 2866 RVA: 0x0016B037 File Offset: 0x00169237
		public frm_IE_Excel()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0016B068 File Offset: 0x00169268
		private void InitEvents()
		{
			base.Load += this.frm_IE_Excel_Load;
			base.KeyDown += this.frm_IE_Excel_KeyDown;
			this.cmdExport.Click += this.cmdExport_Click;
			this.cmdImport.Click += this.cmdImport_Click;
			this.cmdLoadExcel.Click += this.cmdLoadExcel_Click;
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0016B0E4 File Offset: 0x001692E4
		private void frm_IE_Excel_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0016B0E8 File Offset: 0x001692E8
		private void frm_IE_Excel_Load(object sender, EventArgs e)
		{
			try
			{
				DataTable dataSource = new Select().From(DmucDoituongkcb.Schema).OrderAsc(new string[]
				{
					DmucDoituongkcb.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
				this.grdObjectTypeList.DataSource = dataSource;
				this.Try2LoadHelp();
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi khởi tạo chức năng", ex);
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0016B168 File Offset: 0x00169368
		private void Try2LoadHelp()
		{
			try
			{
				string text = Application.StartupPath + "\\Help\\Nhap_xuat_exel_thuoc.rtf";
				if (File.Exists(text))
				{
					this.lblNofile.SendToBack();
					this.txtHelp.LoadFile(text);
				}
				else
				{
					this.lblNofile.BringToFront();
					Utility.SetMsg(this.lblNofile, "Không tìm thấy file hướng dẫn tại địa chỉ " + text, true);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi khởi tạo chức năng", ex);
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0016B1FC File Offset: 0x001693FC
		private void cmdLoadExcel_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					this.LoadExcel(openFileDialog.FileName);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi mở file Excel", ex);
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0016B258 File Offset: 0x00169458
		private void LoadExcel(string filePath)
		{
			IExcelDataReader excelDataReader = null;
			try
			{
				FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read);
				if (this.optOffice2003.Checked)
				{
					excelDataReader = ExcelReaderFactory.CreateBinaryReader(fileStream);
				}
				else
				{
					excelDataReader = ExcelReaderFactory.CreateOpenXmlReader(fileStream);
				}
				excelDataReader.IsFirstRowAsColumnNames = true;
				DataSet dataSet = excelDataReader.AsDataSet();
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					if (!this.CheckColumn(dataSet.Tables[0]))
					{
						Utility.ShowMsg("File excel của bạn không đúng định dạng. Nhấn OK để hệ thống sinh file mẫu và mời bạn đọc lại hướng dẫn nạp dữ liệu từ file Excel");
						this.Save2Excel(false);
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[1];
					}
					else
					{
						if (!dataSet.Tables[0].Columns.Contains("Error"))
						{
							dataSet.Tables[0].Columns.Add(new DataColumn("Error", typeof(int)));
						}
						if (!dataSet.Tables[0].Columns.Contains("Success"))
						{
							dataSet.Tables[0].Columns.Add(new DataColumn("Success", typeof(int)));
						}
						foreach (object obj in dataSet.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["Error"] = 0;
							dataRow["Success"] = 1;
						}
						Utility.SetDataSourceForDataGridEx(this.grdList, dataSet.Tables[0], true, true, "Success=1", "ten_thuoc");
						this.grdList.CheckAllRecords();
					}
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu danh mục thuốc từ file Excel");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi nạp danh mục thuốc từ file Excel", ex);
			}
			finally
			{
				excelDataReader.Close();
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0016B4F4 File Offset: 0x001696F4
		private void LoadDataFromFileExcelToGrid(string Path)
		{
			Utility.SetDataSourceForDataGridEx(this.grdList, null, true, true, "1=1", "ten_thuoc");
			OleDbConnection oleDbConnection = null;
			if (this.optOffice2003.Checked)
			{
				oleDbConnection = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Path + ";Extended Properties=Excel 8.0;");
			}
			else
			{
				oleDbConnection = new OleDbConnection("provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Path + ";Extended Properties=Excel 12.0;");
			}
			try
			{
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
				string str = oleDbSchemaTable.Rows[1]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * from [" + str + "$] ", oleDbConnection);
				DataSet dataSet = new DataSet();
				oleDbDataAdapter.Fill(dataSet);
				if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					if (!this.CheckColumn(dataSet.Tables[0]))
					{
						Utility.ShowMsg("File excel của bạn không đúng định dạng. Nhấn OK để hệ thống sinh file mẫu và mời bạn đọc lại hướng dẫn nạp dữ liệu từ file Excel");
						this.Save2Excel(false);
						this.tabControl1.SelectedTab = this.tabControl1.TabPages[1];
					}
					else
					{
						if (!dataSet.Tables[0].Columns.Contains("Error"))
						{
							dataSet.Tables[0].Columns.Add(new DataColumn("Error", typeof(int)));
						}
						if (!dataSet.Tables[0].Columns.Contains("Success"))
						{
							dataSet.Tables[0].Columns.Add(new DataColumn("Success", typeof(int)));
						}
						foreach (object obj in dataSet.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							dataRow["Error"] = 0;
							dataRow["Success"] = 1;
						}
						Utility.SetDataSourceForDataGridEx(this.grdList, dataSet.Tables[0], true, true, "Success=1", "ten_thuoc");
						this.grdList.CheckAllRecords();
					}
				}
				else
				{
					Utility.ShowMsg("Không có dữ liệu danh mục thuốc từ file Excel");
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi nạp danh mục thuốc từ file Excel", ex);
			}
			finally
			{
				oleDbConnection.Close();
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0016B818 File Offset: 0x00169A18
		private bool CheckColumn(DataTable dt)
		{
			return dt.Columns.Contains(DmucThuoc.Columns.DangBaoche) && dt.Columns.Contains(DmucThuoc.Columns.DonGia) && dt.Columns.Contains(DmucThuoc.Columns.GiaBhyt) && dt.Columns.Contains(DmucThuoc.Columns.HamLuong) && dt.Columns.Contains(DmucThuoc.Columns.HangSanxuat) && dt.Columns.Contains(DmucThuoc.Columns.HoatChat) && dt.Columns.Contains(DmucThuoc.Columns.IdLoaithuoc) && dt.Columns.Contains(DmucThuoc.Columns.KieuThuocvattu) && dt.Columns.Contains(DmucThuoc.Columns.MaDonvitinh) && dt.Columns.Contains(DmucThuoc.Columns.MaThuoc) && dt.Columns.Contains(DmucThuoc.Columns.MotaThem) && dt.Columns.Contains(DmucThuoc.Columns.NoitruNgoaitru) && dt.Columns.Contains(DmucThuoc.Columns.NuocSanxuat) && dt.Columns.Contains(DmucThuoc.Columns.PhuthuDungtuyen) && dt.Columns.Contains(DmucThuoc.Columns.PhuthuTraituyen) && dt.Columns.Contains(DmucThuoc.Columns.QD31) && dt.Columns.Contains(DmucThuoc.Columns.SoDangky) && dt.Columns.Contains(DmucThuoc.Columns.TenBhyt) && dt.Columns.Contains(DmucThuoc.Columns.TenThuoc) && dt.Columns.Contains(DmucThuoc.Columns.TinhChat) && dt.Columns.Contains(DmucThuoc.Columns.TrangThai) && dt.Columns.Contains(DmucThuoc.Columns.TuTuc);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0016B9E4 File Offset: 0x00169BE4
		private void cmdImport_Click(object sender, EventArgs e)
		{
			if (this.grdList.GetCheckedRows().Length <= 0)
			{
				Utility.ShowMsg("Bạn cần chọn ít nhất một thuốc để thực hiện đẩy vào hệ thống");
			}
			else if (Utility.AcceptQuestion("Bạn có chắc chắn muốn thay thế dữ liệu thuốc trong hệ thống bằng dữ liệu từ file excel vừa nạp hay không?\nChú ý: Nếu bạn đồng ý thực hiện, toàn bộ dữ liệu liên quan đến thuốc sẽ bị xóa để khởi tạo lại", "Cảnh báo", true) && Utility.AcceptQuestion("Toàn bộ dữ liệu biến động thuốc(Nhập-xuất-tồn) sẽ bị xóa để khởi tạo lại. Bạn có chắc chắn?", "Cảnh báo", true) && Utility.AcceptQuestion("Toàn bộ dữ liệu kê đơn thuốc, cấp phát thuốc sẽ bị xóa để khởi tạo lại. Bạn có chắc chắn", "Cảnh báo", true))
			{
				this.ImportFromExcel(this.chkQuanhe.Checked);
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0016BA6C File Offset: 0x00169C6C
		private void ImportFromExcel(bool taoquanhe)
		{
			bool flag = false;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SPs.ResetDuocAll().Execute();
						int num = 0;
						List<string> list = new List<string>
						{
							"ALL",
							"NOI",
							"NGOAI"
						};
						List<string> list2 = new List<string>
						{
							"THUOC",
							"VT"
						};
						this.progressBar1.Visible = true;
						this.lblCount.Visible = true;
						this.progressBar1.Minimum = 0;
						this.progressBar1.Maximum = this.grdList.GetCheckedRows().Length;
						this.progressBar1.Value = 0;
						foreach (GridEXRow gridEXRow in this.grdList.GetCheckedRows())
						{
							num++;
							if (this.progressBar1.Value + 1 <= this.progressBar1.Maximum)
							{
								this.progressBar1.Value++;
							}
							this.lblCount.Text = this.progressBar1.Value.ToString() + " / " + this.progressBar1.Maximum.ToString();
							try
							{
								DmucThuoc dmucThuoc = new DmucThuoc();
								dmucThuoc.DangBaoche = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.DangBaoche].Value, "");
								dmucThuoc.DonGia = Utility.DecimaltoDbnull(gridEXRow.Cells[DmucThuoc.Columns.DonGia].Value, 0);
								dmucThuoc.GiaBhyt = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[DmucThuoc.Columns.GiaBhyt].Value, 0));
								dmucThuoc.HamLuong = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.HamLuong].Value, "");
								dmucThuoc.HangSanxuat = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.HangSanxuat].Value, "");
								dmucThuoc.HoatChat = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.HoatChat].Value, "");
								dmucThuoc.IdLoaithuoc = Utility.Int16Dbnull(gridEXRow.Cells[DmucThuoc.Columns.IdLoaithuoc].Value, -1);
								dmucThuoc.IdThuoc = -1;
								string text = Utility.DoTrim(Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.KieuThuocvattu].Value, "THUOC"));
								dmucThuoc.KieuThuocvattu = ((text == "" || !list2.Contains(text)) ? "THUOC" : text);
								dmucThuoc.MaDonvitinh = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.MaDonvitinh].Value, "");
								string text2 = Utility.DoTrim(Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.MaThuoc].Value, ""));
								dmucThuoc.MaThuoc = ((text2 == "") ? ("T" + num.ToString()) : text2);
								dmucThuoc.MotaThem = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.MotaThem].Value, "");
								string text3 = Utility.DoTrim(Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.NoitruNgoaitru].Value, ""));
								dmucThuoc.NoitruNgoaitru = ((text3 == "" || !list.Contains(text3)) ? "ALL" : text3);
								dmucThuoc.NuocSanxuat = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.NuocSanxuat].Value, "");
								dmucThuoc.PhuthuDungtuyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[DmucThuoc.Columns.PhuthuDungtuyen].Value, 0));
								dmucThuoc.PhuthuTraituyen = new decimal?(Utility.DecimaltoDbnull(gridEXRow.Cells[DmucThuoc.Columns.PhuthuTraituyen].Value, 0));
								dmucThuoc.QD31 = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.QD31].Value, "");
								dmucThuoc.SoDangky = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.SoDangky].Value, "");
								dmucThuoc.TenBhyt = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.TenBhyt].Value, "");
								dmucThuoc.TenThuoc = Utility.sDbnull(gridEXRow.Cells[DmucThuoc.Columns.TenThuoc].Value, "");
								dmucThuoc.TinhChat = Utility.ByteDbnull(gridEXRow.Cells[DmucThuoc.Columns.TinhChat].Value, 0);
								dmucThuoc.TrangThai = 1;
								dmucThuoc.TuTuc = new byte?(Utility.ByteDbnull(gridEXRow.Cells[DmucThuoc.Columns.TuTuc].Value, 0));
								dmucThuoc.IsNew = true;
								dmucThuoc.Save();
								if (taoquanhe)
								{
									foreach (GridEXRow gridEXRow2 in this.grdObjectTypeList.GetCheckedRows())
									{
										DmucDoituongkcb dmucDoituongkcb = ReadOnlyRecord<DmucDoituongkcb>.FetchByID(Utility.Int32Dbnull(gridEXRow2.Cells[DmucDoituongkcb.Columns.IdDoituongKcb].Value, -1));
										new QheDoituongThuoc
										{
											IdDoituongKcb = new int?((int)dmucDoituongkcb.IdDoituongKcb),
											IdLoaithuoc = new short?(dmucThuoc.IdLoaithuoc),
											IdThuoc = dmucThuoc.IdThuoc,
											TyleGiamgia = 0m,
											KieuGiamgia = "%",
											DonGia = (THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb) ? Utility.DecimaltoDbnull(dmucThuoc.GiaBhyt, 0) : Utility.DecimaltoDbnull(dmucThuoc.DonGia, 0)),
											PhuthuDungtuyen = new decimal?(THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb) ? Utility.DecimaltoDbnull(dmucThuoc.PhuthuDungtuyen, 0) : 0m),
											PhuthuTraituyen = new decimal?(THU_VIEN_CHUNG.IsBaoHiem(dmucDoituongkcb.IdLoaidoituongKcb) ? Utility.DecimaltoDbnull(dmucThuoc.PhuthuTraituyen, 0) : 0m),
											IdLoaidoituongKcb = (int)dmucDoituongkcb.IdLoaidoituongKcb,
											MaDoituongKcb = dmucDoituongkcb.MaDoituongKcb,
											MaKhoaThuchien = globalVariables.MA_KHOA_THIEN,
											NgayTao = new DateTime?(globalVariables.SysDate),
											NguoiTao = globalVariables.UserName,
											IsNew = true
										}.Save();
									}
								}
							}
							catch
							{
								flag = true;
								gridEXRow.BeginEdit();
								gridEXRow.Cells["Error"].Value = 1;
								gridEXRow.Cells["Success"].Value = 0;
								gridEXRow.EndEdit();
							}
							finally
							{
								Application.DoEvents();
							}
						}
					}
					if (flag)
					{
						if (Utility.AcceptQuestion("Có lỗi trong quá trình đẩy dữ liệu thuốc từ file excel vào hệ thống. Bạn có muốn chấp nhận các dữ liệu đã đẩy thành công hay không?\nChú ý: Với các dữ liệu lỗi bạn có thể liên hệ để được trợ giúp để khắc phục"))
						{
							transactionScope.Complete();
							this.m_blnCancel = false;
						}
					}
					else
					{
						transactionScope.Complete();
						Utility.ShowMsg("Đã nhập liệu thành công. Nhấn OK để kết thúc");
						this.m_blnCancel = false;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xuất thuốc ra file Excel", ex);
			}
			finally
			{
				this.progressBar1.Visible = false;
				this.lblCount.Visible = false;
			}
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0016C378 File Offset: 0x0016A578
		private void cmdExport_Click(object sender, EventArgs e)
		{
			this.Save2Excel(true);
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0016C384 File Offset: 0x0016A584
		private void Save2Excel(bool allData)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					DataTable dtData = SPs.DmucLaydanhmucthuocXuatexcel(new int?(allData ? 1 : -1)).GetDataSet().Tables[0];
					ExportExcel.exportToExcel(dtData, saveFileDialog.FileName, "Danhmuc_thuoc");
					Utility.OpenProcess(saveFileDialog.FileName);
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("Lỗi khi xuất thuốc ra file Excel", ex);
			}
		}

		// Token: 0x040013DD RID: 5085
		public bool m_blnCancel = true;
	}
}
