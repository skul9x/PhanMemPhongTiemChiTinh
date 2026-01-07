using System;
using System.IO;
using System.Xml;

// Token: 0x02000092 RID: 146
internal class eb : XmlTextReader
{
	// Token: 0x0600052F RID: 1327 RVA: 0x0002737C File Offset: 0x0002637C
	public eb(Stream A_0) : base(A_0)
	{
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x00027385 File Offset: 0x00026385
	public bool c(string A_0)
	{
		if (this.a(A_0))
		{
			return false;
		}
		while (this.Read())
		{
			if (this.a(A_0))
			{
				return false;
			}
			if (this.NodeType == XmlNodeType.Element)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x000273B1 File Offset: 0x000263B1
	public object a(Type A_0)
	{
		this.Read();
		return Convert.ChangeType(this.Value, A_0);
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x000273C6 File Offset: 0x000263C6
	public bool a(string A_0)
	{
		return this.Name == A_0 && ((this.NodeType == XmlNodeType.Element && this.IsEmptyElement) || this.NodeType == XmlNodeType.EndElement);
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x000273F5 File Offset: 0x000263F5
	public string b(string A_0)
	{
		return cj.f(this, A_0);
	}
}
