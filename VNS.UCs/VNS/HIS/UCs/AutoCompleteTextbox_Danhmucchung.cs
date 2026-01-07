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
	// Token: 0x02000003 RID: 3
	public class AutoCompleteTextbox_Danhmucchung : TextBox
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000014 RID: 20 RVA: 0x000024B8 File Offset: 0x000006B8
		// (remove) Token: 0x06000015 RID: 21 RVA: 0x000024F4 File Offset: 0x000006F4
		public event AutoCompleteTextbox_Danhmucchung.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000016 RID: 22 RVA: 0x00002530 File Offset: 0x00000730
		// (remove) Token: 0x06000017 RID: 23 RVA: 0x0000256C File Offset: 0x0000076C
		public event AutoCompleteTextbox_Danhmucchung.OnEnterMe _OnEnterMe;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000018 RID: 24 RVA: 0x000025A8 File Offset: 0x000007A8
		// (remove) Token: 0x06000019 RID: 25 RVA: 0x000025E4 File Offset: 0x000007E4
		public event AutoCompleteTextbox_Danhmucchung.OnShowData _OnShowData;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600001A RID: 26 RVA: 0x00002620 File Offset: 0x00000820
		// (remove) Token: 0x0600001B RID: 27 RVA: 0x0000265C File Offset: 0x0000085C
		public event AutoCompleteTextbox_Danhmucchung.OnSaveAs _OnSaveAs;

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002698 File Offset: 0x00000898
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000026AF File Offset: 0x000008AF
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000026B8 File Offset: 0x000008B8
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000026CF File Offset: 0x000008CF
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000026D8 File Offset: 0x000008D8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000026EF File Offset: 0x000008EF
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000026F8 File Offset: 0x000008F8
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000270F File Offset: 0x0000090F
		public TextBox txtMyID { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002718 File Offset: 0x00000918
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000272F File Offset: 0x0000092F
		public TextBox txtMyCode { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002738 File Offset: 0x00000938
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000274F File Offset: 0x0000094F
		public TextBox txtMyName { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002758 File Offset: 0x00000958
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000276F File Offset: 0x0000096F
		public Control txtNext { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002778 File Offset: 0x00000978
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000278F File Offset: 0x0000098F
		public object MyID { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002798 File Offset: 0x00000998
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000027AF File Offset: 0x000009AF
		public string MyCode { get; set; }

		// Token: 0x0600002E RID: 46 RVA: 0x000027B8 File Offset: 0x000009B8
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
			ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("Lưu thành");
			toolStripMenuItem.Click += this._item_Click;
			toolStripMenuItem2.Click += this._itemSaveas_Click;
			this.ctx.Items.Add(toolStripMenuItem);
			this.ctx.Items.Add(toolStripMenuItem2);
			this.ContextMenuStrip = this.ctx;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002B88 File Offset: 0x00000D88
		private void _itemSaveas_Click(object sender, EventArgs e)
		{
			if (this._OnSaveAs != null)
			{
				this._OnSaveAs();
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002BB0 File Offset: 0x00000DB0
		private void _item_Click(object sender, EventArgs e)
		{
			if (this._OnShowData != null)
			{
				this._OnShowData();
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002BD7 File Offset: 0x00000DD7
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002C16 File Offset: 0x00000E16
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002C40 File Offset: 0x00000E40
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002C5D File Offset: 0x00000E5D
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002C8D File Offset: 0x00000E8D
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002CB7 File Offset: 0x00000EB7
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002CC0 File Offset: 0x00000EC0
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002CD7 File Offset: 0x00000ED7
		public bool CaseSensitive { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002CE0 File Offset: 0x00000EE0
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002CF7 File Offset: 0x00000EF7
		public bool TakeCode { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002D00 File Offset: 0x00000F00
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002D17 File Offset: 0x00000F17
		public bool CompareNoID { get; set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002D20 File Offset: 0x00000F20
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002D37 File Offset: 0x00000F37
		public int MinTypedCharacters { get; set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002D40 File Offset: 0x00000F40
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002D57 File Offset: 0x00000F57
		public int ExtraWidth { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002D77 File Offset: 0x00000F77
		public char splitChar { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002D80 File Offset: 0x00000F80
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002D97 File Offset: 0x00000F97
		public string DefaultID { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002DA0 File Offset: 0x00000FA0
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002DB7 File Offset: 0x00000FB7
		public string DefaultCode { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002DD7 File Offset: 0x00000FD7
		public string LOAI_DANHMUC { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002DE0 File Offset: 0x00000FE0
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002DF7 File Offset: 0x00000FF7
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000020 RID: 32
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002E00 File Offset: 0x00001000
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002E19 File Offset: 0x00001019
		public void ClearText()
		{
			this.AllowTextChanged = false;
			this.PreventEvents();
			this._Text = "";
			this.ResetEvents();
			this.AllowTextChanged = true;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002E44 File Offset: 0x00001044
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00002E64 File Offset: 0x00001064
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002E98 File Offset: 0x00001098
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00002EAF File Offset: 0x000010AF
		public string Drug_ID { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002EC4 File Offset: 0x000010C4
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002EB8 File Offset: 0x000010B8
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002EE4 File Offset: 0x000010E4
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002EDB File Offset: 0x000010DB
		public bool RaiseEvent { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002F04 File Offset: 0x00001104
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00002EFB File Offset: 0x000010FB
		public bool RaiseEventEnter { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002F24 File Offset: 0x00001124
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002F1B File Offset: 0x0000111B
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002F44 File Offset: 0x00001144
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002F3B File Offset: 0x0000113B
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002F64 File Offset: 0x00001164
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002F5B File Offset: 0x0000115B
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002F84 File Offset: 0x00001184
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002F7B File Offset: 0x0000117B
		public int MaxHeight { get; set; }

		// Token: 0x06000061 RID: 97 RVA: 0x00002F9C File Offset: 0x0000119C
		public void SetCode(string code)
		{
			this.myCode = code;
			this.MyCode = this.myCode;
			DataRow[] array = this.m_dtDanhmucChung.Select("MA='" + code + "'");
			if (array.Length > 0)
			{
				this._Text = array[0]["TEN"].ToString();
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003070 File Offset: 0x00001270
		public void Init()
		{
			try
			{
				this.m_dtDanhmucChung = AutoCompleteTextbox_Danhmucchung.LayDulieuDanhmucChung(new List<string>
				{
					this.LOAI_DANHMUC
				});
				if (this.m_dtDanhmucChung != null && this.m_dtDanhmucChung.Columns.Count > 0)
				{
					if (!this.m_dtDanhmucChung.Columns.Contains("ShortCut"))
					{
						this.m_dtDanhmucChung.Columns.Add(new DataColumn("ShortCut", typeof(string)));
					}
					foreach (object obj in this.m_dtDanhmucChung.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = dataRow["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRow["TEN"].ToString().Trim());
						string text2 = dataRow["MA"].ToString().Trim();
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
						p.Field("MA").ToString(),
						"@",
						p.Field("TEN").ToString(),
						"@",
						p.Field("shortcut").ToString()
					});
					autoCompleteList = source.ToList<string>();
					this.AutoCompleteList = autoCompleteList;
					this.CaseSensitive = false;
					this.MinTypedCharacters = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi tạo Autocomplete cho danh mục dùng chung\n" + ex.Message);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000033BC File Offset: 0x000015BC
		public void Init(DataTable dtData)
		{
			try
			{
				if (dtData != null && dtData.Columns.Count > 0)
				{
					DataRow[] array = dtData.Select("LOAI='" + this.LOAI_DANHMUC + "'", DmucChung.Columns.SttHthi);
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
								string text = dataRow["TEN"].ToString().Trim() + " " + Utility.Bodau(dataRow["TEN"].ToString().Trim());
								string text2 = dataRow["MA"].ToString().Trim();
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
								p.Field("MA").ToString(),
								"@",
								p.Field("TEN").ToString(),
								"@",
								p.Field("shortcut").ToString()
							});
							autoCompleteList = source.ToList<string>();
							this.AutoCompleteList = autoCompleteList;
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

		// Token: 0x06000064 RID: 100 RVA: 0x000036C4 File Offset: 0x000018C4
		public static DataTable LayDulieuDanhmucChung(List<string> lstLoai)
		{
			DataTable dataTable = new DataTable();
			return new Select(new string[]
			{
				DmucChung.Columns.Ma,
				DmucChung.Columns.Ten,
				DmucChung.Columns.Loai,
				DmucChung.Columns.SttHthi
			}).From(DmucChung.Schema).Where(DmucChung.Columns.Loai).In(lstLoai).OrderAsc(new string[]
			{
				DmucChung.Columns.SttHthi
			}).ExecuteDataSet().Tables[0];
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000374C File Offset: 0x0000194C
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

		// Token: 0x06000066 RID: 102 RVA: 0x000037AC File Offset: 0x000019AC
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

		// Token: 0x06000067 RID: 103 RVA: 0x000039A8 File Offset: 0x00001BA8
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

		// Token: 0x06000068 RID: 104 RVA: 0x00003A04 File Offset: 0x00001C04
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003A38 File Offset: 0x00001C38
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003A78 File Offset: 0x00001C78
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

		// Token: 0x0600006B RID: 107 RVA: 0x00003CB0 File Offset: 0x00001EB0
		private void listBox_MouseClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003CEC File Offset: 0x00001EEC
		private void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.SelectItem();
			if (this.RaiseEventEnter && this._OnEnterMe != null)
			{
				this._OnEnterMe();
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003D28 File Offset: 0x00001F28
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

		// Token: 0x0600006E RID: 110 RVA: 0x00003D90 File Offset: 0x00001F90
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

		// Token: 0x0600006F RID: 111 RVA: 0x00003FA8 File Offset: 0x000021A8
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

		// Token: 0x06000070 RID: 112 RVA: 0x00004188 File Offset: 0x00002388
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

		// Token: 0x06000071 RID: 113 RVA: 0x00004238 File Offset: 0x00002438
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

		// Token: 0x06000072 RID: 114 RVA: 0x000043F0 File Offset: 0x000025F0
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

		// Token: 0x06000073 RID: 115 RVA: 0x000044D0 File Offset: 0x000026D0
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004500 File Offset: 0x00002700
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

		// Token: 0x06000075 RID: 117 RVA: 0x0000460B File Offset: 0x0000280B
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000005 RID: 5
		private ListBox listBox;

		// Token: 0x0400000A RID: 10
		private ContextMenuStrip ctx = new ContextMenuStrip();

		// Token: 0x0400000B RID: 11
		private string oldText;

		// Token: 0x0400000C RID: 12
		public DataTable dtData = null;

		// Token: 0x0400000D RID: 13
		public bool AllowTextChanged = true;

		// Token: 0x0400000E RID: 14
		public object currentID = null;

		// Token: 0x0400000F RID: 15
		public string myCode = "";

		// Token: 0x04000010 RID: 16
		private IContainer components;

		// Token: 0x04000011 RID: 17
		private Panel panel;

		// Token: 0x04000012 RID: 18
		private ToolTip _ToolTip = new ToolTip();

		// Token: 0x04000013 RID: 19
		private bool _RaiseEvent_old;

		// Token: 0x04000014 RID: 20
		private bool RaiseEventEnter_old;

		// Token: 0x04000015 RID: 21
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x04000016 RID: 22
		private DataTable m_dtDanhmucChung = null;

		// Token: 0x04000017 RID: 23
		private bool AllowChangedListBox = true;

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000079 RID: 121
		public delegate void OnSelectionChanged();

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600007D RID: 125
		public delegate void OnEnterMe();

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000081 RID: 129
		public delegate void OnShowData();

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000085 RID: 133
		public delegate void OnSaveAs();
	}
}
