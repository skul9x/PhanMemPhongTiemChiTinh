using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000210 RID: 528
	public class ReportRenderBase
	{
		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0002C858 File Offset: 0x0002B858
		protected EventHandlerList Events
		{
			get
			{
				if (this._events == null)
				{
					this._events = new EventHandlerList();
				}
				return this._events;
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0002C88D File Offset: 0x0002B88D
		public virtual void OnPreRender(object reportContent)
		{
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0002C890 File Offset: 0x0002B890
		public string Render(object reportContent)
		{
			CrystalHtmlTextWriter crystalHtmlTextWriter = new CrystalHtmlTextWriter(this.OutputSchema);
			this.Render(reportContent, crystalHtmlTextWriter);
			return crystalHtmlTextWriter.ToString();
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0002C8C0 File Offset: 0x0002B8C0
		public void Render(object reportContent, HtmlTextWriter writer)
		{
			CrystalHtmlTextWriter writer2 = new CrystalHtmlTextWriter(writer, this.OutputSchema);
			this.Render(reportContent, writer2);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0002C8E4 File Offset: 0x0002B8E4
		protected internal virtual void Render(object reportContent, CrystalHtmlTextWriter writer)
		{
			this.OnBeforeRender(writer);
			this.RenderScript(reportContent, writer);
			this.RenderStyle(reportContent, writer);
			this.OnBeforeRenderContent(writer);
			this.RenderContent(reportContent, writer);
			this.OnAfterRenderContent(writer);
			this.OnAfterRender(writer);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0002C922 File Offset: 0x0002B922
		protected internal virtual void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			writer.Write("it is a wrong place to go!!! from ReportContentRender:-)");
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x0002C934 File Offset: 0x0002B934
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x0002C94C File Offset: 0x0002B94C
		public virtual HtmlOutputSchema OutputSchema
		{
			get
			{
				return this.m_lOutputSchema;
			}
			set
			{
				this.m_lOutputSchema = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0002C958 File Offset: 0x0002B958
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x0002C970 File Offset: 0x0002B970
		public virtual string DrilldownTarget
		{
			get
			{
				return this.m_strDrilldownTarget;
			}
			set
			{
				this.m_strDrilldownTarget = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0002C97C File Offset: 0x0002B97C
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x0002C994 File Offset: 0x0002B994
		public virtual string DrilldownPrefix
		{
			get
			{
				return this.m_strDrilldownPrefix;
			}
			set
			{
				this.m_strDrilldownPrefix = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0002C9A0 File Offset: 0x0002B9A0
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x0002C9B8 File Offset: 0x0002B9B8
		public virtual string DrilldownSuffix
		{
			get
			{
				return this.m_strDrilldownSuffix;
			}
			set
			{
				this.m_strDrilldownSuffix = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0002C9C4 File Offset: 0x0002B9C4
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x0002C9DC File Offset: 0x0002B9DC
		public virtual string ImagePrefix
		{
			get
			{
				return this.m_strImagePrefix;
			}
			set
			{
				this.m_strImagePrefix = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0002C9E8 File Offset: 0x0002B9E8
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x0002CA00 File Offset: 0x0002BA00
		public virtual string ImageSuffix
		{
			get
			{
				return this.m_strImageSuffix;
			}
			set
			{
				this.m_strImageSuffix = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0002CA0C File Offset: 0x0002BA0C
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x0002CA24 File Offset: 0x0002BA24
		public virtual bool EnableDrilldown
		{
			get
			{
				return this.m_bEnableDrilldown;
			}
			set
			{
				this.m_bEnableDrilldown = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0002CA30 File Offset: 0x0002BA30
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x0002CA48 File Offset: 0x0002BA48
		public virtual bool EnableToolTips
		{
			get
			{
				return this.m_bEnableToolTips;
			}
			set
			{
				this.m_bEnableToolTips = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0002CA54 File Offset: 0x0002BA54
		// (set) Token: 0x06000C1D RID: 3101 RVA: 0x0002CA6C File Offset: 0x0002BA6C
		public virtual WebControl WebControlRendered
		{
			get
			{
				return this.m_WebControlRendered;
			}
			set
			{
				this.m_WebControlRendered = value;
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0002CA78 File Offset: 0x0002BA78
		protected virtual string AddOnScript(object reportContent)
		{
			return null;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0002CA8C File Offset: 0x0002BA8C
		protected virtual string AddOnStyle(object reportContent)
		{
			return null;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0002CAA0 File Offset: 0x0002BAA0
		protected virtual void OnBeforeRender(CrystalHtmlTextWriter writer)
		{
			BeforeRenderEvent beforeRenderEvent = new BeforeRenderEvent();
			BeforeRenderEventHandler beforeRenderEventHandler = (BeforeRenderEventHandler)this.Events[ReportRenderBase.EventBeforeRender];
			if (beforeRenderEventHandler != null)
			{
				beforeRenderEventHandler(this, beforeRenderEvent);
				if (beforeRenderEvent.NeedRenderHTMLTag)
				{
					this.m_bNeedRenderHTMLTag = true;
					writer.RenderBeginTag(HtmlTextWriterTag.Html);
				}
				if (beforeRenderEvent.AddAtBeginning != null)
				{
					writer.Write(beforeRenderEvent.AddAtBeginning);
				}
			}
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0002CB18 File Offset: 0x0002BB18
		protected virtual void OnAfterRender(CrystalHtmlTextWriter writer)
		{
			AfterRenderEvent afterRenderEvent = new AfterRenderEvent();
			AfterRenderEventHandler afterRenderEventHandler = (AfterRenderEventHandler)this.Events[ReportRenderBase.EventAfterRender];
			if (afterRenderEventHandler != null)
			{
				afterRenderEventHandler(this, afterRenderEvent);
				if (afterRenderEvent.AddAtEnd != null)
				{
					writer.Write(afterRenderEvent.AddAtEnd);
				}
			}
			if (this.m_bNeedRenderHTMLTag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0002CB88 File Offset: 0x0002BB88
		protected virtual void RenderScript(object reportContent, CrystalHtmlTextWriter writer)
		{
			OnRenderScriptEvent onRenderScriptEvent = new OnRenderScriptEvent();
			onRenderScriptEvent.Script = this.AddOnScript(reportContent);
			OnRenderScriptEventHandler onRenderScriptEventHandler = (OnRenderScriptEventHandler)this.Events[ReportRenderBase.EventOnRenderScript];
			if (onRenderScriptEventHandler != null)
			{
				onRenderScriptEventHandler(this, onRenderScriptEvent);
			}
			if (!onRenderScriptEvent.Handled)
			{
				writer.Write(onRenderScriptEvent.Script);
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0002CBEC File Offset: 0x0002BBEC
		protected virtual void RenderStyle(object reportContent, CrystalHtmlTextWriter writer)
		{
			OnRenderStyleEvent onRenderStyleEvent = new OnRenderStyleEvent();
			onRenderStyleEvent.Style = this.AddOnStyle(reportContent);
			OnRenderStyleEventHandler onRenderStyleEventHandler = (OnRenderStyleEventHandler)this.Events[ReportRenderBase.EventOnRenderStyle];
			if (onRenderStyleEventHandler != null)
			{
				onRenderStyleEventHandler(this, onRenderStyleEvent);
			}
			if (!onRenderStyleEvent.Handled)
			{
				writer.Write(onRenderStyleEvent.Style);
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0002CC50 File Offset: 0x0002BC50
		protected virtual void OnBeforeRenderContent(CrystalHtmlTextWriter writer)
		{
			BeforeRenderContentEvent beforeRenderContentEvent = new BeforeRenderContentEvent();
			BeforeRenderContentEventHandler beforeRenderContentEventHandler = (BeforeRenderContentEventHandler)this.Events[ReportRenderBase.EventBeforeRenderContent];
			if (beforeRenderContentEventHandler != null)
			{
				beforeRenderContentEventHandler(this, beforeRenderContentEvent);
				if (beforeRenderContentEvent.NeedRenderBodyTag)
				{
					this.m_bNeedRenderBodyTag = true;
					writer.RenderBeginTag(HtmlTextWriterTag.Body);
				}
				if (beforeRenderContentEvent.AddBeforeContent != null)
				{
					writer.Write(beforeRenderContentEvent.AddBeforeContent);
				}
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0002CCC8 File Offset: 0x0002BCC8
		protected virtual void OnAfterRenderContent(CrystalHtmlTextWriter writer)
		{
			AfterRenderContentEvent afterRenderContentEvent = new AfterRenderContentEvent();
			AfterRenderContentEventHandler afterRenderContentEventHandler = (AfterRenderContentEventHandler)this.Events[ReportRenderBase.EventAfterRenderContent];
			if (afterRenderContentEventHandler != null)
			{
				afterRenderContentEventHandler(this, afterRenderContentEvent);
				if (afterRenderContentEvent.AddAfterContent != null)
				{
					writer.Write(afterRenderContentEvent.AddAfterContent);
				}
			}
			if (this.m_bNeedRenderBodyTag)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0002CD38 File Offset: 0x0002BD38
		public virtual void OnBeforeRenderObject(BeforeRenderObjectEvent ev)
		{
			BeforeRenderObjectEventHandler beforeRenderObjectEventHandler = (BeforeRenderObjectEventHandler)this.Events[ReportRenderBase.EventBeforeRenderObject];
			if (beforeRenderObjectEventHandler != null)
			{
				beforeRenderObjectEventHandler(this, ev);
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0002CD70 File Offset: 0x0002BD70
		public virtual void OnAfterRenderObject(AfterRenderObjectEvent ev)
		{
			AfterRenderObjectEventHandler afterRenderObjectEventHandler = (AfterRenderObjectEventHandler)this.Events[ReportRenderBase.EventAfterRenderObject];
			if (afterRenderObjectEventHandler != null)
			{
				afterRenderObjectEventHandler(this, ev);
			}
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0002CDA8 File Offset: 0x0002BDA8
		public virtual void OnBeforeRenderDrilldown(BeforeRenderDrilldownEvent ev)
		{
			BeforeRenderDrilldownEventHandler beforeRenderDrilldownEventHandler = (BeforeRenderDrilldownEventHandler)this.Events[ReportRenderBase.EventBeforeRenderDrilldown];
			if (beforeRenderDrilldownEventHandler != null)
			{
				beforeRenderDrilldownEventHandler(this, ev);
			}
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0002CDE0 File Offset: 0x0002BDE0
		public virtual void OnBeforeRenderReportPartBookmark(BeforeRenderReportPartBookmarkEvent ev)
		{
			BeforeRenderReportPartBookmarkEventHandler beforeRenderReportPartBookmarkEventHandler = (BeforeRenderReportPartBookmarkEventHandler)this.Events[ReportRenderBase.EventBeforeRenderReportPartBookmark];
			if (beforeRenderReportPartBookmarkEventHandler != null)
			{
				beforeRenderReportPartBookmarkEventHandler(this, ev);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000C2A RID: 3114 RVA: 0x0002CE17 File Offset: 0x0002BE17
		// (remove) Token: 0x06000C2B RID: 3115 RVA: 0x0002CE2C File Offset: 0x0002BE2C
		public event BeforeRenderEventHandler BeforeRender
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventBeforeRender, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventBeforeRender, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000C2C RID: 3116 RVA: 0x0002CE41 File Offset: 0x0002BE41
		// (remove) Token: 0x06000C2D RID: 3117 RVA: 0x0002CE56 File Offset: 0x0002BE56
		public event AfterRenderEventHandler AfterRender
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventAfterRender, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventAfterRender, value);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000C2E RID: 3118 RVA: 0x0002CE6B File Offset: 0x0002BE6B
		// (remove) Token: 0x06000C2F RID: 3119 RVA: 0x0002CE80 File Offset: 0x0002BE80
		public event OnRenderScriptEventHandler OnRenderScript
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventOnRenderScript, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventOnRenderScript, value);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000C30 RID: 3120 RVA: 0x0002CE95 File Offset: 0x0002BE95
		// (remove) Token: 0x06000C31 RID: 3121 RVA: 0x0002CEAA File Offset: 0x0002BEAA
		public event OnRenderStyleEventHandler OnRenderStyle
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventOnRenderStyle, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventOnRenderStyle, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000C32 RID: 3122 RVA: 0x0002CEBF File Offset: 0x0002BEBF
		// (remove) Token: 0x06000C33 RID: 3123 RVA: 0x0002CED4 File Offset: 0x0002BED4
		public event BeforeRenderContentEventHandler BeforeRenderContent
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventBeforeRenderContent, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventBeforeRenderContent, value);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000C34 RID: 3124 RVA: 0x0002CEE9 File Offset: 0x0002BEE9
		// (remove) Token: 0x06000C35 RID: 3125 RVA: 0x0002CEFE File Offset: 0x0002BEFE
		public event AfterRenderContentEventHandler AfterRenderContent
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventAfterRenderContent, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventAfterRenderContent, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000C36 RID: 3126 RVA: 0x0002CF13 File Offset: 0x0002BF13
		// (remove) Token: 0x06000C37 RID: 3127 RVA: 0x0002CF28 File Offset: 0x0002BF28
		public event BeforeRenderObjectEventHandler BeforeRenderObject
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventBeforeRenderObject, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventBeforeRenderObject, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000C38 RID: 3128 RVA: 0x0002CF3D File Offset: 0x0002BF3D
		// (remove) Token: 0x06000C39 RID: 3129 RVA: 0x0002CF52 File Offset: 0x0002BF52
		public event AfterRenderObjectEventHandler AfterRenderObject
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventAfterRenderObject, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventAfterRenderObject, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000C3A RID: 3130 RVA: 0x0002CF67 File Offset: 0x0002BF67
		// (remove) Token: 0x06000C3B RID: 3131 RVA: 0x0002CF7C File Offset: 0x0002BF7C
		public event BeforeRenderDrilldownEventHandler BeforeRenderDrilldown
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventBeforeRenderDrilldown, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventBeforeRenderDrilldown, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000C3C RID: 3132 RVA: 0x0002CF91 File Offset: 0x0002BF91
		// (remove) Token: 0x06000C3D RID: 3133 RVA: 0x0002CFA6 File Offset: 0x0002BFA6
		public event BeforeRenderReportPartBookmarkEventHandler BeforeRenderReportPartBookmark
		{
			add
			{
				this.Events.AddHandler(ReportRenderBase.EventBeforeRenderReportPartBookmark, value);
			}
			remove
			{
				this.Events.RemoveHandler(ReportRenderBase.EventBeforeRenderReportPartBookmark, value);
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0002CFBC File Offset: 0x0002BFBC
		public static string EncodeSingleQuote(string argument)
		{
			string input = string.Empty;
			input = Regex.Replace(argument, "'", "\\'");
			return Regex.Replace(input, "’", "\\’");
		}

		// Token: 0x04001242 RID: 4674
		private bool m_bNeedRenderHTMLTag = false;

		// Token: 0x04001243 RID: 4675
		private bool m_bNeedRenderBodyTag = false;

		// Token: 0x04001244 RID: 4676
		private HtmlOutputSchema m_lOutputSchema = HtmlOutputSchema.Html40;

		// Token: 0x04001245 RID: 4677
		private string m_strDrilldownTarget = null;

		// Token: 0x04001246 RID: 4678
		private string m_strDrilldownPrefix = null;

		// Token: 0x04001247 RID: 4679
		private string m_strDrilldownSuffix = null;

		// Token: 0x04001248 RID: 4680
		private string m_strImagePrefix = null;

		// Token: 0x04001249 RID: 4681
		private string m_strImageSuffix = null;

		// Token: 0x0400124A RID: 4682
		private bool m_bEnableDrilldown = true;

		// Token: 0x0400124B RID: 4683
		private bool m_bEnableToolTips = true;

		// Token: 0x0400124C RID: 4684
		private WebControl m_WebControlRendered = null;

		// Token: 0x0400124D RID: 4685
		private EventHandlerList _events = null;

		// Token: 0x0400124E RID: 4686
		protected static readonly object EventBeforeRender = new object();

		// Token: 0x0400124F RID: 4687
		protected static readonly object EventAfterRender = new object();

		// Token: 0x04001250 RID: 4688
		protected static readonly object EventOnRenderScript = new object();

		// Token: 0x04001251 RID: 4689
		protected static readonly object EventOnRenderStyle = new object();

		// Token: 0x04001252 RID: 4690
		protected static readonly object EventBeforeRenderContent = new object();

		// Token: 0x04001253 RID: 4691
		protected static readonly object EventAfterRenderContent = new object();

		// Token: 0x04001254 RID: 4692
		protected static readonly object EventBeforeRenderObject = new object();

		// Token: 0x04001255 RID: 4693
		protected static readonly object EventAfterRenderObject = new object();

		// Token: 0x04001256 RID: 4694
		protected static readonly object EventBeforeRenderDrilldown = new object();

		// Token: 0x04001257 RID: 4695
		protected static readonly object EventBeforeRenderReportPartBookmark = new object();
	}
}
