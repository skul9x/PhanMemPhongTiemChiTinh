using System;

namespace NLog.Internal
{
	/// <summary>
	/// Simple character tokenizer.
	/// </summary>
	// Token: 0x02000082 RID: 130
	internal class SimpleStringReader
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.SimpleStringReader" /> class.
		/// </summary>
		/// <param name="text">The text to be tokenized.</param>
		// Token: 0x0600031B RID: 795 RVA: 0x0000A158 File Offset: 0x00008358
		public SimpleStringReader(string text)
		{
			this.text = text;
			this.Position = 0;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0000A16E File Offset: 0x0000836E
		// (set) Token: 0x0600031D RID: 797 RVA: 0x0000A176 File Offset: 0x00008376
		internal int Position { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000A17F File Offset: 0x0000837F
		internal string Text
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000A187 File Offset: 0x00008387
		internal int Peek()
		{
			if (this.Position < this.text.Length)
			{
				return (int)this.text[this.Position];
			}
			return -1;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000A1B0 File Offset: 0x000083B0
		internal int Read()
		{
			if (this.Position < this.text.Length)
			{
				return (int)this.text[this.Position++];
			}
			return -1;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000A1EE File Offset: 0x000083EE
		internal string Substring(int p0, int p1)
		{
			return this.text.Substring(p0, p1 - p0);
		}

		// Token: 0x040000D5 RID: 213
		private readonly string text;
	}
}
