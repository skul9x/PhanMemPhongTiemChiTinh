using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using VNS.Libs;

namespace VNS.HIS.UCs
{
	// Token: 0x02000002 RID: 2
	public class AutoCompleteTextbox : TextBox
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		public event AutoCompleteTextbox.OnSelectionChanged _OnSelectionChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000003 RID: 3 RVA: 0x000020C8 File Offset: 0x000002C8
		// (remove) Token: 0x06000004 RID: 4 RVA: 0x00002104 File Offset: 0x00000304
		public event AutoCompleteTextbox.OnEnterMe _OnEnterMe;

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002157 File Offset: 0x00000357
		public EditBox txtMyID_Edit { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002160 File Offset: 0x00000360
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002177 File Offset: 0x00000377
		public EditBox txtMyCode_Edit { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002180 File Offset: 0x00000380
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002197 File Offset: 0x00000397
		public EditBox txtMyName_Edit { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000021A0 File Offset: 0x000003A0
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000021B7 File Offset: 0x000003B7
		public TextBox txtMyID { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000021C0 File Offset: 0x000003C0
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000021D7 File Offset: 0x000003D7
		public TextBox txtMyCode { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000021E0 File Offset: 0x000003E0
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021F7 File Offset: 0x000003F7
		public TextBox txtMyName { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002200 File Offset: 0x00000400
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002217 File Offset: 0x00000417
		public Control txtNext { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002220 File Offset: 0x00000420
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002237 File Offset: 0x00000437
		public object MyID { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002240 File Offset: 0x00000440
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002257 File Offset: 0x00000457
		public string MyCode { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002260 File Offset: 0x00000460
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002277 File Offset: 0x00000477
		public string MyText { get; set; }

		// Token: 0x06000019 RID: 25 RVA: 0x00002280 File Offset: 0x00000480
		public AutoCompleteTextbox()
		{
			this.MinTypedCharacters = 2;
			this.ExtraWidth = 0;
			this.MaxHeight = -1;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
			this.DefaultCode = "-1";
			this.DefaultID = "-1";
			this.splitChar = '@';
			this.splitCharIDAndCode = '#';
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
			this.MyText = "";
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
			this.listBox.Font = new Font("Arial", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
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
			this.oldText = this.Text;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002593 File Offset: 0x00000793
		public void PreventEvents()
		{
			this._RaiseEvent_old = this.RaiseEvent;
			this.RaiseEventEnter_old = this.RaiseEventEnter;
			this.RaiseEventEnterWhenEmpty_old = this.RaiseEventEnterWhenEmpty;
			this.RaiseEvent = false;
			this.RaiseEventEnter = false;
			this.RaiseEventEnterWhenEmpty = false;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000025D2 File Offset: 0x000007D2
		public void ResetEvents()
		{
			this.RaiseEvent = this._RaiseEvent_old;
			this.RaiseEventEnter = this.RaiseEventEnter_old;
			this.RaiseEventEnterWhenEmpty = this.RaiseEventEnterWhenEmpty_old;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000025FC File Offset: 0x000007FC
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002619 File Offset: 0x00000819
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000262C File Offset: 0x0000082C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002649 File Offset: 0x00000849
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000265C File Offset: 0x0000085C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002673 File Offset: 0x00000873
		public List<string> AutoCompleteList { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000267C File Offset: 0x0000087C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002693 File Offset: 0x00000893
		public bool CaseSensitive { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000024 RID: 36 RVA: 0x0000269C File Offset: 0x0000089C
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000026B3 File Offset: 0x000008B3
		public bool TakeCode { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026BC File Offset: 0x000008BC
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000026D3 File Offset: 0x000008D3
		public bool CompareNoID { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000026F4 File Offset: 0x000008F4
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002717 File Offset: 0x00000917
		public int MinTypedCharacters { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002737 File Offset: 0x00000937
		public int ExtraWidth { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002740 File Offset: 0x00000940
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002757 File Offset: 0x00000957
		public char splitChar { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002760 File Offset: 0x00000960
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002777 File Offset: 0x00000977
		public string DefaultID { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002780 File Offset: 0x00000980
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002797 File Offset: 0x00000997
		public string DefaultCode { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000027A0 File Offset: 0x000009A0
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000027B7 File Offset: 0x000009B7
		public char splitCharIDAndCode { get; set; }

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000027C0 File Offset: 0x000009C0
		public string _Text
		{
			set
			{
				this.AllowTextChanged = false;
				this.Text = value;
				this.AllowTextChanged = true;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000027DC File Offset: 0x000009DC
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000027FC File Offset: 0x000009FC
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002830 File Offset: 0x00000A30
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002847 File Offset: 0x00000A47
		public string Drug_ID { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003C RID: 60 RVA: 0x0000285C File Offset: 0x00000A5C
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002850 File Offset: 0x00000A50
		private List<string> CurrentAutoCompleteList { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000287C File Offset: 0x00000A7C
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002873 File Offset: 0x00000A73
		public bool RaiseEvent { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000289C File Offset: 0x00000A9C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002893 File Offset: 0x00000A93
		public bool RaiseEventEnter { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000028BC File Offset: 0x00000ABC
		// (set) Token: 0x06000041 RID: 65 RVA: 0x000028B3 File Offset: 0x00000AB3
		public bool RaiseEventEnterWhenEmpty { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000028DC File Offset: 0x00000ADC
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000028D3 File Offset: 0x00000AD3
		public bool FillValueAfterSelect { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000028FC File Offset: 0x00000AFC
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000028F3 File Offset: 0x00000AF3
		private List<string> CurrentAutoCompleteList_IDAndCode { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000291C File Offset: 0x00000B1C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00002913 File Offset: 0x00000B13
		public int MaxHeight { get; set; }

		// Token: 0x06000049 RID: 73 RVA: 0x00002934 File Offset: 0x00000B34
		public void ClearMe()
		{
			this.AllowTextChanged = false;
			base.Clear();
			this.AllowChangedListBox = false;
			this.listBox.SelectedIndex = -1;
			this.AllowChangedListBox = true;
			this.CurrentAutoCompleteList.Clear();
			this.setDefaultValue();
			this.AllowTextChanged = true;
			this.HideSuggestionListBox();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002A40 File Offset: 0x00000C40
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
					if (dtData.DefaultView.Count == 1)
					{
						this.defaultItem = dtData.DefaultView[0][lstIdCodeName[1]].ToString().Trim();
					}
					foreach (object obj in dtData.DefaultView)
					{
						DataRowView dataRowView = (DataRowView)obj;
						if (dtData.Columns.Contains("mac_dinh") && Utility.Byte2Bool(dataRowView["mac_dinh"]))
						{
							this.defaultItem = dataRowView[lstIdCodeName[1]].ToString().Trim();
						}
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
					this.SetCode(this.defaultItem);
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002E50 File Offset: 0x00001050
		public void Init(DataTable dtData)
		{
			try
			{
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
					Utility.sDbnull(p["ID"], ""),
					"#",
					Utility.sDbnull(p["MA"], ""),
					"@",
					Utility.sDbnull(p["TEN"], ""),
					"@",
					p.Field("shortcut").ToString()
				});
				autoCompleteList = source.ToList<string>();
				this.AutoCompleteList = autoCompleteList;
				base.TextAlign = this._TextAlign;
				this.CaseSensitive = false;
				this.MinTypedCharacters = 1;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000030F8 File Offset: 0x000012F8
		public void AddNewItems(DataRow dr, List<string> lstIdCodeName)
		{
			try
			{
				string text = dr[lstIdCodeName[2]].ToString().Trim() + " " + Utility.Bodau(dr[lstIdCodeName[2]].ToString().Trim());
				string text2 = dr[lstIdCodeName[1]].ToString().Trim();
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
				dr["ShortCut"] = text2;
				string item = string.Concat(new string[]
				{
					Utility.sDbnull(dr[lstIdCodeName[0]], ""),
					"#",
					Utility.sDbnull(dr[lstIdCodeName[1]], ""),
					"@",
					Utility.sDbnull(dr[lstIdCodeName[2]], ""),
					"@",
					Utility.sDbnull(dr["shortcut"], "")
				});
				this.AutoCompleteList.Add(item);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000330C File Offset: 0x0000150C
		public void AddNewItems(DataRow dr)
		{
			try
			{
				if (dr != null && !dr.Table.Columns.Contains("ShortCut"))
				{
					dr.Table.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				string text = dr[this.lstIdCodeName[2]].ToString().Trim() + " " + Utility.Bodau(dr[this.lstIdCodeName[2]].ToString().Trim());
				string text2 = dr[this.lstIdCodeName[1]].ToString().Trim();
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
				dr["ShortCut"] = text2;
				string item = string.Concat(new string[]
				{
					Utility.sDbnull(dr[this.lstIdCodeName[0]], ""),
					"#",
					Utility.sDbnull(dr[this.lstIdCodeName[1]], ""),
					"@",
					Utility.sDbnull(dr[this.lstIdCodeName[2]], ""),
					"@",
					Utility.sDbnull(dr["shortcut"], "")
				});
				this.AutoCompleteList.Add(item);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003584 File Offset: 0x00001784
		public void UpdateItems(DataRow dr)
		{
			try
			{
				if (dr != null && !dr.Table.Columns.Contains("ShortCut"))
				{
					dr.Table.Columns.Add(new DataColumn("ShortCut", typeof(string)));
				}
				string text = dr[this.lstIdCodeName[2]].ToString().Trim() + " " + Utility.Bodau(dr[this.lstIdCodeName[2]].ToString().Trim());
				string text2 = dr[this.lstIdCodeName[1]].ToString().Trim();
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
				dr["ShortCut"] = text2;
				string value = string.Concat(new string[]
				{
					Utility.sDbnull(dr[this.lstIdCodeName[0]], ""),
					"#",
					Utility.sDbnull(dr[this.lstIdCodeName[1]], ""),
					"@",
					Utility.sDbnull(dr[this.lstIdCodeName[2]], ""),
					"@",
					Utility.sDbnull(dr["shortcut"], "")
				});
				this.AutoCompleteList[this.getIndex(Utility.Int32Dbnull(dr[this.lstIdCodeName[0]], -1))] = value;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000385C File Offset: 0x00001A5C
		public int getIndex(int ID)
		{
			return this.AutoCompleteList.FindIndex((string c) => Utility.Int32Dbnull(c.Split(new char[]
			{
				'#'
			})[0]) == ID);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000038C8 File Offset: 0x00001AC8
		public void SetId(object id)
		{
			this.MyID = id;
			List<string> list = (from q in this.AutoCompleteList
			where q.StartsWith(Utility.sDbnull(id) + "#")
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

		// Token: 0x06000051 RID: 81 RVA: 0x00003984 File Offset: 0x00001B84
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

		// Token: 0x06000052 RID: 82 RVA: 0x00003A28 File Offset: 0x00001C28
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

		// Token: 0x06000053 RID: 83 RVA: 0x00003B7C File Offset: 0x00001D7C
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

		// Token: 0x06000054 RID: 84 RVA: 0x00003BDC File Offset: 0x00001DDC
		protected override void OnKeyDown(KeyEventArgs args)
		{
			if ((args.Control && args.KeyCode == Keys.D) || args.KeyCode == Keys.Delete)
			{
				this._Text = "";
				this.setDefaultValue();
				if (this.RaiseEventEnterWhenEmpty && this._OnSelectionChanged != null)
				{
					this._OnSelectionChanged();
				}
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
				base.SelectionStart = 0;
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

		// Token: 0x06000055 RID: 85 RVA: 0x00003E0C File Offset: 0x0000200C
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

		// Token: 0x06000056 RID: 86 RVA: 0x00003E68 File Offset: 0x00002068
		protected override void OnTextChanged(EventArgs args)
		{
			if (!base.DesignMode)
			{
				this.ShowSuggests();
			}
			base.OnTextChanged(args);
			this.oldText = this.Text;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003E9C File Offset: 0x0000209C
		private void listBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SelectItem();
				this.OnKeyDown(new KeyEventArgs(Keys.Return));
				e.Handled = true;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003EDC File Offset: 0x000020DC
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
							this.MyID = array[0];
							this.MyCode = array[1];
							this.MyText = this.listBox.SelectedItem.ToString();
							if (this.txtMyName != null)
							{
								this.txtMyName.Text = this.listBox.SelectedItem.ToString();
							}
							if (this.txtMyName_Edit != null)
							{
								this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
							}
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

		// Token: 0x06000059 RID: 89 RVA: 0x0000412C File Offset: 0x0000232C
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

		// Token: 0x0600005A RID: 90 RVA: 0x00004174 File Offset: 0x00002374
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

		// Token: 0x0600005B RID: 91 RVA: 0x000041BC File Offset: 0x000023BC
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

		// Token: 0x0600005C RID: 92 RVA: 0x00004224 File Offset: 0x00002424
		private bool SelectItem()
		{
			bool result;
			try
			{
				if (this.listBox.Items.Count > 0 && this.SelectedIndex > -1)
				{
					if (this.CurrentAutoCompleteList.Count != this.CurrentAutoCompleteList_IDAndCode.Count)
					{
						return false;
					}
					string[] array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
					{
						this.splitCharIDAndCode
					});
					if (this.TakeCode)
					{
						array = this.CurrentAutoCompleteList_IDAndCode[this.listBox.SelectedIndex].ToString().Trim().Split(new char[]
						{
							this.splitCharIDAndCode
						});
						if (array.Length > 1)
						{
							this._Text = array[1];
						}
					}
					else
					{
						this._Text = this.listBox.SelectedItem.ToString();
					}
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
						if (this.txtMyName != null)
						{
							this.txtMyName.Text = this.listBox.SelectedItem.ToString();
						}
						if (this.txtMyName_Edit != null)
						{
							this.txtMyName_Edit.Text = this.listBox.SelectedItem.ToString();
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

		// Token: 0x0600005D RID: 93 RVA: 0x000044AC File Offset: 0x000026AC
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
				if (Utility.DoTrim(this.Text) == "")
				{
					if (this.RaiseEventEnterWhenEmpty && this._OnSelectionChanged != null)
					{
						this._OnSelectionChanged();
					}
					if (this.RaiseEventEnterWhenEmpty && this._OnEnterMe != null)
					{
						this._OnEnterMe();
					}
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000046BC File Offset: 0x000028BC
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
			this.MyID = this.DefaultID;
			this.MyCode = this.DefaultCode;
			this.MyText = "";
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000476C File Offset: 0x0000296C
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

		// Token: 0x06000060 RID: 96 RVA: 0x00004924 File Offset: 0x00002B24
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
					if (this.CurrentAutoCompleteList.Count <= 0)
					{
						this.setDefaultValue();
					}
					((CurrencyManager)this.listBox.BindingContext[this.CurrentAutoCompleteList]).Refresh();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00004A1C File Offset: 0x00002C1C
		private Point FindLocation(Control ctrl)
		{
			return ctrl.TopLevelControl.PointToClient(ctrl.Parent.PointToScreen(ctrl.Location));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00004A4C File Offset: 0x00002C4C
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

		// Token: 0x04000001 RID: 1
		private List<string> lstIdCodeName = new List<string>();

		// Token: 0x04000002 RID: 2
		private ListBox listBox;

		// Token: 0x04000005 RID: 5
		private string oldText;

		// Token: 0x04000006 RID: 6
		public DataTable dtData = null;

		// Token: 0x04000007 RID: 7
		public bool AllowTextChanged = true;

		// Token: 0x04000008 RID: 8
		public object currentID = null;

		// Token: 0x04000009 RID: 9
		private Panel panel;

		// Token: 0x0400000A RID: 10
		private bool _RaiseEvent_old;

		// Token: 0x0400000B RID: 11
		private bool RaiseEventEnter_old;

		// Token: 0x0400000C RID: 12
		private bool RaiseEventEnterWhenEmpty_old;

		// Token: 0x0400000D RID: 13
		private string defaultItem = "";

		// Token: 0x0400000E RID: 14
		private bool AllowChangedListBox = true;

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000065 RID: 101
		public delegate void OnSelectionChanged();

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000069 RID: 105
		public delegate void OnEnterMe();
	}
}
