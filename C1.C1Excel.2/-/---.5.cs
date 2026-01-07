using System;
using System.IO;
using System.Text;
using C1.C1Excel;

namespace \u0090\u009F\u0004
{
	// Token: 0x02000071 RID: 113
	internal class \u0005\u0001\u0005 : \u0003\u0001\u0005
	{
		// Token: 0x060004FA RID: 1274 RVA: 0x0002D12C File Offset: 0x0002992C
		public \u0005\u0001\u0005(C1XLBook book) : base(book)
		{
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0002D138 File Offset: 0x00029938
		public \u0005\u0001\u0005(C1XLBook book, string s) : base(book)
		{
			this.\u0001 = s;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x0002D148 File Offset: 0x00029948
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x0002D160 File Offset: 0x00029960
		public string Value
		{
			get
			{
				if (this.\u0001 != null)
				{
					return this.\u0001;
				}
				return string.Empty;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0002D16C File Offset: 0x0002996C
		public override int Length
		{
			get
			{
				string text = this.Value;
				text = text.Substring(0, Math.Min(text.Length, 255));
				bool flag = \u0005\u0001\u0005.\u0010\u0098\u0004(text);
				return text.Length * (flag ? 2 : 1) + 3;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0002D1B0 File Offset: 0x000299B0
		public override \u008D\u0001\u0005 Identifier
		{
			get
			{
				return \u008D\u0001\u0005.\u001D;
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0002D1B4 File Offset: 0x000299B4
		public override void Read(BinaryReader br)
		{
			base.Read(br);
			int num = (int)br.ReadByte();
			bool flag = (br.ReadByte() & 1) != 0;
			byte[] array = new byte[flag ? (2 * num) : num];
			br.Read(array, 0, array.Length);
			Encoding encoding = flag ? Encoding.Unicode : Encoding.ASCII;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				using (StreamReader streamReader = new StreamReader(memoryStream, encoding))
				{
					this.\u0001 = streamReader.ReadToEnd();
				}
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0002D260 File Offset: 0x00029A60
		public override void Write(BinaryWriter bw)
		{
			base.Write(bw);
			string text = this.Value;
			int length = text.Length;
			text = text.Substring(0, Math.Min(length, 255));
			length = text.Length;
			bool flag = \u0005\u0001\u0005.\u0010\u0098\u0004(text);
			bw.Write((byte)length);
			bw.Write(flag ? 1 : 0);
			byte[] buffer = new byte[flag ? (2 + 2 * length) : length];
			Encoding encoding = flag ? Encoding.Unicode : Encoding.ASCII;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream, encoding))
				{
					streamWriter.Write(text);
				}
			}
			bw.Write(buffer, flag ? 2 : 0, flag ? (2 * length) : length);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0002D348 File Offset: 0x00029B48
		public override string ToString()
		{
			return "\"" + this.\u0001 + "\"";
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0002D360 File Offset: 0x00029B60
		private static bool \u0010\u0098\u0004(string text)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (text[i] > '\u007f')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000405 RID: 1029
		private string \u0001;
	}
}
