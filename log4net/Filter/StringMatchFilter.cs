using System;
using System.Text.RegularExpressions;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x020000B0 RID: 176
	public class StringMatchFilter : FilterSkeleton
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0000FB6C File Offset: 0x0000EB6C
		public override void ActivateOptions()
		{
			if (this.m_stringRegexToMatch != null)
			{
				this.m_regexToMatch = new Regex(this.m_stringRegexToMatch, RegexOptions.Compiled);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000FB88 File Offset: 0x0000EB88
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x0000FB90 File Offset: 0x0000EB90
		public bool AcceptOnMatch
		{
			get
			{
				return this.m_acceptOnMatch;
			}
			set
			{
				this.m_acceptOnMatch = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000FB99 File Offset: 0x0000EB99
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0000FBA1 File Offset: 0x0000EBA1
		public string StringToMatch
		{
			get
			{
				return this.m_stringToMatch;
			}
			set
			{
				this.m_stringToMatch = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0000FBAA File Offset: 0x0000EBAA
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000FBB2 File Offset: 0x0000EBB2
		public string RegexToMatch
		{
			get
			{
				return this.m_stringRegexToMatch;
			}
			set
			{
				this.m_stringRegexToMatch = value;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000FBBC File Offset: 0x0000EBBC
		public override FilterDecision Decide(LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			string renderedMessage = loggingEvent.RenderedMessage;
			if (renderedMessage == null || (this.m_stringToMatch == null && this.m_regexToMatch == null))
			{
				return FilterDecision.Neutral;
			}
			if (this.m_regexToMatch != null)
			{
				if (!this.m_regexToMatch.Match(renderedMessage).Success)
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
				if (renderedMessage.IndexOf(this.m_stringToMatch) == -1)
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

		// Token: 0x040001DA RID: 474
		protected bool m_acceptOnMatch = true;

		// Token: 0x040001DB RID: 475
		protected string m_stringToMatch;

		// Token: 0x040001DC RID: 476
		protected string m_stringRegexToMatch;

		// Token: 0x040001DD RID: 477
		protected Regex m_regexToMatch;
	}
}
