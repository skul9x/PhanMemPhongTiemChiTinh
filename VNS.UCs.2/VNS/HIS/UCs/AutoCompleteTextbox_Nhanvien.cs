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
	// Token: 0x02000012 RID: 18
	public class AutoCompleteTextbox_Nhanvien : TextBox
	{
		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060001B9 RID: 441 RVA: 0x0000C030 File Offset: 0x0000A230
		// (remove) Token: 0x060001BA RID: 442 RVA: 0x0000C06C File Offset: 0x0000A26C
		public event AutoCompleteTextbox_Nhanvien.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060001BB RID: 443 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		// (remove) Token: 0x060001BC RID: 444 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		public event AutoCompleteTextbox_Nhanvien.OnEnterMe _OnEnterMe;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060001BD RID: 445 RVA: 0x0000C120 File Offset: 0x0000A320
		// (remove) Token: 0x060001BE RID: 446 RVA: 0x0000C15C File Offset: 0x0000A35C
		public event AutoCompleteTextbox_Nhanvien.OnShowData _OnShowData;

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000C198 File Offset: 0x0000A398
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x0000C1AF File Offset: 0x0000A3AF
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000C1B8 File Offset: 0x0000A3B8
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000C1CF File Offset: 0x0000A3CF
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000C1D8 File Offset: 0x0000A3D8
		// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000C1EF File Offset: 0x0000A3EF
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000C20F File Offset: 0x0000A40F
		public TextBox txtMyID { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000C218 File Offset: 0x0000A418
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000C22F File Offset: 0x0000A42F
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000C238 File Offset: 0x0000A438
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000C24F File Offset: 0x0000A44F
		public TextBox txtMyName { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000C258 File Offset: 0x0000A458
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000C26F File Offset: 0x0000A46F
		public Control txtNext { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001CD RID: 461 RVA: 0x0000C278 File Offset: 0x0000A478
		// (set) Token: 0x060001CE RID: 462 RVA: 0x0000C28F File Offset: 0x0000A48F
		public object MyID { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000C298 File Offset: 0x0000A498
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000C2AF File Offset: 0x0000A4AF
		public string MyCode { get; set; }

		// Token: 0x060001D1 RID: 465 RVA: 0x0000C2B8 File Offset: 0x0000A4B8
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
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Cấu hình danh mục");
			toolStripMenuItem.Click += this._item_Click;
			this.ctx.Items.Add(toolStripMenuItem);
			this.ContextMenuStrip = this.ctx;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000C64C File Offset: 0x0000A84C
		private void _item_Click(object sender, EventArgs e)
		{
			if (this._OnShowData != null)
			{
				this._OnShowData();
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000C673 File Offset: 0x0000A873
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000C6B2 File Offset: 0x0000A8B2
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		// (set) Token: 0x060001D6 RID: 470 RVA: 0x0000C6F9 File Offset: 0x0000A8F9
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

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000C70C File Offset: 0x0000A90C
		// (set) Token: 0x060001D8 RID: 472 RVA: 0x0000C729 File Offset: 0x0000A929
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001D9 RID: 473 RVA: 0x0000C73C File Offset: 0x0000A93C
		// (set) Token: 0x060001DA RID: 474 RVA: 0x0000C753 File Offset: 0x0000A953
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001DB RID: 475 RVA: 0x0000C75C File Offset: 0x0000A95C
		// (set) Token: 0x060001DC RID: 476 RVA: 0x0000C773 File Offset: 0x0000A973
		public bool CaseSensitive { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000C77C File Offset: 0x0000A97C
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000C793 File Offset: 0x0000A993
		public bool TakeCode { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000C79C File Offset: 0x0000A99C
		// (set) Token: 0x060001E0 RID: 480 RVA: 0x0000C7B3 File Offset: 0x0000A9B3
		public bool CompareNoID { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000C7BC File Offset: 0x0000A9BC
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000C7D3 File Offset: 0x0000A9D3
		public int MinTypedCharacters { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000C7DC File Offset: 0x0000A9DC
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000C7F3 File Offset: 0x0000A9F3
		public int ExtraWidth { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x0000C813 File Offset: 0x0000AA13
		public char splitChar { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000C81C File Offset: 0x0000AA1C
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000C833 File Offset: 0x0000AA33
		public string DefaultID { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000C83C File Offset: 0x0000AA3C
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000C853 File Offset: 0x0000AA53
		public string DefaultCode { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000C85C File Offset: 0x0000AA5C
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000C873 File Offset: 0x0000AA73
		public string LOAI_NHANVIEN { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000C87C File Offset: 0x0000AA7C
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000C893 File Offset: 0x0000AA93
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000096 RID: 150
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000C89C File Offset: 0x0000AA9C
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000C8B5 File Offset: 0x0000AAB5
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000C8E0 File Offset: 0x0000AAE0
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000C900 File Offset: 0x0000AB00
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000C934 File Offset: 0x0000AB34
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000C94B File Offset: 0x0000AB4B
		public string Drug_ID { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000C960 File Offset: 0x0000AB60
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000C954 File Offset: 0x0000AB54
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000C980 File Offset: 0x0000AB80
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000C977 File Offset: 0x0000AB77
		public bool RaiseEvent { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000C9A0 File Offset: 0x0000ABA0
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000C997 File Offset: 0x0000AB97
		public bool RaiseEventEnter { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000C9B7 File Offset: 0x0000ABB7
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000C9D7 File Offset: 0x0000ABD7
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000CA00 File Offset: 0x0000AC00
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000C9F7 File Offset: 0x0000ABF7
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000CA20 File Offset: 0x0000AC20
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000CA17 File Offset: 0x0000AC17
		public int MaxHeight { get; set; }

		// Token: 0x06000203 RID: 515 RVA: 0x0000CA74 File Offset: 0x0000AC74
		public void SetId(object _Id)
		{
			try
			{
				this.MyID = _Id;
				List<string> list = (from q in this.AutoCompleteList
				where q.Contains(Utility.DoTrim(_Id.ToString()) + "#")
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

		// Token: 0x06000204 RID: 516 RVA: 0x0000CB54 File Offset: 0x0000AD54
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

		// Token: 0x06000205 RID: 517 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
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
					this.MyCode = array2[0];
					this._Text = array2[1];
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000CD90 File Offset: 0x0000AF90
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
						Utility.sDbnull(p[VDmucNhanvien.Columns.IdNhanvien], ""),
						"#",
						Utility.sDbnull(p[VDmucNhanvien.Columns.MaNhanvien], ""),
						"@",
						Utility.sDbnull(p[VDmucNhanvien.Columns.TenNhanvien], ""),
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

		// Token: 0x06000207 RID: 519 RVA: 0x0000D0F8 File Offset: 0x0000B2F8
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
						Utility.sDbnull(p[VDmucNhanvien.Columns.IdNhanvien], ""),
						"#",
						Utility.sDbnull(p[VDmucNhanvien.Columns.MaNhanvien], ""),
						"@",
						Utility.sDbnull(p[VDmucNhanvien.Columns.TenNhanvien], ""),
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

		// Token: 0x06000208 RID: 520 RVA: 0x0000D460 File Offset: 0x0000B660
		public void Init(DataTable dtData)
		{
			try
			{
				if (dtData != null && dtData.Columns.Count > 0)
				{
					DataRow[] array = dtData.Select("1=1", VDmucNhanvien.Columns.SttHthi);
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
								Utility.sDbnull(p[VDmucNhanvien.Columns.IdNhanvien], ""),
								"#",
								Utility.sDbnull(p[VDmucNhanvien.Columns.MaNhanvien], ""),
								"@",
								Utility.sDbnull(p[VDmucNhanvien.Columns.TenNhanvien], ""),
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

		// Token: 0x06000209 RID: 521 RVA: 0x0000D760 File Offset: 0x0000B960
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

		// Token: 0x0600020A RID: 522 RVA: 0x0000D7C0 File Offset: 0x0000B9C0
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

		// Token: 0x0600020B RID: 523 RVA: 0x0000D9C4 File Offset: 0x0000BBC4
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

		// Token: 0x0600020C RID: 524 RVA: 0x0000DA20 File Offset: 0x0000BC20
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000DA54 File Offset: 0x0000BC54
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000DA94 File Offset: 0x0000BC94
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
							this.MyID = array[0];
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

		// Token: 0x0600020F RID: 527 RVA: 0x0000DCD8 File Offset: 0x0000BED8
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

		// Token: 0x06000210 RID: 528 RVA: 0x0000DD20 File Offset: 0x0000BF20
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

		// Token: 0x06000211 RID: 529 RVA: 0x0000DD68 File Offset: 0x0000BF68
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

		// Token: 0x06000212 RID: 530 RVA: 0x0000DDD0 File Offset: 0x0000BFD0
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
						this.MyID = array[0];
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

		// Token: 0x06000213 RID: 531 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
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

		// Token: 0x06000214 RID: 532 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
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

		// Token: 0x06000215 RID: 533 RVA: 0x0000E288 File Offset: 0x0000C488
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

		// Token: 0x06000216 RID: 534 RVA: 0x0000E440 File Offset: 0x0000C640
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

		// Token: 0x06000217 RID: 535 RVA: 0x0000E520 File Offset: 0x0000C720
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000E550 File Offset: 0x0000C750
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

		// Token: 0x06000219 RID: 537 RVA: 0x0000E664 File Offset: 0x0000C864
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

		// Token: 0x0600021A RID: 538 RVA: 0x0000E6AC File Offset: 0x0000C8AC
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000B5 RID: 181
		private ListBox listBox;

		// Token: 0x040000B9 RID: 185
		private ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x040000BA RID: 186
		private string oldText;

		// Token: 0x040000BB RID: 187
		public DataTable dtData = null;

		// Token: 0x040000BC RID: 188
		public bool AllowTextChanged = true;

		// Token: 0x040000BD RID: 189
		public object currentID = null;

		// Token: 0x040000BE RID: 190
		public string myCode = "";

		// Token: 0x040000BF RID: 191
		private IContainer components;

		// Token: 0x040000C0 RID: 192
		private Panel panel;

		// Token: 0x040000C1 RID: 193
		private ToolTip _ToolTip = new ToolTip();

		// Token: 0x040000C2 RID: 194
		private bool _RaiseEvent_old;

		// Token: 0x040000C3 RID: 195
		private bool RaiseEventEnter_old;

		// Token: 0x040000C4 RID: 196
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x040000C5 RID: 197
		private DataTable m_dtDanhmucChung = null;

		// Token: 0x040000C6 RID: 198
		private bool AllowChangedListBox = true;

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600021F RID: 543
		public delegate void OnSelectionChanged();

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000223 RID: 547
		public delegate void OnEnterMe();

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000227 RID: 551
		public delegate void OnShowData();
	}
}
