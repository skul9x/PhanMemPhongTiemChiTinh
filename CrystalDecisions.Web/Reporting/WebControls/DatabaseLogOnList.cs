using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Reporting.WebControls
{
	// Token: 0x02000042 RID: 66
	[DesignerCategory("Form")]
	[ToolboxItem(typeof(WebControlToolboxItem))]
	[ToolboxData("<{0}:DatabaseLogOnList runat=\"server\"></{0}:DatabaseLogOnList>")]
	[ToolboxBitmap(typeof(CrystalReportViewer))]
	public class DatabaseLogOnList : WebControl, IPostBackDataHandler, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x0600047E RID: 1150 RVA: 0x0001ABC1 File Offset: 0x00019BC1
		public DatabaseLogOnList()
		{
			this.m_Renderer = new DatabaseLogonRenderer();
			this.m_Renderer.WebControlRendered = this;
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0001ABF4 File Offset: 0x00019BF4
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0001AC11 File Offset: 0x00019C11
		public bool SubmitButtonVisible
		{
			get
			{
				return this.m_Renderer.SubmitButtonVisible;
			}
			set
			{
				this.m_Renderer.SubmitButtonVisible = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0001AC24 File Offset: 0x00019C24
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0001AC41 File Offset: 0x00019C41
		public string SubmitButtonText
		{
			get
			{
				return this.m_Renderer.SubmitButtonText;
			}
			set
			{
				this.m_Renderer.SubmitButtonText = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0001AC54 File Offset: 0x00019C54
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0001AC71 File Offset: 0x00019C71
		public CrystalDecisions.Web.HtmlReportRender.ButtonType SubmitButtonType
		{
			get
			{
				return this.m_Renderer.SubmitButtonType;
			}
			set
			{
				this.m_Renderer.SubmitButtonType = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0001AC84 File Offset: 0x00019C84
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0001ACA1 File Offset: 0x00019CA1
		public string SubmitButtonImageURL
		{
			get
			{
				return this.m_Renderer.SubmitButtonImageURL;
			}
			set
			{
				this.m_Renderer.SubmitButtonImageURL = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0001ACB4 File Offset: 0x00019CB4
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0001ACD1 File Offset: 0x00019CD1
		public HorizontalAlign SubmitButtonAlignment
		{
			get
			{
				return this.m_Renderer.SubmitButtonAlignment;
			}
			set
			{
				this.m_Renderer.SubmitButtonAlignment = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0001ACE4 File Offset: 0x00019CE4
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0001AD01 File Offset: 0x00019D01
		public string ServerNameLabelText
		{
			get
			{
				return this.m_Renderer.ServerNameLabelText;
			}
			set
			{
				this.m_Renderer.ServerNameLabelText = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0001AD14 File Offset: 0x00019D14
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x0001AD31 File Offset: 0x00019D31
		public string DatabaseNameLabelText
		{
			get
			{
				return this.m_Renderer.DatabaseNameLabelText;
			}
			set
			{
				this.m_Renderer.DatabaseNameLabelText = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001AD44 File Offset: 0x00019D44
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x0001AD61 File Offset: 0x00019D61
		public string UserNameLabelText
		{
			get
			{
				return this.m_Renderer.UserNameLabelText;
			}
			set
			{
				this.m_Renderer.UserNameLabelText = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x0001AD74 File Offset: 0x00019D74
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0001AD91 File Offset: 0x00019D91
		public string PasswordLabelText
		{
			get
			{
				return this.m_Renderer.PasswordLabelText;
			}
			set
			{
				this.m_Renderer.PasswordLabelText = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0001ADA4 File Offset: 0x00019DA4
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0001ADC1 File Offset: 0x00019DC1
		public HorizontalAlign LabelAlignment
		{
			get
			{
				return this.m_Renderer.LabelAlignment;
			}
			set
			{
				this.m_Renderer.LabelAlignment = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0001ADD4 File Offset: 0x00019DD4
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0001ADF1 File Offset: 0x00019DF1
		public bool ShowHeader
		{
			get
			{
				return this.m_Renderer.ShowHeader;
			}
			set
			{
				this.m_Renderer.ShowHeader = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001AE04 File Offset: 0x00019E04
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x0001AE1C File Offset: 0x00019E1C
		[ViewerSysDescription("ID_LogOnInfoDescr")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(true)]
		[Browsable(false)]
		[DefaultValue(null)]
		public TableLogOnInfos LogOnInfos
		{
			get
			{
				return this.m_LogonInfos;
			}
			set
			{
				this.m_LogonInfos = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001AE28 File Offset: 0x00019E28
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x0001AE45 File Offset: 0x00019E45
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string InlineStyle
		{
			get
			{
				return this.m_Renderer.InlineStyle;
			}
			set
			{
				this.m_Renderer.InlineStyle = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001AE58 File Offset: 0x00019E58
		// (set) Token: 0x0600049A RID: 1178 RVA: 0x0001AE75 File Offset: 0x00019E75
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string InputInlineStyle
		{
			get
			{
				return this.m_Renderer.InputInlineStyle;
			}
			set
			{
				this.m_Renderer.InputInlineStyle = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0001AE88 File Offset: 0x00019E88
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x0001AEA5 File Offset: 0x00019EA5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string LabelInlineStyle
		{
			get
			{
				return this.m_Renderer.LabelInlineStyle;
			}
			set
			{
				this.m_Renderer.LabelInlineStyle = value;
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600049D RID: 1181 RVA: 0x0001AEB5 File Offset: 0x00019EB5
		// (remove) Token: 0x0600049E RID: 1182 RVA: 0x0001AECE File Offset: 0x00019ECE
		public event EventHandler LogOnChanged;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600049F RID: 1183 RVA: 0x0001AEE7 File Offset: 0x00019EE7
		// (remove) Token: 0x060004A0 RID: 1184 RVA: 0x0001AF00 File Offset: 0x00019F00
		public event EventHandler LogOnSubmit;

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001AF19 File Offset: 0x00019F19
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001AF24 File Offset: 0x00019F24
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				if (hashtable.ContainsKey("SubmitVisible"))
				{
					this.m_Renderer.SubmitButtonVisible = (bool)hashtable["SubmitVisible"];
				}
				if (hashtable.ContainsKey("SubmitText"))
				{
					this.m_Renderer.SubmitButtonText = (string)hashtable["SubmitText"];
				}
				if (hashtable.ContainsKey("PromptingInfo"))
				{
					ArrayList list = (ArrayList)hashtable["PromptingInfo"];
					this.LoadLogonsFromList(list);
				}
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001AFCF File Offset: 0x00019FCF
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001AFDC File Offset: 0x00019FDC
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override object SaveViewState()
		{
			Hashtable hashtable = new Hashtable();
			if (!this.m_Renderer.SubmitButtonVisible)
			{
				hashtable["SubmitVisible"] = this.m_Renderer.SubmitButtonVisible;
			}
			if (this.m_Renderer.SubmitButtonText != DatabaseLogonRenderer.DEFAULT_SUBMIT_BUTTON_TEXT)
			{
				hashtable["SubmitText"] = this.m_Renderer.SubmitButtonText;
			}
			hashtable["PromptingInfo"] = this.SaveLogonsToList(this.LogOnInfos);
			return (hashtable.Count > 0) ? hashtable : null;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001B078 File Offset: 0x0001A078
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			this.OnLogOnSubmit(EventArgs.Empty);
			if (eventArgument != null)
			{
				ViewerGlobal.ParseArgument(this.Context, eventArgument);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0001B0AC File Offset: 0x0001A0AC
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			bool result = false;
			TableLogOnInfos logOnInfos = this.LogOnInfos;
			for (int i = 0; i < logOnInfos.Count; i++)
			{
				TableLogOnInfo tableLogOnInfo = logOnInfos[i];
				ConnectionInfo connectionInfo = tableLogOnInfo.ConnectionInfo;
				string objectName = DatabaseLogonRenderer.GetObjectName(tableLogOnInfo);
				string text = postCollection["ServerName-" + objectName];
				if (text != null && connectionInfo.ServerName != text)
				{
					connectionInfo.ServerName = text;
				}
				string text2 = postCollection["DatabaseName-" + objectName];
				if (text2 != null && connectionInfo.DatabaseName != text2)
				{
					connectionInfo.DatabaseName = text2;
				}
				string text3 = postCollection["User-" + objectName];
				if (text3 != null && connectionInfo.UserID != text3)
				{
					connectionInfo.UserID = text3;
				}
				string text4 = postCollection["Password-" + objectName];
				if (text4 != null && connectionInfo.Password != text4)
				{
					connectionInfo.Password = text4;
				}
				string text5 = postCollection["UseIntegratedSecurity-" + objectName];
				if (text5 != null)
				{
					bool integratedSecurity = false;
					if (0 == string.Compare(text5, "on", true, CultureInfo.InvariantCulture))
					{
						integratedSecurity = true;
					}
					connectionInfo.IntegratedSecurity = integratedSecurity;
					result = true;
				}
				else
				{
					bool integratedSecurity2 = connectionInfo.IntegratedSecurity;
					connectionInfo.IntegratedSecurity = false;
					result = integratedSecurity2;
				}
			}
			return result;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001B26D File Offset: 0x0001A26D
		public virtual void RaisePostDataChangedEvent()
		{
			this.OnLogOnChanged(EventArgs.Empty);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001B27C File Offset: 0x0001A27C
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.m_Renderer.Enabled = this.Enabled;
			this.m_Renderer.CssClass = this.CssClass;
			this.m_Renderer.OnPreRender(this.LogOnInfos);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001B2C8 File Offset: 0x0001A2C8
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			try
			{
				if (this.LogOnInfos == null || this.LogOnInfos.Count <= 0)
				{
					this.AddAttributesToRender(output);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					string value = ViewerGlobal.GetNoReportSourceHTML(ViewerSys.GetString("ID_NoLogOnInfos"), base.Site, this.ID, this.Width, this.Height, base.GetType());
					output.Write(value);
					output.RenderEndTag();
				}
				else
				{
					this.AddAttributesToRender(output);
					output.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
					this.m_Renderer.Enabled = this.Enabled;
					this.m_Renderer.CssClass = this.CssClass;
					this.m_Renderer.Render(this.LogOnInfos, output);
				}
			}
			catch (Exception e)
			{
				string value = ViewerGlobal.GetErrorDisplayHTML(e, base.Site, this.ID, this.Width, this.Height, base.GetType());
				output.WriteLine(value);
			}
			catch
			{
				string value = ViewerGlobal.GetErrorDisplayHTML(new CrystalReportsException("Non-CLS Exception"), base.Site, this.ID, this.Width, this.Height, base.GetType());
				output.WriteLine(value);
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0001B424 File Offset: 0x0001A424
		private string GetFormName()
		{
			for (Control parent = this.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is HtmlForm)
				{
					return parent.ClientID;
				}
			}
			string text = ViewerSys.GetString("ID_ControlMustBeInForm");
			text = string.Format(text, this.ClientID);
			throw new CrystalReportsException(text);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0001B490 File Offset: 0x0001A490
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnUnload(EventArgs e)
		{
			try
			{
				base.OnUnload(e);
			}
			finally
			{
				SharedUtils.ResetThreadStaticMembers();
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001B4C4 File Offset: 0x0001A4C4
		internal void LoadLogonsFromList(ArrayList list)
		{
			if (list != null)
			{
				int count = list.Count;
				TableLogOnInfos tableLogOnInfos = new TableLogOnInfos();
				tableLogOnInfos.Capacity = count;
				for (int i = 0; i < list.Count; i++)
				{
					Hashtable hashtable = (Hashtable)list[i];
					if (hashtable != null)
					{
						TableLogOnInfo tableLogOnInfo = new TableLogOnInfo();
						if (hashtable.ContainsKey("Attributes"))
						{
							Hashtable hashtable2 = (Hashtable)hashtable["Attributes"];
							tableLogOnInfo.ConnectionInfo.Attributes = SharedUtils.ConvertHashtableToDbConnectionAttributes(hashtable2);
						}
						if (hashtable.ContainsKey("Table"))
						{
							tableLogOnInfo.TableName = (string)hashtable["Table"];
						}
						if (hashtable.ContainsKey("Report"))
						{
							tableLogOnInfo.ReportName = (string)hashtable["Report"];
						}
						if (hashtable.ContainsKey("Custom"))
						{
							tableLogOnInfo.ConnectionInfo.AllowCustomConnection = (bool)hashtable["Custom"];
						}
						if (hashtable.ContainsKey("Server"))
						{
							tableLogOnInfo.ConnectionInfo.ServerName = (string)hashtable["Server"];
						}
						if (hashtable.ContainsKey("Database"))
						{
							tableLogOnInfo.ConnectionInfo.DatabaseName = (string)hashtable["Database"];
						}
						if (hashtable.ContainsKey("User"))
						{
							tableLogOnInfo.ConnectionInfo.UserID = (string)hashtable["User"];
						}
						if (hashtable.ContainsKey("Password"))
						{
							tableLogOnInfo.ConnectionInfo.Password = (string)hashtable["Password"];
						}
						if (hashtable.ContainsKey("Type"))
						{
							tableLogOnInfo.ConnectionInfo.Type = (ConnectionInfoType)hashtable["Type"];
						}
						if (hashtable.ContainsKey("UseIntegratedSecurity"))
						{
							tableLogOnInfo.ConnectionInfo.IntegratedSecurity = (bool)hashtable["UseIntegratedSecurity"];
						}
						tableLogOnInfos.Add(tableLogOnInfo);
					}
				}
				this.LogOnInfos = tableLogOnInfos;
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001B738 File Offset: 0x0001A738
		internal ArrayList SaveLogonsToList(TableLogOnInfos logonInfos)
		{
			ArrayList result;
			if (logonInfos == null)
			{
				result = null;
			}
			else
			{
				int count = logonInfos.Count;
				ArrayList arrayList = new ArrayList(count);
				for (int i = 0; i < count; i++)
				{
					Hashtable hashtable = new Hashtable();
					TableLogOnInfo tableLogOnInfo = logonInfos[i];
					string tableName = tableLogOnInfo.TableName;
					if (tableName != null && !tableName.Equals(string.Empty))
					{
						hashtable["Table"] = tableName;
					}
					string reportName = tableLogOnInfo.ReportName;
					if (reportName != null && !reportName.Equals(string.Empty))
					{
						hashtable["Report"] = reportName;
					}
					ConnectionInfo connectionInfo = tableLogOnInfo.ConnectionInfo;
					if (connectionInfo != null)
					{
						hashtable["Custom"] = connectionInfo.AllowCustomConnection;
						string serverName = connectionInfo.ServerName;
						if (serverName != null && !serverName.Equals(string.Empty))
						{
							hashtable["Server"] = serverName;
						}
						string databaseName = connectionInfo.DatabaseName;
						if (databaseName != null && !databaseName.Equals(string.Empty))
						{
							hashtable["Database"] = databaseName;
						}
						string userID = connectionInfo.UserID;
						if (userID != null && !userID.Equals(string.Empty))
						{
							hashtable["User"] = userID;
						}
						string password = connectionInfo.Password;
						if (password != null && !password.Equals(string.Empty))
						{
							hashtable["Password"] = password;
						}
						hashtable["UseIntegratedSecurity"] = connectionInfo.IntegratedSecurity;
						hashtable["Type"] = (int)connectionInfo.Type;
						hashtable["Attributes"] = SharedUtils.ConvertDbConnectionAttributesToHashtable(connectionInfo.Attributes);
					}
					arrayList.Add(hashtable);
				}
				result = arrayList;
			}
			return result;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001B93C File Offset: 0x0001A93C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			this.m_Renderer.Init();
			this.m_Renderer.OutputSchema = HtmlOutputSchema.Html40;
			this.m_Renderer.FormName = this.UniqueID;
			this.m_Renderer.DrilldownPrefix = ViewerGlobal.GetPostBackPrefix(this) + "'";
			this.m_Renderer.DrilldownSuffix = "')";
			this.m_Renderer.EventArgument = "crprompt=logon";
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001B9B4 File Offset: 0x0001A9B4
		protected virtual void OnLogOnChanged(EventArgs e)
		{
			if (this.LogOnChanged != null)
			{
				this.LogOnChanged(this, e);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0001B9E0 File Offset: 0x0001A9E0
		protected virtual void OnLogOnSubmit(EventArgs e)
		{
			if (this.LogOnSubmit != null)
			{
				this.LogOnSubmit(this, e);
			}
		}

		// Token: 0x0400027F RID: 639
		private const string VS_SUBMIT_VISIBLE = "SubmitVisible";

		// Token: 0x04000280 RID: 640
		private const string VS_SUBMIT_TEXT = "SubmitText";

		// Token: 0x04000281 RID: 641
		private const string VS_LOGONINFO = "PromptingInfo";

		// Token: 0x04000282 RID: 642
		private const string VS_LOGONINFO_TABLE = "Table";

		// Token: 0x04000283 RID: 643
		private const string VS_LOGONINFO_REPORT = "Report";

		// Token: 0x04000284 RID: 644
		private const string VS_LOGONINFO_TYPE = "Type";

		// Token: 0x04000285 RID: 645
		private const string VS_LOGONINFO_CUSTOM_CONNECTION = "Custom";

		// Token: 0x04000286 RID: 646
		private const string VS_LOGONINFO_SERVER = "Server";

		// Token: 0x04000287 RID: 647
		private const string VS_LOGONINFO_DATABASE = "Database";

		// Token: 0x04000288 RID: 648
		private const string VS_LOGONINFO_USER = "User";

		// Token: 0x04000289 RID: 649
		private const string VS_LOGONINFO_PASSWORD = "Password";

		// Token: 0x0400028A RID: 650
		private const string VS_LOGONINFO_ATTRIBUTES = "Attributes";

		// Token: 0x0400028B RID: 651
		private const string VS_USEINTEGRATEDSECURITY = "UseIntegratedSecurity";

		// Token: 0x0400028C RID: 652
		private TableLogOnInfos m_LogonInfos = null;

		// Token: 0x0400028D RID: 653
		private DatabaseLogonRenderer m_Renderer = null;
	}
}
