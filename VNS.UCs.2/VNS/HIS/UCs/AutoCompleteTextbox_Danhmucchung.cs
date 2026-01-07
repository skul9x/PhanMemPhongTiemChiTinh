using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x0200000D RID: 13
	public class AutoCompleteTextbox_Danhmucchung : TextBox
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000918C File Offset: 0x0000738C
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000091A3 File Offset: 0x000073A3
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000091AC File Offset: 0x000073AC
		// (set) Token: 0x0600013C RID: 316 RVA: 0x000091C3 File Offset: 0x000073C3
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000091CC File Offset: 0x000073CC
		// (set) Token: 0x0600013E RID: 318 RVA: 0x000091E3 File Offset: 0x000073E3
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600013F RID: 319 RVA: 0x000091EC File Offset: 0x000073EC
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00009203 File Offset: 0x00007403
		public TextBox txtMyID { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000920C File Offset: 0x0000740C
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00009223 File Offset: 0x00007423
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000922C File Offset: 0x0000742C
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00009243 File Offset: 0x00007443
		public TextBox txtMyName { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000924C File Offset: 0x0000744C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00009263 File Offset: 0x00007463
		public Control txtNext { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000926C File Offset: 0x0000746C
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00009283 File Offset: 0x00007483
		public object MyID { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000928C File Offset: 0x0000748C
		// (set) Token: 0x0600014A RID: 330 RVA: 0x000092A3 File Offset: 0x000074A3
		public string MyCode { get; set; }

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600014B RID: 331 RVA: 0x000092AC File Offset: 0x000074AC
		// (remove) Token: 0x0600014C RID: 332 RVA: 0x000092E8 File Offset: 0x000074E8
		public event AutoCompleteTextbox_Danhmucchung.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600014D RID: 333 RVA: 0x00009324 File Offset: 0x00007524
		// (remove) Token: 0x0600014E RID: 334 RVA: 0x00009360 File Offset: 0x00007560
		public event AutoCompleteTextbox_Danhmucchung.OnEnterMe _OnEnterMe;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600014F RID: 335 RVA: 0x0000939C File Offset: 0x0000759C
		// (remove) Token: 0x06000150 RID: 336 RVA: 0x000093D8 File Offset: 0x000075D8
		public event AutoCompleteTextbox_Danhmucchung.OnShowData _OnShowData;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000151 RID: 337 RVA: 0x00009414 File Offset: 0x00007614
		// (remove) Token: 0x06000152 RID: 338 RVA: 0x00009450 File Offset: 0x00007650
		public event AutoCompleteTextbox_Danhmucchung.OnSaveAs _OnSaveAs;

		// Token: 0x06000153 RID: 339 RVA: 0x0000948C File Offset: 0x0000768C
		public AutoCompleteTextbox_Danhmucchung()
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
			this.AddValues = true;
			this.AutoCompleteList = new List<string>();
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
			this._item.Click += this._item_Click;
			this._itemSaveas.Click += this._itemSaveas_Click;
			this._itemRefresh.Click += this._itemRefresh_Click;
			this.ctx.Items.Add(this._item);
			this.ctx.Items.Add(this._itemSaveas);
			this.ctx.Items.Add(this._itemRefresh);
			this.ContextMenuStrip = this.ctx;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000098C2 File Offset: 0x00007AC2
		private void _itemRefresh_Click(object sender, EventArgs e)
		{
			this.Init();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000098CC File Offset: 0x00007ACC
		private void _itemSaveas_Click(object sender, EventArgs e)
		{
			if (this._OnSaveAs != null)
			{
				this._OnSaveAs();
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000098F4 File Offset: 0x00007AF4
		private void _item_Click(object sender, EventArgs e)
		{
			if (this._OnShowData != null)
			{
				this._OnShowData();
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000991B File Offset: 0x00007B1B
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000995A File Offset: 0x00007B5A
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00009984 File Offset: 0x00007B84
		// (set) Token: 0x0600015A RID: 346 RVA: 0x000099A1 File Offset: 0x00007BA1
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000099B4 File Offset: 0x00007BB4
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000099D1 File Offset: 0x00007BD1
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000099E4 File Offset: 0x00007BE4
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000099FB File Offset: 0x00007BFB
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00009A04 File Offset: 0x00007C04
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00009A1B File Offset: 0x00007C1B
		public bool CaseSensitive { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00009A24 File Offset: 0x00007C24
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00009A3B File Offset: 0x00007C3B
		public bool AddValues { get; set; }

		// Token: 0x1700006B RID: 107
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00009A44 File Offset: 0x00007C44
		public bool AllowEdit
		{
			set
			{
				this._item.Visible = value;
				this._itemSaveas.Visible = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00009A64 File Offset: 0x00007C64
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00009A7B File Offset: 0x00007C7B
		public bool TakeCode { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00009A84 File Offset: 0x00007C84
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00009A9B File Offset: 0x00007C9B
		public bool CompareNoID { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00009AA4 File Offset: 0x00007CA4
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00009ABB File Offset: 0x00007CBB
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00009AC4 File Offset: 0x00007CC4
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00009ADB File Offset: 0x00007CDB
		public int ExtraWidth { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00009AE4 File Offset: 0x00007CE4
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00009AFB File Offset: 0x00007CFB
		public char splitChar { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00009B04 File Offset: 0x00007D04
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00009B1B File Offset: 0x00007D1B
		public string DefaultID { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00009B24 File Offset: 0x00007D24
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00009B3B File Offset: 0x00007D3B
		public string DefaultCode { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00009B44 File Offset: 0x00007D44
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009B5B File Offset: 0x00007D5B
		public string LOAI_DANHMUC { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00009B64 File Offset: 0x00007D64
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00009B7B File Offset: 0x00007D7B
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000075 RID: 117
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00009B84 File Offset: 0x00007D84
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00009BA0 File Offset: 0x00007DA0
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00009BB8 File Offset: 0x00007DB8
		public HorizontalAlignment _TextAlign
		{
			get
			{
				return base.TextAlign;
			}
			set
			{
				base.TextAlign = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00009BC4 File Offset: 0x00007DC4
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00009BE4 File Offset: 0x00007DE4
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00009C18 File Offset: 0x00007E18
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00009C2F File Offset: 0x00007E2F
		public string Drug_ID { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009C44 File Offset: 0x00007E44
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009C38 File Offset: 0x00007E38
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009C64 File Offset: 0x00007E64
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009C5B File Offset: 0x00007E5B
		public bool RaiseEvent { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00009C84 File Offset: 0x00007E84
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009C7B File Offset: 0x00007E7B
		public bool RaiseEventEnter { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009CA4 File Offset: 0x00007EA4
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009C9B File Offset: 0x00007E9B
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009CC4 File Offset: 0x00007EC4
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00009CBB File Offset: 0x00007EBB
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00009CE4 File Offset: 0x00007EE4
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009CDB File Offset: 0x00007EDB
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00009D04 File Offset: 0x00007F04
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00009CFB File Offset: 0x00007EFB
		public int MaxHeight { get; set; }

		// Token: 0x0600018B RID: 395 RVA: 0x00009D1B File Offset: 0x00007F1B
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009D48 File Offset: 0x00007F48
		public void SetCode(string code)
		{
			this.myCode = code;
			this.MyCode = this.myCode;
			if (this.dtData != null)
			{
				DataRow[] array = this.dtData.Select("MA='" + code + "'");
				if (array.Length > 0)
				{
					this._Text = array[0]["TEN"].ToString();
				}
				else
				{
					this._Text = "";
					this.setDefaultValue();
				}
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009E38 File Offset: 0x00008038
		public void Init()
		{
			try
			{
				bool flag = globalVariables.IsAdmin;
				if (!flag)
				{
					flag = (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_themdanhmucdungchung"));
				}
				if (!this.AddValues)
				{
					flag = false;
				}
				this.AllowEdit = flag;
				this.dtData = SPs.DmucLaydulieudanhmuchung(this.LOAI_DANHMUC, globalVariables.UserName).GetDataSet().Tables[0];
				if (this.dtData != null && this.dtData.Columns.Count > 0)
				{
					if (!this.dtData.Columns.Contains("ShortCut"))
					{
						this.dtData.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.dtData.DefaultView.Sort = DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten;
					if (this.dtData.DefaultView.Count == 1)
					{
						this.defaultItem = this.dtData.DefaultView[0]["MA"].ToString().Trim();
					}
					foreach (object obj in this.dtData.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj;
						if (Utility.Byte2Bool(dataRowView[DmucChung.Columns.TrangthaiMacdinh]))
						{
							this.defaultItem = dataRowView["MA"].ToString().Trim();
						}
						string text = dataRowView["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRowView["TEN"].ToString().Trim());
						string text2 = dataRowView["MA"].ToString().Trim();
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
						dataRowView["ShortCut"] = text2;
					}
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in this.dtData.AsEnumerable()
					select string.Concat(new string[]
					{
						"-1#",
						p.Field("MA"),
						"@",
						p.Field("TEN"),
						"@",
						p.Field("shortcut")
					});
					autoCompleteList = source.ToList<string>();
					this.AutoCompleteList = autoCompleteList;
					this.CaseSensitive = false;
					this.MinTypedCharacters = 1;
					this.SetCode(this.defaultItem);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000A240 File Offset: 0x00008440
		public void Init(List<string> lstValues)
		{
			try
			{
				List<string> autoCompleteList = new List<string>();
				IEnumerable<string> source = from p in lstValues
				select string.Concat(new string[]
				{
					"-1#",
					p,
					"@",
					p,
					"@SC"
				});
				autoCompleteList = source.ToList<string>();
				this.AutoCompleteList = autoCompleteList;
				this.CaseSensitive = false;
				this.MinTypedCharacters = 1;
				this.SetCode(this.defaultItem);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A338 File Offset: 0x00008538
		public void Init(string IncludeList)
		{
			try
			{
				bool flag = globalVariables.IsAdmin;
				if (!flag)
				{
					flag = (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_themdanhmucdungchung"));
				}
				this.AllowEdit = flag;
				IncludeList = "," + IncludeList + ",";
				this.dtData = AutoCompleteTextbox_Danhmucchung.LayDulieuDanhmucChung(new List<string>
				{
					this.LOAI_DANHMUC
				});
				DataTable dataTable = this.dtData.Clone();
				foreach (object obj in this.dtData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (IncludeList.Contains("ALL") || IncludeList.Contains("," + Utility.sDbnull(dataRow["MA"]) + ","))
					{
						dataTable.ImportRow(dataRow);
					}
				}
				this.dtData = dataTable.Copy();
				if (this.dtData != null && this.dtData.Columns.Count > 0)
				{
					if (!this.dtData.Columns.Contains("ShortCut"))
					{
						this.dtData.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					this.dtData.DefaultView.Sort = DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten;
					if (this.dtData.Rows.Count == 1)
					{
						this.defaultItem = this.dtData.Rows[0]["MA"].ToString().Trim();
					}
					foreach (object obj2 in this.dtData.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj2;
						if (Utility.Byte2Bool(dataRowView[DmucChung.Columns.TrangthaiMacdinh]))
						{
							this.defaultItem = dataRowView["MA"].ToString().Trim();
						}
						string text = dataRowView["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRowView["TEN"].ToString().Trim());
						string text2 = dataRowView["MA"].ToString().Trim();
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
						dataRowView["ShortCut"] = text2;
					}
					List<string> autoCompleteList = new List<string>();
					EnumerableRowCollection<string> source = from p in this.dtData.AsEnumerable()
					select string.Concat(new string[]
					{
						"-1#",
						p.Field("MA"),
						"@",
						p.Field("TEN"),
						"@",
						p.Field("shortcut")
					});
					autoCompleteList = source.ToList<string>();
					this.AutoCompleteList = autoCompleteList;
					this.CaseSensitive = false;
					this.MinTypedCharacters = 1;
					this.SetCode(this.defaultItem);
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A7D0 File Offset: 0x000089D0
		public void SetDefaultItem()
		{
			this.SetCode(this.defaultItem);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A894 File Offset: 0x00008A94
		public void Init(DataTable dtData, List<string> lstIdCodeName)
		{
			try
			{
				this.lstIdCodeName = lstIdCodeName;
				this.dtData = dtData;
				if (dtData != null)
				{
					if (!dtData.Columns.Contains("ShortCut"))
					{
						dtData.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in dtData.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj;
						string text = dataRowView[lstIdCodeName[2]].ToString().Trim() + " " + Utility.Bodau(dataRowView[lstIdCodeName[2]].ToString().Trim());
						string text2 = dataRowView[lstIdCodeName[1]].ToString().Trim();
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
						dataRowView["ShortCut"] = text2;
					}
				}
			}
			catch
			{
			}
			finally
			{
				List<string> autoCompleteList = new List<string>();
				EnumerableRowCollection<string> source = from p in dtData.AsEnumerable()
				select string.Concat(new string[]
				{
					Utility.sDbnull(p[lstIdCodeName[0]], ""),
					"#",
					Utility.sDbnull(p[lstIdCodeName[1]], ""),
					"@",
					Utility.sDbnull(p[lstIdCodeName[2]], ""),
					"@",
					Utility.sDbnull(p["shortcut"], "")
				});
				autoCompleteList = source.ToList<string>();
				this.AutoCompleteList = autoCompleteList;
				base.TextAlign = this._TextAlign;
				this.CaseSensitive = false;
				this.MinTypedCharacters = 1;
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000ABCC File Offset: 0x00008DCC
		public void Init(DataTable dtData)
		{
			try
			{
				bool flag = globalVariables.IsAdmin;
				if (!flag)
				{
					flag = (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_themdanhmucdungchung"));
				}
				this.AllowEdit = flag;
				string code = "";
				if (dtData != null && dtData.Columns.Count > 0)
				{
					DataRow[] array = dtData.Select("LOAI='" + this.LOAI_DANHMUC + "'", DmucChung.Columns.SttHthi);
					if (array.Length > 0)
					{
						dtData = array.CopyToDataTable<DataRow>();
						if (dtData != null)
						{
							if (!dtData.Columns.Contains("ShortCut"))
							{
								dtData.Columns.Add(new DataColumn("ShortCut", typeof(string)));
							}
							dtData.DefaultView.Sort = DmucChung.Columns.SttHthi + "," + DmucChung.Columns.Ten;
							if (dtData.DefaultView.Count == 1)
							{
								code = dtData.DefaultView[0]["MA"].ToString().Trim();
							}
							foreach (object obj in dtData.DefaultView)
							{
								DataRowView dataRowView = (DataRowView)obj;
								if (Utility.Byte2Bool(dataRowView[DmucChung.Columns.TrangthaiMacdinh]))
								{
									code = dataRowView["MA"].ToString().Trim();
								}
								string text = dataRowView["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRowView["TEN"].ToString().Trim());
								string text2 = dataRowView["MA"].ToString().Trim();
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
								dataRowView["ShortCut"] = text2;
							}
							List<string> autoCompleteList = new List<string>();
							EnumerableRowCollection<string> source = from p in dtData.AsEnumerable()
							select string.Concat(new string[]
							{
								"-1#",
								p.Field("MA"),
								"@",
								p.Field("TEN"),
								"@",
								p.Field("shortcut")
							});
							autoCompleteList = source.ToList<string>();
							this.AutoCompleteList = autoCompleteList;
							this.SetCode(code);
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

		// Token: 0x06000193 RID: 403 RVA: 0x0000AF80 File Offset: 0x00009180
		public static DataTable LayDulieuDanhmucChung(List<string> lstLoai)
		{
			DataTable result = new DataTable();
			if (globalVariables.IsAdmin)
			{
				result = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).OrderAsc(new string[]
				{
					DmucChung.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
			}
			else if (THU_VIEN_CHUNG.Laygiatrithamsohethong("DMUC_DUNGCHUNG", "0", false) == "0")
			{
				result = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).And(DmucChung.Columns.NguoiTao).IsEqualTo(globalVariables.UserName).Or(DmucChung.Columns.Loai).In(lstLoai).And(DmucChung.Columns.NguoiTao).IsEqualTo("ADMIN").OrderAsc(new string[]
				{
					DmucChung.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
			}
			else
			{
				result = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).And(DmucChung.Columns.NguoiTao).IsEqualTo(globalVariables.UserName).Or(DmucChung.Columns.Loai).In(lstLoai).And(DmucChung.Columns.NguoiTao).IsEqualTo("ADMIN").OrderAsc(new string[]
				{
					DmucChung.Columns.SttHthi
				}).ExecuteDataSet().Tables[0];
			}
			return result;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000B118 File Offset: 0x00009318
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

		// Token: 0x06000195 RID: 405 RVA: 0x0000B178 File Offset: 0x00009378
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

		// Token: 0x06000196 RID: 406 RVA: 0x0000B37C File Offset: 0x0000957C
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

		// Token: 0x06000197 RID: 407 RVA: 0x0000B3D8 File Offset: 0x000095D8
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000B40C File Offset: 0x0000960C
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000B44C File Offset: 0x0000964C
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
						string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].Trim().Split(new char[]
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

		// Token: 0x0600019A RID: 410 RVA: 0x0000B680 File Offset: 0x00009880
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.AllowChangedListBox = false;
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
			this.AllowChangedListBox = true;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000B6C8 File Offset: 0x000098C8
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.AllowChangedListBox = false;
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
			this.AllowChangedListBox = true;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000B710 File Offset: 0x00009910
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

		// Token: 0x0600019D RID: 413 RVA: 0x0000B778 File Offset: 0x00009978
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].Trim().Split(new char[]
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
								this._Text = array[1];
							}
						}
						else
						{
							this._Text = this.listBox.SelectedItem.ToString();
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

		// Token: 0x0600019E RID: 414 RVA: 0x0000B98C File Offset: 0x00009B8C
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
				if (this.RaiseEventEnterWhenEmpty && this._OnSelectionChanged != null)
				{
					this._OnSelectionChanged();
				}
				if (Utility.DoTrim(this.Text) == "" && this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
				{
					this._OnEnterMe();
				}
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000BB98 File Offset: 0x00009D98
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

		// Token: 0x060001A0 RID: 416 RVA: 0x0000BC48 File Offset: 0x00009E48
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

		// Token: 0x060001A1 RID: 417 RVA: 0x0000BE00 File Offset: 0x0000A000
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

		// Token: 0x060001A2 RID: 418 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000BF10 File Offset: 0x0000A110
		private int GetMyHeigh()
		{
			int result;
			if ((this.CurrentAutoCompleteList.Count + 1) * 15 >= this.MaxHeight && this.MaxHeight > base.TopLevelControl.ClientSize.Height - base.Height - base.Location.Y)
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

		// Token: 0x060001A4 RID: 420 RVA: 0x0000C01B File Offset: 0x0000A21B
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x0400007D RID: 125
		private readonly ToolTip _ToolTip = new ToolTip();

		// Token: 0x0400007E RID: 126
		private readonly ToolStripMenuItem _item = new ToolStripMenuItem("Cấu hình danh mục");

		// Token: 0x0400007F RID: 127
		private readonly ToolStripMenuItem _itemRefresh = new ToolStripMenuItem("Refresh");

		// Token: 0x04000080 RID: 128
		private readonly ToolStripMenuItem _itemSaveas = new ToolStripMenuItem("Lưu thành");

		// Token: 0x04000081 RID: 129
		private readonly ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x04000082 RID: 130
		private readonly ListBox listBox;

		// Token: 0x04000083 RID: 131
		private readonly Panel panel;

		// Token: 0x04000084 RID: 132
		public bool AllowTextChanged = true;

		// Token: 0x04000085 RID: 133
		private IContainer components;

		// Token: 0x04000086 RID: 134
		public object currentID = null;

		// Token: 0x04000087 RID: 135
		public DataTable dtData = null;

		// Token: 0x04000088 RID: 136
		private List<string> lstIdCodeName = new List<string>();

		// Token: 0x04000089 RID: 137
		public string myCode = "";

		// Token: 0x0400008A RID: 138
		private string oldText;

		// Token: 0x0400008F RID: 143
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x04000090 RID: 144
		private bool RaiseEventEnter_old;

		// Token: 0x04000091 RID: 145
		private bool _RaiseEvent_old;

		// Token: 0x04000092 RID: 146
		private bool AllowChangedListBox = true;

		// Token: 0x04000093 RID: 147
		private string defaultItem = "";

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x060001AA RID: 426
		public delegate void OnEnterMe();

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x060001AE RID: 430
		public delegate void OnSaveAs();

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x060001B2 RID: 434
		public delegate void OnSelectionChanged();

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x060001B6 RID: 438
		public delegate void OnShowData();
	}
}
