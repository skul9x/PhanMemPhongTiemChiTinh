using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x020000B1 RID: 177
	public class PropertyFilter : StringMatchFilter
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0000FC4A File Offset: 0x0000EC4A
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0000FC52 File Offset: 0x0000EC52
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000FC5C File Offset: 0x0000EC5C
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			if (this.m_key == null)
			{
				return FilterDecision.Neutral;
			}
			object obj = loggingEvent.LookupProperty(this.m_key);
			string text = loggingEvent.Repository.RendererMap.FindAndRender(obj);
			if (text == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
			{
				return FilterDecision.Neutral;
			}
			if (this.m_regexToMatch != null)
			{
				if (!this.m_regexToMatch.Match(text).Success)
				{
					return FilterDecision.Neutral;
				}
				if (this.m_acceptOnMatch)
				{
					return FilterDecision.Accept;
				}
				return FilterDecision.Deny;
			}
			else
			{
				if (this.m_stringToMatch == null)
				{
					return FilterDecision.Neutral;
				}
				if (text.IndexOf(this.m_stringToMatch) == -1)
				{
					return FilterDecision.Neutral;
				}
				if (this.m_acceptOnMatch)
				{
					return FilterDecision.Accept;
				}
				return FilterDecision.Deny;
			}
		}

		// Token: 0x040001DE RID: 478
		private string m_key;
	}
}
