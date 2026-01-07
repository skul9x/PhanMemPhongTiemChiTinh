using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Janus.Windows.CalendarCombo;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.FORMs.BAOCAO.BHYT.UserControls
{
	// Token: 0x02000045 RID: 69
	public class BHYT_14A : UserControl
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x00082F3D File Offset: 0x0008113D
		public BHYT_14A()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00082F70 File Offset: 0x00081170
		private void InitEvents()
		{
			this.cmdSearch.Click += this.cmdSearch_Click;
			this.cmdPrint.Click += this.cmdPrint_Click;
			this.cmdPreview.Click += this.cmdPreview_Click;
			this.cmdExcel.Click += this.cmdExcel_Click;
			this.dtpFromDate.ValueChanged += this.dtpFromDate_ValueChanged;
			this.dtpToDate.ValueChanged += this.dtpToDate_ValueChanged;
			base.KeyDown += this.BHYT_14A_KeyDown;
			base.Load += this.BHYT_14A_Load;
			this.optNew.CheckedChanged += this.optNew_CheckedChanged;
			this.optOld.CheckedChanged += this.optOld_CheckedChanged;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00083064 File Offset: 0x00081264
		private void optOld_CheckedChanged(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("BHYT_14A_CU");
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00083078 File Offset: 0x00081278
		private void optNew_CheckedChanged(object sender, EventArgs e)
		{
			this.baocaO_TIEUDE1.Init("BHYT_14A_MOI");
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0008308C File Offset: 0x0008128C
		private void BHYT_14A_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00083090 File Offset: 0x00081290
		public void Init()
		{
			this.dtPrintDate.Value = globalVariables.SysDate;
			this.dtpFromDate.Value = globalVariables.SysDate;
			this.dtpToDate.Value = globalVariables.SysDate;
			DataBinding.BindData(this.cboObject, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(new List<string>
			{
				"BHYT"
			}), DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb);
			this.baocaO_TIEUDE1.Init("BHYT_14A_MOI");
			this.txtNhomBHYT.Init();
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0008311C File Offset: 0x0008131C
		private void BHYT_14A_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00083148 File Offset: 0x00081348
		private void cmdExcel_Click(object sender, EventArgs e)
		{
			this.gridEXExporter1.GridEX = this.grdList;
			if (this.gridEXExporter1.GridEX.RowCount <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu", "Thông báo");
			}
			else
			{
				this.saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
				this.saveFileDialog1.FileName = "BaoCaoBHYT-14Aa.xls";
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

		// Token: 0x06000423 RID: 1059 RVA: 0x0008322E File Offset: 0x0008142E
		private void cmdPreview_Click(object sender, EventArgs e)
		{
			this.PrintReport(true);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00083239 File Offset: 0x00081439
		private void cmdPrint_Click(object sender, EventArgs e)
		{
			this.PrintReport(false);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00083244 File Offset: 0x00081444
		private void PrintReport(bool view)
		{
			if (this.optOld.Checked)
			{
				this.PrintViewOld14a(view);
			}
			else
			{
				this.PrintViewNew14a(view);
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00083278 File Offset: 0x00081478
		private void PrintViewNew14a(bool view)
		{
			if (this.mdtReport != null)
			{
				if (this.mdtReport.Rows.Count > 0 && this.mdtReport.Columns.Count > 0)
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("BHYT_14A_MOI", ref text, ref path);
					if (report != null)
					{
						report.SetDataSource(this.mdtReport);
						frmPrintPreview frmPrintPreview = new frmPrintPreview(Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE), report, true, this.mdtReport.Rows.Count > 0);
						Utility.UpdateLogotoDatatable(ref this.mdtReport);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "BHYT_14A_MOI";
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "sBangChu", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal(this.mdtReport)));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtPrintDate.Value));
						Utility.SetParameterValue(report, "title", this.baocaO_TIEUDE1.TIEUDE);
						string pVal = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhóm :{3}", new object[]
						{
							this.dtpFromDate.Text,
							this.dtpToDate.Text,
							(this.cboObject.SelectedIndex > 0) ? Utility.sDbnull(this.cboObject.Text) : "Tất cả",
							(this.txtNhomBHYT.myCode != "-1") ? this.txtNhomBHYT.myCode : "Tất cả"
						});
						Utility.SetParameterValue(report, "sCondition", pVal);
						frmPrintPreview.crptViewer.ReportSource = report;
						if (view)
						{
							frmPrintPreview.ShowDialog();
						}
						else
						{
							report.PrintOptions.PaperSize = PaperSize.PaperLetter;
							report.PrintOptions.PaperOrientation = PaperOrientation.Landscape;
							report.PrintToPrinter(1, false, 1, 1);
						}
					}
				}
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x000834CC File Offset: 0x000816CC
		private void PrintViewOld14a(bool view)
		{
			if (this.mdtReport != null)
			{
				if (this.mdtReport.Rows.Count > 0 && this.mdtReport.Columns.Count > 0)
				{
					string text = "";
					string path = "";
					ReportDocument report = Utility.GetReport("BHYT_14A_CU", ref text, ref path);
					if (report != null)
					{
						frmPrintPreview frmPrintPreview = new frmPrintPreview(Utility.DoTrim(this.baocaO_TIEUDE1.TIEUDE), report, true, true);
						Utility.UpdateLogotoDatatable(ref this.mdtReport);
						report.SetDataSource(this.mdtReport);
						frmPrintPreview.mv_sReportFileName = Path.GetFileName(path);
						frmPrintPreview.mv_sReportCode = "BHYT_14A_CU";
						Utility.SetParameterValue(report, "ParentBranchName", globalVariables.ParentBranch_Name);
						Utility.SetParameterValue(report, "Address", globalVariables.Branch_Address);
						Utility.SetParameterValue(report, "BranchName", globalVariables.Branch_Name);
						Utility.SetParameterValue(report, "sBangChu", this.sMoneyByLetter.sMoneyToLetter(this.SumOfTotal(this.mdtReport)));
						Utility.SetParameterValue(report, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(this.dtPrintDate.Value));
						Utility.SetParameterValue(report, "Title", this.baocaO_TIEUDE1.TIEUDE);
						Utility.SetParameterValue(report, "sCondition", ("Đối tượng : " + this.cboObject.Text + "; Nhóm :" + this.txtNhomBHYT.myCode != "-1") ? this.txtNhomBHYT.myCode : ("Tất cả; Từ ngày :" + this.dtpFromDate.Text + " đến ngày " + this.dtpToDate.Text));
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
					}
				}
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x000836E0 File Offset: 0x000818E0
		private string SumOfTotal(DataTable dataTable)
		{
			return Utility.sDbnull(dataTable.Compute("SUM(BHTT)", "1=1"), 0);
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0008370D File Offset: 0x0008190D
		private void cmdSearch_Click(object sender, EventArgs e)
		{
			this.LoadDataView();
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00083718 File Offset: 0x00081918
		private void LoadDataView()
		{
			try
			{
				this.mdtReport = new BAOCAO_BHYT().BHYT_14A_NEW(new DateTime?(this.dtpFromDate.Value), new DateTime?(this.dtpToDate.Value), "BHYT", this.txtNhomBHYT.myCode);
				this.ModifyCommands();
				THU_VIEN_CHUNG.CreateXML(this.mdtReport, "BHYT14A.xml");
				this.grdList.DataSource = this.mdtReport;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x000837B4 File Offset: 0x000819B4
		private void ModifyCommands()
		{
			this.cmdPrint.Enabled = (this.mdtReport != null && this.mdtReport.Rows.Count > 0);
			this.cmdPreview.Enabled = this.cmdPrint.Enabled;
			this.cmdExcel.Enabled = this.cmdPrint.Enabled;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0008381C File Offset: 0x00081A1C
		private void dtpFromDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpToDate.Value = this.dtpFromDate.Value;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00083868 File Offset: 0x00081A68
		private void dtpToDate_ValueChanged(object sender, EventArgs e)
		{
			if (this.dtpFromDate.Value > this.dtpToDate.Value)
			{
				this.dtpFromDate.Value = this.dtpToDate.Value;
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000838B4 File Offset: 0x00081AB4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x000838EC File Offset: 0x00081AEC
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(BHYT_14A));
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.toolTip1 = new ToolTip(this.components);
			this.saveFileDialog1 = new SaveFileDialog();
			this.gridEXExporter1 = new GridEXExporter(this.components);
			this.prgBar = new ProgressBar();
			this.cmdExcel = new UIButton();
			this.cmdPrint = new UIButton();
			this.cmdPreview = new UIButton();
			this.pnlfunctions = new Panel();
			this.label2 = new Label();
			this.label5 = new Label();
			this.dtPrintDate = new CalendarCombo();
			this.groupBox1 = new GroupBox();
			this.optOld = new RadioButton();
			this.optNew = new RadioButton();
			this.pnlHeader = new Panel();
			this.baocaO_TIEUDE1 = new BAOCAO_TIEUDE();
			this.pnlSearch = new Panel();
			this.txtNhomBHYT = new AutoCompleteTextbox_Danhmucchung();
			this.cboObject = new ComboBox();
			this.label4 = new Label();
			this.cmdSearch = new UIButton();
			this.label3 = new Label();
			this.dtpToDate = new CalendarCombo();
			this.lbFromDate = new Label();
			this.dtpFromDate = new CalendarCombo();
			this.label1 = new Label();
			this.pnlMain = new Panel();
			this.grdList = new GridEX();
			this.pnlfunctions.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.pnlHeader.SuspendLayout();
			this.pnlSearch.SuspendLayout();
			this.pnlMain.SuspendLayout();
			((ISupportInitialize)this.grdList).BeginInit();
			base.SuspendLayout();
			this.prgBar.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.prgBar.Location = new Point(9, 40);
			this.prgBar.Name = "prgBar";
			this.prgBar.Size = new Size(466, 10);
			this.prgBar.TabIndex = 18;
			this.prgBar.Visible = false;
			this.cmdExcel.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdExcel.Enabled = false;
			this.cmdExcel.Image = (Image)componentResourceManager.GetObject("cmdExcel.Image");
			this.cmdExcel.ImageSize = new Size(24, 24);
			this.cmdExcel.Location = new Point(869, 7);
			this.cmdExcel.Name = "cmdExcel";
			this.cmdExcel.Size = new Size(140, 39);
			this.cmdExcel.TabIndex = 17;
			this.cmdExcel.Text = "Xuất Excel";
			this.cmdPrint.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPrint.Enabled = false;
			this.cmdPrint.Image = (Image)componentResourceManager.GetObject("cmdPrint.Image");
			this.cmdPrint.ImageSize = new Size(24, 24);
			this.cmdPrint.Location = new Point(564, 7);
			this.cmdPrint.Name = "cmdPrint";
			this.cmdPrint.Size = new Size(140, 39);
			this.cmdPrint.TabIndex = 13;
			this.cmdPrint.Text = "In";
			this.cmdPreview.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.cmdPreview.Enabled = false;
			this.cmdPreview.Image = (Image)componentResourceManager.GetObject("cmdPreview.Image");
			this.cmdPreview.ImageSize = new Size(24, 24);
			this.cmdPreview.Location = new Point(711, 7);
			this.cmdPreview.Name = "cmdPreview";
			this.cmdPreview.Size = new Size(152, 39);
			this.cmdPreview.TabIndex = 12;
			this.cmdPreview.Text = "Xem trước khi in";
			this.pnlfunctions.Controls.Add(this.prgBar);
			this.pnlfunctions.Controls.Add(this.cmdExcel);
			this.pnlfunctions.Controls.Add(this.cmdPrint);
			this.pnlfunctions.Controls.Add(this.label2);
			this.pnlfunctions.Controls.Add(this.label5);
			this.pnlfunctions.Controls.Add(this.cmdPreview);
			this.pnlfunctions.Controls.Add(this.dtPrintDate);
			this.pnlfunctions.Controls.Add(this.groupBox1);
			this.pnlfunctions.Dock = DockStyle.Bottom;
			this.pnlfunctions.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlfunctions.Location = new Point(0, 545);
			this.pnlfunctions.Name = "pnlfunctions";
			this.pnlfunctions.Size = new Size(1024, 55);
			this.pnlfunctions.TabIndex = 6;
			this.label2.Location = new Point(6, 18);
			this.label2.Name = "label2";
			this.label2.Size = new Size(101, 23);
			this.label2.TabIndex = 51;
			this.label2.Text = "Mẫu báo cáo";
			this.label2.TextAlign = ContentAlignment.MiddleRight;
			this.label5.ForeColor = Color.Black;
			this.label5.Location = new Point(308, 18);
			this.label5.Name = "label5";
			this.label5.Size = new Size(101, 23);
			this.label5.TabIndex = 50;
			this.label5.Text = "Ngày in:";
			this.label5.TextAlign = ContentAlignment.MiddleRight;
			this.dtPrintDate.CustomFormat = "dd/MM/yyyy";
			this.dtPrintDate.DateFormat = DateFormat.Custom;
			this.dtPrintDate.DropDownCalendar.Name = "";
			this.dtPrintDate.ForeColor = Color.Black;
			this.dtPrintDate.Location = new Point(415, 17);
			this.dtPrintDate.Name = "dtPrintDate";
			this.dtPrintDate.ShowUpDown = true;
			this.dtPrintDate.Size = new Size(126, 21);
			this.dtPrintDate.TabIndex = 49;
			this.dtPrintDate.Value = new DateTime(2014, 10, 7, 0, 0, 0, 0);
			this.groupBox1.Controls.Add(this.optOld);
			this.groupBox1.Controls.Add(this.optNew);
			this.groupBox1.Location = new Point(113, 8);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(184, 38);
			this.groupBox1.TabIndex = 48;
			this.groupBox1.TabStop = false;
			this.optOld.AutoSize = true;
			this.optOld.Location = new Point(108, 12);
			this.optOld.Name = "optOld";
			this.optOld.Size = new Size(64, 19);
			this.optOld.TabIndex = 1;
			this.optOld.Text = "Mẫu cũ";
			this.optOld.UseVisualStyleBackColor = true;
			this.optNew.AutoSize = true;
			this.optNew.Checked = true;
			this.optNew.Location = new Point(24, 12);
			this.optNew.Name = "optNew";
			this.optNew.Size = new Size(73, 19);
			this.optNew.TabIndex = 0;
			this.optNew.TabStop = true;
			this.optNew.Text = "Mẫu mới";
			this.optNew.UseVisualStyleBackColor = true;
			this.pnlHeader.Controls.Add(this.baocaO_TIEUDE1);
			this.pnlHeader.Dock = DockStyle.Top;
			this.pnlHeader.Location = new Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new Size(1024, 31);
			this.pnlHeader.TabIndex = 4;
			this.baocaO_TIEUDE1.Dock = DockStyle.Top;
			this.baocaO_TIEUDE1.Location = new Point(0, 0);
			this.baocaO_TIEUDE1.MA_BAOCAO = "BHYT14A";
			this.baocaO_TIEUDE1.Name = "baocaO_TIEUDE1";
			this.baocaO_TIEUDE1.Phimtat = "";
			this.baocaO_TIEUDE1.PicImg = (Image)componentResourceManager.GetObject("baocaO_TIEUDE1.PicImg");
			this.baocaO_TIEUDE1.ShortcutAlignment = ContentAlignment.MiddleCenter;
			this.baocaO_TIEUDE1.ShortcutFont = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.baocaO_TIEUDE1.showHelp = false;
			this.baocaO_TIEUDE1.Size = new Size(1024, 31);
			this.baocaO_TIEUDE1.TabIndex = 3;
			this.baocaO_TIEUDE1.TIEUDE = "THỐNG KÊ CHI PHÍ KCB NGOẠI TRÚ CÁC NHÓM ĐỐI TƯỢNG THEO TUYỄN CHUYÊN MÔN KỸ THUẬT";
			this.baocaO_TIEUDE1.TitleFont = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.pnlSearch.Controls.Add(this.txtNhomBHYT);
			this.pnlSearch.Controls.Add(this.cboObject);
			this.pnlSearch.Controls.Add(this.label4);
			this.pnlSearch.Controls.Add(this.cmdSearch);
			this.pnlSearch.Controls.Add(this.label3);
			this.pnlSearch.Controls.Add(this.dtpToDate);
			this.pnlSearch.Controls.Add(this.lbFromDate);
			this.pnlSearch.Controls.Add(this.dtpFromDate);
			this.pnlSearch.Controls.Add(this.label1);
			this.pnlSearch.Dock = DockStyle.Top;
			this.pnlSearch.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.pnlSearch.Location = new Point(0, 31);
			this.pnlSearch.Name = "pnlSearch";
			this.pnlSearch.Size = new Size(1024, 52);
			this.pnlSearch.TabIndex = 8;
			this.txtNhomBHYT._backcolor = Color.FromArgb(192, 255, 255);
			this.txtNhomBHYT._Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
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
			this.txtNhomBHYT.Location = new Point(482, 17);
			this.txtNhomBHYT.MaxHeight = 300;
			this.txtNhomBHYT.MinTypedCharacters = 2;
			this.txtNhomBHYT.MyCode = "-1";
			this.txtNhomBHYT.MyID = "-1";
			this.txtNhomBHYT.Name = "txtNhomBHYT";
			this.txtNhomBHYT.RaiseEvent = false;
			this.txtNhomBHYT.RaiseEventEnter = false;
			this.txtNhomBHYT.RaiseEventEnterWhenEmpty = false;
			this.txtNhomBHYT.SelectedIndex = -1;
			this.txtNhomBHYT.Size = new Size(381, 21);
			this.txtNhomBHYT.splitChar = '@';
			this.txtNhomBHYT.splitCharIDAndCode = '#';
			this.txtNhomBHYT.TabIndex = 54;
			this.txtNhomBHYT.TakeCode = false;
			this.txtNhomBHYT.txtMyCode = null;
			this.txtNhomBHYT.txtMyCode_Edit = null;
			this.txtNhomBHYT.txtMyID = null;
			this.txtNhomBHYT.txtMyID_Edit = null;
			this.txtNhomBHYT.txtMyName = null;
			this.txtNhomBHYT.txtMyName_Edit = null;
			this.txtNhomBHYT.txtNext = null;
			this.cboObject.DropDownStyle = ComboBoxStyle.DropDownList;
			this.cboObject.FormattingEnabled = true;
			this.cboObject.Location = new Point(113, 50);
			this.cboObject.Name = "cboObject";
			this.cboObject.Size = new Size(303, 23);
			this.cboObject.TabIndex = 2;
			this.cboObject.Visible = false;
			this.label4.AutoSize = true;
			this.label4.ForeColor = Color.RoyalBlue;
			this.label4.Location = new Point(426, 21);
			this.label4.Name = "label4";
			this.label4.Size = new Size(41, 15);
			this.label4.TabIndex = 53;
			this.label4.Text = "Nhóm";
			this.cmdSearch.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.cmdSearch.Image = (Image)componentResourceManager.GetObject("cmdSearch.Image");
			this.cmdSearch.ImageSize = new Size(0, 0);
			this.cmdSearch.Location = new Point(881, 8);
			this.cmdSearch.Name = "cmdSearch";
			this.cmdSearch.Size = new Size(140, 38);
			this.cmdSearch.TabIndex = 4;
			this.cmdSearch.Text = "Tìm kiếm(F3)";
			this.label3.Location = new Point(252, 17);
			this.label3.Name = "label3";
			this.label3.Size = new Size(34, 23);
			this.label3.TabIndex = 45;
			this.label3.Text = "đến";
			this.label3.TextAlign = ContentAlignment.MiddleRight;
			this.dtpToDate.CustomFormat = "dd/MM/yyyy";
			this.dtpToDate.DateFormat = DateFormat.Custom;
			this.dtpToDate.DropDownCalendar.Name = "";
			this.dtpToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpToDate.Location = new Point(292, 17);
			this.dtpToDate.Name = "dtpToDate";
			this.dtpToDate.ShowUpDown = true;
			this.dtpToDate.Size = new Size(124, 21);
			this.dtpToDate.TabIndex = 1;
			this.dtpToDate.Value = new DateTime(2014, 10, 7, 0, 0, 0, 0);
			this.lbFromDate.Location = new Point(6, 17);
			this.lbFromDate.Name = "lbFromDate";
			this.lbFromDate.Size = new Size(101, 23);
			this.lbFromDate.TabIndex = 44;
			this.lbFromDate.Text = "Từ ngày";
			this.lbFromDate.TextAlign = ContentAlignment.MiddleRight;
			this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
			this.dtpFromDate.DateFormat = DateFormat.Custom;
			this.dtpFromDate.DropDownCalendar.FirstDayOfWeek = CalendarDayOfWeek.Sunday;
			this.dtpFromDate.DropDownCalendar.Name = "";
			this.dtpFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
			this.dtpFromDate.Location = new Point(113, 17);
			this.dtpFromDate.Name = "dtpFromDate";
			this.dtpFromDate.ShowUpDown = true;
			this.dtpFromDate.Size = new Size(133, 21);
			this.dtpFromDate.TabIndex = 0;
			this.dtpFromDate.Value = new DateTime(2014, 10, 7, 0, 0, 0, 0);
			this.label1.ForeColor = Color.Black;
			this.label1.Location = new Point(-2, 52);
			this.label1.Name = "label1";
			this.label1.Size = new Size(109, 23);
			this.label1.TabIndex = 43;
			this.label1.Text = "Đối tượng KCB:";
			this.label1.TextAlign = ContentAlignment.MiddleRight;
			this.label1.Visible = false;
			this.pnlMain.Controls.Add(this.grdList);
			this.pnlMain.Dock = DockStyle.Fill;
			this.pnlMain.Location = new Point(0, 83);
			this.pnlMain.Name = "pnlMain";
			this.pnlMain.Size = new Size(1024, 462);
			this.pnlMain.TabIndex = 9;
			this.grdList.AlternatingColors = true;
			gridEXLayout.LayoutString = componentResourceManager.GetString("grdList_DesignTimeLayout.LayoutString");
			this.grdList.DesignTimeLayout = gridEXLayout;
			this.grdList.Dock = DockStyle.Fill;
			this.grdList.FilterMode = FilterMode.Automatic;
			this.grdList.FilterRowFormatStyle.BackColor = Color.FromArgb(192, 255, 192);
			this.grdList.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
			this.grdList.GroupByBoxVisible = false;
			this.grdList.Location = new Point(0, 0);
			this.grdList.Name = "grdList";
			this.grdList.RecordNavigator = true;
			this.grdList.RowHeaders = InheritableBoolean.True;
			this.grdList.Size = new Size(1024, 462);
			this.grdList.TabIndex = 272;
			this.grdList.TotalRow = InheritableBoolean.True;
			this.grdList.TotalRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
			this.grdList.TotalRowFormatStyle.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
			this.grdList.TotalRowPosition = TotalRowPosition.BottomFixed;
			this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.pnlMain);
			base.Controls.Add(this.pnlSearch);
			base.Controls.Add(this.pnlfunctions);
			base.Controls.Add(this.pnlHeader);
			this.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = "BHYT_14A";
			base.Size = new Size(1024, 600);
			this.pnlfunctions.ResumeLayout(false);
			this.pnlfunctions.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.pnlHeader.ResumeLayout(false);
			this.pnlSearch.ResumeLayout(false);
			this.pnlSearch.PerformLayout();
			this.pnlMain.ResumeLayout(false);
			((ISupportInitialize)this.grdList).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x04000740 RID: 1856
		private DataTable mdtReport;

		// Token: 0x04000741 RID: 1857
		private MoneyByLetter sMoneyByLetter = new MoneyByLetter();

		// Token: 0x04000742 RID: 1858
		private IContainer components = null;

		// Token: 0x04000743 RID: 1859
		private ToolTip toolTip1;

		// Token: 0x04000744 RID: 1860
		private SaveFileDialog saveFileDialog1;

		// Token: 0x04000745 RID: 1861
		private GridEXExporter gridEXExporter1;

		// Token: 0x04000746 RID: 1862
		private ProgressBar prgBar;

		// Token: 0x04000747 RID: 1863
		private UIButton cmdExcel;

		// Token: 0x04000748 RID: 1864
		private UIButton cmdPrint;

		// Token: 0x04000749 RID: 1865
		private UIButton cmdPreview;

		// Token: 0x0400074A RID: 1866
		private Panel pnlfunctions;

		// Token: 0x0400074B RID: 1867
		private Panel pnlHeader;

		// Token: 0x0400074C RID: 1868
		private Panel pnlSearch;

		// Token: 0x0400074D RID: 1869
		private Label label2;

		// Token: 0x0400074E RID: 1870
		private Label label5;

		// Token: 0x0400074F RID: 1871
		private CalendarCombo dtPrintDate;

		// Token: 0x04000750 RID: 1872
		private GroupBox groupBox1;

		// Token: 0x04000751 RID: 1873
		private RadioButton optOld;

		// Token: 0x04000752 RID: 1874
		private RadioButton optNew;

		// Token: 0x04000753 RID: 1875
		private UIButton cmdSearch;

		// Token: 0x04000754 RID: 1876
		private Label label3;

		// Token: 0x04000755 RID: 1877
		private CalendarCombo dtpToDate;

		// Token: 0x04000756 RID: 1878
		private Label lbFromDate;

		// Token: 0x04000757 RID: 1879
		private CalendarCombo dtpFromDate;

		// Token: 0x04000758 RID: 1880
		private Label label1;

		// Token: 0x04000759 RID: 1881
		private Panel pnlMain;

		// Token: 0x0400075A RID: 1882
		private Label label4;

		// Token: 0x0400075B RID: 1883
		private GridEX grdList;

		// Token: 0x0400075C RID: 1884
		private ComboBox cboObject;

		// Token: 0x0400075D RID: 1885
		private BAOCAO_TIEUDE baocaO_TIEUDE1;

		// Token: 0x0400075E RID: 1886
		private AutoCompleteTextbox_Danhmucchung txtNhomBHYT;
	}
}
