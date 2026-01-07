using System;
using System.IO;
using C1.C1Excel;
using C1.C1Excel.Tokens;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000080 RID: 128
	internal class \u0019\u0001\u0005 : \u0017\u0001\u0005
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x0002FA88 File Offset: 0x0002C288
		public \u0019\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0002FA94 File Offset: 0x0002C294
		public \u0019\u0001\u0005(C1XLBook book, string name, int args) : base(book)
		{
			this.\u0001 = args;
			base.Index = \u0017\u0001\u0005.\u0090\u0003\u0005(name);
			if (base.Index != FuncItemType.UNKNOWN)
			{
				\u0016\u0001\u0005 u0016_u0001_u = \u0017\u0001\u0005.\u0084\u008C(base.Index);
				if (!u0016_u0001_u.IsEmpty && u0016_u0001_u.\u0005 != null && u0016_u0001_u.\u0005.Length > 0)
				{
					base.ParamClass = u0016_u0001_u.\u0005[0];
				}
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002FB00 File Offset: 0x0002C300
		public override int Length
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0002FB04 File Offset: 0x0002C304
		public override int NumArguments
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0002FB0C File Offset: 0x0002C30C
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u0088;
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0002FB10 File Offset: 0x0002C310
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			this.\u0001 = (int)br.ReadByte();
			base.Index = (FuncItemType)br.ReadInt16();
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0002FB34 File Offset: 0x0002C334
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			bw.Write((byte)this.\u0001);
			bw.Write((short)base.Index);
		}

		// Token: 0x04000418 RID: 1048
		private int \u0001;
	}
}
