using System;
using System.Text;

namespace log4net.Util
{
	// Token: 0x0200007C RID: 124
	public sealed class SystemStringFormat
	{
		// Token: 0x0600035C RID: 860 RVA: 0x0000AD10 File Offset: 0x00009D10
		public SystemStringFormat(IFormatProvider provider, string format, params object[] args)
		{
			this.m_provider = provider;
			this.m_format = format;
			this.m_args = args;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000AD2D File Offset: 0x00009D2D
		public override string ToString()
		{
			return SystemStringFormat.StringFormat(this.m_provider, this.m_format, this.m_args);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000AD48 File Offset: 0x00009D48
		private static string StringFormat(IFormatProvider provider, string format, params object[] args)
		{
			string result;
			try
			{
				if (format == null)
				{
					result = null;
				}
				else if (args == null)
				{
					result = format;
				}
				else
				{
					result = string.Format(provider, format, args);
				}
			}
			catch (Exception ex)
			{
				LogLog.Warn("StringFormat: Exception while rendering format [" + format + "]", ex);
				result = SystemStringFormat.StringFormatError(ex, format, args);
			}
			catch
			{
				LogLog.Warn("StringFormat: Exception while rendering format [" + format + "]");
				result = SystemStringFormat.StringFormatError(null, format, args);
			}
			return result;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000ADD0 File Offset: 0x00009DD0
		private static string StringFormatError(Exception formatException, string format, object[] args)
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder("<log4net.Error>");
				if (formatException != null)
				{
					stringBuilder.Append("Exception during StringFormat: ").Append(formatException.Message);
				}
				else
				{
					stringBuilder.Append("Exception during StringFormat");
				}
				stringBuilder.Append(" <format>").Append(format).Append("</format>");
				stringBuilder.Append("<args>");
				SystemStringFormat.RenderArray(args, stringBuilder);
				stringBuilder.Append("</args>");
				stringBuilder.Append("</log4net.Error>");
				result = stringBuilder.ToString();
			}
			catch (Exception exception)
			{
				LogLog.Error("StringFormat: INTERNAL ERROR during StringFormat error handling", exception);
				result = "<log4net.Error>Exception during StringFormat. See Internal Log.</log4net.Error>";
			}
			catch
			{
				LogLog.Error("StringFormat: INTERNAL ERROR during StringFormat error handling");
				result = "<log4net.Error>Exception during StringFormat. See Internal Log.</log4net.Error>";
			}
			return result;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000AEA4 File Offset: 0x00009EA4
		private static void RenderArray(Array array, StringBuilder buffer)
		{
			if (array == null)
			{
				buffer.Append(SystemInfo.NullText);
				return;
			}
			if (array.Rank != 1)
			{
				buffer.Append(array.ToString());
				return;
			}
			buffer.Append("{");
			int length = array.Length;
			if (length > 0)
			{
				SystemStringFormat.RenderObject(array.GetValue(0), buffer);
				for (int i = 1; i < length; i++)
				{
					buffer.Append(", ");
					SystemStringFormat.RenderObject(array.GetValue(i), buffer);
				}
			}
			buffer.Append("}");
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000AF30 File Offset: 0x00009F30
		private static void RenderObject(object obj, StringBuilder buffer)
		{
			if (obj == null)
			{
				buffer.Append(SystemInfo.NullText);
				return;
			}
			try
			{
				buffer.Append(obj);
			}
			catch (Exception ex)
			{
				buffer.Append("<Exception: ").Append(ex.Message).Append(">");
			}
			catch
			{
				buffer.Append("<Exception>");
			}
		}

		// Token: 0x0400011D RID: 285
		private readonly IFormatProvider m_provider;

		// Token: 0x0400011E RID: 286
		private readonly string m_format;

		// Token: 0x0400011F RID: 287
		private readonly object[] m_args;
	}
}
