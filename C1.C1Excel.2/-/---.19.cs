using System;
using System.IO;
using C1.C1Excel;
using C1.C1Excel.Tokens;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200007F RID: 127
	internal class \u0018\u0001\u0005 : \u0017\u0001\u0005
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x0002F9F8 File Offset: 0x0002C1F8
		public \u0018\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0002FA04 File Offset: 0x0002C204
		public \u0018\u0001\u0005(C1XLBook book, string name) : base(book)
		{
			base.Index = \u0017\u0001\u0005.\u0090\u0003\u0005(name);
			if (base.Index != FuncItemType.UNKNOWN)
			{
				\u0016\u0001\u0005 u0016_u0001_u = \u0017\u0001\u0005.\u0084\u008C(base.Index);
				if (!u0016_u0001_u.IsEmpty)
				{
					base.ParamClass = u0016_u0001_u.\u0004;
				}
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0002FA50 File Offset: 0x0002C250
		public override int Length
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x0002FA54 File Offset: 0x0002C254
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0087;
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0002FA58 File Offset: 0x0002C258
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			base.Index = (FuncItemType)br.ReadInt16();
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0002FA70 File Offset: 0x0002C270
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((short)base.Index);
		}
	}
}
