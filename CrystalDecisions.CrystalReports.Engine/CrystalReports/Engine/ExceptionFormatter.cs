using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000027 RID: 39
	internal class ExceptionFormatter
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00004DEC File Offset: 0x00003DEC
		public static string GetFormattedStackTrace(Exception e)
		{
			ExceptionFormatter exceptionFormatter = new ExceptionFormatter(e);
			exceptionFormatter.PrepareFormatter();
			return exceptionFormatter.FormattedStackTrace;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004E12 File Offset: 0x00003E12
		internal ExceptionFormatter(Exception e) : this(e, null, null)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00004E20 File Offset: 0x00003E20
		internal ExceptionFormatter(Exception e, string message, string postMessage)
		{
			this.m_message = message;
			this.m_postMessage = postMessage;
			this.m_e = e;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004E4C File Offset: 0x00003E4C
		public virtual void PrepareFormatter()
		{
			for (Exception ex = this.m_e; ex != null; ex = ex.InnerException)
			{
				this.m_exStack.Add(ex);
				this.m_initialException = ex;
			}
			this.m_sStackTrace = this.FormattedStackTrace;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00004E98 File Offset: 0x00003E98
		protected virtual Exception Exception
		{
			get
			{
				return this.m_e;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00004EB0 File Offset: 0x00003EB0
		protected virtual string ErrorTitle
		{
			get
			{
				return this.m_initialException.Message;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00004ED0 File Offset: 0x00003ED0
		protected virtual string Description
		{
			get
			{
				string result;
				if (this.m_message != null)
				{
					result = this.m_message;
				}
				else
				{
					result = string.Empty;
				}
				return result;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00004F00 File Offset: 0x00003F00
		protected virtual string FormattedStackTrace
		{
			get
			{
				string sStackTrace;
				if (this.m_sStackTrace != null)
				{
					sStackTrace = this.m_sStackTrace;
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = this.m_exStack.Count - 1; i >= 0; i--)
					{
						if (i < this.m_exStack.Count - 1)
						{
							stringBuilder.Append("\r\n");
						}
						Exception ex = (Exception)this.m_exStack[i];
						stringBuilder.Append("[" + this.m_exStack[i].GetType().Name);
						if (ex is ExternalException && ((ExternalException)ex).ErrorCode != 0)
						{
							stringBuilder.Append(" (0x" + ((ExternalException)ex).ErrorCode.ToString("x") + ")");
						}
						if (ex.Message != null && ex.Message.Length > 0)
						{
							stringBuilder.Append(": " + ex.Message);
						}
						stringBuilder.Append("]\r\n");
					}
					StackTrace stackTrace = new StackTrace(true);
					for (int j = 0; j < stackTrace.FrameCount; j++)
					{
						StackFrame frame = stackTrace.GetFrame(j);
						MethodBase method = frame.GetMethod();
						Type declaringType = method.DeclaringType;
						string text = string.Empty;
						if (declaringType != null)
						{
							text = declaringType.Namespace;
						}
						if (text != null)
						{
							text += ".";
						}
						if (declaringType == null)
						{
							stringBuilder.Append("   " + method.Name + "(");
						}
						else
						{
							stringBuilder.Append(string.Concat(new string[]
							{
								"   ",
								text,
								declaringType.Name,
								".",
								method.Name,
								"("
							}));
						}
						ParameterInfo[] parameters = method.GetParameters();
						for (int k = 0; k < parameters.Length; k++)
						{
							stringBuilder.Append(((k != 0) ? ", " : "") + parameters[k].ParameterType.Name + " " + parameters[k].Name);
						}
						stringBuilder.Append(")");
						if (frame.GetILOffset() != -1)
						{
							string fileName = frame.GetFileName();
							if (fileName != null)
							{
								if (this.m_fileName == null && File.Exists(fileName))
								{
									this.m_fileName = fileName;
									this.m_line = frame.GetFileLineNumber();
								}
								stringBuilder.Append(string.Concat(new object[]
								{
									" in ",
									fileName,
									":",
									frame.GetFileLineNumber()
								}));
							}
						}
						else
						{
							stringBuilder.Append(" +" + frame.GetNativeOffset());
						}
						stringBuilder.Append("\r\n");
					}
					this.m_sStackTrace = HttpUtility.HtmlEncode(stringBuilder.ToString());
					sStackTrace = this.m_sStackTrace;
				}
				return sStackTrace;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00005294 File Offset: 0x00004294
		protected virtual string PostMessage
		{
			get
			{
				return this.m_postMessage;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000052AC File Offset: 0x000042AC
		protected virtual bool ShowSourceFileInfo
		{
			get
			{
				return this.m_fileName != null;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000052CC File Offset: 0x000042CC
		protected virtual string SourceFileName
		{
			get
			{
				return this.m_fileName;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000052E4 File Offset: 0x000042E4
		protected virtual int SourceFileLineNumber
		{
			get
			{
				return this.m_line;
			}
		}

		// Token: 0x0400003B RID: 59
		protected Exception m_e;

		// Token: 0x0400003C RID: 60
		protected Exception m_initialException;

		// Token: 0x0400003D RID: 61
		protected ArrayList m_exStack = new ArrayList();

		// Token: 0x0400003E RID: 62
		protected string m_fileName;

		// Token: 0x0400003F RID: 63
		protected int m_line;

		// Token: 0x04000040 RID: 64
		private string m_sStackTrace;

		// Token: 0x04000041 RID: 65
		protected string m_message;

		// Token: 0x04000042 RID: 66
		protected string m_postMessage;
	}
}
