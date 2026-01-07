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
	// Token: 0x02000023 RID: 35
	public class AutoCompleteTextbox_Thuoc : TextBox
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060001DD RID: 477 RVA: 0x0000BBA4 File Offset: 0x00009DA4
		// (remove) Token: 0x060001DE RID: 478 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		public event AutoCompleteTextbox_Thuoc.OnChangedView _OnChangedView;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060001DF RID: 479 RVA: 0x0000BC1C File Offset: 0x00009E1C
		// (remove) Token: 0x060001E0 RID: 480 RVA: 0x0000BC58 File Offset: 0x00009E58
		public event AutoCompleteTextbox_Thuoc.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060001E1 RID: 481 RVA: 0x0000BC94 File Offset: 0x00009E94
		// (remove) Token: 0x060001E2 RID: 482 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		public event AutoCompleteTextbox_Thuoc.OnGridSelectionChanged _OnGridSelectionChanged;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060001E3 RID: 483 RVA: 0x0000BD0C File Offset: 0x00009F0C
		// (remove) Token: 0x060001E4 RID: 484 RVA: 0x0000BD48 File Offset: 0x00009F48
		public event AutoCompleteTextbox_Thuoc.OnEnterMe _OnEnterMe;

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000BD84 File Offset: 0x00009F84
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000BD9B File Offset: 0x00009F9B
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000BDA4 File Offset: 0x00009FA4
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000BDBB File Offset: 0x00009FBB
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000BDDB File Offset: 0x00009FDB
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000BDFB File Offset: 0x00009FFB
		public TextBox txtMyID { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000BE04 File Offset: 0x0000A004
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000BE1B File Offset: 0x0000A01B
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000BE24 File Offset: 0x0000A024
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000BE3B File Offset: 0x0000A03B
		public TextBox txtMyName { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000BE44 File Offset: 0x0000A044
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000BE5B File Offset: 0x0000A05B
		public object MyID { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000BE64 File Offset: 0x0000A064
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000BE7B File Offset: 0x0000A07B
		public string MyCode { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000BE84 File Offset: 0x0000A084
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000BE9B File Offset: 0x0000A09B
		public Control txtNext { get; set; }

		// Token: 0x060001F7 RID: 503 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		public AutoCompleteTextbox_Thuoc()
		{
			this.MinTypedCharacters = 2;
			this.ExtraWidth = 0;
			this.ExtraWidth_Pre = 0;
			this.GridView = true;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
			this.DefaultCode = "-1";
			this.DefaultID = "-1";
			this.splitChar = '@';
			this.splitCharIDAndCode = '#';
			this.MaxHeight = -1;
			this.RaiseEvent = false;
			this.CompareNoID = true;
			this.FillValueAfterSelect = false;
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
			this._useGrid.CheckOnClick = true;
			this._useGrid.Click += this._useGrid_Click;
			this.ctx.Items.Add(this._useGrid);
			this.ContextMenuStrip = this.ctx;
			this.CaseSensitive = false;
			this.AutoCompleteList = new List<string>();
			this._grid = new ucGrid();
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
			if (!this.panel.Controls.Contains(this._grid))
			{
				this.panel.Controls.Add(this._grid);
			}
			this.listBox.Dock = DockStyle.Fill;
			this._grid.Dock = DockStyle.Fill;
			this.listBox.SelectionMode = SelectionMode.One;
			this.listBox.KeyDown += this.listBox_KeyDown;
			this.listBox.MouseClick += this.listBox_MouseClick;
			this.listBox.MouseDoubleClick += this.listBox_MouseDoubleClick;
			this.listBox.SelectedIndexChanged += this.listBox_SelectedIndexChanged;
			this.CurrentAutoCompleteList = new List<string>();
			this.CurrentAutoCompleteList_IDAndCode = new List<string>();
			this.CurrentAutoCompleteList_IDThuockho = new List<string>();
			this.listBox.DataSource = this.CurrentAutoCompleteList;
			this._grid._OnCellValueChanged += this._grid__OnCellValueChanged;
			this._grid._OnKeyDown += this._grid__OnKeyDown;
			this._grid._OnPreviewKeyDown += this._grid__OnPreviewKeyDown;
			this._grid._OnSelectionChanged += this._grid__OnSelectionChanged;
			this._grid.AllowedChanged = false;
			this.oldText = this.Text;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000C323 File Offset: 0x0000A523
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000C350 File Offset: 0x0000A550
		private void _useGrid_Click(object sender, EventArgs e)
		{
			this.GridView = this._useGrid.Checked;
			this.ChangeDataSource();
			if (this._OnChangedView != null)
			{
				this._OnChangedView(this.GridView);
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000C398 File Offset: 0x0000A598
		private void _grid__OnSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
		{
			if (this.AllowTextChanged)
			{
				if (this.txtMyID != null)
				{
					this.txtMyID.Text = ID;
				}
				if (this.txtMyID_Edit != null)
				{
					this.txtMyID_Edit.Text = ID;
				}
				id_thuockho = id_thuockho;
				this.MyID = ID;
				if (this.txtMyName != null)
				{
					this.txtMyName.Text = _name;
				}
				if (this.txtMyName_Edit != null)
				{
					this.txtMyName_Edit.Text = _name;
				}
				this._OnGridSelectionChanged(ID, id_thuockho, _name, Dongia, phuthu, tutuc);
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000C43D File Offset: 0x0000A63D
		private void _grid__OnKeyDown(string ID, int id_thuockho, string _name, string ngayhethan)
		{
			this._Text = _name;
			this.OnKeyDown(new KeyEventArgs(Keys.Return));
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000C456 File Offset: 0x0000A656
		private void _grid__OnPreviewKeyDown()
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000C459 File Offset: 0x0000A659
		private void _grid__OnCellValueChanged(string _name, int id_thuockho, string dongia, string donvi)
		{
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001FF RID: 511 RVA: 0x0000C45C File Offset: 0x0000A65C
		// (set) Token: 0x06000200 RID: 512 RVA: 0x0000C479 File Offset: 0x0000A679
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000C48C File Offset: 0x0000A68C
		// (set) Token: 0x06000202 RID: 514 RVA: 0x0000C4A9 File Offset: 0x0000A6A9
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		// (set) Token: 0x06000204 RID: 516 RVA: 0x0000C4D3 File Offset: 0x0000A6D3
		public string DefaultID { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0000C4DC File Offset: 0x0000A6DC
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000C4F3 File Offset: 0x0000A6F3
		public string DefaultCode { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000C4FC File Offset: 0x0000A6FC
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000C513 File Offset: 0x0000A713
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000C51C File Offset: 0x0000A71C
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000C533 File Offset: 0x0000A733
		public bool CaseSensitive { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000C53C File Offset: 0x0000A73C
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000C553 File Offset: 0x0000A753
		public bool GridView { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000C55C File Offset: 0x0000A75C
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000C573 File Offset: 0x0000A773
		public bool AllowedSelectPrice { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000C57C File Offset: 0x0000A77C
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000C593 File Offset: 0x0000A793
		public bool CompareNoID { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000C59C File Offset: 0x0000A79C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000C5B3 File Offset: 0x0000A7B3
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000C5BC File Offset: 0x0000A7BC
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000C5D3 File Offset: 0x0000A7D3
		public int ExtraWidth { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000C5F3 File Offset: 0x0000A7F3
		public int ExtraWidth_Pre { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000C5FC File Offset: 0x0000A7FC
		// (set) Token: 0x06000218 RID: 536 RVA: 0x0000C613 File Offset: 0x0000A813
		public char splitChar { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000C61C File Offset: 0x0000A81C
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000C633 File Offset: 0x0000A833
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000093 RID: 147
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000C63C File Offset: 0x0000A83C
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000C655 File Offset: 0x0000A855
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000C680 File Offset: 0x0000A880
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000C6E4 File Offset: 0x0000A8E4
		public int SelectedIndex
		{
			get
			{
				int result;
				if (this.GridView)
				{
					if (this._grid.grdListDrug.CurrentRow == null)
					{
						result = -1;
					}
					else
					{
						result = this._grid.grdListDrug.CurrentRow.Position;
					}
				}
				else
				{
					result = this.listBox.SelectedIndex;
				}
				return result;
			}
			set
			{
				if (!this.GridView)
				{
					if (this.listBox.Items.Count != 0)
					{
						this.listBox.SelectedIndex = value;
					}
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000C72C File Offset: 0x0000A92C
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000C743 File Offset: 0x0000A943
		public string Drug_ID { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000C758 File Offset: 0x0000A958
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000C74C File Offset: 0x0000A94C
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000C778 File Offset: 0x0000A978
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000C76F File Offset: 0x0000A96F
		public bool RaiseEvent { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000C798 File Offset: 0x0000A998
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000C78F File Offset: 0x0000A98F
		public bool RaiseEventEnter { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000C7AF File Offset: 0x0000A9AF
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000C7CF File Offset: 0x0000A9CF
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000C7EF File Offset: 0x0000A9EF
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000C818 File Offset: 0x0000AA18
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000C80F File Offset: 0x0000AA0F
		private List<string> CurrentAutoCompleteList_IDThuockho { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000C838 File Offset: 0x0000AA38
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000C82F File Offset: 0x0000AA2F
		public int MaxHeight { get; set; }

		// Token: 0x06000231 RID: 561 RVA: 0x0000C850 File Offset: 0x0000AA50
		public void ChangeDataSource()
		{
			try
			{
				if (this.AllowedSelectPrice)
				{
					this.GridView = true;
				}
				this.id_thuockho = -1;
				this._grid.AllowedChanged = false;
				this._grid.HideColums(this.AllowedSelectPrice);
				this.MinTypedCharacters = 1;
				this._grid.Visible = this.GridView;
				this.listBox.Visible = !this.GridView;
				if (this.dtData == null)
				{
					this.AutoCompleteList = new List<string>();
				}
				else
				{
					this.dtData.DefaultView.RowFilter = "1=1";
					this.dtData.AcceptChanges();
					if (!this.GridView)
					{
						this.CreateAutocomplete();
					}
					else
					{
						Utility.SetDataSourceForDataGridEx_BasicNofilter(this._grid.grdListDrug, this.dtData, true, true, "1=1", DmucThuoc.Columns.TenThuoc);
						if (this._grid.grdListDrug.GetDataRows().Length > 0)
						{
							this._grid.grdListDrug.MoveFirst();
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				this._grid.AllowedChanged = true;
			}
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
		private void CreateAutocomplete()
		{
			try
			{
				if (this.dtData != null)
				{
					if (!this.dtData.Columns.Contains("ShortCut"))
					{
						this.dtData.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.dtData.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow[DmucThuoc.Columns.TenThuoc].ToString().Trim() + " " + (this.dtData.Columns.Contains(DmucThuoc.Columns.HoatChat) ? Utility.Bodau(dataRow[DmucThuoc.Columns.HoatChat].ToString().Trim()) : Utility.Bodau(dataRow[DmucThuoc.Columns.HoatChat].ToString().Trim()));
						string text2 = dataRow[DmucThuoc.Columns.MaThuoc].ToString().Trim();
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
				bool existed = this.dtData.Columns.Contains("id_thuockho");
				IEnumerable<string> source = from p in this.dtData.Select("1=1", DmucThuoc.Columns.TenThuoc).AsEnumerable<DataRow>()
				select string.Concat(new string[]
				{
					p[DmucThuoc.Columns.IdThuoc].ToString(),
					"#",
					p[DmucThuoc.Columns.MaThuoc].ToString(),
					"@",
					p[DmucThuoc.Columns.TenThuoc].ToString(),
					"(",
					this.dtData.Columns.Contains(DmucThuoc.Columns.HoatChat) ? p[DmucThuoc.Columns.HoatChat].ToString().Trim() : p[DmucThuoc.Columns.HoatChat].ToString().Trim(),
					")@",
					p["shortcut"].ToString(),
					"$",
					existed ? p["id_thuockho"].ToString() : "-1"
				});
				autoCompleteList = source.ToList<string>();
				this.AutoCompleteList = autoCompleteList;
				base.TextAlign = HorizontalAlignment.Center;
				this.CaseSensitive = false;
				this.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		private void txtDrug_Code_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000CDEB File Offset: 0x0000AFEB
		private void txtDrug_Code_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		private void LoadFilterDrugCode(string text)
		{
			string rowFilter = "";
			if (this.dtData != null && this.dtData.Rows.Count > 0)
			{
				try
				{
					if (Utility.DoTrim(text) == "")
					{
						rowFilter = "1=1";
					}
					if (text.Trim() != "")
					{
						rowFilter = string.Concat(new string[]
						{
							DmucThuoc.Columns.HoatChat,
							" like '%",
							text,
							"%' OR ",
							DmucThuoc.Columns.MaThuoc,
							" LIKE '%",
							text,
							"%' OR ",
							DmucThuoc.Columns.TenThuoc,
							" LIKE '%",
							text,
							"%' OR ",
							DmucThuoc.Columns.HoatChat,
							" LIKE '%",
							text,
							"%'"
						});
					}
					this.dtData.DefaultView.RowFilter = "1=1";
					this.dtData.DefaultView.RowFilter = rowFilter;
					this.dtData.AcceptChanges();
					this._grid.grdListDrug.MoveFirst();
				}
				catch (Exception)
				{
				}
				finally
				{
					if (this._grid.grdListDrug.GetDataRows().Length <= 0)
					{
						this.id_thuockho = -1;
					}
					this._grid.RowIndex = 1;
				}
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000CFA0 File Offset: 0x0000B1A0
		private int getHeighOfGridview()
		{
			int result;
			if ((this._grid.grdListDrug.RowCount + 1) * 15 >= 210)
			{
				result = 210;
			}
			else
			{
				result = (this._grid.grdListDrug.RowCount + 1) * 20;
			}
			return result;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000CFF0 File Offset: 0x0000B1F0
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

		// Token: 0x06000238 RID: 568 RVA: 0x0000D050 File Offset: 0x0000B250
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if ((args.Control && args.KeyCode == Keys.D) || args.KeyCode == Keys.Delete)
			{
				this._Text = "";
				this.setDefaultValue();
				if (this.RaiseEventEnterWhenEmpty)
				{
					this._OnEnterMe();
				}
				this.HideSuggestionListBox();
			}
			if (args.KeyCode == Keys.Up || args.KeyCode == Keys.NumPad8)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 1, false);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Down || args.KeyCode == Keys.NumPad2)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 1, true);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Prior)
			{
				this.MoveSelectionInListBox(this.SelectedIndex - 10, false);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Next)
			{
				this.MoveSelectionInListBox(this.SelectedIndex + 10, true);
				args.Handled = true;
			}
			else if (args.KeyCode == Keys.Return)
			{
				this.AllowChangedListBox = false;
				if (this.GridView)
				{
					if (Utility.isValidGrid(this._grid.grdListDrug) && this._grid.grdListDrug.CurrentRow.Position >= 0)
					{
						this.SelectItem();
					}
					this._grid.RowIndex = -1;
					this._grid.AllowedChanged = true;
					if (this.txtNext != null)
					{
						this.txtNext.Focus();
					}
				}
				else
				{
					if (this.listBox.SelectedIndex != -1 && this.CurrentAutoCompleteList.Count > 0)
					{
						this.SelectItem();
					}
					this.listBox.SelectedIndex = -1;
					if (this.txtNext != null)
					{
						this.txtNext.Focus();
					}
				}
				this.AllowChangedListBox = true;
				if (this.RaiseEventEnter && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
				args.Handled = true;
			}
			else
			{
				base.OnKeyDown(args);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000D2C0 File Offset: 0x0000B4C0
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

		// Token: 0x0600023A RID: 570 RVA: 0x0000D31C File Offset: 0x0000B51C
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000D350 File Offset: 0x0000B550
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000D390 File Offset: 0x0000B590
		private void listBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				if (base.TopLevelControl.Controls.Contains(this.panel))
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
					else if (this.CurrentAutoCompleteList.Count == this.CurrentAutoCompleteList_IDAndCode.Count && this.listBox.SelectedIndex >= 0)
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
							this.MyID = array[0];
							this.MyCode = array[1];
							this.id_thuockho = Utility.Int32Dbnull(this.CurrentAutoCompleteList_IDThuockho[this.listBox.SelectedIndex], -1);
							if (this.txtMyName != null)
							{
								this.txtMyName.Text = this.listBox.SelectedItem.ToString();
							}
							if (this.txtMyName_Edit != null)
							{
								this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
							}
						}
						if (this.RaiseEvent)
						{
							this._OnSelectionChanged();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException("listBox_SelectedIndexChanged", ex);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000D5F4 File Offset: 0x0000B7F4
		public void setDefaultValue()
		{
			this.id_thuockho = -1;
			this._grid.RowIndex = -1;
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
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000D6AC File Offset: 0x0000B8AC
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000D6DC File Offset: 0x0000B8DC
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000D70C File Offset: 0x0000B90C
		private void MoveSelectionInListBox(int Index, bool foreward)
		{
			if (this.GridView)
			{
				this.MoveSelectionInGrid(foreward);
			}
			else if (Index <= -1)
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

		// Token: 0x06000241 RID: 577 RVA: 0x0000D78C File Offset: 0x0000B98C
		private void MoveSelectionInGrid(bool foreward)
		{
			if (Utility.isValidGrid(this._grid.grdListDrug))
			{
				if (foreward)
				{
					if (this._grid.grdListDrug.CurrentRow.Position < this._grid.grdListDrug.RowCount - 1)
					{
						this._grid.grdListDrug.MoveNext();
					}
					else
					{
						this._grid.grdListDrug.MoveFirst();
					}
				}
				else if (this._grid.grdListDrug.CurrentRow.Position > 0)
				{
					this._grid.grdListDrug.MovePrevious();
				}
				else
				{
					this._grid.grdListDrug.MoveLast();
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000D858 File Offset: 0x0000BA58
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.GridView)
				{
					if (Utility.isValidGrid(this._grid.grdListDrug))
					{
						this._Text = this._grid.grdListDrug.GetValue(DmucThuoc.Columns.TenThuoc).ToString();
						base.Select(this.Text.Length, 0);
						this.AllowTextChanged = false;
						this._grid.AllowedChanged = this.AllowTextChanged;
						this._grid.grdListDrug.MoveFirst();
						this.AllowTextChanged = true;
					}
				}
				else if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					this.Text = this.listBox.SelectedItem.ToString();
					base.Select(this.Text.Length, 0);
					this.SelectedIndex = 0;
				}
				this.HideSuggestionListBox();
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
				this.CurrentAutoCompleteList_IDThuockho.Clear();
			}
			return result;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000D9AC File Offset: 0x0000BBAC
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
					if ((this.GridView && ((DataView)this._grid.grdListDrug.DataSource).Count > 0) || (this.CurrentAutoCompleteList != null && this.CurrentAutoCompleteList.Count > 0))
					{
						this.panel.Show();
						this.panel.BringToFront();
						if (this.GridView)
						{
							this._grid.grdListDrug.MoveFirst();
						}
						if (!this.GridView)
						{
							this.listBox_SelectedIndexChanged(this.listBox, new EventArgs());
						}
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
					this.setDefaultValue();
					this.HideSuggestionListBox();
				}
				if (Utility.DoTrim(this.Text) == "" && this.RaiseEventEnterWhenEmpty)
				{
					this._OnEnterMe();
				}
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		private void UpdateCurrentAutoCompleteList()
		{
			if (this.GridView)
			{
				this.LoadFilterDrugCode(this.Text);
			}
			else
			{
				string text = Utility.DoTrim(this.Text);
				if (text == "")
				{
					text = " ";
				}
				this.CurrentAutoCompleteList.Clear();
				this.CurrentAutoCompleteList_IDAndCode.Clear();
				this.CurrentAutoCompleteList_IDThuockho.Clear();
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
					if (this.CaseSensitive)
					{
						if (text3.IndexOf(text) > -1)
						{
							this.CurrentAutoCompleteList.Add(text2.Split(new char[]
							{
								this.splitChar
							})[1]);
							this.CurrentAutoCompleteList_IDAndCode.Add(text2.Split(new char[]
							{
								this.splitChar
							})[0]);
							this.CurrentAutoCompleteList_IDThuockho.Add(text2.Substring(text2.LastIndexOf("$") + 1));
						}
					}
					else if (text3.ToLower().IndexOf(text.ToLower()) > -1)
					{
						this.CurrentAutoCompleteList.Add(text2.Split(new char[]
						{
							this.splitChar
						})[1]);
						this.CurrentAutoCompleteList_IDAndCode.Add(text2.Split(new char[]
						{
							this.splitChar
						})[0]);
						this.CurrentAutoCompleteList_IDThuockho.Add(text2.Substring(text2.LastIndexOf("$") + 1));
					}
				}
			}
			this.UpdateListBoxItems();
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		private void UpdateListBoxItems()
		{
			try
			{
				if (base.TopLevelControl != null)
				{
					this._grid.Visible = this.GridView;
					this.listBox.Visible = !this.GridView;
					if (this.GridView)
					{
						this._grid.BringToFront();
					}
					else
					{
						this._grid.SendToBack();
					}
					this.panel.Width = base.Width + this.ExtraWidth + (this.GridView ? this.ExtraWidth_Pre : 0);
					this.panel.Height = this.GetMyHeigh();
					this.panel.Location = this.FindLocation(this) + new Size(0, base.Height);
					if (!base.TopLevelControl.Controls.Contains(this.panel))
					{
						base.TopLevelControl.Controls.Add(this.panel);
					}
					if (!this.GridView)
					{
						((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000DF3C File Offset: 0x0000C13C
		private Point FindLocation(Control ctrl)
		{
			Point point = ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
			return new Point(point.X - (this.GridView ? this.ExtraWidth_Pre : 0), point.Y);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000DF90 File Offset: 0x0000C190
		private int GetMyHeigh()
		{
			int result;
			if (this.GridView)
			{
				result = ((this.MaxHeight <= -1) ? 300 : this.MaxHeight);
			}
			else if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight && this.MaxHeight > base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y)
			{
				result = base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y;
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
				result = base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y;
			}
			return result;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000E0BC File Offset: 0x0000C2BC
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000C8 RID: 200
		private ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x040000C9 RID: 201
		private ListBox listBox;

		// Token: 0x040000CA RID: 202
		private ToolStripMenuItem _useGrid = new ToolStripMenuItem("Tìm theo lưới");

		// Token: 0x040000CF RID: 207
		private ucGrid _grid;

		// Token: 0x040000D0 RID: 208
		private string oldText;

		// Token: 0x040000D1 RID: 209
		public DataTable dtData = null;

		// Token: 0x040000D2 RID: 210
		public bool AllowTextChanged = true;

		// Token: 0x040000D3 RID: 211
		public object currentID = null;

		// Token: 0x040000D4 RID: 212
		private IContainer components;

		// Token: 0x040000D5 RID: 213
		public int id_thuockho = -1;

		// Token: 0x040000D6 RID: 214
		private Panel panel;

		// Token: 0x040000D7 RID: 215
		private bool _RaiseEvent_old;

		// Token: 0x040000D8 RID: 216
		private bool RaiseEventEnter_old;

		// Token: 0x040000D9 RID: 217
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x040000DA RID: 218
		private string UnitName = "";

		// Token: 0x040000DB RID: 219
		private bool AllowChangedListBox = true;

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x0600024A RID: 586
		public delegate void OnSelectionChanged();

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x0600024E RID: 590
		public delegate void OnChangedView(bool gridview);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000252 RID: 594
		public delegate void OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x06000256 RID: 598
		public delegate void OnEnterMe();
	}
}
