using System;
using System.ComponentModel;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.Web
{
	// Token: 0x0200003D RID: 61
	internal class RendererEventAgent
	{
		// Token: 0x060003D9 RID: 985 RVA: 0x00018BC8 File Offset: 0x00017BC8
		internal RendererEventAgent()
		{
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x060003DA RID: 986 RVA: 0x00018BF3 File Offset: 0x00017BF3
		// (remove) Token: 0x060003DB RID: 987 RVA: 0x00018C08 File Offset: 0x00017C08
		internal event BeforeRenderEventHandler BeforeRender
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventBeforeRender, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventBeforeRender, value);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060003DC RID: 988 RVA: 0x00018C1D File Offset: 0x00017C1D
		// (remove) Token: 0x060003DD RID: 989 RVA: 0x00018C32 File Offset: 0x00017C32
		internal event AfterRenderEventHandler AfterRender
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventAfterRender, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventAfterRender, value);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060003DE RID: 990 RVA: 0x00018C47 File Offset: 0x00017C47
		// (remove) Token: 0x060003DF RID: 991 RVA: 0x00018C5C File Offset: 0x00017C5C
		internal event OnRenderScriptEventHandler OnRenderScript
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventOnRenderScript, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventOnRenderScript, value);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060003E0 RID: 992 RVA: 0x00018C71 File Offset: 0x00017C71
		// (remove) Token: 0x060003E1 RID: 993 RVA: 0x00018C86 File Offset: 0x00017C86
		internal event OnRenderStyleEventHandler OnRenderStyle
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventOnRenderStyle, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventOnRenderStyle, value);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060003E2 RID: 994 RVA: 0x00018C9B File Offset: 0x00017C9B
		// (remove) Token: 0x060003E3 RID: 995 RVA: 0x00018CB0 File Offset: 0x00017CB0
		internal event BeforeRenderContentEventHandler BeforeRenderContent
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventBeforeRenderContent, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventBeforeRenderContent, value);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060003E4 RID: 996 RVA: 0x00018CC5 File Offset: 0x00017CC5
		// (remove) Token: 0x060003E5 RID: 997 RVA: 0x00018CDA File Offset: 0x00017CDA
		internal event AfterRenderContentEventHandler AfterRenderContent
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventAfterRenderContent, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventAfterRenderContent, value);
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x060003E6 RID: 998 RVA: 0x00018CEF File Offset: 0x00017CEF
		// (remove) Token: 0x060003E7 RID: 999 RVA: 0x00018D04 File Offset: 0x00017D04
		internal event BeforeRenderObjectEventHandler BeforeRenderObject
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventBeforeRenderObject, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventBeforeRenderObject, value);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x060003E8 RID: 1000 RVA: 0x00018D19 File Offset: 0x00017D19
		// (remove) Token: 0x060003E9 RID: 1001 RVA: 0x00018D2E File Offset: 0x00017D2E
		internal event AfterRenderObjectEventHandler AfterRenderObject
		{
			add
			{
				this.Events.AddHandler(RendererEventAgent.EventAfterRenderObject, value);
			}
			remove
			{
				this.Events.RemoveHandler(RendererEventAgent.EventAfterRenderObject, value);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00018D44 File Offset: 0x00017D44
		internal virtual void OnRelayBeforeRenderEvent(object source, BeforeRenderEvent e)
		{
			if (this.EnableBeginPageEvents)
			{
				BeforeRenderEventHandler beforeRenderEventHandler = (BeforeRenderEventHandler)this.Events[RendererEventAgent.EventBeforeRender];
				if (beforeRenderEventHandler != null)
				{
					beforeRenderEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00018D88 File Offset: 0x00017D88
		internal virtual void OnRelayAfterRenderEvent(object source, AfterRenderEvent e)
		{
			if (this.EnableEndPageEvents)
			{
				AfterRenderEventHandler afterRenderEventHandler = (AfterRenderEventHandler)this.Events[RendererEventAgent.EventAfterRender];
				if (afterRenderEventHandler != null)
				{
					afterRenderEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00018DCC File Offset: 0x00017DCC
		internal virtual void OnRelayBeforeRenderContentEvent(object source, BeforeRenderContentEvent e)
		{
			if (this.EnableBeginPageEvents)
			{
				BeforeRenderContentEventHandler beforeRenderContentEventHandler = (BeforeRenderContentEventHandler)this.Events[RendererEventAgent.EventBeforeRenderContent];
				if (beforeRenderContentEventHandler != null)
				{
					beforeRenderContentEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00018E10 File Offset: 0x00017E10
		internal virtual void OnRelayAfterRenderContentEvent(object source, AfterRenderContentEvent e)
		{
			if (this.EnableEndPageEvents)
			{
				AfterRenderContentEventHandler afterRenderContentEventHandler = (AfterRenderContentEventHandler)this.Events[RendererEventAgent.EventAfterRenderContent];
				if (afterRenderContentEventHandler != null)
				{
					afterRenderContentEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00018E54 File Offset: 0x00017E54
		internal virtual void OnRelayBeforeRenderObjectEvent(object source, BeforeRenderObjectEvent e)
		{
			BeforeRenderObjectEventHandler beforeRenderObjectEventHandler = (BeforeRenderObjectEventHandler)this.Events[RendererEventAgent.EventBeforeRenderObject];
			if (beforeRenderObjectEventHandler != null)
			{
				beforeRenderObjectEventHandler(source, e);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00018E8C File Offset: 0x00017E8C
		internal virtual void OnRelayAfterRenderObjectEvent(object source, AfterRenderObjectEvent e)
		{
			AfterRenderObjectEventHandler afterRenderObjectEventHandler = (AfterRenderObjectEventHandler)this.Events[RendererEventAgent.EventAfterRenderObject];
			if (afterRenderObjectEventHandler != null)
			{
				afterRenderObjectEventHandler(source, e);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00018EC4 File Offset: 0x00017EC4
		internal virtual void OnRelayRenderScriptEvent(object source, OnRenderScriptEvent e)
		{
			if (this.EnableBeginPageEvents)
			{
				OnRenderScriptEventHandler onRenderScriptEventHandler = (OnRenderScriptEventHandler)this.Events[RendererEventAgent.EventOnRenderScript];
				if (onRenderScriptEventHandler != null)
				{
					onRenderScriptEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00018F08 File Offset: 0x00017F08
		internal virtual void OnRelayRenderStyleEvent(object source, OnRenderStyleEvent e)
		{
			if (this.EnableBeginPageEvents)
			{
				OnRenderStyleEventHandler onRenderStyleEventHandler = (OnRenderStyleEventHandler)this.Events[RendererEventAgent.EventOnRenderStyle];
				if (onRenderStyleEventHandler != null)
				{
					onRenderStyleEventHandler(source, e);
				}
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00018F4C File Offset: 0x00017F4C
		internal void Connect(ReportRenderBase o)
		{
			if (o != null)
			{
				o.BeforeRender += this.OnRelayBeforeRenderEvent;
				o.AfterRender += this.OnRelayAfterRenderEvent;
				o.BeforeRenderContent += this.OnRelayBeforeRenderContentEvent;
				o.AfterRenderContent += this.OnRelayAfterRenderContentEvent;
				o.BeforeRenderObject += this.OnRelayBeforeRenderObjectEvent;
				o.AfterRenderObject += this.OnRelayAfterRenderObjectEvent;
				o.OnRenderScript += this.OnRelayRenderScriptEvent;
				o.OnRenderStyle += this.OnRelayRenderStyleEvent;
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00019008 File Offset: 0x00018008
		internal void Disconnect(ReportRenderBase o)
		{
			if (o != null)
			{
				o.BeforeRender -= this.OnRelayBeforeRenderEvent;
				o.AfterRender -= this.OnRelayAfterRenderEvent;
				o.BeforeRenderContent -= this.OnRelayBeforeRenderContentEvent;
				o.AfterRenderContent -= this.OnRelayAfterRenderContentEvent;
				o.BeforeRenderObject -= this.OnRelayBeforeRenderObjectEvent;
				o.AfterRenderObject -= this.OnRelayAfterRenderObjectEvent;
				o.OnRenderScript -= this.OnRelayRenderScriptEvent;
				o.OnRenderStyle -= this.OnRelayRenderStyleEvent;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000190C4 File Offset: 0x000180C4
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x000190DC File Offset: 0x000180DC
		internal bool SeparatePages
		{
			get
			{
				return this.m_bSeparatePages;
			}
			set
			{
				this.m_bSeparatePages = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000190E8 File Offset: 0x000180E8
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00019100 File Offset: 0x00018100
		internal bool EnableBeginPageEvents
		{
			get
			{
				return this.m_bEnableBeginPageEvents;
			}
			set
			{
				this.m_bEnableBeginPageEvents = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x0001910C File Offset: 0x0001810C
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00019124 File Offset: 0x00018124
		internal bool EnableEndPageEvents
		{
			get
			{
				return this.m_bEnableEndPageEvents;
			}
			set
			{
				this.m_bEnableEndPageEvents = value;
			}
		}

		// Token: 0x04000263 RID: 611
		protected static readonly object EventBeforeRender = new object();

		// Token: 0x04000264 RID: 612
		protected static readonly object EventAfterRender = new object();

		// Token: 0x04000265 RID: 613
		protected static readonly object EventOnRenderScript = new object();

		// Token: 0x04000266 RID: 614
		protected static readonly object EventOnRenderStyle = new object();

		// Token: 0x04000267 RID: 615
		protected static readonly object EventBeforeRenderContent = new object();

		// Token: 0x04000268 RID: 616
		protected static readonly object EventAfterRenderContent = new object();

		// Token: 0x04000269 RID: 617
		protected static readonly object EventBeforeRenderObject = new object();

		// Token: 0x0400026A RID: 618
		protected static readonly object EventAfterRenderObject = new object();

		// Token: 0x0400026B RID: 619
		protected bool m_bSeparatePages = true;

		// Token: 0x0400026C RID: 620
		protected bool m_bEnableBeginPageEvents = true;

		// Token: 0x0400026D RID: 621
		protected bool m_bEnableEndPageEvents = true;

		// Token: 0x0400026E RID: 622
		protected EventHandlerList Events = new EventHandlerList();
	}
}
