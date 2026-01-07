using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RicherTextBox.Properties;

namespace RicherTextBox
{
	// Token: 0x02000006 RID: 6
	public class RicherTextBox : UserControl
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000022 RID: 34 RVA: 0x00002BF8 File Offset: 0x00000DF8
		// (remove) Token: 0x06000023 RID: 35 RVA: 0x00002C34 File Offset: 0x00000E34
		public event RicherTextBox.OnKeyDown _OnKeyDown;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000024 RID: 36 RVA: 0x00002C70 File Offset: 0x00000E70
		// (remove) Token: 0x06000025 RID: 37 RVA: 0x00002CAC File Offset: 0x00000EAC
		public event RicherTextBox.OnLostFocus _OnLostFocus;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000026 RID: 38 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (remove) Token: 0x06000027 RID: 39 RVA: 0x00002D24 File Offset: 0x00000F24
		public event RicherTextBox.OnTextChanged _OnTextChanged;

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002D78 File Offset: 0x00000F78
		[Description("Value indicating the number of characters used for indentation")]
		[Category("Settings")]
		public int INDENT
		{
			get
			{
				return this.indent;
			}
			set
			{
				this.indent = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002D84 File Offset: 0x00000F84
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002DA1 File Offset: 0x00000FA1
		public bool _Readonly
		{
			get
			{
				return this.rtbDocument.ReadOnly;
			}
			set
			{
				this.rtbDocument.ReadOnly = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002DB4 File Offset: 0x00000FB4
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002DD1 File Offset: 0x00000FD1
		public bool _AcceptsTab
		{
			get
			{
				return this.rtbDocument.AcceptsTab;
			}
			set
			{
				this.rtbDocument.AcceptsTab = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002DE4 File Offset: 0x00000FE4
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002E01 File Offset: 0x00001001
		public bool _Multiline
		{
			get
			{
				return this.rtbDocument.Multiline;
			}
			set
			{
				this.rtbDocument.Multiline = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002E14 File Offset: 0x00001014
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002E2D File Offset: 0x0000102D
		[Category("Toolstip items visibility")]
		public bool GroupSaveAndLoadVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.SaveAndLoad);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.SaveAndLoad, value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002E3C File Offset: 0x0000103C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002E55 File Offset: 0x00001055
		[Category("Toolstip items visibility")]
		public bool GroupFontNameAndSizeVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.FontNameAndSize);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.FontNameAndSize, value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002E64 File Offset: 0x00001064
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002E7D File Offset: 0x0000107D
		[Category("Toolstip items visibility")]
		public bool GroupBoldUnderlineItalicVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.BoldUnderlineItalic);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.BoldUnderlineItalic, value);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002E8C File Offset: 0x0000108C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002EA5 File Offset: 0x000010A5
		[Category("Toolstip items visibility")]
		public bool GroupAlignmentVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.Alignment);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.Alignment, value);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002EB4 File Offset: 0x000010B4
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002ECE File Offset: 0x000010CE
		[Category("Toolstip items visibility")]
		public bool GroupFontColorVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.FontColor);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.FontColor, value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002EDC File Offset: 0x000010DC
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002EF6 File Offset: 0x000010F6
		[Category("Toolstip items visibility")]
		public bool GroupIndentationAndBulletsVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.IndentationAndBullets);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.IndentationAndBullets, value);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002F04 File Offset: 0x00001104
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002F1E File Offset: 0x0000111E
		[Category("Toolstip items visibility")]
		public bool GroupInsertVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.Insert);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.Insert, value);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002F2C File Offset: 0x0000112C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002F49 File Offset: 0x00001149
		[Category("Toolstip items visibility")]
		public bool GroupZoomVisible
		{
			get
			{
				return this.IsGroupVisible(RicherTextBoxToolStripGroups.Zoom);
			}
			set
			{
				this.HideToolstripItemsByGroup(RicherTextBoxToolStripGroups.Zoom, value);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002F5C File Offset: 0x0000115C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002F79 File Offset: 0x00001179
		[Category("Toolstip items visibility")]
		public bool ToolStripVisible
		{
			get
			{
				return this.toolStrip1.Visible;
			}
			set
			{
				this.toolStrip1.Visible = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002F8C File Offset: 0x0000118C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002FA9 File Offset: 0x000011A9
		[Category("Toolstip items visibility")]
		public bool FindReplaceVisible
		{
			get
			{
				return this.toolStripFindReplace.Visible;
			}
			set
			{
				this.toolStripFindReplace.Visible = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002FBC File Offset: 0x000011BC
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002FD9 File Offset: 0x000011D9
		[Category("Toolstrip single items visibility")]
		public bool SaveVisible
		{
			get
			{
				return this.tsbtnSave.Visible;
			}
			set
			{
				this.tsbtnSave.Visible = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002FEC File Offset: 0x000011EC
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003009 File Offset: 0x00001209
		[Category("Toolstrip single items visibility")]
		public bool LoadVisible
		{
			get
			{
				return this.tsbtnOpen.Visible;
			}
			set
			{
				this.tsbtnOpen.Visible = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000301C File Offset: 0x0000121C
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00003039 File Offset: 0x00001239
		[Category("Toolstrip single items visibility")]
		public bool SeparatorSaveLoadVisible
		{
			get
			{
				return this.toolStripSeparator6.Visible;
			}
			set
			{
				this.toolStripSeparator6.Visible = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000304C File Offset: 0x0000124C
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00003069 File Offset: 0x00001269
		[Category("Toolstrip single items visibility")]
		public bool FontFamilyVisible
		{
			get
			{
				return this.tscmbFont.Visible;
			}
			set
			{
				this.tscmbFont.Visible = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000307C File Offset: 0x0000127C
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003099 File Offset: 0x00001299
		[Category("Toolstrip single items visibility")]
		public bool FontSizeVisible
		{
			get
			{
				return this.tscmbFontSize.Visible;
			}
			set
			{
				this.tscmbFontSize.Visible = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000030AC File Offset: 0x000012AC
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000030C9 File Offset: 0x000012C9
		[Category("Toolstrip single items visibility")]
		public bool ChooseFontVisible
		{
			get
			{
				return this.tsbtnChooseFont.Visible;
			}
			set
			{
				this.tsbtnChooseFont.Visible = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000030DC File Offset: 0x000012DC
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000030F9 File Offset: 0x000012F9
		[Category("Toolstrip single items visibility")]
		public bool SeparatorFontVisible
		{
			get
			{
				return this.toolStripSeparator1.Visible;
			}
			set
			{
				this.toolStripSeparator1.Visible = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000310C File Offset: 0x0000130C
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003129 File Offset: 0x00001329
		[Category("Toolstrip single items visibility")]
		public bool BoldVisible
		{
			get
			{
				return this.tsbtnBold.Visible;
			}
			set
			{
				this.tsbtnBold.Visible = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000313C File Offset: 0x0000133C
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003159 File Offset: 0x00001359
		[Category("Toolstrip single items visibility")]
		public bool ItalicVisible
		{
			get
			{
				return this.tsbtnItalic.Visible;
			}
			set
			{
				this.tsbtnItalic.Visible = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000316C File Offset: 0x0000136C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003189 File Offset: 0x00001389
		[Category("Toolstrip single items visibility")]
		public bool UnderlineVisible
		{
			get
			{
				return this.tsbtnUnderline.Visible;
			}
			set
			{
				this.tsbtnUnderline.Visible = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000319C File Offset: 0x0000139C
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000031B9 File Offset: 0x000013B9
		[Category("Toolstrip single items visibility")]
		public bool SeparatorBoldUnderlineItalicVisible
		{
			get
			{
				return this.toolStripSeparator2.Visible;
			}
			set
			{
				this.toolStripSeparator2.Visible = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000031CC File Offset: 0x000013CC
		// (set) Token: 0x0600005B RID: 91 RVA: 0x000031E9 File Offset: 0x000013E9
		[Category("Toolstrip single items visibility")]
		public bool AlignLeftVisible
		{
			get
			{
				return this.tsbtnAlignLeft.Visible;
			}
			set
			{
				this.tsbtnAlignLeft.Visible = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000031FC File Offset: 0x000013FC
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003219 File Offset: 0x00001419
		[Category("Toolstrip single items visibility")]
		public bool AlignRightVisible
		{
			get
			{
				return this.tsbtnAlignRight.Visible;
			}
			set
			{
				this.tsbtnAlignRight.Visible = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000322C File Offset: 0x0000142C
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003249 File Offset: 0x00001449
		[Category("Toolstrip single items visibility")]
		public bool AlignCenterVisible
		{
			get
			{
				return this.tsbtnAlignCenter.Visible;
			}
			set
			{
				this.tsbtnAlignCenter.Visible = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000325C File Offset: 0x0000145C
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003279 File Offset: 0x00001479
		[Category("Toolstrip single items visibility")]
		public bool SeparatorAlignVisible
		{
			get
			{
				return this.toolStripSeparator3.Visible;
			}
			set
			{
				this.toolStripSeparator3.Visible = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000062 RID: 98 RVA: 0x0000328C File Offset: 0x0000148C
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000032A9 File Offset: 0x000014A9
		[Category("Toolstrip single items visibility")]
		public bool FontColorVisible
		{
			get
			{
				return this.tsbtnFontColor.Visible;
			}
			set
			{
				this.tsbtnFontColor.Visible = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000032BC File Offset: 0x000014BC
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000032D9 File Offset: 0x000014D9
		[Category("Toolstrip single items visibility")]
		public bool WordWrapVisible
		{
			get
			{
				return this.tsbtnWordWrap.Visible;
			}
			set
			{
				this.tsbtnWordWrap.Visible = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000032EC File Offset: 0x000014EC
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003309 File Offset: 0x00001509
		[Category("Toolstrip single items visibility")]
		public bool SeparatorFontColorVisible
		{
			get
			{
				return this.toolStripSeparator4.Visible;
			}
			set
			{
				this.toolStripSeparator4.Visible = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000331C File Offset: 0x0000151C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003339 File Offset: 0x00001539
		[Category("Toolstrip single items visibility")]
		public bool IndentVisible
		{
			get
			{
				return this.tsbtnIndent.Visible;
			}
			set
			{
				this.tsbtnIndent.Visible = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000334C File Offset: 0x0000154C
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003369 File Offset: 0x00001569
		[Category("Toolstrip single items visibility")]
		public bool OutdentVisible
		{
			get
			{
				return this.tsbtnOutdent.Visible;
			}
			set
			{
				this.tsbtnOutdent.Visible = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000337C File Offset: 0x0000157C
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003399 File Offset: 0x00001599
		[Category("Toolstrip single items visibility")]
		public bool BulletsVisible
		{
			get
			{
				return this.tsbtnBullets.Visible;
			}
			set
			{
				this.tsbtnBullets.Visible = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000033AC File Offset: 0x000015AC
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000033C9 File Offset: 0x000015C9
		[Category("Toolstrip single items visibility")]
		public bool SeparatorIndentAndBulletsVisible
		{
			get
			{
				return this.toolStripSeparator5.Visible;
			}
			set
			{
				this.toolStripSeparator5.Visible = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000033DC File Offset: 0x000015DC
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000033F9 File Offset: 0x000015F9
		[Category("Toolstrip single items visibility")]
		public bool InsertPictureVisible
		{
			get
			{
				return this.tsbtnInsertPicture.Visible;
			}
			set
			{
				this.tsbtnInsertPicture.Visible = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000072 RID: 114 RVA: 0x0000340C File Offset: 0x0000160C
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00003429 File Offset: 0x00001629
		[Category("Toolstrip single items visibility")]
		public bool SeparatorInsertVisible
		{
			get
			{
				return this.toolStripSeparator7.Visible;
			}
			set
			{
				this.toolStripSeparator7.Visible = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000074 RID: 116 RVA: 0x0000343C File Offset: 0x0000163C
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00003459 File Offset: 0x00001659
		[Category("Toolstrip single items visibility")]
		public bool ZoomInVisible
		{
			get
			{
				return this.tsbtnZoomIn.Visible;
			}
			set
			{
				this.tsbtnZoomIn.Visible = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000346C File Offset: 0x0000166C
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003489 File Offset: 0x00001689
		[Category("Toolstrip single items visibility")]
		public bool ZoomOutVisible
		{
			get
			{
				return this.tsbtnZoomOut.Visible;
			}
			set
			{
				this.tsbtnZoomOut.Visible = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000078 RID: 120 RVA: 0x0000349C File Offset: 0x0000169C
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000034B9 File Offset: 0x000016B9
		[Category("Toolstrip single items visibility")]
		public bool ZoomFactorTextVisible
		{
			get
			{
				return this.tstxtZoomFactor.Visible;
			}
			set
			{
				this.tstxtZoomFactor.Visible = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000034CC File Offset: 0x000016CC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x000034E9 File Offset: 0x000016E9
		[Category("Document data")]
		[Browsable(true)]
		[Description("RicherTextBox content in plain text")]
		public override string Text
		{
			get
			{
				return this.rtbDocument.Text;
			}
			set
			{
				this.rtbDocument.Text = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000034FC File Offset: 0x000016FC
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00003519 File Offset: 0x00001719
		public int SelectionLength
		{
			get
			{
				return this.rtbDocument.SelectionLength;
			}
			set
			{
				this.rtbDocument.SelectionLength = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000352C File Offset: 0x0000172C
		// (set) Token: 0x0600007F RID: 127 RVA: 0x0000354C File Offset: 0x0000174C
		[Category("Document data")]
		[Description("RicherTextBox content in rich-text format")]
		public string Rtf
		{
			get
			{
				return this.rtbDocument.Rtf;
			}
			set
			{
				try
				{
					this.rtbDocument.Rtf = value;
				}
				catch (ArgumentException)
				{
					this.rtbDocument.Text = value;
				}
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003590 File Offset: 0x00001790
		public RicherTextBox()
		{
			this.InitializeComponent();
			this.rtbDocument.KeyDown += this.rtbDocument_KeyDown;
			this.rtbDocument.TextChanged += this.rtbDocument_TextChanged;
			this.rtbDocument.LostFocus += this.rtbDocument_LostFocus;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003604 File Offset: 0x00001804
		private void rtbDocument_LostFocus(object sender, EventArgs e)
		{
			if (this._OnLostFocus != null)
			{
				this._OnLostFocus(sender, e);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003630 File Offset: 0x00001830
		private void rtbDocument_TextChanged(object sender, EventArgs e)
		{
			if (this._OnTextChanged != null)
			{
				this._OnTextChanged(sender, e);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000365C File Offset: 0x0000185C
		private void rtbDocument_KeyDown(object sender, KeyEventArgs e)
		{
			if (this._OnKeyDown != null)
			{
				this._OnKeyDown(sender, e);
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003688 File Offset: 0x00001888
		private void RicherTextBox_Load(object sender, EventArgs e)
		{
			foreach (FontFamily family in FontFamily.Families)
			{
				this.tscmbFont.Items.Add(family.Name);
			}
			this.tscmbFont.SelectedItem = "Microsoft Sans Serif";
			this.tscmbFontSize.SelectedItem = "9";
			this.tstxtZoomFactor.Text = Convert.ToString(this.rtbDocument.ZoomFactor * 100f);
			this.tsbtnWordWrap.Checked = this.rtbDocument.WordWrap;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003728 File Offset: 0x00001928
		private void tsbtnBIU_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.rtbDocument.SelectionFont != null)
				{
					Font currentFont = this.rtbDocument.SelectionFont;
					FontStyle newFontStyle = this.rtbDocument.SelectionFont.Style;
					string txt = (sender as ToolStripButton).Name;
					if (txt.IndexOf("Bold") >= 0)
					{
						newFontStyle = (this.rtbDocument.SelectionFont.Style ^ FontStyle.Bold);
					}
					else if (txt.IndexOf("Italic") >= 0)
					{
						newFontStyle = (this.rtbDocument.SelectionFont.Style ^ FontStyle.Italic);
					}
					else if (txt.IndexOf("Underline") >= 0)
					{
						newFontStyle = (this.rtbDocument.SelectionFont.Style ^ FontStyle.Underline);
					}
					this.rtbDocument.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newFontStyle);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003840 File Offset: 0x00001A40
		private void rtbDocument_SelectionChanged(object sender, EventArgs e)
		{
			if (this.rtbDocument.SelectionFont != null)
			{
				this.tsbtnBold.Checked = this.rtbDocument.SelectionFont.Bold;
				this.tsbtnItalic.Checked = this.rtbDocument.SelectionFont.Italic;
				this.tsbtnUnderline.Checked = this.rtbDocument.SelectionFont.Underline;
				this.boldToolStripMenuItem.Checked = this.rtbDocument.SelectionFont.Bold;
				this.italicToolStripMenuItem.Checked = this.rtbDocument.SelectionFont.Italic;
				this.underlineToolStripMenuItem.Checked = this.rtbDocument.SelectionFont.Underline;
				switch (this.rtbDocument.SelectionAlignment)
				{
				case HorizontalAlignment.Left:
					this.tsbtnAlignLeft.Checked = true;
					this.tsbtnAlignCenter.Checked = false;
					this.tsbtnAlignRight.Checked = false;
					this.leftToolStripMenuItem.Checked = true;
					this.centerToolStripMenuItem.Checked = false;
					this.rightToolStripMenuItem.Checked = false;
					break;
				case HorizontalAlignment.Right:
					this.tsbtnAlignLeft.Checked = false;
					this.tsbtnAlignCenter.Checked = false;
					this.tsbtnAlignRight.Checked = true;
					this.leftToolStripMenuItem.Checked = false;
					this.centerToolStripMenuItem.Checked = false;
					this.rightToolStripMenuItem.Checked = true;
					break;
				case HorizontalAlignment.Center:
					this.tsbtnAlignLeft.Checked = false;
					this.tsbtnAlignCenter.Checked = true;
					this.tsbtnAlignRight.Checked = false;
					this.leftToolStripMenuItem.Checked = false;
					this.centerToolStripMenuItem.Checked = true;
					this.rightToolStripMenuItem.Checked = false;
					break;
				}
				this.tsbtnBullets.Checked = this.rtbDocument.SelectionBullet;
				this.bulletsToolStripMenuItem.Checked = this.rtbDocument.SelectionBullet;
				this.tscmbFont.SelectedItem = this.rtbDocument.SelectionFont.FontFamily.Name;
				this.tscmbFontSize.SelectedItem = this.rtbDocument.SelectionFont.Size.ToString();
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003A98 File Offset: 0x00001C98
		private void tsbtnAlignment_Click(object sender, EventArgs e)
		{
			try
			{
				string txt = (sender as ToolStripButton).Name;
				if (txt.IndexOf("Left") >= 0)
				{
					this.rtbDocument.SelectionAlignment = HorizontalAlignment.Left;
					this.tsbtnAlignLeft.Checked = true;
					this.tsbtnAlignCenter.Checked = false;
					this.tsbtnAlignRight.Checked = false;
				}
				else if (txt.IndexOf("Center") >= 0)
				{
					this.rtbDocument.SelectionAlignment = HorizontalAlignment.Center;
					this.tsbtnAlignLeft.Checked = false;
					this.tsbtnAlignCenter.Checked = true;
					this.tsbtnAlignRight.Checked = false;
				}
				else if (txt.IndexOf("Right") >= 0)
				{
					this.rtbDocument.SelectionAlignment = HorizontalAlignment.Right;
					this.tsbtnAlignLeft.Checked = false;
					this.tsbtnAlignCenter.Checked = false;
					this.tsbtnAlignRight.Checked = true;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003BC4 File Offset: 0x00001DC4
		private void tsbtnFontColor_Click(object sender, EventArgs e)
		{
			try
			{
				using (ColorDialog dlg = new ColorDialog())
				{
					dlg.Color = this.rtbDocument.SelectionColor;
					if (dlg.ShowDialog() == DialogResult.OK)
					{
						this.rtbDocument.SelectionColor = dlg.Color;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003C60 File Offset: 0x00001E60
		private void tsbtnBulletsAndNumbering_Click(object sender, EventArgs e)
		{
			try
			{
				string name = (sender as ToolStripButton).Name;
				if (name.IndexOf("Bullets") >= 0)
				{
					this.rtbDocument.SelectionBullet = this.tsbtnBullets.Checked;
				}
				else if (name.IndexOf("Indent") >= 0)
				{
					this.rtbDocument.SelectionIndent += this.INDENT;
				}
				else if (name.IndexOf("Outdent") >= 0)
				{
					this.rtbDocument.SelectionIndent -= this.INDENT;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003D30 File Offset: 0x00001F30
		private void tscmbFontSize_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.rtbDocument.SelectionFont != null)
				{
					Font currentFont = this.rtbDocument.SelectionFont;
					float newSize = Convert.ToSingle(this.tscmbFontSize.SelectedItem.ToString());
					this.rtbDocument.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003DC4 File Offset: 0x00001FC4
		private void tscmbFontSize_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (this.rtbDocument.SelectionFont != null)
				{
					Font currentFont = this.rtbDocument.SelectionFont;
					float newSize = Convert.ToSingle(this.tscmbFontSize.Text);
					this.rtbDocument.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003E54 File Offset: 0x00002054
		private void tscmbFont_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.rtbDocument.SelectionFont != null)
				{
					Font currentFont = this.rtbDocument.SelectionFont;
					FontFamily newFamily = new FontFamily(this.tscmbFont.SelectedItem.ToString());
					this.rtbDocument.SelectionFont = new Font(newFamily, currentFont.Size, currentFont.Style);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message.ToString(), "Error");
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003EE8 File Offset: 0x000020E8
		private void btnChooseFont_Click(object sender, EventArgs e)
		{
			using (FontDialog dlg = new FontDialog())
			{
				if (this.rtbDocument.SelectionFont != null)
				{
					dlg.Font = this.rtbDocument.SelectionFont;
				}
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					this.rtbDocument.SelectionFont = dlg.Font;
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003F6C File Offset: 0x0000216C
		private void tsbtnInsertPicture_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog dlg = new OpenFileDialog())
			{
				dlg.Title = "Insert picture";
				dlg.DefaultExt = "jpg";
				dlg.Filter = "Bitmap Files|*.bmp|JPEG Files|*.jpg|GIF Files|*.gif|All files|*.*";
				dlg.FilterIndex = 1;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					try
					{
						string strImagePath = dlg.FileName;
						Image img = Image.FromFile(strImagePath);
						Clipboard.SetDataObject(img);
						DataFormats.Format df = DataFormats.GetFormat(DataFormats.Bitmap);
						if (this.rtbDocument.CanPaste(df))
						{
							this.rtbDocument.Paste(df);
						}
					}
					catch
					{
						MessageBox.Show("Unable to insert image.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004054 File Offset: 0x00002254
		private void tsbtnSave_Click(object sender, EventArgs e)
		{
			using (SaveFileDialog dlg = new SaveFileDialog())
			{
				dlg.Filter = "Rich text format|*.rtf";
				dlg.FilterIndex = 0;
				dlg.OverwritePrompt = true;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					try
					{
						this.rtbDocument.SaveFile(dlg.FileName, RichTextBoxStreamType.RichText);
					}
					catch (IOException exc)
					{
						MessageBox.Show("Error writing file: \n" + exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					catch (ArgumentException exc_a)
					{
						MessageBox.Show("Error writing file: \n" + exc_a.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004134 File Offset: 0x00002334
		private void tsbtnOpen_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog dlg = new OpenFileDialog())
			{
				dlg.Filter = "Rich text format|*.rtf";
				dlg.FilterIndex = 0;
				if (dlg.ShowDialog() == DialogResult.OK)
				{
					try
					{
						this.rtbDocument.LoadFile(dlg.FileName, RichTextBoxStreamType.RichText);
					}
					catch (IOException exc)
					{
						MessageBox.Show("Error reading file: \n" + exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
					catch (ArgumentException exc_a)
					{
						MessageBox.Show("Error reading file: \n" + exc_a.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000420C File Offset: 0x0000240C
		private void toolStripButton1_Click(object sender, EventArgs e)
		{
			if (this.rtbDocument.ZoomFactor < 63.8f)
			{
				this.rtbDocument.ZoomFactor += 0.2f;
				this.tstxtZoomFactor.Text = string.Format("{0:F0}", this.rtbDocument.ZoomFactor * 100f);
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000427C File Offset: 0x0000247C
		private void tsbtnZoomOut_Click(object sender, EventArgs e)
		{
			if (this.rtbDocument.ZoomFactor > 0.36f)
			{
				this.rtbDocument.ZoomFactor -= 0.2f;
				this.tstxtZoomFactor.Text = string.Format("{0:F0}", this.rtbDocument.ZoomFactor * 100f);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000042EC File Offset: 0x000024EC
		private void tstxtZoomFactor_Leave(object sender, EventArgs e)
		{
			try
			{
				this.rtbDocument.ZoomFactor = Convert.ToSingle(this.tstxtZoomFactor.Text) / 100f;
			}
			catch (FormatException)
			{
				MessageBox.Show("Enter valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.tstxtZoomFactor.Focus();
				this.tstxtZoomFactor.SelectAll();
			}
			catch (OverflowException)
			{
				MessageBox.Show("Enter valid number", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.tstxtZoomFactor.Focus();
				this.tstxtZoomFactor.SelectAll();
			}
			catch (ArgumentException)
			{
				MessageBox.Show("Zoom factor should be between 20% and 6400%", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.tstxtZoomFactor.Focus();
				this.tstxtZoomFactor.SelectAll();
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000043DC File Offset: 0x000025DC
		private void tsbtnWordWrap_Click(object sender, EventArgs e)
		{
			this.rtbDocument.WordWrap = this.tsbtnWordWrap.Checked;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000043F8 File Offset: 0x000025F8
		public void HideToolstripItemsByGroup(RicherTextBoxToolStripGroups group, bool visible)
		{
			if ((group & RicherTextBoxToolStripGroups.SaveAndLoad) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnSave.Visible = visible;
				this.tsbtnOpen.Visible = visible;
				this.toolStripSeparator6.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.FontNameAndSize) != (RicherTextBoxToolStripGroups)0)
			{
				this.tscmbFont.Visible = visible;
				this.tscmbFontSize.Visible = visible;
				this.tsbtnChooseFont.Visible = visible;
				this.toolStripSeparator1.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.BoldUnderlineItalic) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnBold.Visible = visible;
				this.tsbtnItalic.Visible = visible;
				this.tsbtnUnderline.Visible = visible;
				this.toolStripSeparator2.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.Alignment) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnAlignLeft.Visible = visible;
				this.tsbtnAlignRight.Visible = visible;
				this.tsbtnAlignCenter.Visible = visible;
				this.toolStripSeparator3.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.FontColor) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnFontColor.Visible = visible;
				this.tsbtnWordWrap.Visible = visible;
				this.toolStripSeparator4.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.IndentationAndBullets) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnIndent.Visible = visible;
				this.tsbtnOutdent.Visible = visible;
				this.tsbtnBullets.Visible = visible;
				this.toolStripSeparator5.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.Insert) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnInsertPicture.Visible = visible;
				this.toolStripSeparator7.Visible = visible;
			}
			if ((group & RicherTextBoxToolStripGroups.Zoom) != (RicherTextBoxToolStripGroups)0)
			{
				this.tsbtnZoomOut.Visible = visible;
				this.tsbtnZoomIn.Visible = visible;
				this.tstxtZoomFactor.Visible = visible;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000045CC File Offset: 0x000027CC
		public bool IsGroupVisible(RicherTextBoxToolStripGroups group)
		{
			if (group <= RicherTextBoxToolStripGroups.FontColor)
			{
				switch (group)
				{
				case RicherTextBoxToolStripGroups.SaveAndLoad:
					return this.tsbtnSave.Visible && this.tsbtnOpen.Visible && this.toolStripSeparator6.Visible;
				case RicherTextBoxToolStripGroups.FontNameAndSize:
					return this.tscmbFont.Visible && this.tscmbFontSize.Visible && this.tsbtnChooseFont.Visible && this.toolStripSeparator1.Visible;
				case (RicherTextBoxToolStripGroups)3:
					break;
				case RicherTextBoxToolStripGroups.BoldUnderlineItalic:
					return this.tsbtnBold.Visible && this.tsbtnItalic.Visible && this.tsbtnUnderline.Visible && this.toolStripSeparator2.Visible;
				default:
					if (group == RicherTextBoxToolStripGroups.Alignment)
					{
						return this.tsbtnAlignLeft.Visible && this.tsbtnAlignRight.Visible && this.tsbtnAlignCenter.Visible && this.toolStripSeparator3.Visible;
					}
					if (group == RicherTextBoxToolStripGroups.FontColor)
					{
						return this.tsbtnFontColor.Visible && this.tsbtnWordWrap.Visible && this.toolStripSeparator4.Visible;
					}
					break;
				}
			}
			else
			{
				if (group == RicherTextBoxToolStripGroups.IndentationAndBullets)
				{
					return this.tsbtnIndent.Visible && this.tsbtnOutdent.Visible && this.tsbtnBullets.Visible && this.toolStripSeparator5.Visible;
				}
				if (group == RicherTextBoxToolStripGroups.Insert)
				{
					return this.tsbtnInsertPicture.Visible && this.toolStripSeparator7.Visible;
				}
				if (group == RicherTextBoxToolStripGroups.Zoom)
				{
					return this.tsbtnZoomOut.Visible && this.tsbtnZoomIn.Visible && this.tstxtZoomFactor.Visible;
				}
			}
			return false;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000047C8 File Offset: 0x000029C8
		public void SetFontFamily(FontFamily family)
		{
			if (family != null)
			{
				this.tscmbFont.SelectedItem = family.Name;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000047F2 File Offset: 0x000029F2
		public void SetFontSize(float newSize)
		{
			this.tscmbFontSize.Text = newSize.ToString();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004808 File Offset: 0x00002A08
		public void ToggleBold()
		{
			this.tsbtnBold.PerformClick();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004817 File Offset: 0x00002A17
		public void ToggleItalic()
		{
			this.tsbtnItalic.PerformClick();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004826 File Offset: 0x00002A26
		public void ToggleUnderline()
		{
			this.tsbtnUnderline.PerformClick();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004838 File Offset: 0x00002A38
		public void SetAlign(HorizontalAlignment alignment)
		{
			switch (alignment)
			{
			case HorizontalAlignment.Left:
				this.tsbtnAlignLeft.PerformClick();
				break;
			case HorizontalAlignment.Right:
				this.tsbtnAlignRight.PerformClick();
				break;
			case HorizontalAlignment.Center:
				this.tsbtnAlignCenter.PerformClick();
				break;
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004886 File Offset: 0x00002A86
		public void Indent()
		{
			this.tsbtnIndent.PerformClick();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004895 File Offset: 0x00002A95
		public void Outdent()
		{
			this.tsbtnOutdent.PerformClick();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000048A4 File Offset: 0x00002AA4
		public void ToggleBullets()
		{
			this.tsbtnBullets.PerformClick();
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000048B3 File Offset: 0x00002AB3
		public void ZoomIn()
		{
			this.tsbtnZoomIn.PerformClick();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000048C2 File Offset: 0x00002AC2
		public void ZoomOut()
		{
			this.tsbtnZoomOut.PerformClick();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000048D1 File Offset: 0x00002AD1
		public void ZoomTo(float factor)
		{
			this.rtbDocument.ZoomFactor = factor;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000048E1 File Offset: 0x00002AE1
		public void SetWordWrap(bool activated)
		{
			this.rtbDocument.WordWrap = activated;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000048F1 File Offset: 0x00002AF1
		private void cutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Cut();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004900 File Offset: 0x00002B00
		private void copyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Copy();
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000490F File Offset: 0x00002B0F
		private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Paste();
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000491E File Offset: 0x00002B1E
		private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Clear();
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000492D File Offset: 0x00002B2D
		private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.SelectAll();
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000493C File Offset: 0x00002B3C
		private void undoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Undo();
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000494B File Offset: 0x00002B4B
		private void redoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.rtbDocument.Redo();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000495A File Offset: 0x00002B5A
		private void leftToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnAlignLeft.PerformClick();
			this.leftToolStripMenuItem.Checked = true;
			this.centerToolStripMenuItem.Checked = false;
			this.rightToolStripMenuItem.Checked = false;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004990 File Offset: 0x00002B90
		private void centerToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnAlignCenter.PerformClick();
			this.leftToolStripMenuItem.Checked = false;
			this.centerToolStripMenuItem.Checked = true;
			this.rightToolStripMenuItem.Checked = false;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x000049C6 File Offset: 0x00002BC6
		private void rightToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnAlignRight.PerformClick();
			this.leftToolStripMenuItem.Checked = false;
			this.centerToolStripMenuItem.Checked = false;
			this.rightToolStripMenuItem.Checked = true;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000049FC File Offset: 0x00002BFC
		private void boldToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnBold.PerformClick();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004A0B File Offset: 0x00002C0B
		private void italicToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnItalic.PerformClick();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004A1A File Offset: 0x00002C1A
		private void underlineToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnUnderline.PerformClick();
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004A29 File Offset: 0x00002C29
		private void increaseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnIndent.PerformClick();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004A38 File Offset: 0x00002C38
		private void decreaseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnOutdent.PerformClick();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004A47 File Offset: 0x00002C47
		private void bulletsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnBullets.PerformClick();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004A56 File Offset: 0x00002C56
		private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnZoomIn.PerformClick();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004A65 File Offset: 0x00002C65
		private void zoomOuToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnZoomOut.PerformClick();
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004A74 File Offset: 0x00002C74
		private void insertPictureToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.tsbtnInsertPicture.PerformClick();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004A84 File Offset: 0x00002C84
		private void tsbtnFind_Click(object sender, EventArgs e)
		{
			new FindForm
			{
				RtbInstance = this.rtbDocument,
				InitialText = this.tstxtSearchText.Text
			}.Show();
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004AC0 File Offset: 0x00002CC0
		private void tsbtnReplace_Click(object sender, EventArgs e)
		{
			new ReplaceForm
			{
				RtbInstance = this.rtbDocument,
				InitialText = this.tstxtSearchText.Text
			}.Show();
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004AFC File Offset: 0x00002CFC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004B34 File Offset: 0x00002D34
		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager resources = new ComponentResourceManager(typeof(RicherTextBox));
			this.rtbDocument = new RichTextBox();
			this.contextMenu = new ContextMenuStrip(this.components);
			this.cutToolStripMenuItem = new ToolStripMenuItem();
			this.copyToolStripMenuItem = new ToolStripMenuItem();
			this.pasteToolStripMenuItem = new ToolStripMenuItem();
			this.deleteToolStripMenuItem = new ToolStripMenuItem();
			this.selectAllToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem1 = new ToolStripSeparator();
			this.undoToolStripMenuItem = new ToolStripMenuItem();
			this.redoToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem2 = new ToolStripSeparator();
			this.alignmentToolStripMenuItem = new ToolStripMenuItem();
			this.leftToolStripMenuItem = new ToolStripMenuItem();
			this.centerToolStripMenuItem = new ToolStripMenuItem();
			this.rightToolStripMenuItem = new ToolStripMenuItem();
			this.styleToolStripMenuItem = new ToolStripMenuItem();
			this.boldToolStripMenuItem = new ToolStripMenuItem();
			this.italicToolStripMenuItem = new ToolStripMenuItem();
			this.underlineToolStripMenuItem = new ToolStripMenuItem();
			this.indentationToolStripMenuItem = new ToolStripMenuItem();
			this.increaseToolStripMenuItem = new ToolStripMenuItem();
			this.decreaseToolStripMenuItem = new ToolStripMenuItem();
			this.bulletsToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem3 = new ToolStripSeparator();
			this.insertPictureToolStripMenuItem = new ToolStripMenuItem();
			this.toolStripMenuItem4 = new ToolStripSeparator();
			this.zoomInToolStripMenuItem = new ToolStripMenuItem();
			this.zoomOuToolStripMenuItem = new ToolStripMenuItem();
			this.toolStrip1 = new ToolStrip();
			this.tsbtnSave = new ToolStripButton();
			this.tsbtnOpen = new ToolStripButton();
			this.toolStripSeparator6 = new ToolStripSeparator();
			this.tscmbFont = new ToolStripComboBox();
			this.tscmbFontSize = new ToolStripComboBox();
			this.tsbtnChooseFont = new ToolStripButton();
			this.toolStripSeparator1 = new ToolStripSeparator();
			this.tsbtnBold = new ToolStripButton();
			this.tsbtnItalic = new ToolStripButton();
			this.tsbtnUnderline = new ToolStripButton();
			this.toolStripSeparator2 = new ToolStripSeparator();
			this.tsbtnAlignLeft = new ToolStripButton();
			this.tsbtnAlignCenter = new ToolStripButton();
			this.tsbtnAlignRight = new ToolStripButton();
			this.toolStripSeparator3 = new ToolStripSeparator();
			this.tsbtnFontColor = new ToolStripButton();
			this.tsbtnWordWrap = new ToolStripButton();
			this.toolStripSeparator4 = new ToolStripSeparator();
			this.tsbtnIndent = new ToolStripButton();
			this.tsbtnOutdent = new ToolStripButton();
			this.tsbtnBullets = new ToolStripButton();
			this.toolStripSeparator5 = new ToolStripSeparator();
			this.tsbtnInsertPicture = new ToolStripButton();
			this.toolStripSeparator7 = new ToolStripSeparator();
			this.tsbtnZoomIn = new ToolStripButton();
			this.tsbtnZoomOut = new ToolStripButton();
			this.tstxtZoomFactor = new ToolStripTextBox();
			this.toolStripFindReplace = new ToolStrip();
			this.tstxtSearchText = new ToolStripTextBox();
			this.tsbtnFind = new ToolStripButton();
			this.tsbtnReplace = new ToolStripButton();
			this.contextMenu.SuspendLayout();
			this.toolStrip1.SuspendLayout();
			this.toolStripFindReplace.SuspendLayout();
			base.SuspendLayout();
			this.rtbDocument.AcceptsTab = true;
			this.rtbDocument.BorderStyle = BorderStyle.FixedSingle;
			this.rtbDocument.ContextMenuStrip = this.contextMenu;
			this.rtbDocument.Dock = DockStyle.Fill;
			this.rtbDocument.EnableAutoDragDrop = true;
			this.rtbDocument.Font = new Font("Microsoft Sans Serif", 9f, FontStyle.Regular, GraphicsUnit.Point, 204);
			this.rtbDocument.Location = new Point(0, 51);
			this.rtbDocument.Name = "rtbDocument";
			this.rtbDocument.Size = new Size(667, 262);
			this.rtbDocument.TabIndex = 0;
			this.rtbDocument.Text = "";
			this.rtbDocument.SelectionChanged += this.rtbDocument_SelectionChanged;
			this.contextMenu.Items.AddRange(new ToolStripItem[]
			{
				this.cutToolStripMenuItem,
				this.copyToolStripMenuItem,
				this.pasteToolStripMenuItem,
				this.deleteToolStripMenuItem,
				this.selectAllToolStripMenuItem,
				this.toolStripMenuItem1,
				this.undoToolStripMenuItem,
				this.redoToolStripMenuItem,
				this.toolStripMenuItem2,
				this.alignmentToolStripMenuItem,
				this.styleToolStripMenuItem,
				this.indentationToolStripMenuItem,
				this.toolStripMenuItem3,
				this.insertPictureToolStripMenuItem,
				this.toolStripMenuItem4,
				this.zoomInToolStripMenuItem,
				this.zoomOuToolStripMenuItem
			});
			this.contextMenu.Name = "contextMenu";
			this.contextMenu.Size = new Size(144, 314);
			this.cutToolStripMenuItem.Image = (Image)resources.GetObject("cutToolStripMenuItem.Image");
			this.cutToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
			this.cutToolStripMenuItem.Size = new Size(143, 22);
			this.cutToolStripMenuItem.Text = "Cut";
			this.cutToolStripMenuItem.Click += this.cutToolStripMenuItem_Click;
			this.copyToolStripMenuItem.Image = (Image)resources.GetObject("copyToolStripMenuItem.Image");
			this.copyToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
			this.copyToolStripMenuItem.Size = new Size(143, 22);
			this.copyToolStripMenuItem.Text = "Copy";
			this.copyToolStripMenuItem.Click += this.copyToolStripMenuItem_Click;
			this.pasteToolStripMenuItem.Image = (Image)resources.GetObject("pasteToolStripMenuItem.Image");
			this.pasteToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
			this.pasteToolStripMenuItem.Size = new Size(143, 22);
			this.pasteToolStripMenuItem.Text = "Paste";
			this.pasteToolStripMenuItem.Click += this.pasteToolStripMenuItem_Click;
			this.deleteToolStripMenuItem.Image = (Image)resources.GetObject("deleteToolStripMenuItem.Image");
			this.deleteToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
			this.deleteToolStripMenuItem.Size = new Size(143, 22);
			this.deleteToolStripMenuItem.Text = "Clear";
			this.deleteToolStripMenuItem.Click += this.deleteToolStripMenuItem_Click;
			this.selectAllToolStripMenuItem.Image = (Image)resources.GetObject("selectAllToolStripMenuItem.Image");
			this.selectAllToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
			this.selectAllToolStripMenuItem.Size = new Size(143, 22);
			this.selectAllToolStripMenuItem.Text = "Select All";
			this.selectAllToolStripMenuItem.Click += this.selectAllToolStripMenuItem_Click;
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new Size(140, 6);
			this.undoToolStripMenuItem.Image = (Image)resources.GetObject("undoToolStripMenuItem.Image");
			this.undoToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.undoToolStripMenuItem.Name = "undoToolStripMenuItem";
			this.undoToolStripMenuItem.Size = new Size(143, 22);
			this.undoToolStripMenuItem.Text = "Undo";
			this.undoToolStripMenuItem.Click += this.undoToolStripMenuItem_Click;
			this.redoToolStripMenuItem.Image = (Image)resources.GetObject("redoToolStripMenuItem.Image");
			this.redoToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.redoToolStripMenuItem.Name = "redoToolStripMenuItem";
			this.redoToolStripMenuItem.Size = new Size(143, 22);
			this.redoToolStripMenuItem.Text = "Redo";
			this.redoToolStripMenuItem.Click += this.redoToolStripMenuItem_Click;
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new Size(140, 6);
			this.alignmentToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
			{
				this.leftToolStripMenuItem,
				this.centerToolStripMenuItem,
				this.rightToolStripMenuItem
			});
			this.alignmentToolStripMenuItem.Image = Resources.AlignTableCellMiddleCenterHS;
			this.alignmentToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.alignmentToolStripMenuItem.Name = "alignmentToolStripMenuItem";
			this.alignmentToolStripMenuItem.Size = new Size(143, 22);
			this.alignmentToolStripMenuItem.Text = "Alignment";
			this.leftToolStripMenuItem.CheckOnClick = true;
			this.leftToolStripMenuItem.Image = Resources.AlignTableCellMiddleLeftJustHS;
			this.leftToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.leftToolStripMenuItem.Name = "leftToolStripMenuItem";
			this.leftToolStripMenuItem.Size = new Size(109, 22);
			this.leftToolStripMenuItem.Text = "Left";
			this.leftToolStripMenuItem.Click += this.leftToolStripMenuItem_Click;
			this.centerToolStripMenuItem.CheckOnClick = true;
			this.centerToolStripMenuItem.Image = Resources.AlignTableCellMiddleCenterHS;
			this.centerToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.centerToolStripMenuItem.Name = "centerToolStripMenuItem";
			this.centerToolStripMenuItem.Size = new Size(109, 22);
			this.centerToolStripMenuItem.Text = "Center";
			this.centerToolStripMenuItem.Click += this.centerToolStripMenuItem_Click;
			this.rightToolStripMenuItem.CheckOnClick = true;
			this.rightToolStripMenuItem.Image = Resources.AlignTableCellMiddleRightHS;
			this.rightToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.rightToolStripMenuItem.Name = "rightToolStripMenuItem";
			this.rightToolStripMenuItem.Size = new Size(109, 22);
			this.rightToolStripMenuItem.Text = "Right";
			this.rightToolStripMenuItem.Click += this.rightToolStripMenuItem_Click;
			this.styleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
			{
				this.boldToolStripMenuItem,
				this.italicToolStripMenuItem,
				this.underlineToolStripMenuItem
			});
			this.styleToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.styleToolStripMenuItem.Name = "styleToolStripMenuItem";
			this.styleToolStripMenuItem.Size = new Size(143, 22);
			this.styleToolStripMenuItem.Text = "Style";
			this.boldToolStripMenuItem.CheckOnClick = true;
			this.boldToolStripMenuItem.Name = "boldToolStripMenuItem";
			this.boldToolStripMenuItem.Size = new Size(125, 22);
			this.boldToolStripMenuItem.Text = "Bold";
			this.boldToolStripMenuItem.Click += this.boldToolStripMenuItem_Click;
			this.italicToolStripMenuItem.CheckOnClick = true;
			this.italicToolStripMenuItem.Name = "italicToolStripMenuItem";
			this.italicToolStripMenuItem.Size = new Size(125, 22);
			this.italicToolStripMenuItem.Text = "Italic";
			this.italicToolStripMenuItem.Click += this.italicToolStripMenuItem_Click;
			this.underlineToolStripMenuItem.CheckOnClick = true;
			this.underlineToolStripMenuItem.Name = "underlineToolStripMenuItem";
			this.underlineToolStripMenuItem.Size = new Size(125, 22);
			this.underlineToolStripMenuItem.Text = "Underline";
			this.underlineToolStripMenuItem.Click += this.underlineToolStripMenuItem_Click;
			this.indentationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
			{
				this.increaseToolStripMenuItem,
				this.decreaseToolStripMenuItem,
				this.bulletsToolStripMenuItem
			});
			this.indentationToolStripMenuItem.Image = Resources.List_BulletsHS;
			this.indentationToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.indentationToolStripMenuItem.Name = "indentationToolStripMenuItem";
			this.indentationToolStripMenuItem.Size = new Size(143, 22);
			this.indentationToolStripMenuItem.Text = "Indentation";
			this.increaseToolStripMenuItem.Image = Resources.IndentHS;
			this.increaseToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.increaseToolStripMenuItem.Name = "increaseToolStripMenuItem";
			this.increaseToolStripMenuItem.Size = new Size(121, 22);
			this.increaseToolStripMenuItem.Text = "Increase";
			this.increaseToolStripMenuItem.Click += this.increaseToolStripMenuItem_Click;
			this.decreaseToolStripMenuItem.Image = Resources.OutdentHS;
			this.decreaseToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.decreaseToolStripMenuItem.Name = "decreaseToolStripMenuItem";
			this.decreaseToolStripMenuItem.Size = new Size(121, 22);
			this.decreaseToolStripMenuItem.Text = "Decrease";
			this.decreaseToolStripMenuItem.Click += this.decreaseToolStripMenuItem_Click;
			this.bulletsToolStripMenuItem.CheckOnClick = true;
			this.bulletsToolStripMenuItem.Image = Resources.List_BulletsHS;
			this.bulletsToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.bulletsToolStripMenuItem.Name = "bulletsToolStripMenuItem";
			this.bulletsToolStripMenuItem.Size = new Size(121, 22);
			this.bulletsToolStripMenuItem.Text = "Bullets";
			this.bulletsToolStripMenuItem.Click += this.bulletsToolStripMenuItem_Click;
			this.toolStripMenuItem3.Name = "toolStripMenuItem3";
			this.toolStripMenuItem3.Size = new Size(140, 6);
			this.insertPictureToolStripMenuItem.Image = Resources.InsertPictureHS;
			this.insertPictureToolStripMenuItem.ImageTransparentColor = Color.Black;
			this.insertPictureToolStripMenuItem.Name = "insertPictureToolStripMenuItem";
			this.insertPictureToolStripMenuItem.Size = new Size(143, 22);
			this.insertPictureToolStripMenuItem.Text = "Insert Picture";
			this.insertPictureToolStripMenuItem.Click += this.insertPictureToolStripMenuItem_Click;
			this.toolStripMenuItem4.Name = "toolStripMenuItem4";
			this.toolStripMenuItem4.Size = new Size(140, 6);
			this.zoomInToolStripMenuItem.Image = Resources.ZoomIn;
			this.zoomInToolStripMenuItem.ImageTransparentColor = Color.White;
			this.zoomInToolStripMenuItem.Name = "zoomInToolStripMenuItem";
			this.zoomInToolStripMenuItem.Size = new Size(143, 22);
			this.zoomInToolStripMenuItem.Text = "Zoom In";
			this.zoomInToolStripMenuItem.Click += this.zoomInToolStripMenuItem_Click;
			this.zoomOuToolStripMenuItem.Image = Resources.ZoomOut;
			this.zoomOuToolStripMenuItem.ImageTransparentColor = Color.White;
			this.zoomOuToolStripMenuItem.Name = "zoomOuToolStripMenuItem";
			this.zoomOuToolStripMenuItem.Size = new Size(143, 22);
			this.zoomOuToolStripMenuItem.Text = "Zoom Out";
			this.zoomOuToolStripMenuItem.Click += this.zoomOuToolStripMenuItem_Click;
			this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
			this.toolStrip1.Items.AddRange(new ToolStripItem[]
			{
				this.tsbtnSave,
				this.tsbtnOpen,
				this.toolStripSeparator6,
				this.tscmbFont,
				this.tscmbFontSize,
				this.tsbtnChooseFont,
				this.toolStripSeparator1,
				this.tsbtnBold,
				this.tsbtnItalic,
				this.tsbtnUnderline,
				this.toolStripSeparator2,
				this.tsbtnAlignLeft,
				this.tsbtnAlignCenter,
				this.tsbtnAlignRight,
				this.toolStripSeparator3,
				this.tsbtnFontColor,
				this.tsbtnWordWrap,
				this.toolStripSeparator4,
				this.tsbtnIndent,
				this.tsbtnOutdent,
				this.tsbtnBullets,
				this.toolStripSeparator5,
				this.tsbtnInsertPicture,
				this.toolStripSeparator7,
				this.tsbtnZoomIn,
				this.tsbtnZoomOut,
				this.tstxtZoomFactor
			});
			this.toolStrip1.Location = new Point(0, 0);
			this.toolStrip1.Name = "toolStrip1";
			this.toolStrip1.Size = new Size(667, 26);
			this.toolStrip1.TabIndex = 2;
			this.toolStrip1.Text = "toolStrip1";
			this.tsbtnSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnSave.Image = (Image)resources.GetObject("tsbtnSave.Image");
			this.tsbtnSave.ImageTransparentColor = Color.Black;
			this.tsbtnSave.Name = "tsbtnSave";
			this.tsbtnSave.Size = new Size(23, 23);
			this.tsbtnSave.Text = "toolStripButton1";
			this.tsbtnSave.ToolTipText = "Save Document";
			this.tsbtnSave.Click += this.tsbtnSave_Click;
			this.tsbtnOpen.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnOpen.Image = (Image)resources.GetObject("tsbtnOpen.Image");
			this.tsbtnOpen.ImageTransparentColor = Color.Black;
			this.tsbtnOpen.Name = "tsbtnOpen";
			this.tsbtnOpen.Size = new Size(23, 23);
			this.tsbtnOpen.Text = "toolStripButton2";
			this.tsbtnOpen.ToolTipText = "Load Document";
			this.tsbtnOpen.Click += this.tsbtnOpen_Click;
			this.toolStripSeparator6.Name = "toolStripSeparator6";
			this.toolStripSeparator6.Size = new Size(6, 26);
			this.tscmbFont.Name = "tscmbFont";
			this.tscmbFont.Size = new Size(121, 26);
			this.tscmbFont.SelectedIndexChanged += this.tscmbFont_Click;
			this.tscmbFontSize.AutoSize = false;
			this.tscmbFontSize.Items.AddRange(new object[]
			{
				"8",
				"9",
				"10",
				"11",
				"12",
				"14",
				"16",
				"18",
				"20",
				"22",
				"24",
				"26",
				"28",
				"36",
				"48",
				"72"
			});
			this.tscmbFontSize.Name = "tscmbFontSize";
			this.tscmbFontSize.Size = new Size(40, 23);
			this.tscmbFontSize.SelectedIndexChanged += this.tscmbFontSize_Click;
			this.tscmbFontSize.TextChanged += this.tscmbFontSize_TextChanged;
			this.tsbtnChooseFont.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnChooseFont.Image = (Image)resources.GetObject("tsbtnChooseFont.Image");
			this.tsbtnChooseFont.ImageTransparentColor = Color.Black;
			this.tsbtnChooseFont.Name = "tsbtnChooseFont";
			this.tsbtnChooseFont.Size = new Size(23, 23);
			this.tsbtnChooseFont.Text = "toolStripButton1";
			this.tsbtnChooseFont.ToolTipText = "Select Font";
			this.tsbtnChooseFont.Click += this.btnChooseFont_Click;
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new Size(6, 26);
			this.tsbtnBold.CheckOnClick = true;
			this.tsbtnBold.DisplayStyle = ToolStripItemDisplayStyle.Text;
			this.tsbtnBold.Font = new Font("Times New Roman", 12f, FontStyle.Bold, GraphicsUnit.Point, 204);
			this.tsbtnBold.ImageTransparentColor = Color.Magenta;
			this.tsbtnBold.Name = "tsbtnBold";
			this.tsbtnBold.Size = new Size(24, 23);
			this.tsbtnBold.Text = "B";
			this.tsbtnBold.ToolTipText = "Toggle Bold";
			this.tsbtnBold.Click += this.tsbtnBIU_Click;
			this.tsbtnItalic.CheckOnClick = true;
			this.tsbtnItalic.DisplayStyle = ToolStripItemDisplayStyle.Text;
			this.tsbtnItalic.Font = new Font("Times New Roman", 12f, FontStyle.Italic);
			this.tsbtnItalic.ImageTransparentColor = Color.Magenta;
			this.tsbtnItalic.Name = "tsbtnItalic";
			this.tsbtnItalic.Size = new Size(23, 23);
			this.tsbtnItalic.Text = "I";
			this.tsbtnItalic.ToolTipText = "Toggle Italic";
			this.tsbtnItalic.Click += this.tsbtnBIU_Click;
			this.tsbtnUnderline.CheckOnClick = true;
			this.tsbtnUnderline.DisplayStyle = ToolStripItemDisplayStyle.Text;
			this.tsbtnUnderline.Font = new Font("Times New Roman", 12f, FontStyle.Underline);
			this.tsbtnUnderline.ImageTransparentColor = Color.Magenta;
			this.tsbtnUnderline.Name = "tsbtnUnderline";
			this.tsbtnUnderline.Size = new Size(24, 23);
			this.tsbtnUnderline.Text = "U";
			this.tsbtnUnderline.ToolTipText = "Toggle Underline";
			this.tsbtnUnderline.Click += this.tsbtnBIU_Click;
			this.toolStripSeparator2.Name = "toolStripSeparator2";
			this.toolStripSeparator2.Size = new Size(6, 26);
			this.tsbtnAlignLeft.CheckOnClick = true;
			this.tsbtnAlignLeft.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnAlignLeft.Image = (Image)resources.GetObject("tsbtnAlignLeft.Image");
			this.tsbtnAlignLeft.ImageTransparentColor = Color.Black;
			this.tsbtnAlignLeft.Name = "tsbtnAlignLeft";
			this.tsbtnAlignLeft.Size = new Size(23, 23);
			this.tsbtnAlignLeft.Text = "toolStripButton1";
			this.tsbtnAlignLeft.ToolTipText = "Align Left";
			this.tsbtnAlignLeft.Click += this.tsbtnAlignment_Click;
			this.tsbtnAlignCenter.CheckOnClick = true;
			this.tsbtnAlignCenter.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnAlignCenter.Image = (Image)resources.GetObject("tsbtnAlignCenter.Image");
			this.tsbtnAlignCenter.ImageTransparentColor = Color.Black;
			this.tsbtnAlignCenter.Name = "tsbtnAlignCenter";
			this.tsbtnAlignCenter.Size = new Size(23, 23);
			this.tsbtnAlignCenter.Text = "toolStripButton2";
			this.tsbtnAlignCenter.ToolTipText = "Align Center";
			this.tsbtnAlignCenter.Click += this.tsbtnAlignment_Click;
			this.tsbtnAlignRight.CheckOnClick = true;
			this.tsbtnAlignRight.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnAlignRight.Image = (Image)resources.GetObject("tsbtnAlignRight.Image");
			this.tsbtnAlignRight.ImageTransparentColor = Color.Black;
			this.tsbtnAlignRight.Name = "tsbtnAlignRight";
			this.tsbtnAlignRight.Size = new Size(23, 23);
			this.tsbtnAlignRight.Text = "toolStripButton3";
			this.tsbtnAlignRight.ToolTipText = "Align Right";
			this.tsbtnAlignRight.Click += this.tsbtnAlignment_Click;
			this.toolStripSeparator3.Name = "toolStripSeparator3";
			this.toolStripSeparator3.Size = new Size(6, 26);
			this.tsbtnFontColor.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnFontColor.Image = (Image)resources.GetObject("tsbtnFontColor.Image");
			this.tsbtnFontColor.ImageTransparentColor = Color.Black;
			this.tsbtnFontColor.Name = "tsbtnFontColor";
			this.tsbtnFontColor.Size = new Size(23, 23);
			this.tsbtnFontColor.Text = "toolStripButton4";
			this.tsbtnFontColor.ToolTipText = "Pick Font Color";
			this.tsbtnFontColor.Click += this.tsbtnFontColor_Click;
			this.tsbtnWordWrap.CheckOnClick = true;
			this.tsbtnWordWrap.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnWordWrap.Image = (Image)resources.GetObject("tsbtnWordWrap.Image");
			this.tsbtnWordWrap.ImageTransparentColor = Color.Black;
			this.tsbtnWordWrap.Name = "tsbtnWordWrap";
			this.tsbtnWordWrap.Size = new Size(23, 23);
			this.tsbtnWordWrap.Text = "toolStripButton1";
			this.tsbtnWordWrap.ToolTipText = "Word Wrap";
			this.tsbtnWordWrap.Click += this.tsbtnWordWrap_Click;
			this.toolStripSeparator4.Name = "toolStripSeparator4";
			this.toolStripSeparator4.Size = new Size(6, 26);
			this.tsbtnIndent.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnIndent.Image = (Image)resources.GetObject("tsbtnIndent.Image");
			this.tsbtnIndent.ImageTransparentColor = Color.Black;
			this.tsbtnIndent.Name = "tsbtnIndent";
			this.tsbtnIndent.Size = new Size(23, 23);
			this.tsbtnIndent.Text = "toolStripButton1";
			this.tsbtnIndent.ToolTipText = "Indent";
			this.tsbtnIndent.Click += this.tsbtnBulletsAndNumbering_Click;
			this.tsbtnOutdent.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnOutdent.Image = (Image)resources.GetObject("tsbtnOutdent.Image");
			this.tsbtnOutdent.ImageTransparentColor = Color.Black;
			this.tsbtnOutdent.Name = "tsbtnOutdent";
			this.tsbtnOutdent.Size = new Size(23, 23);
			this.tsbtnOutdent.Text = "toolStripButton3";
			this.tsbtnOutdent.ToolTipText = "Outdent";
			this.tsbtnOutdent.Click += this.tsbtnBulletsAndNumbering_Click;
			this.tsbtnBullets.CheckOnClick = true;
			this.tsbtnBullets.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnBullets.Image = (Image)resources.GetObject("tsbtnBullets.Image");
			this.tsbtnBullets.ImageTransparentColor = Color.Black;
			this.tsbtnBullets.Name = "tsbtnBullets";
			this.tsbtnBullets.Size = new Size(23, 23);
			this.tsbtnBullets.Text = "toolStripButton2";
			this.tsbtnBullets.ToolTipText = "Toggle Bullets";
			this.tsbtnBullets.Click += this.tsbtnBulletsAndNumbering_Click;
			this.toolStripSeparator5.Name = "toolStripSeparator5";
			this.toolStripSeparator5.Size = new Size(6, 26);
			this.tsbtnInsertPicture.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnInsertPicture.Image = (Image)resources.GetObject("tsbtnInsertPicture.Image");
			this.tsbtnInsertPicture.ImageTransparentColor = Color.Black;
			this.tsbtnInsertPicture.Name = "tsbtnInsertPicture";
			this.tsbtnInsertPicture.Size = new Size(23, 23);
			this.tsbtnInsertPicture.Text = "toolStripButton1";
			this.tsbtnInsertPicture.ToolTipText = "Insert Picture";
			this.tsbtnInsertPicture.Click += this.tsbtnInsertPicture_Click;
			this.toolStripSeparator7.Name = "toolStripSeparator7";
			this.toolStripSeparator7.Size = new Size(6, 26);
			this.tsbtnZoomIn.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnZoomIn.Image = (Image)resources.GetObject("tsbtnZoomIn.Image");
			this.tsbtnZoomIn.ImageTransparentColor = Color.White;
			this.tsbtnZoomIn.Name = "tsbtnZoomIn";
			this.tsbtnZoomIn.Size = new Size(23, 23);
			this.tsbtnZoomIn.Text = "toolStripButton1";
			this.tsbtnZoomIn.ToolTipText = "Zoom In";
			this.tsbtnZoomIn.Click += this.toolStripButton1_Click;
			this.tsbtnZoomOut.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnZoomOut.Image = (Image)resources.GetObject("tsbtnZoomOut.Image");
			this.tsbtnZoomOut.ImageTransparentColor = Color.White;
			this.tsbtnZoomOut.Name = "tsbtnZoomOut";
			this.tsbtnZoomOut.Size = new Size(23, 23);
			this.tsbtnZoomOut.Text = "toolStripButton2";
			this.tsbtnZoomOut.ToolTipText = "Zoom Out";
			this.tsbtnZoomOut.Click += this.tsbtnZoomOut_Click;
			this.tstxtZoomFactor.Name = "tstxtZoomFactor";
			this.tstxtZoomFactor.Size = new Size(30, 26);
			this.tstxtZoomFactor.Leave += this.tstxtZoomFactor_Leave;
			this.toolStripFindReplace.GripStyle = ToolStripGripStyle.Hidden;
			this.toolStripFindReplace.Items.AddRange(new ToolStripItem[]
			{
				this.tstxtSearchText,
				this.tsbtnFind,
				this.tsbtnReplace
			});
			this.toolStripFindReplace.Location = new Point(0, 26);
			this.toolStripFindReplace.Name = "toolStripFindReplace";
			this.toolStripFindReplace.Size = new Size(667, 25);
			this.toolStripFindReplace.TabIndex = 1;
			this.toolStripFindReplace.Text = "toolStrip2";
			this.tstxtSearchText.Name = "tstxtSearchText";
			this.tstxtSearchText.Size = new Size(100, 25);
			this.tsbtnFind.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnFind.Image = Resources.FindHS;
			this.tsbtnFind.ImageTransparentColor = Color.Black;
			this.tsbtnFind.Name = "tsbtnFind";
			this.tsbtnFind.Size = new Size(23, 22);
			this.tsbtnFind.Text = "toolStripButton1";
			this.tsbtnFind.ToolTipText = "Find";
			this.tsbtnFind.Click += this.tsbtnFind_Click;
			this.tsbtnReplace.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.tsbtnReplace.Image = Resources.FindNextHS;
			this.tsbtnReplace.ImageTransparentColor = Color.Black;
			this.tsbtnReplace.Name = "tsbtnReplace";
			this.tsbtnReplace.Size = new Size(23, 22);
			this.tsbtnReplace.Text = "toolStripButton2";
			this.tsbtnReplace.ToolTipText = "Replace";
			this.tsbtnReplace.Click += this.tsbtnReplace_Click;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.rtbDocument);
			base.Controls.Add(this.toolStripFindReplace);
			base.Controls.Add(this.toolStrip1);
			base.Name = "RicherTextBox";
			base.Size = new Size(667, 313);
			base.Load += this.RicherTextBox_Load;
			this.contextMenu.ResumeLayout(false);
			this.toolStrip1.ResumeLayout(false);
			this.toolStrip1.PerformLayout();
			this.toolStripFindReplace.ResumeLayout(false);
			this.toolStripFindReplace.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400001C RID: 28
		private int indent = 10;

		// Token: 0x0400001D RID: 29
		private IContainer components = null;

		// Token: 0x0400001E RID: 30
		private ToolStrip toolStrip1;

		// Token: 0x0400001F RID: 31
		private ToolStripComboBox tscmbFont;

		// Token: 0x04000020 RID: 32
		private ToolStripSeparator toolStripSeparator1;

		// Token: 0x04000021 RID: 33
		private ToolStripButton tsbtnBold;

		// Token: 0x04000022 RID: 34
		private ToolStripButton tsbtnItalic;

		// Token: 0x04000023 RID: 35
		private ToolStripButton tsbtnUnderline;

		// Token: 0x04000024 RID: 36
		private ToolStripSeparator toolStripSeparator2;

		// Token: 0x04000025 RID: 37
		private ToolStripButton tsbtnAlignLeft;

		// Token: 0x04000026 RID: 38
		private ToolStripButton tsbtnAlignCenter;

		// Token: 0x04000027 RID: 39
		private ToolStripButton tsbtnAlignRight;

		// Token: 0x04000028 RID: 40
		private ToolStripSeparator toolStripSeparator3;

		// Token: 0x04000029 RID: 41
		private ToolStripButton tsbtnFontColor;

		// Token: 0x0400002A RID: 42
		private ToolStripSeparator toolStripSeparator4;

		// Token: 0x0400002B RID: 43
		private ToolStripButton tsbtnIndent;

		// Token: 0x0400002C RID: 44
		private ToolStripButton tsbtnBullets;

		// Token: 0x0400002D RID: 45
		private ToolStripButton tsbtnOutdent;

		// Token: 0x0400002E RID: 46
		private ToolStripComboBox tscmbFontSize;

		// Token: 0x0400002F RID: 47
		private ToolStripButton tsbtnChooseFont;

		// Token: 0x04000030 RID: 48
		private ToolStripSeparator toolStripSeparator5;

		// Token: 0x04000031 RID: 49
		private ToolStripButton tsbtnInsertPicture;

		// Token: 0x04000032 RID: 50
		private ToolStripButton tsbtnSave;

		// Token: 0x04000033 RID: 51
		private ToolStripButton tsbtnOpen;

		// Token: 0x04000034 RID: 52
		private ToolStripSeparator toolStripSeparator6;

		// Token: 0x04000035 RID: 53
		private ToolStripSeparator toolStripSeparator7;

		// Token: 0x04000036 RID: 54
		private ToolStripButton tsbtnZoomIn;

		// Token: 0x04000037 RID: 55
		private ToolStripButton tsbtnZoomOut;

		// Token: 0x04000038 RID: 56
		private ToolStripTextBox tstxtZoomFactor;

		// Token: 0x04000039 RID: 57
		private ToolStripButton tsbtnWordWrap;

		// Token: 0x0400003A RID: 58
		private ContextMenuStrip contextMenu;

		// Token: 0x0400003B RID: 59
		private ToolStripMenuItem cutToolStripMenuItem;

		// Token: 0x0400003C RID: 60
		private ToolStripMenuItem copyToolStripMenuItem;

		// Token: 0x0400003D RID: 61
		private ToolStripMenuItem pasteToolStripMenuItem;

		// Token: 0x0400003E RID: 62
		private ToolStripMenuItem deleteToolStripMenuItem;

		// Token: 0x0400003F RID: 63
		private ToolStripMenuItem selectAllToolStripMenuItem;

		// Token: 0x04000040 RID: 64
		private ToolStripSeparator toolStripMenuItem1;

		// Token: 0x04000041 RID: 65
		private ToolStripMenuItem undoToolStripMenuItem;

		// Token: 0x04000042 RID: 66
		private ToolStripMenuItem redoToolStripMenuItem;

		// Token: 0x04000043 RID: 67
		private ToolStripSeparator toolStripMenuItem2;

		// Token: 0x04000044 RID: 68
		private ToolStripMenuItem alignmentToolStripMenuItem;

		// Token: 0x04000045 RID: 69
		private ToolStripMenuItem leftToolStripMenuItem;

		// Token: 0x04000046 RID: 70
		private ToolStripMenuItem centerToolStripMenuItem;

		// Token: 0x04000047 RID: 71
		private ToolStripMenuItem rightToolStripMenuItem;

		// Token: 0x04000048 RID: 72
		private ToolStripMenuItem styleToolStripMenuItem;

		// Token: 0x04000049 RID: 73
		private ToolStripMenuItem boldToolStripMenuItem;

		// Token: 0x0400004A RID: 74
		private ToolStripMenuItem italicToolStripMenuItem;

		// Token: 0x0400004B RID: 75
		private ToolStripMenuItem underlineToolStripMenuItem;

		// Token: 0x0400004C RID: 76
		private ToolStripMenuItem indentationToolStripMenuItem;

		// Token: 0x0400004D RID: 77
		private ToolStripMenuItem increaseToolStripMenuItem;

		// Token: 0x0400004E RID: 78
		private ToolStripMenuItem decreaseToolStripMenuItem;

		// Token: 0x0400004F RID: 79
		private ToolStripMenuItem bulletsToolStripMenuItem;

		// Token: 0x04000050 RID: 80
		private ToolStripSeparator toolStripMenuItem3;

		// Token: 0x04000051 RID: 81
		private ToolStripMenuItem insertPictureToolStripMenuItem;

		// Token: 0x04000052 RID: 82
		private ToolStripSeparator toolStripMenuItem4;

		// Token: 0x04000053 RID: 83
		private ToolStripMenuItem zoomInToolStripMenuItem;

		// Token: 0x04000054 RID: 84
		private ToolStripMenuItem zoomOuToolStripMenuItem;

		// Token: 0x04000055 RID: 85
		private ToolStrip toolStripFindReplace;

		// Token: 0x04000056 RID: 86
		private ToolStripTextBox tstxtSearchText;

		// Token: 0x04000057 RID: 87
		private ToolStripButton tsbtnFind;

		// Token: 0x04000058 RID: 88
		private ToolStripButton tsbtnReplace;

		// Token: 0x04000059 RID: 89
		public RichTextBox rtbDocument;

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x060000BC RID: 188
		public new delegate void OnKeyDown(object sender, KeyEventArgs e);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x060000C0 RID: 192
		public new delegate void OnLostFocus(object sender, EventArgs e);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x060000C4 RID: 196
		public new delegate void OnTextChanged(object sender, EventArgs e);
	}
}
