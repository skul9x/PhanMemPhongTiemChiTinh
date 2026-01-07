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
	// Token: 0x02000008 RID: 8
	public class AutoCompleteTextbox_Thuoc : TextBox
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000B5 RID: 181 RVA: 0x000065CC File Offset: 0x000047CC
		// (remove) Token: 0x060000B6 RID: 182 RVA: 0x00006608 File Offset: 0x00004808
		public event AutoCompleteTextbox_Thuoc.OnChangedView _OnChangedView;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000B7 RID: 183 RVA: 0x00006644 File Offset: 0x00004844
		// (remove) Token: 0x060000B8 RID: 184 RVA: 0x00006680 File Offset: 0x00004880
		public event AutoCompleteTextbox_Thuoc.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000B9 RID: 185 RVA: 0x000066BC File Offset: 0x000048BC
		// (remove) Token: 0x060000BA RID: 186 RVA: 0x000066F8 File Offset: 0x000048F8
		public event AutoCompleteTextbox_Thuoc.OnGridSelectionChanged _OnGridSelectionChanged;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000BB RID: 187 RVA: 0x00006734 File Offset: 0x00004934
		// (remove) Token: 0x060000BC RID: 188 RVA: 0x00006770 File Offset: 0x00004970
		public event AutoCompleteTextbox_Thuoc.OnEnterMe _OnEnterMe;

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000067AC File Offset: 0x000049AC
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000067C3 File Offset: 0x000049C3
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000067CC File Offset: 0x000049CC
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000067E3 File Offset: 0x000049E3
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000067EC File Offset: 0x000049EC
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00006803 File Offset: 0x00004A03
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000680C File Offset: 0x00004A0C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00006823 File Offset: 0x00004A23
		public TextBox txtMyID { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000682C File Offset: 0x00004A2C
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00006843 File Offset: 0x00004A43
		public TextBox txtMyCode { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000684C File Offset: 0x00004A4C
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00006863 File Offset: 0x00004A63
		public TextBox txtMyName { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000686C File Offset: 0x00004A6C
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00006883 File Offset: 0x00004A83
		public object MyID { get; set; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000688C File Offset: 0x00004A8C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000068A3 File Offset: 0x00004AA3
		public string MyCode { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000068AC File Offset: 0x00004AAC
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000068C3 File Offset: 0x00004AC3
		public Control txtNext { get; set; }

		// Token: 0x060000CF RID: 207 RVA: 0x000068CC File Offset: 0x00004ACC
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
			this.MyText = "";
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
			this.listBox.BackColor = Color.FromKnownColor(KnownColor.Control);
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

		// Token: 0x060000D0 RID: 208 RVA: 0x00006D0A File Offset: 0x00004F0A
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006D49 File Offset: 0x00004F49
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00006D74 File Offset: 0x00004F74
		private void _useGrid_Click(object sender, EventArgs e)
		{
			this.GridView = this._useGrid.Checked;
			this.ChangeDataSource();
			if (this._OnChangedView != null)
			{
				this._OnChangedView(this.GridView);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006DBC File Offset: 0x00004FBC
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

		// Token: 0x060000D4 RID: 212 RVA: 0x00006E61 File Offset: 0x00005061
		private void _grid__OnKeyDown(string ID, int id_thuockho, string _name, string ngayhethan)
		{
			this._Text = _name;
			this.OnKeyDown(new KeyEventArgs(Keys.Return));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00006E7A File Offset: 0x0000507A
		private void _grid__OnPreviewKeyDown()
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006E7D File Offset: 0x0000507D
		private void _grid__OnCellValueChanged(string _name, int id_thuockho, string dongia, string donvi)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006E80 File Offset: 0x00005080
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00006E97 File Offset: 0x00005097
		public bool TakeCode { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00006EA0 File Offset: 0x000050A0
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00006EBD File Offset: 0x000050BD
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006ED0 File Offset: 0x000050D0
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00006EED File Offset: 0x000050ED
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006F00 File Offset: 0x00005100
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006F17 File Offset: 0x00005117
		public string DefaultID { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006F20 File Offset: 0x00005120
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00006F37 File Offset: 0x00005137
		public string DefaultCode { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006F40 File Offset: 0x00005140
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00006F57 File Offset: 0x00005157
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006F60 File Offset: 0x00005160
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006F77 File Offset: 0x00005177
		public bool CaseSensitive { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006F80 File Offset: 0x00005180
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006F97 File Offset: 0x00005197
		public bool GridView { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006FA0 File Offset: 0x000051A0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00006FB7 File Offset: 0x000051B7
		public bool AllowedSelectPrice { get; set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006FC0 File Offset: 0x000051C0
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00006FD7 File Offset: 0x000051D7
		public bool CompareNoID { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006FE0 File Offset: 0x000051E0
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00006FF7 File Offset: 0x000051F7
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00007000 File Offset: 0x00005200
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00007017 File Offset: 0x00005217
		public int ExtraWidth { get; set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00007020 File Offset: 0x00005220
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00007037 File Offset: 0x00005237
		public int ExtraWidth_Pre { get; set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00007040 File Offset: 0x00005240
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00007057 File Offset: 0x00005257
		public char splitChar { get; set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00007060 File Offset: 0x00005260
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00007077 File Offset: 0x00005277
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000051 RID: 81
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00007080 File Offset: 0x00005280
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000709C File Offset: 0x0000529C
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x000070B3 File Offset: 0x000052B3
		public string MyText { get; set; }

		// Token: 0x060000F8 RID: 248 RVA: 0x000070BC File Offset: 0x000052BC
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000070E8 File Offset: 0x000052E8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000714C File Offset: 0x0000534C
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00007194 File Offset: 0x00005394
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000071AB File Offset: 0x000053AB
		public string Drug_ID { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000071C0 File Offset: 0x000053C0
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000071B4 File Offset: 0x000053B4
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000071E0 File Offset: 0x000053E0
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000071D7 File Offset: 0x000053D7
		public bool RaiseEvent { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00007200 File Offset: 0x00005400
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000071F7 File Offset: 0x000053F7
		public bool RaiseEventEnter { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00007220 File Offset: 0x00005420
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00007217 File Offset: 0x00005417
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00007240 File Offset: 0x00005440
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00007237 File Offset: 0x00005437
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00007260 File Offset: 0x00005460
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00007257 File Offset: 0x00005457
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00007280 File Offset: 0x00005480
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00007277 File Offset: 0x00005477
		private List<string> CurrentAutoCompleteList_IDThuockho { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000072A0 File Offset: 0x000054A0
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00007297 File Offset: 0x00005497
		public int MaxHeight { get; set; }

		// Token: 0x0600010D RID: 269 RVA: 0x000072B8 File Offset: 0x000054B8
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
						Utility.SetDataSourceForDataGridEx(this._grid.grdListDrug, this.dtData, false, true, "", DmucThuoc.Columns.TenThuoc);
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

		// Token: 0x0600010E RID: 270 RVA: 0x00007538 File Offset: 0x00005738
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

		// Token: 0x0600010F RID: 271 RVA: 0x00007884 File Offset: 0x00005A84
		public void SetId(object _Id)
		{
			try
			{
				this.MyID = _Id;
				List<string> list = (from q in this.AutoCompleteList
				where q.Contains(Utility.sDbnull(_Id) + "#")
				select q).ToList<string>();
				if (list.Count > 0)
				{
					this.try2getName(list.First<string>());
				}
				else
				{
					this.setDefaultValue();
					this._Text = "";
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00007964 File Offset: 0x00005B64
		public void SetCode(object code)
		{
			try
			{
				this.MyCode = code.ToString();
				List<string> list = (from q in this.AutoCompleteList
				where q.Contains("#" + Utility.DoTrim(code.ToString()) + "@")
				select q).ToList<string>();
				if (list.Count > 0)
				{
					this.try2getName(list.First<string>());
				}
				else
				{
					this.setDefaultValue();
					this._Text = "";
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00007A08 File Offset: 0x00005C08
		private void try2getName(string value)
		{
			try
			{
				string[] array = value.Split(new char[]
				{
					'#'
				});
				string[] array2 = array[1].Split(new char[]
				{
					'@'
				});
				if (array.Count<string>() == 2)
				{
					if (this.txtMyID != null)
					{
						this.txtMyID.Text = array[0];
					}
					if (this.txtMyID_Edit != null)
					{
						this.txtMyID_Edit.Text = array[0];
					}
					this.MyID = array[0];
				}
				if (array2.Count<string>() >= 2)
				{
					if (this.txtMyCode != null)
					{
						this.txtMyCode.Text = array2[0];
					}
					if (this.txtMyCode_Edit != null)
					{
						this.txtMyCode_Edit.Text = array2[0];
					}
					if (this.txtMyName_Edit != null)
					{
						this.txtMyName_Edit.Text = array2[1];
					}
					this.MyCode = array2[0];
					this.MyText = array2[1];
					if (this.TakeCode)
					{
						this._Text = this.MyCode;
					}
					else
					{
						this._Text = array2[1];
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007B5C File Offset: 0x00005D5C
		private void txtDrug_Code_KeyDown(object sender, KeyEventArgs e)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007B5F File Offset: 0x00005D5F
		private void txtDrug_Code_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007B64 File Offset: 0x00005D64
		private void LoadFilterDrugCode(string text)
		{
			string rowFilter = "1=1";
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
							"%' OR UnSigned_thuoc like '%",
							Utility.UnSignedCharacter(text),
							"%' "
						});
					}
					this.dtData.DefaultView.RowFilter = "1=1";
					this.dtData.DefaultView.RowFilter = rowFilter;
					this.dtData.AcceptChanges();
					this._grid.grdListDrug.Refresh();
				}
				catch (Exception)
				{
					this.ChangeDataSource();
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

		// Token: 0x06000115 RID: 277 RVA: 0x00007D0C File Offset: 0x00005F0C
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

		// Token: 0x06000116 RID: 278 RVA: 0x00007D5C File Offset: 0x00005F5C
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

		// Token: 0x06000117 RID: 279 RVA: 0x00007DBC File Offset: 0x00005FBC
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

		// Token: 0x06000118 RID: 280 RVA: 0x00008034 File Offset: 0x00006234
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

		// Token: 0x06000119 RID: 281 RVA: 0x00008090 File Offset: 0x00006290
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000080C4 File Offset: 0x000062C4
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008104 File Offset: 0x00006304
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
							this.MyText = this.listBox.SelectedItem.ToString();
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

		// Token: 0x0600011C RID: 284 RVA: 0x00008390 File Offset: 0x00006590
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
			this.MyText = "";
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008454 File Offset: 0x00006654
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.AllowChangedListBox = false;
			this.SelectItem();
			if (this.RaiseEventEnter)
			{
				this._OnEnterMe();
			}
			this.AllowChangedListBox = true;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008490 File Offset: 0x00006690
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.AllowChangedListBox = false;
			this.SelectItem();
			if (this.RaiseEventEnter)
			{
				this._OnEnterMe();
			}
			this.AllowChangedListBox = true;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000084CC File Offset: 0x000066CC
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

		// Token: 0x06000120 RID: 288 RVA: 0x0000854C File Offset: 0x0000674C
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

		// Token: 0x06000121 RID: 289 RVA: 0x00008618 File Offset: 0x00006818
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
						this.MyID = Utility.Int32Dbnull(this._grid.grdListDrug.GetValue("id_thuoc"), "-1");
						this.MyCode = Utility.sDbnull(this._grid.grdListDrug.GetValue("id_thuoc"), "-1");
						this.id_thuockho = Utility.Int32Dbnull(this._grid.grdListDrug.CurrentRow.Cells["id_thuockho"].Value, -1);
						base.Select(this.Text.Length, 0);
						this.AllowTextChanged = false;
						this._grid.AllowedChanged = this.AllowTextChanged;
						this._grid.grdListDrug.MoveFirst();
						this.AllowTextChanged = true;
					}
				}
				else if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					if (this.CurrentAutoCompleteList.Count != this.CurrentAutoCompleteList_IDAndCode.Count || this.listBox.SelectedIndex < 0)
					{
						return false;
					}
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
						this.MyText = this.listBox.SelectedItem.ToString();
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
					this._Text = this.listBox.SelectedItem.ToString();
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

		// Token: 0x06000122 RID: 290 RVA: 0x000089A8 File Offset: 0x00006BA8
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
					this.AllowChangedListBox = false;
					this.listBox.SelectedIndex = -1;
					this.AllowChangedListBox = true;
					this.CurrentAutoCompleteList.Clear();
					this.CurrentAutoCompleteList_IDAndCode.Clear();
					this.CurrentAutoCompleteList_IDThuockho.Clear();
					this.setDefaultValue();
					this.HideSuggestionListBox();
				}
				if (this.RaiseEventEnterWhenEmpty && this._OnSelectionChanged != null)
				{
					this._OnSelectionChanged();
				}
				if (Utility.DoTrim(this.Text) == "" && this.RaiseEventEnterWhenEmpty)
				{
					this._OnEnterMe();
				}
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008BF4 File Offset: 0x00006DF4
		public void ClearMe()
		{
			this.AllowTextChanged = false;
			base.Clear();
			this.AllowChangedListBox = false;
			this.listBox.SelectedIndex = -1;
			this.AllowChangedListBox = true;
			this.CurrentAutoCompleteList.Clear();
			this.CurrentAutoCompleteList_IDAndCode.Clear();
			this.CurrentAutoCompleteList_IDThuockho.Clear();
			this.setDefaultValue();
			this.AllowTextChanged = true;
			this.HideSuggestionListBox();
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00008C64 File Offset: 0x00006E64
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

		// Token: 0x06000125 RID: 293 RVA: 0x00008EA0 File Offset: 0x000070A0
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

		// Token: 0x06000126 RID: 294 RVA: 0x00008FF4 File Offset: 0x000071F4
		private Point FindLocation(Control ctrl)
		{
			Point point = ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
			return new Point(point.X - (this.GridView ? this.ExtraWidth_Pre : 0), point.Y);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000904C File Offset: 0x0000724C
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

		// Token: 0x06000128 RID: 296 RVA: 0x0000917A File Offset: 0x0000737A
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000049 RID: 73
		private ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x0400004A RID: 74
		private ListBox listBox;

		// Token: 0x0400004B RID: 75
		private ToolStripMenuItem _useGrid = new ToolStripMenuItem("Tìm theo lưới");

		// Token: 0x04000050 RID: 80
		public ucGrid _grid;

		// Token: 0x04000051 RID: 81
		private string oldText;

		// Token: 0x04000052 RID: 82
		public DataTable dtData = null;

		// Token: 0x04000053 RID: 83
		public bool AllowTextChanged = true;

		// Token: 0x04000054 RID: 84
		public object currentID = null;

		// Token: 0x04000055 RID: 85
		private IContainer components;

		// Token: 0x04000056 RID: 86
		public int id_thuockho = -1;

		// Token: 0x04000057 RID: 87
		private Panel panel;

		// Token: 0x04000058 RID: 88
		private bool _RaiseEvent_old;

		// Token: 0x04000059 RID: 89
		private bool RaiseEventEnter_old;

		// Token: 0x0400005A RID: 90
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x0400005B RID: 91
		private string UnitName = "";

		// Token: 0x0400005C RID: 92
		private bool AllowChangedListBox = true;

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600012A RID: 298
		public delegate void OnSelectionChanged();

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600012E RID: 302
		public delegate void OnChangedView(bool gridview);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000132 RID: 306
		public delegate void OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000136 RID: 310
		public delegate void OnEnterMe();
	}
}
