using System;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000211 RID: 529
	public class DatabaseLogonRenderer : ReportRenderBase
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x0002D06C File Offset: 0x0002C06C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x0002D084 File Offset: 0x0002C084
		public bool Enabled
		{
			get
			{
				return this.m_enabled;
			}
			set
			{
				this.m_enabled = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x0002D090 File Offset: 0x0002C090
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x0002D0A8 File Offset: 0x0002C0A8
		public string CssClass
		{
			get
			{
				return this.m_cssClass;
			}
			set
			{
				this.m_cssClass = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x0002D0B4 File Offset: 0x0002C0B4
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x0002D0CC File Offset: 0x0002C0CC
		public string InputInlineStyle
		{
			get
			{
				return this.m_inputInlineStyle;
			}
			set
			{
				this.m_inputInlineStyle = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0002D0D8 File Offset: 0x0002C0D8
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0002D0F0 File Offset: 0x0002C0F0
		public string InlineStyle
		{
			get
			{
				return this.m_inlineStyle;
			}
			set
			{
				this.m_inlineStyle = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0002D0FC File Offset: 0x0002C0FC
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0002D114 File Offset: 0x0002C114
		public string LabelInlineStyle
		{
			get
			{
				return this.m_labelInlineStyle;
			}
			set
			{
				this.m_labelInlineStyle = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0002D120 File Offset: 0x0002C120
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0002D138 File Offset: 0x0002C138
		public string FormName
		{
			get
			{
				return this.m_FormName;
			}
			set
			{
				this.m_FormName = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0002D144 File Offset: 0x0002C144
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0002D15C File Offset: 0x0002C15C
		public string EventArgument
		{
			get
			{
				return this.m_EventArgument;
			}
			set
			{
				this.m_EventArgument = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0002D168 File Offset: 0x0002C168
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0002D180 File Offset: 0x0002C180
		public string SubmitButtonText
		{
			get
			{
				return this.m_SubmitButtonText;
			}
			set
			{
				this.m_SubmitButtonText = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0002D18C File Offset: 0x0002C18C
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0002D1A4 File Offset: 0x0002C1A4
		public bool SubmitButtonVisible
		{
			get
			{
				return this.m_SubmitButtonVisible;
			}
			set
			{
				this.m_SubmitButtonVisible = value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0002D1B0 File Offset: 0x0002C1B0
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0002D1C8 File Offset: 0x0002C1C8
		public ButtonType SubmitButtonType
		{
			get
			{
				return this.m_SubmitButtonType;
			}
			set
			{
				this.m_SubmitButtonType = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0002D1D4 File Offset: 0x0002C1D4
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x0002D1EC File Offset: 0x0002C1EC
		public string SubmitButtonImageURL
		{
			get
			{
				return this.m_SubmitButtonImageURL;
			}
			set
			{
				this.m_SubmitButtonImageURL = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0002D1F8 File Offset: 0x0002C1F8
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x0002D210 File Offset: 0x0002C210
		public HorizontalAlign SubmitButtonAlignment
		{
			get
			{
				return this.m_SubmitButtonAlignment;
			}
			set
			{
				this.m_SubmitButtonAlignment = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0002D21C File Offset: 0x0002C21C
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0002D234 File Offset: 0x0002C234
		public string ServerNameLabelText
		{
			get
			{
				return this.m_ServerNameLabelText;
			}
			set
			{
				this.m_ServerNameLabelText = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0002D240 File Offset: 0x0002C240
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0002D258 File Offset: 0x0002C258
		public string DatabaseNameLabelText
		{
			get
			{
				return this.m_DatabaseNameLabelText;
			}
			set
			{
				this.m_DatabaseNameLabelText = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0002D264 File Offset: 0x0002C264
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0002D27C File Offset: 0x0002C27C
		public string UserNameLabelText
		{
			get
			{
				return this.m_UserNameLabelText;
			}
			set
			{
				this.m_UserNameLabelText = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0002D288 File Offset: 0x0002C288
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0002D2A0 File Offset: 0x0002C2A0
		public string PasswordLabelText
		{
			get
			{
				return this.m_PasswordLabelText;
			}
			set
			{
				this.m_PasswordLabelText = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0002D2AC File Offset: 0x0002C2AC
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0002D2C4 File Offset: 0x0002C2C4
		public HorizontalAlign LabelAlignment
		{
			get
			{
				return this.m_LabelAlignment;
			}
			set
			{
				this.m_LabelAlignment = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0002D2D0 File Offset: 0x0002C2D0
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0002D2E8 File Offset: 0x0002C2E8
		public bool ShowHeader
		{
			get
			{
				return this.m_showHeader;
			}
			set
			{
				this.m_showHeader = value;
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0002D2F4 File Offset: 0x0002C2F4
		public static string GetObjectName(TableLogOnInfo table)
		{
			ConnectionInfo connectionInfo = table.ConnectionInfo;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SharedUtils.RemoveSpecialCharacters(connectionInfo.ServerName));
			stringBuilder.Append(SharedUtils.RemoveSpecialCharacters(connectionInfo.DatabaseName));
			stringBuilder.Append(SharedUtils.RemoveSpecialCharacters(table.ReportName));
			return stringBuilder.ToString();
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0002D350 File Offset: 0x0002C350
		public override void OnPreRender(object reportContent)
		{
			if (!(reportContent is TableLogOnInfos))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportContent"));
			}
			TableLogOnInfos tableLogOnInfos = (TableLogOnInfos)reportContent;
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this.WebControlRendered, "DBLOGON_HEAD_JS", string.Format(DatabaseLogonRenderer.DBLOGON_HEAD_JS, new object[]
			{
				string.Empty,
				this.DrilldownPrefix,
				this.m_EventArgument,
				this.DrilldownSuffix
			}), false);
			string text = string.Empty;
			if (tableLogOnInfos.Count > 0)
			{
				text = DatabaseLogonRenderer.GetObjectName(tableLogOnInfos[0]);
			}
			if (this.Enabled && text != null && text.Length > 0)
			{
				CrystalReportClientScriptManager.RegisterStartupScript(this.WebControlRendered, "DBLOGON_FOCUS", string.Format(DatabaseLogonRenderer.DBLOGON_FOCUS, new object[]
				{
					text
				}), false);
			}
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0002D438 File Offset: 0x0002C438
		protected internal override void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			if (!(reportContent is TableLogOnInfos))
			{
				throw new ArgumentException(SharedSys.GetString("ID_InvalidReportContent"));
			}
			TableLogOnInfos tableLogOnInfos = (TableLogOnInfos)reportContent;
			writer.Write(string.Format("\r\t<input name=\"{0}\" type=\"hidden\">\n", new object[]
			{
				this.m_FormName
			}));
			string text = this.ShowHeader ? string.Format(DatabaseLogonRenderer.DBLOGON_HEADER_TEXT, new object[]
			{
				SharedSys.GetString("ID_Prompt")
			}) : string.Empty;
			writer.Write(string.Format(DatabaseLogonRenderer.DBLOGON_HEAD_1, new object[]
			{
				text
			}));
			writer.Write(string.Format(DatabaseLogonRenderer.TABLE_START, new object[]
			{
				this.m_inlineStyle
			}));
			for (int i = 0; i < tableLogOnInfos.Count; i++)
			{
				ConnectionInfo connectionInfo = tableLogOnInfos[i].ConnectionInfo;
				string serverNameLabelText = this.ServerNameLabelText;
				string databaseNameLabelText = this.DatabaseNameLabelText;
				object[] args = new object[]
				{
					string.Empty,
					HttpUtility.HtmlEncode(serverNameLabelText) + "&nbsp;",
					HttpUtility.HtmlEncode(connectionInfo.ServerName),
					HttpUtility.HtmlEncode(databaseNameLabelText) + "&nbsp;",
					HttpUtility.HtmlEncode(connectionInfo.DatabaseName),
					HttpUtility.HtmlEncode(this.UserNameLabelText) + "&nbsp;",
					HttpUtility.HtmlEncode(this.PasswordLabelText) + "&nbsp;",
					DatabaseLogonRenderer.GetObjectName(tableLogOnInfos[i]),
					this.LabelAlignment.ToString(),
					this.Enabled ? string.Empty : DatabaseLogonRenderer.DISABLED,
					this.CssClass,
					this.InputInlineStyle,
					HttpUtility.HtmlEncode(connectionInfo.UserID),
					connectionInfo.AllowCustomConnection ? string.Empty : "readonly=\"readonly\"",
					this.LabelInlineStyle,
					HttpUtility.HtmlEncode(this.m_UseIntegratedSecurity) + "&nbsp;",
					HttpUtility.HtmlEncode(connectionInfo.IntegratedSecurity ? "Checked" : string.Empty)
				};
				if (i != 0)
				{
					writer.Write(DatabaseLogonRenderer.WHITE_SPACES_LINE);
				}
				writer.Write(string.Format(DatabaseLogonRenderer.DBLOGON_SERVERINFO, args));
			}
			if (this.SubmitButtonVisible)
			{
				string format = string.Empty;
				string text2 = HttpUtility.HtmlEncode(this.SubmitButtonText);
				string text3 = string.Empty;
				switch (this.SubmitButtonType)
				{
				case ButtonType.LinkButton:
					format = DatabaseLogonRenderer.DBLOGON_SUBMIT_LINK_BUTTON;
					goto IL_2F4;
				case ButtonType.ImageButton:
					format = DatabaseLogonRenderer.DBLOGON_SUBMIT_IMAGE_BUTTON;
					text3 = HttpUtility.UrlEncode(this.SubmitButtonImageURL);
					goto IL_2F4;
				}
				format = DatabaseLogonRenderer.DBLOGON_SUBMIT_BUTTON;
				IL_2F4:
				writer.Write(string.Format(format, new object[]
				{
					text2,
					this.Enabled ? string.Empty : DatabaseLogonRenderer.DISABLED,
					this.CssClass,
					this.InputInlineStyle,
					this.SubmitButtonAlignment.ToString(),
					this.Enabled ? DatabaseLogonRenderer.SUBMIT_VALUES : DatabaseLogonRenderer.DO_NOTHING,
					text3
				}));
			}
			writer.Write(DatabaseLogonRenderer.TABLE_END);
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0002D7C4 File Offset: 0x0002C7C4
		public static string DEFAULT_SUBMIT_BUTTON_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_LOGON");
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0002D7E0 File Offset: 0x0002C7E0
		public static string DEFAULT_SERVER_NAME_LABEL_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_ServerName");
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0002D7FC File Offset: 0x0002C7FC
		public static string DEFAULT_DATABASE_NAME_LABEL_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_DatabaseName");
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0002D818 File Offset: 0x0002C818
		public static string DEFAULT_USER_NAME_LABEL_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_UserId");
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0002D834 File Offset: 0x0002C834
		public static string DEFAULT_PASSWORD_LABEL_TEXT
		{
			get
			{
				return SharedSys.GetString("ID_Password");
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0002D850 File Offset: 0x0002C850
		public static string DEFAULT_INTEGRATED_SECURITY
		{
			get
			{
				return SharedSys.GetString("ID_UseIntegratedSecurity");
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0002D86C File Offset: 0x0002C86C
		public static HorizontalAlign DEFAULT_LABEL_ALIGNMENT
		{
			get
			{
				return HorizontalAlign.Left;
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0002D880 File Offset: 0x0002C880
		public void Init()
		{
			this.m_SubmitButtonText = DatabaseLogonRenderer.DEFAULT_SUBMIT_BUTTON_TEXT;
			this.m_ServerNameLabelText = DatabaseLogonRenderer.DEFAULT_SERVER_NAME_LABEL_TEXT;
			this.m_DatabaseNameLabelText = DatabaseLogonRenderer.DEFAULT_DATABASE_NAME_LABEL_TEXT;
			this.m_UserNameLabelText = DatabaseLogonRenderer.DEFAULT_USER_NAME_LABEL_TEXT;
			this.m_PasswordLabelText = DatabaseLogonRenderer.DEFAULT_PASSWORD_LABEL_TEXT;
			this.m_UseIntegratedSecurity = DatabaseLogonRenderer.DEFAULT_INTEGRATED_SECURITY;
		}

		// Token: 0x04001258 RID: 4696
		public const bool DEFAULT_SUBMIT_BUTTON_VISIBLE = true;

		// Token: 0x04001259 RID: 4697
		private const string HTML_BR = "<BR>";

		// Token: 0x0400125A RID: 4698
		private const string DBLOGON_CTRID = "\r\t<input name=\"{0}\" type=\"hidden\">\n";

		// Token: 0x0400125B RID: 4699
		public static string PREPARE_SUBMIT = "prepareLogonSubmit()";

		// Token: 0x0400125C RID: 4700
		private string m_FormName = string.Empty;

		// Token: 0x0400125D RID: 4701
		private string m_EventArgument = string.Empty;

		// Token: 0x0400125E RID: 4702
		private bool m_SubmitButtonVisible = true;

		// Token: 0x0400125F RID: 4703
		private string m_SubmitButtonText = string.Empty;

		// Token: 0x04001260 RID: 4704
		private ButtonType m_SubmitButtonType = ButtonType.Button;

		// Token: 0x04001261 RID: 4705
		private string m_SubmitButtonImageURL = string.Empty;

		// Token: 0x04001262 RID: 4706
		private HorizontalAlign m_SubmitButtonAlignment = HorizontalAlign.Right;

		// Token: 0x04001263 RID: 4707
		private string m_ServerNameLabelText = string.Empty;

		// Token: 0x04001264 RID: 4708
		private string m_DatabaseNameLabelText = string.Empty;

		// Token: 0x04001265 RID: 4709
		private string m_UserNameLabelText = string.Empty;

		// Token: 0x04001266 RID: 4710
		private string m_PasswordLabelText = string.Empty;

		// Token: 0x04001267 RID: 4711
		private string m_UseIntegratedSecurity = string.Empty;

		// Token: 0x04001268 RID: 4712
		private HorizontalAlign m_LabelAlignment = DatabaseLogonRenderer.DEFAULT_LABEL_ALIGNMENT;

		// Token: 0x04001269 RID: 4713
		private bool m_showHeader = false;

		// Token: 0x0400126A RID: 4714
		private static string DBLOGON_HEADER_TEXT = "\r\t<span class=\"promptMessage\">{0}</span><br>\r\t<p><hr class=\"promptRuler\">";

		// Token: 0x0400126B RID: 4715
		private static string DBLOGON_HEAD_1 = "{0}\r\t<!-- logon fields  -->\n\n";

		// Token: 0x0400126C RID: 4716
		private static string DBLOGON_HEAD_JS = "<SCRIPT language=\"JavaScript\">\nfunction submitLogonValues()\n{{\n    if (prepareLogonSubmit())\n\r\t\t\t{1}{2}{3};\n}}\nfunction " + DatabaseLogonRenderer.PREPARE_SUBMIT + "\n{{\n  // do nothing for now\n return true;\n}}\n\r\t</SCRIPT>";

		// Token: 0x0400126D RID: 4717
		private static string TABLE_START = "<TABLE CELLSPACING=\"2\" CELLPADDING=\"0\" style=\"{0}\">";

		// Token: 0x0400126E RID: 4718
		private static string DBLOGON_SERVERINFO = "\r\t<Tr><td colspan='2'><span  class=\"{10}\" style=\"border-style:None;{14}\"> &nbsp;&nbsp;{2} </span></td></tr><!--prompt name-->\r\t<tr><td align=\"{8}\">     <span {9} class=\"{10}\" style=\"border-style:None;{14}\">{1}</span></td>\r\t\t\t<td>       <INPUT class=\"{10}\" {9} style=\"border-style:Inset;border-width=2px;{11}\" TYPE=\"Text\" name=\"ServerName-{7}\" value=\"{2}\" Maxlength=\"255\" style=\"width:200px\" {13}>\n\r\t</tr>\r\t<tr><td align=\"{8}\">     <span {9} class=\"{10}\" style=\"border-style:None;{14}\">{3}</span></td>\r\t\t  <td>       <INPUT class=\"{10}\" {9} style=\"border-style:Inset;border-width=2px;{11}\" TYPE=\"Text\" name=\"DatabaseName-{7}\" value=\"{4}\" Maxlength=\"255\"style=\"width:200px\" {13}>\n\r\t</tr>\r\t<tr><td align=\"{8}\">     <span {9} class=\"{10}\" style=\"border-style:None;{14}\">{5}</span></td>\r\t\t\t<td>       <!-- textbox -->\r\t\t\t\t\t\t<INPUT class=\"{10}\" {9} style=\"border-style:Inset;border-width=2px;{11}\" TYPE=\"Text\" ID=\"User-{7}\" name=\"User-{7}\" value=\"{12}\" Maxlength=\"255\" style=\"width:200px\">\n\r\t\t\t</td>\r\t</tr>\r\t<tr><td align=\"{8}\">     <span {9} class=\"{10}\" style=\"border-style:None;{14}\">{6}</span></td>\r\t\t\t<td>       <!-- textbox -->\r\t\t\t\t\t<INPUT class=\"{10}\" {9} style=\"border-style:Inset;border-width=2px;{11}\" TYPE=\"Password\" name=\"Password-{7}\" Maxlength=\"255\" style=\"width:200px\">\n\r\t\t\t</td>\r\t</tr>\r\t\t\t<td>       <!-- checkbox -->\r\t\t\t\t\t<INPUT class=\"{10}\" {9} style=\"border-style:None;{14}\" TYPE=\"CHECKBOX\" name=\"UseIntegratedSecurity-{7}\" {16}> {15}\n\r\t\t\t</td>\r\t</tr>\n";

		// Token: 0x0400126F RID: 4719
		private static string WHITE_SPACES_LINE = "<tr><td height='30' colspan='2'></td></tr>";

		// Token: 0x04001270 RID: 4720
		private static string SUBMIT_VALUES = "submitLogonValues()";

		// Token: 0x04001271 RID: 4721
		private static string DO_NOTHING = "doNothing()";

		// Token: 0x04001272 RID: 4722
		private static string DBLOGON_SUBMIT_BUTTON = "\r\t<tr><td></td>\r\t\t<td align=\"{4}\">\r\t\t\t<INPUT class=\"{2}\" style=\"border-style:Outset;border_width=2px;{3}\" {1} type=\"button\" value=\"{0}\" onClick=\"{5}\">\r\t\t</td>\r\t\n</tr>";

		// Token: 0x04001273 RID: 4723
		private static string DBLOGON_SUBMIT_LINK_BUTTON = "\r\t<tr><td></td>\r\t\t<td align=\"{4}\">\r\t\t\t<a class=\"{2}\" style=\"border-style:None;{3}\" href=\"javascript:{5}\" {1} align=\"center\" >{0}</a>\r\t\t</td>\r\t\n</tr>";

		// Token: 0x04001274 RID: 4724
		private static string DBLOGON_SUBMIT_IMAGE_BUTTON = "\r\t<tr><td></td>\r\t\t<td align=\"{4}\">\r\t\t\t<INPUT class=\"{2}\" style=\"border-style:None;{3}\" {1} type=\"image\" alt=\"{0}\" src=\"{6}\" onClick=\"{5}\">\r\t\t</td>\r\t\n</tr>";

		// Token: 0x04001275 RID: 4725
		private static string TABLE_END = "</table>";

		// Token: 0x04001276 RID: 4726
		private static string DBLOGON_FOCUS = "<SCRIPT>\r\t\t\tdocument.getElementById(\"User-{0}\").focus();\r\t</SCRIPT>";

		// Token: 0x04001277 RID: 4727
		private static string DISABLED = "disabled=\"disabled\"";

		// Token: 0x04001278 RID: 4728
		private bool m_enabled = true;

		// Token: 0x04001279 RID: 4729
		private string m_cssClass = string.Empty;

		// Token: 0x0400127A RID: 4730
		private string m_inlineStyle = string.Empty;

		// Token: 0x0400127B RID: 4731
		private string m_inputInlineStyle = string.Empty;

		// Token: 0x0400127C RID: 4732
		private string m_labelInlineStyle = string.Empty;
	}
}
