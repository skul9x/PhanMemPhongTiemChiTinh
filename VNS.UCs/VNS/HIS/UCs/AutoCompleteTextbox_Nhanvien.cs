using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x0200001F RID: 31
	public class AutoCompleteTextbox_Nhanvien : TextBox
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600016E RID: 366 RVA: 0x00009808 File Offset: 0x00007A08
		// (remove) Token: 0x0600016F RID: 367 RVA: 0x00009844 File Offset: 0x00007A44
		public event AutoCompleteTextbox_Nhanvien.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000170 RID: 368 RVA: 0x00009880 File Offset: 0x00007A80
		// (remove) Token: 0x06000171 RID: 369 RVA: 0x000098BC File Offset: 0x00007ABC
		public event AutoCompleteTextbox_Nhanvien.OnEnterMe _OnEnterMe;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000172 RID: 370 RVA: 0x000098F8 File Offset: 0x00007AF8
		// (remove) Token: 0x06000173 RID: 371 RVA: 0x00009934 File Offset: 0x00007B34
		public event AutoCompleteTextbox_Nhanvien.OnShowData _OnShowData;

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00009970 File Offset: 0x00007B70
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00009987 File Offset: 0x00007B87
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00009990 File Offset: 0x00007B90
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000099A7 File Offset: 0x00007BA7
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000099B0 File Offset: 0x00007BB0
		// (set) Token: 0x06000179 RID: 377 RVA: 0x000099C7 File Offset: 0x00007BC7
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000099D0 File Offset: 0x00007BD0
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000099E7 File Offset: 0x00007BE7
		public TextBox txtMyID { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600017C RID: 380 RVA: 0x000099F0 File Offset: 0x00007BF0
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009A07 File Offset: 0x00007C07
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009A10 File Offset: 0x00007C10
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009A27 File Offset: 0x00007C27
		public TextBox txtMyName { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009A30 File Offset: 0x00007C30
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009A47 File Offset: 0x00007C47
		public Control txtNext { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00009A50 File Offset: 0x00007C50
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009A67 File Offset: 0x00007C67
		public object MyID { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009A70 File Offset: 0x00007C70
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00009A87 File Offset: 0x00007C87
		public string MyCode { get; set; }

		// Token: 0x06000186 RID: 390 RVA: 0x00009A90 File Offset: 0x00007C90
		public AutoCompleteTextbox_Nhanvien()
		{
			this._ToolTip.IsBalloon = true;
			this._ToolTip.ToolTipTitle = "Trợ giúp";
			this.MinTypedCharacters = 2;
			this.ExtraWidth = 0;
			this.MaxHeight = -1;
			this.splitChar = '@';
			this.splitCharIDAndCode = '#';
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
			this.DefaultCode = "-1";
			this.DefaultID = "-1";
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
			this.myCode = this.MyCode;
			this.CompareNoID = true;
			this.TakeCode = false;
			this.FillValueAfterSelect = false;
			this.CaseSensitive = false;
			this.AutoCompleteList = new List<string>();
			this.listBox = new ListBox();
			this.listBox.Name = "SuggestionListBox";
			this.listBox.Font = this.Font;
			this.listBox.Visible = true;
			this.listBox.BackColor = Color.FromArgb(192, 255, 255);
			this.listBox.Font = new Font("Arial", 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.listBox.ScrollAlwaysVisible = true;
			this.panel = new Panel();
			this.panel.Visible = false;
			this.panel.Font = this.Font;
			this.panel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.panel.ClientSize = new Size(1, 1);
			this.panel.Name = "SuggestionPanel";
			this.panel.Padding = new Padding(0, 0, 0, 0);
			this.panel.Margin = new Padding(0, 0, 0, 0);
			this.panel.BackColor = Color.Transparent;
			this.panel.ForeColor = Color.Transparent;
			this.panel.Text = "";
			this.panel.PerformLayout();
			if (!this.panel.Controls.Contains(this.listBox))
			{
				this.panel.Controls.Add(this.listBox);
			}
			this.listBox.Dock = DockStyle.Fill;
			this.listBox.SelectionMode = SelectionMode.One;
			this.listBox.KeyDown += this.listBox_KeyDown;
			this.listBox.MouseClick += this.listBox_MouseClick;
			this.listBox.MouseDoubleClick += this.listBox_MouseDoubleClick;
			this.listBox.SelectedIndexChanged += this.listBox_SelectedIndexChanged;
			this.CurrentAutoCompleteList = new List<string>();
			this.CurrentAutoCompleteList_IDAndCode = new List<string>();
			this.listBox.DataSource = this.CurrentAutoCompleteList;
			this._ToolTip.SetToolTip(this, "Nhấn chuột phải để cấu hình thêm bớt danh mục");
			this.oldText = this.Text;
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Cấu hình danh mục");
			toolStripMenuItem.Click += this._item_Click;
			this.ctx.Items.Add(toolStripMenuItem);
			this.ContextMenuStrip = this.ctx;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00009E30 File Offset: 0x00008030
		private void _item_Click(object sender, EventArgs e)
		{
			if (this._OnShowData != null)
			{
				this._OnShowData();
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009E57 File Offset: 0x00008057
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009E96 File Offset: 0x00008096
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00009EC0 File Offset: 0x000080C0
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00009EDD File Offset: 0x000080DD
		public Color _backcolor
		{
			get
			{
				return this.listBox.BackColor;
			}
			set
			{
				this.listBox.BackColor = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00009EF0 File Offset: 0x000080F0
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00009F0D File Offset: 0x0000810D
		public Font _Font
		{
			get
			{
				return this.listBox.Font;
			}
			set
			{
				this.listBox.Font = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009F20 File Offset: 0x00008120
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00009F37 File Offset: 0x00008137
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009F40 File Offset: 0x00008140
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00009F57 File Offset: 0x00008157
		public bool CaseSensitive { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00009F60 File Offset: 0x00008160
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00009F77 File Offset: 0x00008177
		public bool TakeCode { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00009F80 File Offset: 0x00008180
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00009F97 File Offset: 0x00008197
		public bool CompareNoID { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00009FA0 File Offset: 0x000081A0
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00009FB7 File Offset: 0x000081B7
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00009FC0 File Offset: 0x000081C0
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00009FD7 File Offset: 0x000081D7
		public int ExtraWidth { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00009FE0 File Offset: 0x000081E0
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009FF7 File Offset: 0x000081F7
		public char splitChar { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000A000 File Offset: 0x00008200
		// (set) Token: 0x0600019D RID: 413 RVA: 0x0000A017 File Offset: 0x00008217
		public string DefaultID { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000A020 File Offset: 0x00008220
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0000A037 File Offset: 0x00008237
		public string DefaultCode { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000A040 File Offset: 0x00008240
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x0000A057 File Offset: 0x00008257
		public string LOAI_NHANVIEN { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000A060 File Offset: 0x00008260
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000A077 File Offset: 0x00008277
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000072 RID: 114
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000A080 File Offset: 0x00008280
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A099 File Offset: 0x00008299
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000A0C4 File Offset: 0x000082C4
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000A0E4 File Offset: 0x000082E4
		public int SelectedIndex
		{
			get
			{
				return this.listBox.SelectedIndex;
			}
			set
			{
				if (this.listBox.Items.Count != 0)
				{
					this.listBox.SelectedIndex = value;
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000A118 File Offset: 0x00008318
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000A12F File Offset: 0x0000832F
		public string Drug_ID { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000A144 File Offset: 0x00008344
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000A138 File Offset: 0x00008338
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000A164 File Offset: 0x00008364
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000A15B File Offset: 0x0000835B
		public bool RaiseEvent { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000A184 File Offset: 0x00008384
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000A17B File Offset: 0x0000837B
		public bool RaiseEventEnter { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000A1A4 File Offset: 0x000083A4
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x0000A19B File Offset: 0x0000839B
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x0000A1C4 File Offset: 0x000083C4
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000A1BB File Offset: 0x000083BB
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x0000A1E4 File Offset: 0x000083E4
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x0000A1DB File Offset: 0x000083DB
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000A204 File Offset: 0x00008404
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000A1FB File Offset: 0x000083FB
		public int MaxHeight { get; set; }

		// Token: 0x060001B8 RID: 440 RVA: 0x0000A21C File Offset: 0x0000841C
		public void SetCode(string code)
		{
			this.myCode = code;
			this.MyCode = this.myCode;
			DataRow[] array = this.m_dtDanhmucChung.Select("MA_NHANVIEN='" + code + "'");
			if (array.Length > 0)
			{
				this._Text = array[0][VDmucNhanvien.Columns.TenNhanvien].ToString();
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000A2F0 File Offset: 0x000084F0
		public void Init()
		{
			try
			{
				this.m_dtDanhmucChung = AutoCompleteTextbox_Nhanvien.Laydanhsachnhanvien(this.LOAI_NHANVIEN);
				if (this.m_dtDanhmucChung != null && this.m_dtDanhmucChung.Columns.Count > 0)
				{
					if (!this.m_dtDanhmucChung.Columns.Contains("ShortCut"))
					{
						this.m_dtDanhmucChung.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_dtDanhmucChung.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[VDmucNhanvien.Columns.MaNhanvien].ToString().Trim();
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
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in this.m_dtDanhmucChung.AsEnumerable()
					select string.Concat(new string[]
					{
						"-1#",
						p.Field(VDmucNhanvien.Columns.MaNhanvien).ToString(),
						"@",
						p.Field(VDmucNhanvien.Columns.TenNhanvien).ToString(),
						"@",
						p.Field("shortcut").ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.AutoCompleteList = autoCompleteList;
					base.TextAlign = HorizontalAlignment.Center;
					this.CaseSensitive = false;
					this.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000A630 File Offset: 0x00008830
		public void Init(string LOAI_NHANVIEN)
		{
			try
			{
				this.LOAI_NHANVIEN = LOAI_NHANVIEN;
				this.m_dtDanhmucChung = AutoCompleteTextbox_Nhanvien.Laydanhsachnhanvien(LOAI_NHANVIEN);
				if (this.m_dtDanhmucChung != null && this.m_dtDanhmucChung.Columns.Count > 0)
				{
					if (!this.m_dtDanhmucChung.Columns.Contains("ShortCut"))
					{
						this.m_dtDanhmucChung.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_dtDanhmucChung.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim());
						string text2 = dataRow[VDmucNhanvien.Columns.MaNhanvien].ToString().Trim();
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
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in this.m_dtDanhmucChung.AsEnumerable()
					select string.Concat(new string[]
					{
						"-1#",
						p.Field(VDmucNhanvien.Columns.MaNhanvien).ToString(),
						"@",
						p.Field(VDmucNhanvien.Columns.TenNhanvien).ToString(),
						"@",
						p.Field("shortcut").ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.AutoCompleteList = autoCompleteList;
					base.TextAlign = HorizontalAlignment.Center;
					this.CaseSensitive = false;
					this.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000A974 File Offset: 0x00008B74
		public void Init(DataTable dtData)
		{
			try
			{
				if (dtData != null && dtData.Columns.Count > 0)
				{
					DataRow[] array = dtData.Select("Ma_loainhanvien='" + this.LOAI_NHANVIEN + "'", VDmucNhanvien.Columns.SttHthi);
					if (array.Length > 0)
					{
						this.m_dtDanhmucChung = array.CopyToDataTable<DataRow>();
						if (this.m_dtDanhmucChung != null)
						{
							if (!this.m_dtDanhmucChung.Columns.Contains("ShortCut"))
							{
								this.m_dtDanhmucChung.Columns.Add(new DataColumn("ShortCut", typeof(string)));
							}
							foreach (object obj in this.m_dtDanhmucChung.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								string text = dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " + Utility.Bodau(dataRow[VDmucNhanvien.Columns.TenNhanvien].ToString().Trim());
								string text2 = dataRow[VDmucNhanvien.Columns.MaNhanvien].ToString().Trim();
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
							List<string> autoCompleteList = new List<string>();
							EnumerableRowCollection<string> source = from p in this.m_dtDanhmucChung.AsEnumerable()
							select string.Concat(new string[]
							{
								"-1#",
								p.Field(VDmucNhanvien.Columns.MaNhanvien).ToString(),
								"@",
								p.Field(VDmucNhanvien.Columns.TenNhanvien).ToString(),
								"@",
								p.Field("shortcut").ToString()
							});
							autoCompleteList = source.ToList<string>();
							this.AutoCompleteList = autoCompleteList;
							base.TextAlign = HorizontalAlignment.Center;
							this.CaseSensitive = false;
							this.MinTypedCharacters = 1;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000AC84 File Offset: 0x00008E84
		public void HideSuggestionListBox()
		{
			if (base.TopLevelControl != null)
			{
				this.panel.Hide();
				if (base.TopLevelControl.Controls.Contains(this.panel))
				{
					base.TopLevelControl.Controls.Remove(this.panel);
				}
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if ((args.Control && args.KeyCode == Keys.D) || args.KeyCode == Keys.Delete)
			{
				this._Text = "";
				this.setDefaultValue();
				if (this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
				this.HideSuggestionListBox();
			}
			if (args.KeyCode == Keys.Up || args.KeyCode == Keys.NumPad8)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Down || args.KeyCode == Keys.NumPad2)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 1);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Prior)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Next)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 10);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Return)
			{
				this.AllowChangedListBox = false;
				if (this.listBox.SelectedIndex != -1 && this.CurrentAutoCompleteList.Count > 0)
				{
					this.SelectItem();
				}
				this.listBox.SelectedIndex = -1;
				this.AllowChangedListBox = true;
				if (this.RaiseEventEnter && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
				if (this.txtNext != null)
				{
					this.txtNext.Focus();
				}
				args.Handled = true;
			}
			else
			{
				base.OnKeyDown(args);
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000AEE0 File Offset: 0x000090E0
		protected override void OnLostFocus(EventArgs e)
		{
			try
			{
				if (!this.panel.ContainsFocus)
				{
					base.OnLostFocus(e);
					this.HideSuggestionListBox();
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000AF3C File Offset: 0x0000913C
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000AF70 File Offset: 0x00009170
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000AFB0 File Offset: 0x000091B0
		private void listBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.AllowChangedListBox && base.TopLevelControl.Controls.Contains(this.panel))
				{
					if (this.AllowChangedListBox && (this.CurrentAutoCompleteList.Count <= 0 || this.listBox.SelectedItem == null))
					{
						this.setDefaultValue();
						if (this.txtMyName != null)
						{
							this.txtMyName.Clear();
						}
						if (this.txtMyName_Edit != null)
						{
							this.txtMyName_Edit.Clear();
						}
					}
					else if (this.CurrentAutoCompleteList.Count == this.CurrentAutoCompleteList_IDAndCode.Count)
					{
						string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
						{
							this.splitCharIDAndCode
						});
						if (array.Length == 2)
						{
							if (this.txtMyID != null)
							{
								this.txtMyID.Text = array[0];
							}
							if (this.txtMyID_Edit != null)
							{
								this.txtMyID_Edit.Text = array[0];
							}
							if (this.txtMyCode != null)
							{
								this.txtMyCode.Text = array[1];
							}
							if (this.txtMyCode_Edit != null)
							{
								this.txtMyCode_Edit.Text = array[1];
							}
							if (this.txtMyName != null)
							{
								this.txtMyName.Text = this.listBox.SelectedItem.ToString();
							}
							if (this.txtMyName_Edit != null)
							{
								this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
							}
							this.myCode = array[1];
							this.MyCode = this.myCode;
						}
						if (this.RaiseEvent && this._OnSelectionChanged != null)
						{
							this._OnSelectionChanged();
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B1E8 File Offset: 0x000093E8
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000B224 File Offset: 0x00009424
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000B260 File Offset: 0x00009460
		private void MoveSelectionInListBox(int Index)
		{
			if (Index <= -1)
			{
				this.SelectedIndex = this.listBox.Items.Count - 1;
			}
			else if (Index > this.listBox.Items.Count - 1)
			{
				this.SelectedIndex = 0;
			}
			else
			{
				this.SelectedIndex = Index;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000B2C8 File Offset: 0x000094C8
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
					{
						this.splitCharIDAndCode
					});
					if (array.Length == 2)
					{
						if (this.txtMyID != null)
						{
							this.txtMyID.Text = array[0];
						}
						if (this.txtMyID_Edit != null)
						{
							this.txtMyID_Edit.Text = array[0];
						}
						if (this.txtMyCode != null)
						{
							this.txtMyCode.Text = array[1];
						}
						if (this.txtMyCode_Edit != null)
						{
							this.txtMyCode_Edit.Text = array[1];
						}
						if (this.txtMyName != null)
						{
							this.txtMyName.Text = this.listBox.SelectedItem.ToString();
						}
						if (this.txtMyName_Edit != null)
						{
							this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
						}
						this.myCode = array[1];
						this.MyCode = this.myCode;
						if (this.TakeCode)
						{
							if (array.Length > 1)
							{
								this.Text = array[1];
							}
						}
						else
						{
							this.Text = this.listBox.SelectedItem.ToString();
						}
					}
					base.Select(this.Text.Length, 0);
					this.SelectedIndex = 0;
					this.HideSuggestionListBox();
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			finally
			{
				this.CurrentAutoCompleteList.Clear();
				this.CurrentAutoCompleteList_IDAndCode.Clear();
			}
			return result;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000B4E0 File Offset: 0x000096E0
		private void ShowSuggests()
		{
			if (this.AllowTextChanged)
			{
				if (this.Text.Length >= this.MinTypedCharacters)
				{
					this.panel.SuspendLayout();
					if (this.Text.Length > 0 && this.oldText == this.Text.Substring(0, this.Text.Length - 1))
					{
						this.UpdateCurrentAutoCompleteList();
					}
					else if (this.oldText.Length > 0 && this.Text == this.oldText.Substring(0, this.oldText.Length - 1))
					{
						this.UpdateCurrentAutoCompleteList();
					}
					else
					{
						this.UpdateCurrentAutoCompleteList();
					}
					if (this.CurrentAutoCompleteList != null && this.CurrentAutoCompleteList.Count > 0)
					{
						this.panel.Show();
						this.panel.BringToFront();
						this.listBox_SelectedIndexChanged(this.listBox, new EventArgs());
						base.Focus();
					}
					else
					{
						this.HideSuggestionListBox();
					}
					this.panel.ResumeLayout(true);
					if (Utility.DoTrim(this.Text) == "")
					{
						this.setDefaultValue();
					}
				}
				else
				{
					this.AllowChangedListBox = false;
					this.listBox.SelectedIndex = -1;
					this.AllowChangedListBox = true;
					this.CurrentAutoCompleteList.Clear();
					this.setDefaultValue();
					this.HideSuggestionListBox();
				}
				if (Utility.DoTrim(this.Text) == "" && this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public void setDefaultValue()
		{
			if (this.txtMyID != null)
			{
				this.txtMyID.Text = this.DefaultID;
			}
			if (this.txtMyID_Edit != null)
			{
				this.txtMyID_Edit.Text = this.DefaultID;
			}
			if (this.txtMyCode != null)
			{
				this.txtMyCode.Text = this.DefaultCode;
			}
			if (this.txtMyCode_Edit != null)
			{
				this.txtMyCode_Edit.Text = this.DefaultCode;
			}
			this.myCode = this.DefaultCode;
			this.MyCode = this.myCode;
			this.MyID = this.DefaultID;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000B770 File Offset: 0x00009970
		private void UpdateCurrentAutoCompleteList()
		{
			this.CurrentAutoCompleteList.Clear();
			this.CurrentAutoCompleteList_IDAndCode.Clear();
			string text = Utility.DoTrim(this.Text);
			if (text == "")
			{
				text = " ";
			}
			foreach (string text2 in this.AutoCompleteList)
			{
				string text3 = text2;
				if (this.CompareNoID && text2.IndexOf("#") >= 0)
				{
					text3 = text2.Split(new char[]
					{
						'#'
					})[1];
				}
				string[] array = text2.Split(new char[]
				{
					this.splitChar
				});
				if (array.Length > 1)
				{
					if (this.CaseSensitive)
					{
						if (text3.IndexOf(text) > -1)
						{
							this.CurrentAutoCompleteList.Add(array[1]);
							this.CurrentAutoCompleteList_IDAndCode.Add(array[0]);
						}
					}
					else if (text3.ToLower().IndexOf(text.ToLower()) > -1)
					{
						this.CurrentAutoCompleteList.Add(array[1]);
						this.CurrentAutoCompleteList_IDAndCode.Add(array[0]);
					}
				}
			}
			if (this.CurrentAutoCompleteList.Count <= 0)
			{
				this.setDefaultValue();
			}
			this.UpdateListBoxItems();
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000B928 File Offset: 0x00009B28
		private void UpdateListBoxItems()
		{
			try
			{
				if (base.TopLevelControl != null)
				{
					this.panel.Width = base.Width + this.ExtraWidth;
					this.panel.Location = this.FindLocation(this) + new Size(0, base.Height);
					this.panel.Height = this.GetMyHeigh();
					if (!base.TopLevelControl.Controls.Contains(this.panel))
					{
						base.TopLevelControl.Controls.Add(this.panel);
					}
					((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000BA08 File Offset: 0x00009C08
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000BA38 File Offset: 0x00009C38
		private int GetMyHeigh()
		{
			int result;
			if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight || this.MaxHeight > base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y)
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y;
			}
			else if (this.MaxHeight != -1)
			{
				if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight)
				{
					result = this.MaxHeight;
				}
				else
				{
					result = (this.CurrentAutoCompleteList.Count + 1) * 15;
				}
			}
			else
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - this.panel.Location.Y;
			}
			return result;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000BB48 File Offset: 0x00009D48
		public static DataTable Laydanhsachnhanvien(string ma_loainv)
		{
			DataTable result;
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = SPs.DmucLaydanhsachNhanvien(ma_loainv).GetDataSet().Tables[0];
				result = dataTable;
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000BB90 File Offset: 0x00009D90
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000097 RID: 151
		private ListBox listBox;

		// Token: 0x0400009B RID: 155
		private ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x0400009C RID: 156
		private string oldText;

		// Token: 0x0400009D RID: 157
		public DataTable dtData = null;

		// Token: 0x0400009E RID: 158
		public bool AllowTextChanged = true;

		// Token: 0x0400009F RID: 159
		public object currentID = null;

		// Token: 0x040000A0 RID: 160
		public string myCode = "";

		// Token: 0x040000A1 RID: 161
		private IContainer components;

		// Token: 0x040000A2 RID: 162
		private Panel panel;

		// Token: 0x040000A3 RID: 163
		private ToolTip _ToolTip = new ToolTip();

		// Token: 0x040000A4 RID: 164
		private bool _RaiseEvent_old;

		// Token: 0x040000A5 RID: 165
		private bool RaiseEventEnter_old;

		// Token: 0x040000A6 RID: 166
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x040000A7 RID: 167
		private DataTable m_dtDanhmucChung = null;

		// Token: 0x040000A8 RID: 168
		private bool AllowChangedListBox = true;

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060001D2 RID: 466
		public delegate void OnSelectionChanged();

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060001D6 RID: 470
		public delegate void OnEnterMe();

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060001DA RID: 474
		public delegate void OnShowData();
	}
}
