using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x020000D5 RID: 213
	[Serializable]
	public class LocationInfo
	{
		// Token: 0x06000646 RID: 1606 RVA: 0x00012C38 File Offset: 0x00011C38
		public LocationInfo(Type callerStackBoundaryDeclaringType)
		{
			this.m_className = "?";
			this.m_fileName = "?";
			this.m_lineNumber = "?";
			this.m_methodName = "?";
			this.m_fullInfo = "?";
			if (callerStackBoundaryDeclaringType != null)
			{
				try
				{
					StackTrace stackTrace = new StackTrace(true);
					for (int i = 0; i < stackTrace.FrameCount; i++)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						if (frame != null && frame.GetMethod().DeclaringType == callerStackBoundaryDeclaringType)
						{
							IL_93:
							while (i < stackTrace.FrameCount)
							{
								StackFrame frame2 = stackTrace.GetFrame(i);
								if (frame2 != null && frame2.GetMethod().DeclaringType != callerStackBoundaryDeclaringType)
								{
									break;
								}
								i++;
							}
							if (i < stackTrace.FrameCount)
							{
								StackFrame frame3 = stackTrace.GetFrame(i);
								if (frame3 != null)
								{
									MethodBase method = frame3.GetMethod();
									if (method != null)
									{
										this.m_methodName = method.Name;
										if (method.DeclaringType != null)
										{
											this.m_className = method.DeclaringType.FullName;
										}
									}
									this.m_fileName = frame3.GetFileName();
									this.m_lineNumber = frame3.GetFileLineNumber().ToString(NumberFormatInfo.InvariantInfo);
									this.m_fullInfo = string.Concat(new object[]
									{
										this.m_className,
										'.',
										this.m_methodName,
										'(',
										this.m_fileName,
										':',
										this.m_lineNumber,
										')'
									});
								}
							}
							return;
						}
					}
					goto IL_93;
				}
				catch (SecurityException)
				{
					LogLog.Debug("LocationInfo: Security exception while trying to get caller stack frame. Error Ignored. Location Information Not Available.");
				}
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00012DF0 File Offset: 0x00011DF0
		public LocationInfo(string className, string methodName, string fileName, string lineNumber)
		{
			this.m_className = className;
			this.m_fileName = fileName;
			this.m_lineNumber = lineNumber;
			this.m_methodName = methodName;
			this.m_fullInfo = string.Concat(new object[]
			{
				this.m_className,
				'.',
				this.m_methodName,
				'(',
				this.m_fileName,
				':',
				this.m_lineNumber,
				')'
			});
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00012E7F File Offset: 0x00011E7F
		public string ClassName
		{
			get
			{
				return this.m_className;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00012E87 File Offset: 0x00011E87
		public string FileName
		{
			get
			{
				return this.m_fileName;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00012E8F File Offset: 0x00011E8F
		public string LineNumber
		{
			get
			{
				return this.m_lineNumber;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00012E97 File Offset: 0x00011E97
		public string MethodName
		{
			get
			{
				return this.m_methodName;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00012E9F File Offset: 0x00011E9F
		public string FullInfo
		{
			get
			{
				return this.m_fullInfo;
			}
		}

		// Token: 0x04000236 RID: 566
		private const string NA = "?";

		// Token: 0x04000237 RID: 567
		private readonly string m_className;

		// Token: 0x04000238 RID: 568
		private readonly string m_fileName;

		// Token: 0x04000239 RID: 569
		private readonly string m_lineNumber;

		// Token: 0x0400023A RID: 570
		private readonly string m_methodName;

		// Token: 0x0400023B RID: 571
		private readonly string m_fullInfo;
	}
}
