using System;
using System.IO;
using System.Reflection;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000063 RID: 99
	public class License
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x0000DB58 File Offset: 0x0000BD58
		public void SetLicense(string licenseName)
		{
			switch (0)
			{
			case 0:
			{
				string text = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			switch (0)
			{
			case 0:
			{
				string text2 = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text2 = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			if (licenseName == null)
			{
				throw new ArgumentNullException(string.Intern("licenseName"));
			}
			c000077 c = new c000077();
			c.m00011e(licenseName, Assembly.GetCallingAssembly());
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0000DC20 File Offset: 0x0000BE20
		public void SetLicense(Stream stream)
		{
			switch (0)
			{
			case 0:
			{
				string text = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			switch (0)
			{
			case 0:
			{
				string text2 = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text2 = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			c000077 c = new c000077();
			c.m00011e(stream);
		}
	}
}
