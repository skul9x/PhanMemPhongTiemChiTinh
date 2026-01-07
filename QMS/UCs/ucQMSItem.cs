using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using SubSonic;
using SView.UCs;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.QMS;

namespace QMS.UCs
{
	// Token: 0x0200000D RID: 13
	public class ucQMSItem : UserControl
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000080 RID: 128 RVA: 0x000093C4 File Offset: 0x000075C4
		// (remove) Token: 0x06000081 RID: 129 RVA: 0x00009400 File Offset: 0x00007600
		public event ucQMSItem.OnCreatedQMSNumber _OnCreatedQMSNumber;

		// Token: 0x06000082 RID: 130 RVA: 0x0000943C File Offset: 0x0000763C
		public ucQMSItem()
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000094C8 File Offset: 0x000076C8
		public ucQMSItem(int id_KhoaKcb, string ma_KhoaKcb, int id_kieukham, int id_phongkham, int id_dichvukcb, string tenhienthi, QMSProperties _QMSProperties, string ma_doituong_kcb, int SoUutien)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.InitEvents();
			this.tenhienthi = tenhienthi;
			this._QMSProperties = _QMSProperties;
			this.id_dichvukcb = id_dichvukcb;
			this.ma_KhoaKcb = ma_KhoaKcb;
			this.setControlProperties();
			this.cmdGetQMS.Text = tenhienthi;
			this.id_KhoaKcb = id_KhoaKcb;
			this.id_kieukham = id_kieukham;
			this.id_phongkham = id_phongkham;
			this.ma_doituong_kcb = ma_doituong_kcb;
			this.SoUutien = SoUutien;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000095B0 File Offset: 0x000077B0
		public void Init(DataRow dr, int id_KhoaKcb, int id_kieukham, int id_phongkham, string tenhienthi, QMSProperties _QMSProperties, string ma_doituong_kcb, int SoUutien)
		{
			this._QMSProperties = _QMSProperties;
			this.tenhienthi = tenhienthi;
			this.setControlProperties();
			this.cmdGetQMS.Text = tenhienthi;
			this.id_KhoaKcb = id_KhoaKcb;
			this.id_kieukham = id_kieukham;
			this.id_phongkham = id_phongkham;
			this.ma_doituong_kcb = ma_doituong_kcb;
			this.SoUutien = SoUutien;
			if (dr == null)
			{
				UIAction.SetText(this.lblQMSNumber, "0");
			}
			else
			{
				string str = Utility.sDbnull(dr["STT_KHAM"], "0");
				if (Utility.Int32Dbnull(dr["STT_KHAM"], 0) < 10)
				{
					str = Utility.FormatNumberToString(Utility.Int32Dbnull(dr["STT_KHAM"], 0), "00");
				}
				UIAction.SetText(this.lblQMSNumber, str);
			}
			this.hasLoaded = true;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00009697 File Offset: 0x00007897
		public void Init(DataTable dtSTTKham)
		{
			this.dtSTTKham = dtSTTKham;
			this.LoadSTTKham();
			this.hasLoaded = true;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000096B0 File Offset: 0x000078B0
		private void LoadSTTKham()
		{
			if (this.dtSTTKham == null)
			{
				UIAction.SetText(this.lblQMSNumber, "00");
			}
			else
			{
				DataRow[] arrDr = this.dtSTTKham.Select(KcbQm.Columns.LoaiQms + "=" + (this.chkSoUutien.IsChecked ? "1" : "0"));
				if (arrDr.Length > 0)
				{
					string str = Utility.sDbnull(arrDr[0]["STT_KHAM"], "0");
					if (Utility.Int32Dbnull(arrDr[0]["STT_KHAM"], 0) < 10)
					{
						str = Utility.FormatNumberToString(Utility.Int32Dbnull(arrDr[0]["STT_KHAM"], 0), "00");
					}
					UIAction.SetText(this.lblQMSNumber, str);
				}
				else
				{
					UIAction.SetText(this.lblQMSNumber, "00");
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000097AC File Offset: 0x000079AC
		public void setControlProperties()
		{
			base.Size = this._QMSProperties.mySize;
			this.cmdGetQMS.Height = this._QMSProperties.ButtonHeigh;
			this.lblQMSNumber.Height = this._QMSProperties.NumberHeigh;
			this.cmdGetQMS.Font = this._QMSProperties.NumberF;
			this.lblQMSNumber.Font = this._QMSProperties.ButtonF;
			this.CauHinh();
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000982F File Offset: 0x00007A2F
		private void CauHinh()
		{
			this.lblQMSNumber.BackColor = this._QMSProperties.MauB1;
			this.lblQMSNumber.ForeColor = this._QMSProperties.MauF1;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00009860 File Offset: 0x00007A60
		private void InitEvents()
		{
			this.cmdGetQMS.Click += this.cmdGetQMS_Click;
			this.nmrMore.ValueChanged += this.nmrMore_ValueChanged;
			this.chkMore.CheckedChanged += this.chkMore_CheckedChanged;
			this.chkSoUutien._Oncheck += this.chkSoUutien__Oncheck;
			this.mnuReprint.Click += this.mnuReprint_Click;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000098E8 File Offset: 0x00007AE8
		private void mnuReprint_Click(object sender, EventArgs e)
		{
			if (this.mnuReprint.Checked)
			{
				this.lblQMSNumber.ReadOnly = false;
				this.lblQMSNumber.BackColor = Color.White;
				this.Reprint = true;
				this.cmdGetQMS.Text = "In lại";
			}
			else
			{
				this.Reprint = false;
				this.lblQMSNumber.BackColor = this.cmdGetQMS.BackColor;
				this.lblQMSNumber.ReadOnly = true;
				this.cmdGetQMS.Text = this.tenhienthi;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00009981 File Offset: 0x00007B81
		private void chkSoUutien__Oncheck()
		{
			this.LoadSTTKham();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000998C File Offset: 0x00007B8C
		private void chkMore_CheckedChanged(object sender, EventArgs e)
		{
			this.nmrMore.Enabled = this.chkMore.Checked;
			if (this.hasLoaded)
			{
				if (this.chkMore.Checked)
				{
					this.toolTip1.SetToolTip(this.lblQMSNumber, "Nếu bạn nhấn nút Lấy số. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.lblQMSNumber.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.lblQMSNumber.Text, 0) + this.nmrMore.Value).ToString());
				}
				else
				{
					this.toolTip1.SetToolTip(this.lblQMSNumber, "");
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00009A60 File Offset: 0x00007C60
		private void nmrMore_ValueChanged(object sender, EventArgs e)
		{
			if (this.hasLoaded)
			{
				if (this.chkMore.Checked)
				{
					this.toolTip1.SetToolTip(this.lblQMSNumber, "Nếu bạn nhấn nút Lấy số. Hệ thống sẽ tự động in từ số " + (Utility.Int32Dbnull(this.lblQMSNumber.Text, 0) + 1).ToString() + " đến số " + (Utility.Int32Dbnull(this.lblQMSNumber.Text, 0) + this.nmrMore.Value).ToString());
				}
				else
				{
					this.toolTip1.SetToolTip(this.lblQMSNumber, "");
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00009B1C File Offset: 0x00007D1C
		private void cmdGetQMS_Click(object sender, EventArgs e)
		{
			UIAction._EnableControl(this.cmdGetQMS, false, "");
			bool RestoreStatus = true;
			try
			{
				int LaysoUutien = this.chkSoUutien.IsChecked ? 1 : this.SoUutien;
				if (this.Reprint)
				{
					KcbQm objQms = new Select().From(KcbQm.Schema).Where(KcbQm.Columns.SttKham).IsEqualTo(Utility.Int32Dbnull(this.lblQMSNumber.Text, 0)).And(KcbQm.Columns.LoaiQms).IsEqualTo(LaysoUutien).And(KcbQm.Columns.IdDichvukcb).IsEqualTo(this.id_dichvukcb).ExecuteSingle<KcbQm>();
					if (objQms == null)
					{
						Utility.ShowMsg("Số thứ tự khám bạn muốn in lại chưa được tạo hoặc không tồn tại. Đề nghị bạn nhập số khác");
						RestoreStatus = false;
						this.lblQMSNumber.SelectAll();
						this.lblQMSNumber.Focus();
					}
					else
					{
						this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdGetQMS, Utility.sDbnull(objQms.SoQms), LaysoUutien);
					}
				}
				else
				{
					int soluong = 1;
					if (this.chkMore.Checked)
					{
						soluong = (int)this.nmrMore.Value;
					}
					for (int i = 1; i <= soluong; i++)
					{
						string qmsNumber = "";
						this.LaySokham(1, this.lblQMSNumber, Utility.sDbnull(this.ma_KhoaKcb), this.ma_doituong_kcb, LaysoUutien, ref qmsNumber);
						if (this._QMSProperties.PrintStatus)
						{
							this.InPhieuKham(this._QMSProperties.TenKhoaKhamBenh, this.cmdGetQMS, qmsNumber, LaysoUutien);
						}
					}
					if (this._QMSProperties.SleepTime > 10)
					{
						Thread.Sleep(this._QMSProperties.SleepTime);
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				if (RestoreStatus)
				{
					this.Reprint = false;
					this.lblQMSNumber.BackColor = this.cmdGetQMS.BackColor;
					this.lblQMSNumber.ReadOnly = true;
					this.mnuReprint.Checked = false;
					if (Utility.DoTrim(this.tenhienthi) != "")
					{
						this.cmdGetQMS.Text = this.tenhienthi;
					}
				}
				UIAction._EnableControl(this.cmdGetQMS, true, "");
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009DDC File Offset: 0x00007FDC
		private void LaySokham(int status, TextBox lblQMSNumber, string MaKhoa, string madoituongkcb, int IsUuTien, ref string qmsNumber)
		{
			try
			{
				int num = 0;
				int sttkham = 0;
				StoredProcedure procedure = SPs.QmsTaoso(new int?(status), this._QMSProperties.MaQuay, MaKhoa, new int?(this.id_KhoaKcb), madoituongkcb, new int?(num), new int?(sttkham), new bool?(this._QMSProperties.PrintStatus), new byte?(0), new int?(IsUuTien), new int?(this.id_kieukham), new int?(this.id_phongkham), new int?(this.id_dichvukcb));
				procedure.Execute();
				int SttKham = Utility.Int32Dbnull(procedure.OutputValues[1]);
				this.UpdateSTTKham(SttKham);
				num = Utility.Int32Dbnull(procedure.OutputValues[0]);
				string str = Utility.sDbnull(num);
				if (Utility.Int32Dbnull(num) < 10)
				{
					str = Utility.FormatNumberToString(num, "00");
				}
				qmsNumber = str;
				if (this._OnCreatedQMSNumber != null)
				{
					this._OnCreatedQMSNumber(str);
				}
				str = Utility.sDbnull(SttKham);
				if (Utility.Int32Dbnull(SttKham) < 10)
				{
					str = Utility.FormatNumberToString(SttKham, "00");
				}
				lblQMSNumber.Text = Utility.sDbnull(str);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi thực hiện lấy số thứ tự tiếp đón\n" + ex.Message);
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00009F70 File Offset: 0x00008170
		private void UpdateSTTKham(int SttKham)
		{
			if (this.dtSTTKham != null)
			{
				DataRow[] arrDr = this.dtSTTKham.Select(KcbQm.Columns.LoaiQms + "=" + (this.chkSoUutien.IsChecked ? "1" : this.SoUutien.ToString()));
				if (arrDr.Length > 0)
				{
					arrDr[0]["STT_KHAM"] = SttKham;
					this.dtSTTKham.AcceptChanges();
				}
				else
				{
					DataRow newdr = this.dtSTTKham.NewRow();
					newdr["STT_KHAM"] = SttKham;
					newdr["so_luong"] = Utility.Int32Dbnull(newdr["so_luong"], 0) + 1;
					newdr["id_khoakcb"] = this.id_KhoaKcb;
					newdr["id_phongkham"] = this.id_phongkham;
					newdr["loai_qms"] = (this.chkSoUutien.IsChecked ? 1 : this.SoUutien);
					this.dtSTTKham.Rows.Add(newdr);
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A0B4 File Offset: 0x000082B4
		private short LaySothutuKCB(int Department_ID)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.KcbTiepdonLaysothutuKcb(new int?(Department_ID), new DateTime?(globalVariables.SysDate)).GetDataSet().Tables[0];
			short So_kham;
			if (dataTable.Rows.Count > 0)
			{
				So_kham = Utility.Int16Dbnull(dataTable.Rows[0]["So_Kham"], 0);
			}
			else
			{
				So_kham = 1;
			}
			return So_kham;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000A134 File Offset: 0x00008334
		private void InPhieuKham(string tenkhoa, Button button, string sokham, int isUuTien)
		{
			try
			{
				string val = "BỆNH NHÂN THƯỜNG";
				if (this.ma_KhoaKcb == "KKB")
				{
					val = ((isUuTien == 0) ? "BỆNH NHÂN THƯỜNG" : "BỆNH NHÂN ƯU TIÊN");
				}
				UIAction._EnableControl(button, false, "");
				DataTable dataTable = new DataTable();
				Utility.AddColumToDataTable(ref dataTable, "So_Kham", typeof(string));
				DataRow row = dataTable.NewRow();
				row["So_Kham"] = Utility.sDbnull(sokham);
				dataTable.Rows.Add(row);
				CRPT_SOKHAM crpt_sokham = new CRPT_SOKHAM();
				crpt_sokham.SetDataSource(dataTable);
				crpt_sokham.SetParameterValue("TEN_BENH_VIEN", this._QMSProperties.TenBenhVien);
				string str2 = ucQMSItem.NgayIn(DateTime.Now);
				crpt_sokham.SetParameterValue("PrintDate", str2);
				crpt_sokham.SetParameterValue("TenKhoa", Utility.sDbnull(tenkhoa));
				crpt_sokham.SetParameterValue("LoaiDoiTuong", val);
				if (!string.IsNullOrEmpty(this._QMSProperties.PrinterName))
				{
					crpt_sokham.PrintOptions.PrinterName = Utility.sDbnull(this._QMSProperties.PrinterName);
				}
				crpt_sokham.PrintToPrinter(1, false, 0, 0);
				UIAction._EnableControl(button, true, "");
				button.Focus();
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi in số khám\n" + ex.Message);
			}
			finally
			{
				UIAction._EnableControl(button, true, "");
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000A2E0 File Offset: 0x000084E0
		public static string NgayIn(DateTime dt)
		{
			string str = "Ngày ";
			return string.Concat(new object[]
			{
				str,
				Strings.Right("0" + dt.Day.ToString(), 2),
				"/",
				Strings.Right("0" + dt.Month.ToString(), 2),
				"/",
				dt.Year,
				" ",
				Strings.Right("0" + dt.Hour.ToString(), 2),
				":",
				Strings.Right("0" + dt.Minute.ToString(), 2),
				":",
				Strings.Right("0" + dt.Second.ToString(), 2)
			});
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000A3F0 File Offset: 0x000085F0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A428 File Offset: 0x00008628
		private void InitializeComponent()
		{
			this.components = new Container();
			this.cmdGetQMS = new Button();
			this.panel1 = new Panel();
			this.chkSoUutien = new medCheckBox();
			this.panel2 = new Panel();
			this.chkMore = new CheckBox();
			this.label1 = new Label();
			this.nmrMore = new NumericUpDown();
			this.toolTip1 = new ToolTip(this.components);
			this.lblQMSNumber = new TextBox();
			this.ctxOptions = new ContextMenuStrip(this.components);
			this.mnuReprint = new ToolStripMenuItem();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			((ISupportInitialize)this.nmrMore).BeginInit();
			this.ctxOptions.SuspendLayout();
			base.SuspendLayout();
			this.cmdGetQMS.Dock = DockStyle.Bottom;
			this.cmdGetQMS.Font = new Font("Arial", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.cmdGetQMS.Location = new Point(0, 145);
			this.cmdGetQMS.Name = "cmdGetQMS";
			this.cmdGetQMS.Size = new Size(401, 65);
			this.cmdGetQMS.TabIndex = 28;
			this.cmdGetQMS.Text = "Buồng 1";
			this.cmdGetQMS.UseVisualStyleBackColor = true;
			this.panel1.Controls.Add(this.chkSoUutien);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Dock = DockStyle.Bottom;
			this.panel1.Location = new Point(0, 89);
			this.panel1.Name = "panel1";
			this.panel1.Size = new Size(401, 56);
			this.panel1.TabIndex = 29;
			this.chkSoUutien._FontColor = Color.Navy;
			this.chkSoUutien.AllowOnCheck = true;
			this.chkSoUutien.BackColor = Color.Transparent;
			this.chkSoUutien.Dock = DockStyle.Fill;
			this.chkSoUutien.FontText = new Font("Arial", 20.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkSoUutien.ForeColor = Color.Navy;
			this.chkSoUutien.IsChecked = false;
			this.chkSoUutien.Location = new Point(0, 0);
			this.chkSoUutien.Margin = new Padding(0);
			this.chkSoUutien.Name = "chkSoUutien";
			this.chkSoUutien.Size = new Size(401, 56);
			this.chkSoUutien.TabIndex = 43;
			this.chkSoUutien.YourText = "Lấy số ưu tiên";
			this.panel2.Controls.Add(this.chkMore);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.nmrMore);
			this.panel2.Location = new Point(3, 11);
			this.panel2.Name = "panel2";
			this.panel2.Size = new Size(10, 20);
			this.panel2.TabIndex = 42;
			this.panel2.Visible = false;
			this.chkMore.AutoSize = true;
			this.chkMore.BackColor = Color.Transparent;
			this.chkMore.Font = new Font("Arial", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.chkMore.ForeColor = Color.FromArgb(0, 0, 64);
			this.chkMore.Location = new Point(3, 8);
			this.chkMore.Name = "chkMore";
			this.chkMore.Size = new Size(86, 20);
			this.chkMore.TabIndex = 39;
			this.chkMore.Text = "Lấy thêm";
			this.chkMore.UseVisualStyleBackColor = false;
			this.label1.AutoSize = true;
			this.label1.BackColor = Color.Transparent;
			this.label1.Font = new Font("Arial", 9.75f, FontStyle.Bold);
			this.label1.Location = new Point(174, 9);
			this.label1.Name = "label1";
			this.label1.Size = new Size(59, 16);
			this.label1.TabIndex = 41;
			this.label1.Text = "(số nữa)";
			this.nmrMore.Enabled = false;
			this.nmrMore.Font = new Font("Arial", 9.75f, FontStyle.Bold);
			this.nmrMore.Location = new Point(95, 7);
			NumericUpDown numericUpDown = this.nmrMore;
			int[] array = new int[4];
			array[0] = 1;
			numericUpDown.Minimum = new decimal(array);
			this.nmrMore.Name = "nmrMore";
			this.nmrMore.Size = new Size(73, 22);
			this.nmrMore.TabIndex = 40;
			this.nmrMore.TextAlign = HorizontalAlignment.Center;
			NumericUpDown numericUpDown2 = this.nmrMore;
			array = new int[4];
			array[0] = 1;
			numericUpDown2.Value = new decimal(array);
			this.toolTip1.IsBalloon = true;
			this.toolTip1.ToolTipTitle = "Trợ giúp:";
			this.lblQMSNumber.BorderStyle = BorderStyle.FixedSingle;
			this.lblQMSNumber.ContextMenuStrip = this.ctxOptions;
			this.lblQMSNumber.Dock = DockStyle.Fill;
			this.lblQMSNumber.Font = new Font("Arial", 50.25f, FontStyle.Bold);
			this.lblQMSNumber.Location = new Point(0, 0);
			this.lblQMSNumber.Name = "lblQMSNumber";
			this.lblQMSNumber.ReadOnly = true;
			this.lblQMSNumber.Size = new Size(401, 85);
			this.lblQMSNumber.TabIndex = 31;
			this.lblQMSNumber.TextAlign = HorizontalAlignment.Center;
			this.toolTip1.SetToolTip(this.lblQMSNumber, "Số thứ tự khám theo phòng khám");
			this.ctxOptions.Items.AddRange(new ToolStripItem[]
			{
				this.mnuReprint
			});
			this.ctxOptions.Name = "ctxOptions";
			this.ctxOptions.Size = new Size(144, 26);
			this.mnuReprint.CheckOnClick = true;
			this.mnuReprint.Name = "mnuReprint";
			this.mnuReprint.Size = new Size(143, 22);
			this.mnuReprint.Text = "In lại số QMS";
			base.AutoScaleMode = AutoScaleMode.None;
			base.BorderStyle = BorderStyle.FixedSingle;
			base.Controls.Add(this.lblQMSNumber);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.cmdGetQMS);
			base.Name = "ucQMSItem";
			base.Size = new Size(401, 210);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			((ISupportInitialize)this.nmrMore).EndInit();
			this.ctxOptions.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400005B RID: 91
		public int id_kieukham = -1;

		// Token: 0x0400005C RID: 92
		public int id_phongkham = -1;

		// Token: 0x0400005D RID: 93
		private string ma_doituong_kcb = "";

		// Token: 0x0400005E RID: 94
		public int id_KhoaKcb = -1;

		// Token: 0x0400005F RID: 95
		public string ma_KhoaKcb = "KKB";

		// Token: 0x04000060 RID: 96
		private int id_dichvukcb = -1;

		// Token: 0x04000061 RID: 97
		private DataTable dtSTTKham = null;

		// Token: 0x04000062 RID: 98
		private bool hasLoaded = false;

		// Token: 0x04000063 RID: 99
		private string tenhienthi = "";

		// Token: 0x04000064 RID: 100
		private int SoUutien = 0;

		// Token: 0x04000066 RID: 102
		private QMSProperties _QMSProperties;

		// Token: 0x04000067 RID: 103
		private bool Reprint = false;

		// Token: 0x04000068 RID: 104
		private IContainer components = null;

		// Token: 0x04000069 RID: 105
		private Button cmdGetQMS;

		// Token: 0x0400006A RID: 106
		private Panel panel1;

		// Token: 0x0400006B RID: 107
		private Label label1;

		// Token: 0x0400006C RID: 108
		private NumericUpDown nmrMore;

		// Token: 0x0400006D RID: 109
		private CheckBox chkMore;

		// Token: 0x0400006E RID: 110
		private ToolTip toolTip1;

		// Token: 0x0400006F RID: 111
		private medCheckBox chkSoUutien;

		// Token: 0x04000070 RID: 112
		private Panel panel2;

		// Token: 0x04000071 RID: 113
		private TextBox lblQMSNumber;

		// Token: 0x04000072 RID: 114
		private ContextMenuStrip ctxOptions;

		// Token: 0x04000073 RID: 115
		private ToolStripMenuItem mnuReprint;

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000097 RID: 151
		public delegate void OnCreatedQMSNumber(string MaxNumber);
	}
}
