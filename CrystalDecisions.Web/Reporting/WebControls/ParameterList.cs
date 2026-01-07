using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Reporting.WebControls
{
	// Token: 0x02000041 RID: 65
	[ToolboxData("<{0}:ParameterList runat=\"server\"></{0}:ParameterList>")]
	[ToolboxItem(typeof(WebControlToolboxItem))]
	[ToolboxBitmap(typeof(CrystalReportViewer))]
	[DesignerCategory("Form")]
	public class ParameterList : WebControl, IPostBackDataHandler, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x0001A0D1 File Offset: 0x000190D1
		public ParameterList()
		{
			this.m_Renderer = new ParameterFieldsRenderer();
			this.m_Renderer.WebControlRendered = this;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001A10C File Offset: 0x0001910C
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0001A129 File Offset: 0x00019129
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0001A13C File Offset: 0x0001913C
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0001A159 File Offset: 0x00019159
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

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0001A16C File Offset: 0x0001916C
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0001A189 File Offset: 0x00019189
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

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0001A19C File Offset: 0x0001919C
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x0001A1B9 File Offset: 0x000191B9
		public string AddText
		{
			get
			{
				return this.m_Renderer.AddText;
			}
			set
			{
				this.m_Renderer.AddText = value;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0001A1CC File Offset: 0x000191CC
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0001A1E9 File Offset: 0x000191E9
		public string AddButtonImageURL
		{
			get
			{
				return this.m_Renderer.AddButtonImageURL;
			}
			set
			{
				this.m_Renderer.AddButtonImageURL = value;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0001A1FC File Offset: 0x000191FC
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001A219 File Offset: 0x00019219
		public CrystalDecisions.Web.HtmlReportRender.ButtonType AddButtonType
		{
			get
			{
				return this.m_Renderer.AddButtonType;
			}
			set
			{
				this.m_Renderer.AddButtonType = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001A22C File Offset: 0x0001922C
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0001A249 File Offset: 0x00019249
		public string RemoveText
		{
			get
			{
				return this.m_Renderer.RemoveText;
			}
			set
			{
				this.m_Renderer.RemoveText = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0001A25C File Offset: 0x0001925C
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0001A279 File Offset: 0x00019279
		public string RemoveButtonImageURL
		{
			get
			{
				return this.m_Renderer.RemoveButtonImageURL;
			}
			set
			{
				this.m_Renderer.RemoveButtonImageURL = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0001A28C File Offset: 0x0001928C
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x0001A2A9 File Offset: 0x000192A9
		public CrystalDecisions.Web.HtmlReportRender.ButtonType RemoveButtonType
		{
			get
			{
				return this.m_Renderer.RemoveButtonType;
			}
			set
			{
				this.m_Renderer.RemoveButtonType = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0001A2BC File Offset: 0x000192BC
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001A2D9 File Offset: 0x000192D9
		public bool SubmitVisible
		{
			get
			{
				return this.m_Renderer.SubmitVisible;
			}
			set
			{
				this.m_Renderer.SubmitVisible = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0001A2EC File Offset: 0x000192EC
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0001A309 File Offset: 0x00019309
		public string SubmitText
		{
			get
			{
				return this.m_Renderer.SubmitText;
			}
			set
			{
				this.m_Renderer.SubmitText = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0001A31C File Offset: 0x0001931C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x0001A339 File Offset: 0x00019339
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0001A34C File Offset: 0x0001934C
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0001A369 File Offset: 0x00019369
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001A37C File Offset: 0x0001937C
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0001A399 File Offset: 0x00019399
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0001A3AC File Offset: 0x000193AC
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0001A3C9 File Offset: 0x000193C9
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001A3DC File Offset: 0x000193DC
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0001A3F9 File Offset: 0x000193F9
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0001A40C File Offset: 0x0001940C
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0001A429 File Offset: 0x00019429
		public string ValueLabelText
		{
			get
			{
				return this.m_Renderer.ValueLabelText;
			}
			set
			{
				this.m_Renderer.ValueLabelText = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0001A43C File Offset: 0x0001943C
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0001A459 File Offset: 0x00019459
		public string ParametersLabelText
		{
			get
			{
				return this.m_Renderer.ParametersLabelText;
			}
			set
			{
				this.m_Renderer.ParametersLabelText = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0001A46C File Offset: 0x0001946C
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0001A484 File Offset: 0x00019484
		[ViewerSysDescription("ID_ParameterFieldInfoDescr")]
		[Bindable(true)]
		[Browsable(false)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				return this.m_ParameterFields;
			}
			set
			{
				this.m_ParameterFields = value;
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x0600046A RID: 1130 RVA: 0x0001A48E File Offset: 0x0001948E
		// (remove) Token: 0x0600046B RID: 1131 RVA: 0x0001A4A7 File Offset: 0x000194A7
		public event EventHandler ParameterChanged;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x0600046C RID: 1132 RVA: 0x0001A4C0 File Offset: 0x000194C0
		// (remove) Token: 0x0600046D RID: 1133 RVA: 0x0001A4D9 File Offset: 0x000194D9
		public event EventHandler ParameterSubmit;

		// Token: 0x0600046E RID: 1134 RVA: 0x0001A4F2 File Offset: 0x000194F2
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001A4FC File Offset: 0x000194FC
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				if (hashtable.ContainsKey("SubmitVisible"))
				{
					this.m_Renderer.SubmitVisible = (bool)hashtable["SubmitVisible"];
				}
				if (hashtable.ContainsKey("SubmitText"))
				{
					this.m_Renderer.SubmitText = (string)hashtable["SubmitText"];
				}
				if (hashtable.ContainsKey("PromptingInfo"))
				{
					byte[] binary = (byte[])hashtable["PromptingInfo"];
					this.LoadParametersFromByteArray(binary);
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001A5A7 File Offset: 0x000195A7
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001A5B4 File Offset: 0x000195B4
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override object SaveViewState()
		{
			Hashtable hashtable = new Hashtable();
			if (!this.m_Renderer.SubmitVisible)
			{
				hashtable["SubmitVisible"] = this.m_Renderer.SubmitVisible;
			}
			if (this.m_Renderer.SubmitText != ParameterFieldsRenderer.DEFAULT_SUBMIT_TEXT)
			{
				hashtable["SubmitText"] = this.m_Renderer.SubmitText;
			}
			if (this.ParameterFieldInfo != null)
			{
				hashtable["PromptingInfo"] = this.SaveParametersToByteArray();
			}
			return (hashtable.Count > 0) ? hashtable : null;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001A658 File Offset: 0x00019658
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			bool result = false;
			ParameterFields parameterFieldInfo = this.ParameterFieldInfo;
			AspNetHostingPermission aspNetHostingPermission = new AspNetHostingPermission(AspNetHostingPermissionLevel.Low);
			for (int i = 0; i < parameterFieldInfo.Count; i++)
			{
				ParameterField parameterField = parameterFieldInfo[i];
				string name = "promptex-" + ParameterFieldsRenderer.GetObjectName(parameterField) + i;
				aspNetHostingPermission.Assert();
				string text = this.Page.Request.Params[name];
				CodeAccessPermission.RevertAssert();
				if (text != null)
				{
					parameterField.CurrentValues.Clear();
					if (parameterField.EnableAllowMultipleValue)
					{
						string text2 = text.Replace("_crMULT_", "\0");
						char[] separator = new char[1];
						string[] array = text2.Split(separator);
						for (int j = 0; j < array.Length; j++)
						{
							ParameterValue parameterValue = ParameterValueParser.Parse(parameterField, array[j]);
							if (parameterValue != null)
							{
								parameterField.CurrentValues.Add(parameterValue);
							}
						}
					}
					else
					{
						ParameterValue parameterValue = ParameterValueParser.Parse(parameterField, text);
						if (parameterValue != null)
						{
							parameterField.CurrentValues.Add(parameterValue);
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001A7AB File Offset: 0x000197AB
		public virtual void RaisePostDataChangedEvent()
		{
			this.OnParameterChanged(EventArgs.Empty);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001A7BC File Offset: 0x000197BC
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			this.OnParameterSubmit(EventArgs.Empty);
			if (eventArgument != null)
			{
				ViewerGlobal.ParseArgument(this.Context, eventArgument);
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001A7F0 File Offset: 0x000197F0
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.m_Renderer.Enabled = this.Enabled;
			this.m_Renderer.CssClass = this.CssClass;
			this.m_Renderer.OnPreRender(this.ParameterFieldInfo);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001A83C File Offset: 0x0001983C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			try
			{
				if (this.ParameterFieldInfo == null || this.ParameterFieldInfo.Count <= 0)
				{
					this.AddAttributesToRender(output);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					string value = ViewerGlobal.GetNoReportSourceHTML(ViewerSys.GetString("ID_NoParameterFields"), base.Site, this.ID, this.Width, this.Height, base.GetType());
					output.Write(value);
					output.RenderEndTag();
				}
				else
				{
					this.AddAttributesToRender(output);
					output.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
					this.m_Renderer.Enabled = this.Enabled;
					this.m_Renderer.CssClass = this.CssClass;
					this.m_Renderer.Render(this.ParameterFieldInfo, output);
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

		// Token: 0x06000477 RID: 1143 RVA: 0x0001A998 File Offset: 0x00019998
		private string GetFormName()
		{
			for (Control parent = this.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is HtmlForm)
				{
					return parent.ClientID;
				}
			}
			return string.Empty;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001A9F0 File Offset: 0x000199F0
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

		// Token: 0x06000479 RID: 1145 RVA: 0x0001AA24 File Offset: 0x00019A24
		protected virtual void OnParameterChanged(EventArgs e)
		{
			if (this.ParameterChanged != null)
			{
				this.ParameterChanged(this, e);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001AA50 File Offset: 0x00019A50
		protected virtual void OnParameterSubmit(EventArgs e)
		{
			if (this.ParameterSubmit != null)
			{
				this.ParameterSubmit(this, e);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001AA7C File Offset: 0x00019A7C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			this.m_Renderer.Init();
			this.m_Renderer.OutputSchema = HtmlOutputSchema.Html40;
			this.m_Renderer.ControlID = this.UniqueID;
			this.m_Renderer.FormName = this.GetFormName();
			this.m_Renderer.DrilldownPrefix = ViewerGlobal.GetPostBackPrefix(this) + "'";
			this.m_Renderer.DrilldownSuffix = "')";
			this.m_Renderer.ResourceVirtualPath = ViewerGlobal.ASPNETClientFolderURL;
			this.m_Renderer.EventArgument = "crprompt=param";
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001AB18 File Offset: 0x00019B18
		private void LoadParametersFromByteArray(byte[] binary)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ParameterFields));
			MemoryStream memoryStream = new MemoryStream(binary);
			this.m_serializePerm.Assert();
			this.ParameterFieldInfo = (ParameterFields)xmlSerializer.Deserialize(memoryStream);
			CodeAccessPermission.RevertAssert();
			memoryStream.Close();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001AB6C File Offset: 0x00019B6C
		private byte[] SaveParametersToByteArray()
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ParameterFields));
			MemoryStream memoryStream = new MemoryStream();
			this.m_serializePerm.Assert();
			xmlSerializer.Serialize(memoryStream, this.ParameterFieldInfo);
			CodeAccessPermission.RevertAssert();
			memoryStream.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x04000277 RID: 631
		private const string VS_SUBMIT_VISIBLE = "SubmitVisible";

		// Token: 0x04000278 RID: 632
		private const string VS_SUBMIT_TEXT = "SubmitText";

		// Token: 0x04000279 RID: 633
		private const string VS_PARAMINFO = "PromptingInfo";

		// Token: 0x0400027A RID: 634
		private ParameterFieldsRenderer m_Renderer;

		// Token: 0x0400027B RID: 635
		private ParameterFields m_ParameterFields = null;

		// Token: 0x0400027C RID: 636
		private SecurityPermission m_serializePerm = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
	}
}
