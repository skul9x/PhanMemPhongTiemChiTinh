using System;
using System.Drawing;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Aspose.Words.NS050
{
	// Token: 0x02000420 RID: 1056
	internal class c0003c7 : ISerializable
	{
		// Token: 0x06002607 RID: 9735 RVA: 0x000D0CB4 File Offset: 0x000CEEB4
		public c0003c7(Font font)
		{
			this.f0014a2 = font;
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000D0CC4 File Offset: 0x000CEEC4
		protected c0003c7(SerializationInfo info, StreamingContext context)
		{
			FontStyle fontStyle = FontStyle.Regular;
			fontStyle = (FontStyle)info.GetValue("Style", fontStyle.GetType());
			this.f0014a2 = new Font(info.GetString("FamilyName"), info.GetSingle("Size"), fontStyle);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000D0D18 File Offset: 0x000CEF18
		[PermissionSet(SecurityAction.Demand, XML = "<PermissionSet class=\"System.Security.PermissionSet\"\r\nversion=\"1\">\r\n<IPermission class=\"System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089\"\r\nversion=\"1\"\r\nFlags=\"SerializationFormatter\"/>\r\n</PermissionSet>\r\n")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("FamilyName", this.f0014a2.FontFamily.Name);
			info.AddValue("Size", this.f0014a2.Size);
			info.AddValue("Style", this.f0014a2.Style);
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x000D0D74 File Offset: 0x000CEF74
		public Font p00029d
		{
			get
			{
				return this.f0014a2;
			}
		}

		// Token: 0x04001F8D RID: 8077
		protected const string f00149f = "Style";

		// Token: 0x04001F8E RID: 8078
		protected const string f0014a0 = "FamilyName";

		// Token: 0x04001F8F RID: 8079
		protected const string f0014a1 = "Size";

		// Token: 0x04001F90 RID: 8080
		[NonSerialized]
		protected Font f0014a2;
	}
}
