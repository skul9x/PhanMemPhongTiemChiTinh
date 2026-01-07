using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000340 RID: 832
	[DefaultEvent("ServerChange")]
	[ValidationProperty("Value")]
	public class HtmlInputGenericControl : HtmlInputControl, IPostBackDataHandler
	{
		// Token: 0x0600264E RID: 9806 RVA: 0x0007DDD0 File Offset: 0x0007BFD0
		public HtmlInputGenericControl() : base("text")
		{
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x0007DDDD File Offset: 0x0007BFDD
		public HtmlInputGenericControl(string type) : base(type)
		{
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002650 RID: 9808 RVA: 0x0007DDE6 File Offset: 0x0007BFE6
		// (remove) Token: 0x06002651 RID: 9809 RVA: 0x0007DDF9 File Offset: 0x0007BFF9
		[WebCategory("Action")]
		[WebSysDescription("HtmlInputText_ServerChange")]
		public event EventHandler ServerChange
		{
			add
			{
				base.Events.AddHandler(HtmlInputGenericControl.EventServerChange, value);
			}
			remove
			{
				base.Events.RemoveHandler(HtmlInputGenericControl.EventServerChange, value);
			}
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x0007DE0C File Offset: 0x0007C00C
		protected virtual void OnServerChange(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[HtmlInputGenericControl.EventServerChange];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x0007DE3A File Offset: 0x0007C03A
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!base.Disabled && this.Page != null)
			{
				this.Page.RegisterEnabledControl(this);
			}
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x0007DE5F File Offset: 0x0007C05F
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x0007DE6C File Offset: 0x0007C06C
		protected virtual bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string value = this.Value;
			string value2 = postCollection.GetValues(postDataKey)[0];
			if (!value.Equals(value2))
			{
				base.ValidateEvent(postDataKey);
				this.Value = value2;
				return true;
			}
			return false;
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x0007DEA4 File Offset: 0x0007C0A4
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x0007DEAC File Offset: 0x0007C0AC
		protected virtual void RaisePostDataChangedEvent()
		{
			this.OnServerChange(EventArgs.Empty);
		}

		// Token: 0x04001DB3 RID: 7603
		private static readonly object EventServerChange = new object();
	}
}
