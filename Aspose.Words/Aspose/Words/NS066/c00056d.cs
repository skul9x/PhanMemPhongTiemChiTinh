using System;

namespace Aspose.Words.NS066
{
	// Token: 0x020004F6 RID: 1270
	internal class c00056d : Node
	{
		// Token: 0x06002EAF RID: 11951 RVA: 0x0010ECA0 File Offset: 0x0010CEA0
		internal c00056d(Document doc) : base(doc)
		{
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x0010ECAC File Offset: 0x0010CEAC
		public override bool Accept(DocumentVisitor visitor)
		{
			return true;
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x0010ECB0 File Offset: 0x0010CEB0
		public override NodeType NodeType
		{
			get
			{
				return NodeType.System;
			}
		}
	}
}
